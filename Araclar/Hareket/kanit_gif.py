# -*- coding: utf-8 -*-
"""Çocuk hareketi kanıtı: HareketKanit'in (Unity editör aracı) kare dizilerinden GIF ve bakış sayfası kurar.

Kullanım:
  python -I Araclar/Hareket/kanit_gif.py <kare klasörü> <çıktı klasörü> [--sayfa] [--sadece ad1,ad2]

<kare klasörü>: Captures/<tarih>_CocukHareket/<etiket>  (içinde <koşul>/oyun_NNNN.jpg, yan_NNNN.jpg, kare.tsv)
Çıktı: <çıktı>/<koşul>_oyun.gif (270x480), <koşul>_yan.gif (480x360), 20 kare/sn, ffmpeg paletiyle.
Yan görüntünün altına zaman, hız ve ağır çekim ölçeği yazılır. --sayfa: <çıktı>/_sayfa/<koşul>_yan.jpg, _oyun.jpg (kare şeridi).
"""
import os, subprocess, sys, tempfile, shutil
from PIL import Image, ImageDraw, ImageFont

FPS = 20

def font(boy):
    for ad in ("consola.ttf", "arial.ttf", "DejaVuSans.ttf"):
        try: return ImageFont.truetype(ad, boy)
        except OSError: pass
    return ImageFont.load_default()

def meta_oku(kl):
    m = {}
    yol = os.path.join(kl, "kare.tsv")
    if os.path.exists(yol):
        for s in open(yol, encoding="utf-8"):
            p = s.strip().split("\t")
            if len(p) >= 5: m[int(p[0])] = (float(p[1]), float(p[2]), float(p[3]), float(p[4]))
    return m

def gif(kareler, hedef, en, boy, meta=None):
    tmp = tempfile.mkdtemp(prefix="kanit_")
    try:
        f = font(15)
        for i, k in enumerate(kareler):
            im = Image.open(k).convert("RGB")
            if im.size != (en, boy): im = im.resize((en, boy), Image.LANCZOS)
            if meta is not None and i in meta:
                t, v, olcek, _ = meta[i]
                yazi = "t=%5.2f sn  hız=%4.2f m/sn" % (t, v) + ("  AĞIR ÇEKİM x%.3g" % olcek if olcek < 0.995 else "")
                d = ImageDraw.Draw(im)
                d.rectangle([0, boy - 22, en, boy], fill=(20, 20, 20))
                d.text((6, boy - 19), yazi, font=f, fill=(255, 220, 120) if olcek < 0.995 else (235, 235, 235))
            im.save(os.path.join(tmp, "k_%04d.png" % i))
        suz = "fps=%d,split[a][b];[a]palettegen=max_colors=160:stats_mode=diff[p];[b][p]paletteuse=dither=bayer:bayer_scale=4:diff_mode=rectangle" % FPS
        subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-framerate", str(FPS), "-i", os.path.join(tmp, "k_%04d.png"),
                        "-filter_complex", suz, hedef], check=True)
    finally:
        shutil.rmtree(tmp, ignore_errors=True)

def sayfa(kareler, hedef, en, boy, sutun, adet):
    if not kareler: return
    sec = [kareler[round(i * (len(kareler) - 1) / max(1, adet - 1))] for i in range(min(adet, len(kareler)))]
    satir = (len(sec) + sutun - 1) // sutun
    s = Image.new("RGB", (en * sutun, boy * satir), (30, 30, 30))
    for i, k in enumerate(sec):
        im = Image.open(k).convert("RGB").resize((en, boy), Image.LANCZOS)
        s.paste(im, ((i % sutun) * en, (i // sutun) * boy))
    s.save(hedef, quality=82)

def main():
    a = [x for x in sys.argv[1:] if not x.startswith("--")]
    if len(a) < 2: print(__doc__); return
    kok, cikti = a[0], a[1]
    sayfali = "--sayfa" in sys.argv
    sadece = None
    if "--sadece" in sys.argv: sadece = set(sys.argv[sys.argv.index("--sadece") + 1].split(","))
    os.makedirs(cikti, exist_ok=True)
    if sayfali: os.makedirs(os.path.join(cikti, "_sayfa"), exist_ok=True)
    for ad in sorted(os.listdir(kok)):
        kl = os.path.join(kok, ad)
        if not os.path.isdir(kl) or (sadece and ad not in sadece): continue
        meta = meta_oku(kl)
        for tur, en, boy in (("oyun", 270, 480), ("yan", 480, 360)):
            kareler = sorted(os.path.join(kl, f) for f in os.listdir(kl) if f.startswith(tur + "_") and f.endswith(".jpg"))
            if not kareler: continue
            gif(kareler, os.path.join(cikti, "%s_%s.gif" % (ad, tur)), en, boy, meta if tur == "yan" else None)
            if sayfali:
                if tur == "yan": sayfa(kareler, os.path.join(cikti, "_sayfa", ad + "_yan.jpg"), 320, 240, 6, 24)
                else: sayfa(kareler, os.path.join(cikti, "_sayfa", ad + "_oyun.jpg"), 180, 320, 8, 8)
        print(ad, len(meta))

if __name__ == "__main__":
    main()

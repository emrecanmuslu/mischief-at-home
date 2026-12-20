"""Mischief at Home — Otomatik 9:16 Dikey Reklam Kurgu Araci (OpenCV + PIL + FFmpeg).
Kullanim:
  1) Ornek teaser videosu uretmek icin:
       python Araclar/Reklam/reklam_kurgula.py --ornek
  2) Ham iPhone/Android kayitlarini kurgulamak icin:
       Araclar/Reklam/ham_kayitlar/ icine 01_vazo.mov (veya .mp4) vb. atin, sonra:
       python Araclar/Reklam/reklam_kurgula.py
"""
import os, sys, math, subprocess, glob
import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont

DIR = os.path.dirname(os.path.abspath(__file__))
KOK = os.path.abspath(os.path.join(DIR, "..", ".."))
HAM_DIR = os.path.join(DIR, "ham_kayitlar")
CIKTI_DIR = os.path.join(DIR, "cikti")
MAGAZA_DIR = os.path.join(KOK, "Tasarim", "Magaza")
SES_DIR = os.path.join(KOK, "Araclar", "Ses", "dunya23_sesler")
os.makedirs(HAM_DIR, exist_ok=True)
os.makedirs(CIKTI_DIR, exist_ok=True)

W, H, FPS = 1080, 1920, 30
LOGO_PATH = os.path.join(MAGAZA_DIR, "Logo_MischiefAtHome.png")

SENARYOLAR = {
    "01_vazo":  ("VAZOYU KURTAR!",    "Annesi görmeden rafa kaldır!", 7.0),
    "02_kedi":  ("KEDİYİ KURTAR!",    "Yumağı yukarıya koy!",         7.0),
    "03_priz":  ("ÇATALI DURDUR!",    "Prizi hemen kapat!",           8.0),
    "04_kopuk": ("BANYOYU KURTAR!",   "Tabureye çıkmasına izin verme!", 8.0),
    "05_tk":    ("ANNESİ GÖRMEDEN!",  "Tuvalet kâğıdını sakla!",      7.0),
}

def font(size, bold=True):
    for p in (
        r"C:\Windows\Fonts\segoeuib.ttf" if bold else r"C:\Windows\Fonts\segoeui.ttf",
        r"C:\Windows\Fonts\arialbd.ttf" if bold else r"C:\Windows\Fonts\arial.ttf",
    ):
        if os.path.exists(p): return ImageFont.truetype(p, size)
    return ImageFont.load_default()

F_BASLIK = font(74, True)
F_ALT    = font(38, False)
F_FAIL   = font(118, True)
F_CTA    = font(54, True)
F_BTN    = font(46, True)
LOGO_IMG = Image.open(LOGO_PATH).convert("RGBA") if os.path.exists(LOGO_PATH) else None

def ust_serit_ciz(im_rgba, baslik, alt_yazi, ilerleme, tehlike=True):
    d = ImageDraw.Draw(im_rgba)
    # Ust yumusak bant
    d.rectangle([(0, 0), (W, 290)], fill=(252, 245, 232, 232))
    d.line([(0, 290), (W, 290)], fill=(214, 184, 152, 255), width=6)

    # Baslik
    bb = d.textbbox((0, 0), baslik, font=F_BASLIK)
    bw = bb[2] - bb[0]
    bx = (W - bw) // 2
    d.text((bx + 3, 52), baslik, font=F_BASLIK, fill=(255, 255, 255, 180))
    d.text((bx, 48), baslik, font=F_BASLIK, fill=(198, 62, 48, 255) if tehlike else (68, 46, 36, 255))

    # Alt yazi
    ab = d.textbbox((0, 0), alt_yazi, font=F_ALT)
    aw = ab[2] - ab[0]
    d.text(((W - aw) // 2, 146), alt_yazi, font=F_ALT, fill=(92, 68, 54, 255))

    # Kirmizi/yesil tehlike geri sayim bari
    bx0, bx1, by0, by1 = 110, W - 110, 218, 252
    d.rounded_rectangle([(bx0, by0), (bx1, by1)], radius=17, fill=(228, 214, 196, 255))
    dol = max(0.04, min(1.0, 1.0 - ilerleme))
    fx1 = int(bx0 + (bx1 - bx0) * dol)
    bar_col = (76, 176, 114, 255) if dol > 0.5 else ((236, 168, 52, 255) if dol > 0.25 else (222, 62, 54, 255))
    d.rounded_rectangle([(bx0, by0), (fx1, by1)], radius=17, fill=bar_col)
    return im_rgba

def fail_muhru_ciz(im_rgba, t_local):
    # 0..1.4 sn arasi yaylanan kirmizi "EYVAH!" muhru
    if t_local < 0 or t_local > 1.8: return im_rgba
    sc = min(1.0, t_local / 0.16)
    sc = 1.0 + 0.14 * math.sin(min(1.0, t_local / 0.35) * math.pi) if t_local < 0.35 else 1.0
    ov = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(ov)
    # Kirmizi kenar parlamasi
    flash = int(max(0.0, 1.0 - t_local / 0.45) * 90)
    if flash > 0:
        d.rectangle([(0, 0), (W, H)], fill=(220, 48, 42, flash))
    bw, bh = int(620 * sc), int(186 * sc)
    x0, y0 = (W - bw) // 2, (H - bh) // 2 - 40
    d.rounded_rectangle([(x0, y0), (x0 + bw, y0 + bh)], radius=36, fill=(214, 52, 46, 242), outline=(255, 246, 232, 255), width=10)
    txt = "EYVAH!"
    tb = d.textbbox((0, 0), txt, font=F_FAIL)
    tw, th = tb[2] - tb[0], tb[3] - tb[1]
    d.text(((W - tw) // 2 - tb[0], y0 + (bh - th) // 2 - tb[1]), txt, font=F_FAIL, fill=(255, 250, 242, 255))
    return Image.alpha_composite(im_rgba, ov)

def kapanis_karti(t_local):
    # 2.6 sn animasyonlu logo + CTA kapanis karti
    im = Image.new("RGBA", (W, H), (246, 236, 220, 255))
    d = ImageDraw.Draw(im)
    # Yumusak puantiyeli kece arka plan
    for r in range(8):
        for c in range(5):
            cx, cy = 110 + c * 215 + (r % 2) * 80, 140 + r * 240
            d.ellipse([(cx - 18, cy - 18), (cx + 18, cy + 18)], fill=(235, 222, 202, 255))
    # Logo (hafif yaylanarak girer)
    sc = 0.86 + 0.14 * min(1.0, t_local / 0.35)
    if LOGO_IMG:
        lw = int(840 * sc)
        lh = int(LOGO_IMG.height * (lw / LOGO_IMG.width))
        lg = LOGO_IMG.resize((lw, lh), Image.LANCZOS)
        im.alpha_composite(lg, ((W - lw) // 2, 460 + (int(840 * LOGO_IMG.height / LOGO_IMG.width) - lh) // 2))
    # Slogan + nabiz atan "ŞİMDİ İNDİR" dugmesi
    cta = "SEN DURDURABİLİR MİSİN?"
    cb = d.textbbox((0, 0), cta, font=F_CTA)
    d.text(((W - (cb[2] - cb[0])) // 2, 1080), cta, font=F_CTA, fill=(78, 52, 38, 255))
    pulse = 1.0 + 0.045 * math.sin(t_local * 7.0)
    bw, bh = int(560 * pulse), int(124 * pulse)
    bx0, by0 = (W - bw) // 2, 1220 - (bh - 124) // 2
    d.rounded_rectangle([(bx0, by0 + 10), (bx0 + bw, by0 + bh + 10)], radius=62, fill=(168, 66, 50, 255))
    d.rounded_rectangle([(bx0, by0), (bx0 + bw, by0 + bh)], radius=62, fill=(224, 96, 74, 255), outline=(255, 246, 232, 255), width=6)
    bt = "ŞİMDİ İNDİR!"
    bb = d.textbbox((0, 0), bt, font=F_BTN)
    d.text(((W - (bb[2] - bb[0])) // 2 - bb[0], by0 + (bh - (bb[3] - bb[1])) // 2 - bb[1]), bt, font=F_BTN, fill=(255, 250, 244, 255))
    return im.convert("RGB")

def ken_burns(pil_img, t, dur, z0=1.0, z1=1.12, dx=0.0):
    u = max(0.0, min(1.0, t / max(0.01, dur)))
    z = z0 + (z1 - z0) * u
    w, h = pil_img.size
    sc = max(W / w, H / h) * z
    nw, nh = int(w * sc), int(h * sc)
    im = pil_img.resize((nw, nh), Image.BILINEAR)
    cx = (nw - W) // 2 + int(dx * u * W)
    cx = max(0, min(nw - W, cx))
    cy = max(0, min(nh - H, (nh - H) // 2))
    return im.crop((cx, cy, cx + W, cy + H)).convert("RGBA")

def sesle_birlestir(sessiz_mp4, cikti_mp4, sfx_olaylar):
    # FFmpeg ile H.264 + AAC ses miksaji (Google Ads / TikTok / Reels uyumlu yuv420p)
    cmd = ["ffmpeg", "-y", "-i", sessiz_mp4]
    valid_sfx = [(p, ms) for p, ms in sfx_olaylar if os.path.exists(p)]
    if not valid_sfx:
        cmd += ["-c:v", "libx264", "-pix_fmt", "yuv420p", "-movflags", "+faststart", cikti_mp4]
    else:
        for p, _ in valid_sfx: cmd += ["-i", p]
        filt = []
        labels = []
        for idx, (_, ms) in enumerate(valid_sfx, start=1):
            filt.append(f"[{idx}:a]adelay={ms}|{ms},volume=0.9[a{idx}]")
            labels.append(f"[a{idx}]")
        filt.append(f"{''.join(labels)}amix=inputs={len(labels)}:duration=longest:normalize=0[aout]")
        cmd += ["-filter_complex", ";".join(filt), "-map", "0:v", "-map", "[aout]",
                "-c:v", "libx264", "-pix_fmt", "yuv420p", "-c:a", "aac", "-b:a", "128k",
                "-shortest", "-movflags", "+faststart", cikti_mp4]
    subprocess.run(cmd, check=True, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    try: os.remove(sessiz_mp4)
    except: pass

def ornek_teaser_uret():
    # Mevcut 3D magaza gorselleriyle 12 sn'lik ornek dikey (9:16) reklam videosu
    p1 = Image.open(os.path.join(MAGAZA_DIR, "Promo_01_Salon.png")).convert("RGB")
    p2 = Image.open(os.path.join(MAGAZA_DIR, "AppIcon_1024.png")).convert("RGB")
    p3 = Image.open(os.path.join(MAGAZA_DIR, "Promo_03_Yazlik.png")).convert("RGB")
    p4 = Image.open(os.path.join(MAGAZA_DIR, "Promo_04_MetaEv.png")).convert("RGB")

    tmp_mp4 = os.path.join(CIKTI_DIR, "_tmp_ornek.mp4")
    out_mp4 = os.path.join(CIKTI_DIR, "Ornek_Teaser_9x16.mp4")
    vw = cv2.VideoWriter(tmp_mp4, cv2.VideoWriter_fourcc(*"mp4v"), FPS, (W, H))

    toplam_sn = 12.0
    n_kare = int(toplam_sn * FPS)
    for f in range(n_kare):
        t = f / FPS
        if t < 3.4:
            im = ken_burns(p1, t, 3.4, 1.02, 1.12)
            im = ust_serit_ciz(im, "VAZOYU KURTAR!", "Annesi görmeden hemen kaldır!", t / 5.8, tehlike=True)
            frame = im.convert("RGB")
        elif t < 6.0:
            im = ken_burns(p2, t - 3.4, 2.6, 1.0, 1.14)
            im = ust_serit_ciz(im, "VAZOYU KURTAR!", "EYVAH! Geç kaldın!", t / 5.8, tehlike=True)
            if t >= 4.2: im = fail_muhru_ciz(im, t - 4.2)
            frame = im.convert("RGB")
        elif t < 7.8:
            im = ken_burns(p3, t - 6.0, 1.8, 1.02, 1.10)
            im = ust_serit_ciz(im, "3 DÜNYA · 120+ BÖLÜM", "Ev, Yazlık ve Plaj Macerası!", 0.2, tehlike=False)
            frame = im.convert("RGB")
        elif t < 9.4:
            im = ken_burns(p4, t - 7.8, 1.6, 1.02, 1.10)
            im = ust_serit_ciz(im, "EVİNİ DEKORE ET!", "Yıldızlarla odaları süsle!", 0.1, tehlike=False)
            frame = im.convert("RGB")
        else:
            frame = kapanis_karti(t - 9.4)
        vw.write(cv2.cvtColor(np.asarray(frame), cv2.COLOR_RGB2BGR))
    vw.release()

    sfx = [
        (os.path.join(SES_DIR, "sfx_dedektor_bip.wav"), 600),
        (os.path.join(SES_DIR, "sfx_dedektor_bip.wav"), 1800),
        (os.path.join(SES_DIR, "sfx_pompa_patla.wav"),  4200),
        (os.path.join(SES_DIR, "sfx_palyaco_boing.wav"), 4400),
        (os.path.join(SES_DIR, "sfx_su_yuzdu.wav"),     6100),
        (os.path.join(SES_DIR, "sfx_radyo_kilit.wav"),  9400),
    ]
    sesle_birlestir(tmp_mp4, out_mp4, sfx)
    print(f"[VIDEO] {out_mp4} (12.0 sn · 1080x1920 9:16 H.264+AAC) TAMAM!")

def ham_kayit_kurgula(ham_yol):
    kok_ad = os.path.splitext(os.path.basename(ham_yol))[0]
    baslik, alt_yazi, fail_sn = SENARYOLAR.get(kok_ad, ("FELAKETİ DURDUR!", "Annesi görmeden kurtar!", 7.0))
    cap = cv2.VideoCapture(ham_yol)
    src_fps = cap.get(cv2.CAP_PROP_FPS) or 30.0
    src_n = int(cap.get(cv2.CAP_PROP_FRAME_COUNT))
    src_dur = min(13.0, src_n / src_fps)

    tmp_mp4 = os.path.join(CIKTI_DIR, f"_tmp_{kok_ad}.mp4")
    out_mp4 = os.path.join(CIKTI_DIR, f"Reklam_{kok_ad}_9x16.mp4")
    vw = cv2.VideoWriter(tmp_mp4, cv2.VideoWriter_fourcc(*"mp4v"), FPS, (W, H))

    out_n = int(src_dur * FPS)
    for f in range(out_n):
        t = f / FPS
        cap.set(cv2.CAP_PROP_POS_MSEC, t * 1000.0)
        ok, bgr = cap.read()
        if not ok: break
        rgb = cv2.cvtColor(bgr, cv2.COLOR_BGR2RGB)
        im = Image.fromarray(rgb)
        sc = max(W / im.width, H / im.height)
        nw, nh = int(im.width * sc), int(im.height * sc)
        im = im.resize((nw, nh), Image.BILINEAR)
        im = im.crop(((nw - W)//2, (nh - H)//2, (nw + W)//2, (nh + H)//2)).convert("RGBA")
        im = ust_serit_ciz(im, baslik, alt_yazi, t / max(1.0, fail_sn + 0.5), tehlike=True)
        if t >= fail_sn: im = fail_muhru_ciz(im, t - fail_sn)
        vw.write(cv2.cvtColor(np.asarray(im.convert("RGB")), cv2.COLOR_RGB2BGR))
    cap.release()
    # 2.6 sn kapanis karti
    for f in range(int(2.6 * FPS)):
        frame = kapanis_karti(f / FPS)
        vw.write(cv2.cvtColor(np.asarray(frame), cv2.COLOR_RGB2BGR))
    vw.release()

    sfx = [
        (os.path.join(SES_DIR, "sfx_pompa_patla.wav"), int(fail_sn * 1000)),
        (os.path.join(SES_DIR, "sfx_radyo_kilit.wav"), int(src_dur * 1000)),
    ]
    sesle_birlestir(tmp_mp4, out_mp4, sfx)
    print(f"[VIDEO] {out_mp4} ({src_dur + 2.6:.1f} sn · 1080x1920 9:16) TAMAM!")

if __name__ == "__main__":
    if "--ornek" in sys.argv:
        ornek_teaser_uret()
    else:
        dosyalar = sorted(glob.glob(os.path.join(HAM_DIR, "*.mp4")) + glob.glob(os.path.join(HAM_DIR, "*.mov")))
        if not dosyalar:
            print("ham_kayitlar/ bos — ornek teaser uretiliyor (--ornek)...")
            ornek_teaser_uret()
        else:
            for d in dosyalar: ham_kayit_kurgula(d)

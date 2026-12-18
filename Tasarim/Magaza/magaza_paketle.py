"""Magaza gorsellerini hazirlar:
- Logo_MischiefAtHome.png (seffaf RGBA PNG, koyu lacivert arka plan temizlenmis)
- 5 adet 1080x1920 dikey App Store / Google Play tanitim gorseli (Promo_01..05.png)
"""
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter

BRAIN = r"C:\Users\User\.gemini\antigravity\brain\828daf99-9f19-411c-b72b-df1f2d8cacbc"
OUT = os.path.dirname(os.path.abspath(__file__))

# 1. Logo seffaf PNG (koyu lacivert #141824 arka plani yumusak kenarli cikar)
logo_src = Image.open(os.path.join(BRAIN, "logo_mischief_at_home_1797506116359.jpg")).convert("RGBA")
logo_src.save(os.path.join(OUT, "Logo_MischiefAtHome_Koyu.png"))
arr = np.asarray(logo_src, dtype=np.float32)
bg = arr[10, 10, :3] # kose arka plan rengi
dist = np.sqrt(np.sum((arr[..., :3] - bg) ** 2, axis=-1))
# Yumusak gecisli alfa maskesi (dist < 22 -> 0, dist > 52 -> 255)
alpha = np.clip((dist - 22.0) / 30.0, 0.0, 1.0)
arr[..., 3] = alpha * 255.0
logo_rgba = Image.fromarray(arr.astype(np.uint8), "RGBA")
bbox = logo_rgba.getbbox()
if bbox:
    pad = 24
    bbox = (max(0, bbox[0]-pad), max(0, bbox[1]-pad), min(logo_rgba.width, bbox[2]+pad), min(logo_rgba.height, bbox[3]+pad))
    logo_rgba = logo_rgba.crop(bbox)
logo_rgba.save(os.path.join(OUT, "Logo_MischiefAtHome.png"))

# Font yukleyici (Windows Segoe UI Bold / Arial Bold — Turkce karakter tam destekli)
def font(size, bold=True):
    for p in (
        r"C:\Windows\Fonts\segoeuib.ttf" if bold else r"C:\Windows\Fonts\segoeui.ttf",
        r"C:\Windows\Fonts\arialbd.ttf" if bold else r"C:\Windows\Fonts\arial.ttf",
    ):
        if os.path.exists(p): return ImageFont.truetype(p, size)
    return ImageFont.load_default()

def dikey_hazirla(src_path, out_name, baslik, alt_yazi, koyu_yazi=True, logo_ekle=False):
    im = Image.open(src_path).convert("RGB")
    # 1080x1920'ye merkezden oranli doldur (cover)
    tw, th = 1080, 1920
    w, h = im.size
    sc = max(tw / w, th / h)
    nw, nh = int(w * sc), int(h * sc)
    im = im.resize((nw, nh), Image.LANCZOS)
    x0, y0 = (nw - tw) // 2, (nh - th) // 2
    im = im.crop((x0, y0, x0 + tw, y0 + th)).convert("RGBA")

    # Ust bolgeye okunakli yumusak pastel golge / acma
    ov = Image.new("RGBA", (tw, th), (0, 0, 0, 0))
    od = ImageDraw.Draw(ov)
    for y in range(440):
        t = 1.0 - (y / 440.0)
        a = int((t ** 1.4) * (165 if koyu_yazi else 155))
        c = (252, 246, 236, a) if koyu_yazi else (26, 40, 62, a)
        od.line([(0, y), (tw, y)], fill=c)
    im = Image.alpha_composite(im, ov)
    d = ImageDraw.Draw(im)

    y_cur = 96
    if logo_ekle:
        lw = 640
        lh = int(logo_rgba.height * (lw / logo_rgba.width))
        lg = logo_rgba.resize((lw, lh), Image.LANCZOS)
        im.alpha_composite(lg, ((tw - lw) // 2, 42))
        y_cur = 42 + lh + 22

    # Baslik (hafif golgeli)
    f_b = font(74, bold=True)
    bb = d.textbbox((0, 0), baslik, font=f_b)
    bw = bb[2] - bb[0]
    bx = (tw - bw) // 2
    col_main = (74, 48, 36, 255) if koyu_yazi else (255, 250, 240, 255)
    col_sh = (255, 250, 242, 180) if koyu_yazi else (20, 32, 52, 190)
    d.text((bx + 3, y_cur + 4), baslik, font=f_b, fill=col_sh)
    d.text((bx, y_cur), baslik, font=f_b, fill=col_main)

    # Alt hap rozet (baslikla tam bosluklu)
    f_a = font(40, bold=False)
    ab = d.textbbox((0, 0), alt_yazi, font=f_a)
    aw = ab[2] - ab[0]
    py = y_cur + bb[3] + 34
    px0, px1 = (tw - aw) // 2 - 40, (tw + aw) // 2 + 40
    py0, py1 = py + ab[1] - 16, py + ab[3] + 18
    d.rounded_rectangle([(px0, py0), (px1, py1)], radius=34, fill=(224, 102, 82, 242))
    d.text(((tw - aw) // 2 - ab[0], py), alt_yazi, font=f_a, fill=(255, 250, 244, 255))

    im.convert("RGB").save(os.path.join(OUT, out_name))

# 5 Dikey Tanitim Karti (1080x1920)
dikey_hazirla(os.path.join(BRAIN, "store_scene_01_livingroom_1797506127726.jpg"), "Promo_01_Salon.png",   "FELAKETİ DURDUR!",       "Vazo düşmeden kurtar!",         koyu_yazi=True,  logo_ekle=True)
dikey_hazirla(os.path.join(OUT, "FeatureGraphic_16x9.png"),                       "Promo_02_Kedi.png",    "KEDİYİ YÖNLENDİR!",      "Akıllı zincirleme çözümler",    koyu_yazi=True,  logo_ekle=False)
dikey_hazirla(os.path.join(BRAIN, "store_scene_02_summer_1797506152720.jpg"),     "Promo_03_Yazlik.png",  "YAZLIK & PLAJ MACERASI!", "3 dünya · 120+ bölüm",          koyu_yazi=False, logo_ekle=False)
dikey_hazirla(os.path.join(BRAIN, "store_scene_03_metahome_1797506169022.jpg"),   "Promo_04_MetaEv.png",  "KENDİ EVİNİ DEKORE ET!", "Yıldızlarla odaları süsle",     koyu_yazi=True,  logo_ekle=False)
dikey_hazirla(os.path.join(OUT, "AppIcon_1024.png"),                              "Promo_05_Komedi.png",  "HER HATA BİR KOMEDİ!",   "Şiddetsiz sevimli mizah",       koyu_yazi=True,  logo_ekle=False)

print("MAGAZA TAM PAKETI (SEFFAF LOGO + 5 DIKEY PROMO) TAMAM!")

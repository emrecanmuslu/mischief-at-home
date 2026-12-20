"""Mischief at Home — Gercek Oynanis Reklam Kurgusu (01_vazo.mp4 -> Reklam_01_Vazo_9x16.mp4)
- iOS kontrol merkezi / harita / kilit ekrani tamamen kesilir (4.4s .. 15.8s saf oynanis).
- iOS ust durum cubugu (Dynamic Island) kirpilir.
- Oyunun kendi sesi korunur + kaza aninda sarsinti & ses vurgusu eklenir.
- Sahneye gore degisen canli ust hap basliklar + 2.4s Logo_MischiefAtHome.png kapanis karti.
"""
import os, math, subprocess
import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont

DIR = os.path.dirname(os.path.abspath(__file__))
KOK = os.path.abspath(os.path.join(DIR, "..", ".."))
HAM = os.path.join(DIR, "ham_kayitlar", "01_vazo.mp4")
CIKTI_DIR = os.path.join(DIR, "cikti")
MAGAZA_DIR = os.path.join(KOK, "Tasarim", "Magaza")
SES_DIR = os.path.join(KOK, "Araclar", "Ses", "dunya23_sesler")
os.makedirs(CIKTI_DIR, exist_ok=True)

W, H, FPS = 1080, 1920, 30
T_START, T_END = 4.40, 15.85
GAME_DUR = T_END - T_START  # 11.45 sn
OUTRO_DUR = 2.45            # toplam 13.90 sn
LOGO = Image.open(os.path.join(MAGAZA_DIR, "Logo_MischiefAtHome.png")).convert("RGBA")

def font(size, bold=True):
    for p in (
        r"C:\Windows\Fonts\segoeuib.ttf" if bold else r"C:\Windows\Fonts\segoeui.ttf",
        r"C:\Windows\Fonts\arialbd.ttf" if bold else r"C:\Windows\Fonts\arial.ttf",
    ):
        if os.path.exists(p): return ImageFont.truetype(p, size)
    return ImageFont.load_default()

F_PILL = font(58, True)
F_CTA  = font(54, True)
F_BTN  = font(46, True)

def hap_ciz(im_rgba, metin, bg_rgb, pulse=1.0):
    d = ImageDraw.Draw(im_rgba)
    bb = d.textbbox((0, 0), metin, font=F_PILL)
    tw, th = bb[2] - bb[0], bb[3] - bb[1]
    pad_x, pad_y = int(46 * pulse), int(22 * pulse)
    pw, ph = tw + pad_x * 2, th + pad_y * 2
    x0, y0 = (W - pw) // 2, 54
    # Alt golge + dikisli hap
    d.rounded_rectangle([(x0, y0 + 8), (x0 + pw, y0 + ph + 8)], radius=ph // 2, fill=(40, 24, 16, 125))
    d.rounded_rectangle([(x0, y0), (x0 + pw, y0 + ph)], radius=ph // 2, fill=(*bg_rgb, 244), outline=(255, 248, 236, 255), width=6)
    d.text(((W - tw) // 2 - bb[0], y0 + (ph - th) // 2 - bb[1]), metin, font=F_PILL, fill=(255, 252, 245, 255))
    return im_rgba

def kapanis_karti(t_loc):
    im = Image.new("RGBA", (W, H), (246, 236, 220, 255))
    d = ImageDraw.Draw(im)
    for r in range(8):
        for c in range(5):
            cx, cy = 110 + c * 215 + (r % 2) * 80, 140 + r * 240
            d.ellipse([(cx - 18, cy - 18), (cx + 18, cy + 18)], fill=(235, 222, 202, 255))
    # Yaylanan logo
    u = min(1.0, t_loc / 0.32)
    sc = 0.78 + 0.22 * (1.0 - (1.0 - u) ** 3) + (0.04 * math.sin(u * math.pi) if u < 1.0 else 0.0)
    lw = int(860 * sc)
    lh = int(LOGO.height * (lw / LOGO.width))
    lg = LOGO.resize((lw, lh), Image.LANCZOS)
    base_h = int(860 * LOGO.height / LOGO.width)
    im.alpha_composite(lg, ((W - lw) // 2, 460 + (base_h - lh) // 2))
    cta = "SEN NEREYE KOYARDIN?"
    cb = d.textbbox((0, 0), cta, font=F_CTA)
    d.text(((W - (cb[2] - cb[0])) // 2, 1085), cta, font=F_CTA, fill=(78, 52, 38, 255))
    pulse = 1.0 + 0.05 * math.sin(t_loc * 8.0)
    bw, bh = int(560 * pulse), int(124 * pulse)
    bx0, by0 = (W - bw) // 2, 1225 - (bh - 124) // 2
    d.rounded_rectangle([(bx0, by0 + 10), (bx0 + bw, by0 + bh + 10)], radius=62, fill=(168, 66, 50, 255))
    d.rounded_rectangle([(bx0, by0), (bx0 + bw, by0 + bh)], radius=62, fill=(224, 96, 74, 255), outline=(255, 246, 232, 255), width=6)
    bt = "ŞİMDİ İNDİR!"
    bb = d.textbbox((0, 0), bt, font=F_BTN)
    d.text(((W - (bb[2] - bb[0])) // 2 - bb[0], by0 + (bh - (bb[3] - bb[1])) // 2 - bb[1]), bt, font=F_BTN, fill=(255, 250, 244, 255))
    return im.convert("RGB")

cap = cv2.VideoCapture(HAM)
tmp_mp4 = os.path.join(CIKTI_DIR, "_tmp_vazo.mp4")
out_mp4 = os.path.join(CIKTI_DIR, "Reklam_01_Vazo_9x16.mp4")
vw = cv2.VideoWriter(tmp_mp4, cv2.VideoWriter_fourcc(*"mp4v"), FPS, (W, H))

n_game = int(GAME_DUR * FPS)
for f in range(n_game):
    t = f / FPS          # 0 .. 11.45
    src_t = T_START + t  # 4.40 .. 15.85
    cap.set(cv2.CAP_PROP_POS_MSEC, src_t * 1000.0)
    ok, bgr = cap.read()
    if not ok: break
    rgb = cv2.cvtColor(bgr, cv2.COLOR_BGR2RGB)
    im = Image.fromarray(rgb)
    # iOS ust durum cubugunu (%5.5) ve alt home bar'i (%2) temizce kirp
    sh, sw = im.height, im.width
    im = im.crop((0, int(sh * 0.055), sw, int(sh * 0.985)))

    # Kaza aninda (t=8.2..8.7s) dinamik zoom + ekran sarsintisi!
    zoom = 1.0
    sx, sy = 0, 0
    if 5.4 <= t < 8.2:
        zoom = 1.0 + 0.05 * ((t - 5.4) / 2.8)
    elif 8.2 <= t < 8.75:
        decay = 1.0 - (t - 8.2) / 0.55
        zoom = 1.06
        sx = int(26 * decay * math.sin(t * 75.0))
        sy = int(20 * decay * math.cos(t * 62.0))
    elif 8.75 <= t < 10.5:
        zoom = 1.04

    sc = max(W / im.width, H / im.height) * zoom
    nw, nh = int(im.width * sc), int(im.height * sc)
    im = im.resize((nw, nh), Image.LANCZOS)
    cx = max(0, min(nw - W, (nw - W) // 2 + sx))
    cy = max(0, min(nh - H, (nh - H) // 2 + sy))
    im = im.crop((cx, cy, cx + W, cy + H)).convert("RGBA")

    # Kaza aninda hafif kirmizi flas
    if 8.2 <= t < 8.55:
        a = int((1.0 - (t - 8.2) / 0.35) * 75)
        ov = Image.new("RGBA", (W, H), (220, 46, 40, a))
        im = Image.alpha_composite(im, ov)

    # Sahneye ozel dinamik ust hap baslik
    if t < 2.4:
        im = hap_ciz(im, "VAZOYU KURTAR!", (218, 86, 66))
    elif t < 5.3:
        im = hap_ciz(im, "ORAYA DEĞİL!", (228, 136, 42), 1.0 + 0.04 * math.sin(t * 10))
    elif t < 8.2:
        im = hap_ciz(im, "BOYU YETECEK!", (212, 48, 46), 1.0 + 0.06 * math.sin(t * 14))
    elif t < 10.6:
        im = hap_ciz(im, "ANNESİ YAKALADI!", (196, 46, 54))
    # 10.6..11.45 arasi oyunun kendi "Eyvah!" polaroid karti tertemiz gorunsun!

    vw.write(cv2.cvtColor(np.asarray(im.convert("RGB")), cv2.COLOR_RGB2BGR))

cap.release()
for f in range(int(OUTRO_DUR * FPS)):
    frame = kapanis_karti(f / FPS)
    vw.write(cv2.cvtColor(np.asarray(frame), cv2.COLOR_RGB2BGR))
vw.release()

# Orijinal oyun sesini (T_START..T_END) koru + kaza/kapanis hafif ses vurgusu ekle
sfx_chime = os.path.join(SES_DIR, "sfx_radyo_kilit.wav")
chime_ms = int(GAME_DUR * 1000)
cmd = [
    "ffmpeg", "-y",
    "-i", tmp_mp4,
    "-ss", f"{T_START:.2f}", "-t", f"{GAME_DUR:.2f}", "-i", HAM,
    "-i", sfx_chime,
    "-filter_complex",
    f"[1:a]aresample=44100,volume=1.0[ag];[2:a]aresample=44100,adelay={chime_ms}|{chime_ms},volume=0.85[ac];[ag][ac]amix=inputs=2:duration=longest:normalize=0[aout]",
    "-map", "0:v", "-map", "[aout]",
    "-c:v", "libx264", "-crf", "20", "-pix_fmt", "yuv420p",
    "-c:a", "aac", "-b:a", "128k", "-shortest", "-movflags", "+faststart",
    out_mp4
]
subprocess.run(cmd, check=True, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
try: os.remove(tmp_mp4)
except: pass
print(f"[REKLAM] {out_mp4} ({GAME_DUR + OUTRO_DUR:.2f} sn · 1080x1920 H.264+AAC) TAMAM!")

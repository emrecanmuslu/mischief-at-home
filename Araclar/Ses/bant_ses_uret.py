"""Koli bandı sesleri (mobil test 3, bantlama A: Seviye 16 / 40). Saf numpy ile sentezlenir (telifsiz).
- BantCirt (3 çeşit, 0,32-0,45 sn): rulodan açılan bandın "cırrt"ı. Yapışkan tabakanın kopup ayrılması = hızlı, düzensiz
  takılıp kayma çıtırtıları (1,2-3,5 ms aralıkla kısa gürültü kırıntıları + 1,6-3,2 kHz'de sönümlü çınlama) ve alçak hışırtı yatağı.
- BantYapis (2 çeşit, ~0,14 sn): bandın kapağa yapışması: tok "tap" (alçak gövde + yumuşak avuç sesi), sonunda kısa sıvazlama.
- BantGeri (1 çeşit, ~0,30 sn): kısa kalan bandın ruloya geri sarılması "fırrt": hızlanan sonra seyrelen çıtırtı, perdesi düşer.
44.1 kHz mono ogg (ffmpeg libvorbis). Kullanım: python -I Araclar/Ses/bant_ses_uret.py
"""
import os, wave, subprocess, tempfile
import numpy as np

SR = 44100
KOK = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SES = os.path.join(KOK, "Assets", "_Oyun", "Resources", "Sesler")
HEDEF_RMS_DB, TEPE_DB = -17.0, -1.0


def lp(x, a):
    y = np.empty_like(x); s = 0.0
    for i in range(len(x)): s += a * (x[i] - s); y[i] = s
    return y


def hp(x, a):
    return x - lp(x, a)


def citirti(rng, n, zaman_fn, aralik, parlak, cinlama):
    """Zamana yayılmış kısa çıtırtılar. zaman_fn(t) 0..1 yoğunluk; aralik (min, max) sn; parlak: çınlama frekansı (Hz) aralığı."""
    x = np.zeros(n); t = 0.0
    while True:
        t += rng.uniform(*aralik)
        i = int(t * SR)
        if i >= n - 8: break
        g = zaman_fn(t)
        if g <= 0.02 or rng.uniform() > 0.35 + 0.65 * g: continue
        L = int(SR * rng.uniform(0.0002, 0.0009)); j = min(n, i + L)
        x[i:j] += rng.normal(0, 1, j - i) * np.hanning(j - i) * g * rng.uniform(0.4, 1.0)
        # yapışkanın kopmasıyla kısa çınlama (bant gergin bir zar gibi titrer)
        f = rng.uniform(*parlak); Lc = int(SR * cinlama); jc = min(n, i + Lc); tt = np.arange(jc - i) / SR
        x[i:jc] += np.sin(2 * np.pi * f * tt) * np.exp(-tt / (cinlama * 0.35)) * g * rng.uniform(0.15, 0.45)
    return x


def cirt(tohum, sure):
    rng = np.random.default_rng(tohum)
    n = int(SR * sure); t = np.arange(n) / SR
    atk, sal = 0.018, 0.07
    zarf = np.minimum(1.0, t / atk) * np.clip((sure - t) / sal, 0, 1) * (0.85 + 0.15 * np.sin(2 * np.pi * rng.uniform(5, 9) * t))
    z = lambda s: float(min(1.0, s / atk) * max(0.0, min(1.0, (sure - s) / sal)))
    c = citirti(rng, n, z, (0.0012, 0.0035), (1600, 3200), 0.004)
    yatak = hp(lp(rng.normal(0, 1, n), 0.25), 0.04) * zarf * 0.18
    x = lp(lp(hp(c, 0.02), 0.45), 0.6) + yatak  # 2,5-4 kHz üstü yumuşatılır (cızırtı değil, çıtırtı)
    return x - np.mean(x)


def yapis(tohum):
    rng = np.random.default_rng(tohum)
    sure = 0.15; n = int(SR * sure); t = np.arange(n) / SR
    f = rng.uniform(95, 130)
    govde = np.sin(2 * np.pi * f * t) * np.exp(-t / 0.028) * 0.9
    avuc = lp(rng.normal(0, 1, n), 0.18) * np.exp(-t / 0.012) * 1.4
    sivaz = lp(hp(rng.normal(0, 1, n), 0.1), 0.3) * np.exp(-np.maximum(0, t - 0.05) / 0.03) * (t > 0.05) * 0.10
    x = govde + avuc + sivaz
    return x - np.mean(x)


def geri(tohum):
    rng = np.random.default_rng(tohum)
    sure = 0.30; n = int(SR * sure); t = np.arange(n) / SR
    z = lambda s: float(min(1.0, s / 0.01) * max(0.0, 1.0 - s / sure) ** 0.7)
    # hızlanan sarma: aralık zamanla daralır, çınlama perdesi düşer
    x = np.zeros(n)
    for k, (a, b, p0, p1) in enumerate([(0.0, 0.12, 2600, 3000), (0.12, 0.30, 1500, 2100)]):
        bol = citirti(rng, n, lambda s, a=a, b=b: z(s) if a <= s < b else 0.0, (0.0007, 0.0018), (p0, p1), 0.003)
        x += bol
    x = lp(lp(hp(x, 0.02), 0.45), 0.6) + hp(lp(rng.normal(0, 1, n), 0.3), 0.05) * np.exp(-t / 0.12) * 0.15
    return x - np.mean(x)


def seviye(x, db=HEDEF_RMS_DB):
    n = 441
    fr = np.array([np.sqrt(np.mean(x[i:i + n] ** 2)) for i in range(0, max(1, len(x) - n), n)])
    akt = fr[fr > np.abs(x).max() * 0.03]
    rms = np.sqrt(np.mean(akt ** 2)) if len(akt) else 1e-6
    x = x * (10 ** (db / 20) / rms)
    tepe = np.abs(x).max(); sinir = 10 ** (TEPE_DB / 20)
    if tepe > sinir: x = x * (sinir / tepe)
    kap = int(SR * 0.006); x[-kap:] *= np.linspace(1.0, 0.0, kap)
    return x


def yaz_ogg(x, yol):
    pcm = (np.clip(x, -1, 1) * 32767).astype(np.int16)
    with tempfile.TemporaryDirectory() as d:
        w = os.path.join(d, "a.wav")
        with wave.open(w, "wb") as f:
            f.setnchannels(1); f.setsampwidth(2); f.setframerate(SR); f.writeframes(pcm.tobytes())
        subprocess.run(["ffmpeg", "-hide_banner", "-loglevel", "error", "-y", "-i", w, "-c:a", "libvorbis", "-q:a", "4", "-ac", "1", yol], check=True)


if __name__ == "__main__":
    isler = [("BantCirt", "bant_cirt_%02d.ogg", [lambda: cirt(11, 0.36), lambda: cirt(29, 0.42), lambda: cirt(47, 0.32)], HEDEF_RMS_DB),
             ("BantYapis", "bant_yapis_%02d.ogg", [lambda: yapis(5), lambda: yapis(17)], -15.0),
             ("BantGeri", "bant_geri_%02d.ogg", [lambda: geri(3)], HEDEF_RMS_DB)]
    for klasor, ad, ureticiler, db in isler:
        d = os.path.join(SES, klasor); os.makedirs(d, exist_ok=True)
        for k, u in enumerate(ureticiler):
            yol = os.path.join(d, ad % k); yaz_ogg(seviye(u(), db), yol); print(klasor, os.path.basename(yol))

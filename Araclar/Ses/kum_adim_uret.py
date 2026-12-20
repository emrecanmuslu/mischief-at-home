"""Kum ayak sesi (2026-12-20, Entegrasyon kullanıcı kararı 10): 4 kısa, yumuşak, hışırtılı kum adımı.
Saf numpy ile sentezlenir (telifsiz): taneli hışırtı (yüksek geçiren gürültü kırıntıları) + yumuşak gövde (alçak geçiren gürültü)
+ çok hafif tok vuruş. 80-150 ms, 44.1 kHz mono; seviye öbür ayak seslerine denk (tepe -1 dBFS, etkin RMS ~-16 dB).
Çıktı: Assets/_Oyun/Resources/Sesler/Adim/Kum/adim_kum_0N.ogg (ffmpeg libvorbis). Kullanım: python -I Araclar/Ses/kum_adim_uret.py
"""
import os, wave, subprocess, tempfile
import numpy as np

SR = 44100
KOK = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
CIKTI = os.path.join(KOK, "Assets", "_Oyun", "Resources", "Sesler", "Adim", "Kum")
HEDEF_RMS_DB, TEPE_DB = -16.0, -1.0

def lp(x, a):
    y = np.empty_like(x); s = 0.0
    for i in range(len(x)): s += a * (x[i] - s); y[i] = s
    return y

def hp(x, a):
    return x - lp(x, a)

def adim(tohum, sure, parlak, tane):
    rng = np.random.default_rng(tohum)
    n = int(SR * sure); t = np.arange(n) / SR
    # zarf: 8-14 ms yükseliş, üstel sönüm; sonda 10 ms yumuşak kapanış
    atk = rng.uniform(0.008, 0.014)
    zarf = np.minimum(1.0, t / atk) * np.exp(-np.maximum(0.0, t - atk) / (sure * 0.38))
    kap = int(SR * 0.010); zarf[-kap:] *= np.linspace(1.0, 0.0, kap)
    # gövde: alçak geçiren gürültü (ayağın kuma gömülmesi)
    govde = lp(lp(rng.normal(0, 1, n), 0.05 + 0.02 * parlak), 0.12) * zarf * 2.2
    # taneli hışırtı: rastgele zamanlarda 0,6-2,5 ms'lik yüksek geçiren kırıntılar, yoğunluk zarfı izler
    hisirti = np.zeros(n)
    adet = int(tane * sure * 1000)
    for _ in range(adet):
        u = rng.uniform(0.0, 1.0)
        i = int(min(n - 1, (atk + rng.exponential(sure * 0.3)) * SR)) if u < 0.85 else int(rng.uniform(0, n - 1))
        L = int(SR * rng.uniform(0.0006, 0.0025)); j = min(n, i + L)
        if j - i < 4: continue
        g = rng.normal(0, 1, j - i) * np.hanning(j - i) * rng.uniform(0.3, 1.0)
        hisirti[i:j] += g
    hisirti = hp(lp(lp(hisirti, 0.22 + 0.08 * parlak), 0.35), 0.03) * 0.6
    # hafif tok vuruş (topuk)
    f = rng.uniform(80, 115)
    tok = np.sin(2 * np.pi * f * t) * np.exp(-t / 0.022) * 0.35
    x = govde + hisirti + tok
    x -= np.mean(x)
    return x

def seviye(x):
    n = 441
    fr = np.array([np.sqrt(np.mean(x[i:i + n] ** 2)) for i in range(0, len(x) - n, n)])
    akt = fr[fr > np.abs(x).max() * 0.03]
    rms = np.sqrt(np.mean(akt ** 2)) if len(akt) else 1e-6
    x = x * (10 ** (HEDEF_RMS_DB / 20) / rms)
    tepe = np.abs(x).max(); sinir = 10 ** (TEPE_DB / 20)
    if tepe > sinir: x = x * (sinir / tepe)  # tepe sınırı aşılırsa bütünüyle kısılır (kırpma yok)
    return x

def yaz_ogg(x, yol):
    pcm = (np.clip(x, -1, 1) * 32767).astype(np.int16)
    with tempfile.TemporaryDirectory() as d:
        w = os.path.join(d, "a.wav")
        with wave.open(w, "wb") as f:
            f.setnchannels(1); f.setsampwidth(2); f.setframerate(SR); f.writeframes(pcm.tobytes())
        subprocess.run(["ffmpeg", "-hide_banner", "-loglevel", "error", "-y", "-i", w, "-c:a", "libvorbis", "-q:a", "4", "-ac", "1", yol], check=True)

if __name__ == "__main__":
    os.makedirs(CIKTI, exist_ok=True)
    ayar = [(11, 0.120, 0.4, 9), (23, 0.095, 0.7, 11), (37, 0.140, 0.2, 8), (53, 0.110, 0.55, 10)]
    for k, (tohum, sure, parlak, tane) in enumerate(ayar):
        x = seviye(adim(tohum, sure, parlak, tane))
        yol = os.path.join(CIKTI, "adim_kum_%02d.ogg" % k)
        yaz_ogg(x, yol)
        print(os.path.basename(yol), "%.0f ms" % (sure * 1000))

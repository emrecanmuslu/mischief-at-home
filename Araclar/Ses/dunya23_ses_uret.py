"""Dunya 2 & Dunya 3 — Telifsiz Prosedurel Ses Efektleri Paketi (14 adet 44.1kHz 16-bit mono WAV).
Mevcut oyunun sicak, sevimli cizgi-film / kece ses diline uygun olarak saf numpy+wave ile uretilir.
"""
import os, wave, math
import numpy as np

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "dunya23_sesler")
os.makedirs(OUT, exist_ok=True)
SR = 44100
rng = np.random.default_rng(42)

def kaydet(ad, sig):
    sig = np.asarray(sig, dtype=np.float32)
    m = np.max(np.abs(sig)) + 1e-6
    sig = (sig / max(1.0, m)) * 0.85
    pcm = (np.clip(sig, -1.0, 1.0) * 32767).astype(np.int16)
    with wave.open(os.path.join(OUT, ad + ".wav"), "wb") as wf:
        wf.setnchannels(1); wf.setsampwidth(2); wf.setframerate(SR); wf.writeframes(pcm.tobytes())

def env_ad(n, atk=0.01, dec=0.2):
    t = np.linspace(0, n/SR, n)
    a = np.minimum(1.0, t / max(1e-4, atk))
    d = np.exp(-t / max(1e-4, dec))
    return a * d

def lp(x, cutoff=0.12):
    # basit 1-pole lowpass
    y = np.zeros_like(x); s = 0.0
    for i in range(len(x)): s += cutoff * (x[i] - s); y[i] = s
    return y

# 1. sfx_pompa_bas: yumusak hava pompasi fissi + hafif basinc tok sesi
t = np.linspace(0, 0.28, int(SR*0.28))
noise = lp(rng.normal(0, 1, len(t)), 0.18) * np.sin(np.pi * t / 0.28)**1.2
thump = np.sin(2*np.pi*(120 - 50*t/0.28)*t) * np.exp(-t/0.05) * 0.6
# 2026-12-22: gercek kayitla degistirildi (Freesound CC0, Tasarim/Ses_Kaynaklari.md); betik yeniden calisirsa ezmesin diye kapali
# kaydet("sfx_pompa_bas", noise*0.55 + thump)

# 2. sfx_pompa_patla: sevimli cizgi film balon/minder patlamasi
t = np.linspace(0, 0.35, int(SR*0.35))
pop = np.sin(2*np.pi*(260*np.exp(-t/0.03) + 60)*t) * np.exp(-t/0.04)
burst = lp(rng.normal(0, 1, len(t)), 0.35) * np.exp(-t/0.07) * 0.9
kaydet("sfx_pompa_patla", pop*0.9 + burst)

# 3. sfx_fermuar_cek: dis dis yukselen fermuar cirti
dur = 0.42; t = np.linspace(0, dur, int(SR*dur))
sig = np.zeros_like(t)
for k in range(22):
    t0 = int((k / 22.0) * (len(t) - 600))
    freq = 900 + k * 45
    dt = np.linspace(0, 0.012, int(SR*0.012))
    tick = np.sin(2*np.pi*freq*dt) * np.exp(-dt/0.003)
    sig[t0:t0+len(tick)] += tick * 0.7
# 2026-12-22: gercek kayitla degistirildi (Freesound CC0, Tasarim/Ses_Kaynaklari.md); betik yeniden calisirsa ezmesin diye kapali
# kaydet("sfx_fermuar_cek", sig)

# 4. sfx_vida_tik: metalik tornavida mandal tiki
t = np.linspace(0, 0.10, int(SR*0.10))
sig = (np.sin(2*np.pi*1650*t) + 0.5*np.sin(2*np.pi*2800*t)) * np.exp(-t/0.014)
kaydet("sfx_vida_tik", sig)

# 5. sfx_kablo_cek: prizden tok "cit/pop" cikma sesi
t = np.linspace(0, 0.16, int(SR*0.16))
freq = 180 + 520 * (t / 0.16)
sig = np.sin(2*np.pi*np.cumsum(freq)/SR) * np.exp(-t/0.035)
kaydet("sfx_kablo_cek", sig)

# 6. sfx_kablo_kivilcim: komik kisa cizgi film elektrik cizirtisi
t = np.linspace(0, 0.28, int(SR*0.28))
buzz = np.sign(np.sin(2*np.pi*(140 + 40*np.sin(2*np.pi*28*t))*t)) * 0.35
spark = rng.normal(0, 1, len(t)) * (np.sin(2*np.pi*45*t) > 0.3) * 0.5
kaydet("sfx_kablo_kivilcim", (buzz + spark) * env_ad(len(t), 0.005, 0.12))

# 7. sfx_buhar_sil: yumusak cam silme "vik" sesi
t = np.linspace(0, 0.26, int(SR*0.26))
f = 780 + 380 * np.sin(2*np.pi*3.5*t)
squeak = np.sin(2*np.pi*np.cumsum(f)/SR) * np.sin(np.pi*t/0.26) * 0.45
rub = lp(rng.normal(0, 1, len(t)), 0.15) * np.sin(np.pi*t/0.26) * 0.35
kaydet("sfx_buhar_sil", squeak + rub)

# 8. sfx_su_dolum: yukselen fokurtulu su dolumu
dur = 0.85; t = np.linspace(0, dur, int(SR*dur))
sig = lp(rng.normal(0, 1, len(t)), 0.10) * 0.28 * np.sin(np.pi*t/dur)**0.5
for k in range(12):
    t0 = int((k/12.0) * (len(t) - 2400))
    dt = np.linspace(0, 0.055, int(SR*0.055))
    f0 = 320 + k * 48
    bub = np.sin(2*np.pi*(f0 + 260*(dt/0.055))*dt) * np.exp(-dt/0.018)
    sig[t0:t0+len(bub)] += bub * 0.5
kaydet("sfx_su_dolum", sig)

# 9. sfx_su_yuzdu: nesne yuzeye cikinca "bloop + isilti!"
t = np.linspace(0, 0.42, int(SR*0.42))
bloop = np.sin(2*np.pi*(360 + 420*np.minimum(1.0, t/0.08))*t) * np.exp(-t/0.055)
chime = (np.sin(2*np.pi*880*t) + 0.6*np.sin(2*np.pi*1320*t)) * np.exp(-np.maximum(0, t-0.06)/0.14) * (t >= 0.06)
kaydet("sfx_su_yuzdu", bloop*0.8 + chime*0.45)

# 10. sfx_dedektor_bip: temiz oyuncak metal dedektor bipi
t = np.linspace(0, 0.14, int(SR*0.14))
sig = (np.sin(2*np.pi*1280*t) + 0.3*np.sin(2*np.pi*2560*t)) * env_ad(len(t), 0.004, 0.045)
kaydet("sfx_dedektor_bip", sig)

# 11. sfx_palyaco_boing: klasik yayli palyaco BOING!
t = np.linspace(0, 0.55, int(SR*0.55))
f = 190 + 180*np.exp(-t/0.18) + 65*np.sin(2*np.pi*16*t)*np.exp(-t/0.25)
sig = np.sin(2*np.pi*np.cumsum(f)/SR) * env_ad(len(t), 0.005, 0.24)
kaydet("sfx_palyaco_boing", sig)

# 12. sfx_radyo_parazit: sicak nostaljik radyo arama hisirtisi
t = np.linspace(0, 0.50, int(SR*0.50))
stat = lp(rng.normal(0, 1, len(t)), 0.22) * 0.45
whistle = np.sin(2*np.pi*(620 + 480*np.sin(2*np.pi*1.8*t))*t) * 0.18
kaydet("sfx_radyo_parazit", (stat + whistle) * np.sin(np.pi*t/0.50)**0.4)

# 13. sfx_radyo_kilit: frekans tutunca sicak 3 notali melodi
dur = 0.55; t = np.linspace(0, dur, int(SR*dur))
sig = np.zeros_like(t)
for i, freq in enumerate([523.25, 659.25, 783.99]): # C5 E5 G5
    t0 = int(i * 0.12 * SR)
    dt = np.linspace(0, 0.26, int(SR*0.26))
    note = (np.sin(2*np.pi*freq*dt) + 0.3*np.sin(2*np.pi*2*freq*dt)) * env_ad(len(dt), 0.008, 0.11)
    end = min(len(sig), t0 + len(note))
    sig[t0:end] += note[:end-t0] * 0.65
kaydet("sfx_radyo_kilit", sig)

# 14. sfx_adim_kum: plaj avlusunda yumusak kum adimi
t = np.linspace(0, 0.16, int(SR*0.16))
sand = lp(rng.normal(0, 1, len(t)), 0.28) * np.sin(np.pi*t/0.16)**1.5 * 0.55
thud = np.sin(2*np.pi*95*t) * np.exp(-t/0.03) * 0.35
kaydet("sfx_adim_kum", sand + thud)

print("DUNYA 2 & 3 SES PAKETI (14 WAV) TAMAM!")

"""Gece denetimi 2 (2026-12-28) niyet simgeleri: ütü, üç katlı pasta, reçel kavanozları, dondurma tepsisi, zımpara.
dunya23_simge.py ile aynı biçim: 256 px, 4x supersampling, RGBA beyaz siluet (Unity'de tintlenir).
Kullanim: python -I gece2_simge.py <cikti_klasoru>
"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw

OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(os.path.abspath(__file__)), "gece2_simgeler")
os.makedirs(OUT, exist_ok=True)
N, SS = 256, 4

def maske(ciz):
    im = Image.new("L", (N * SS, N * SS), 0)
    ciz(ImageDraw.Draw(im), SS)
    return im.resize((N, N), Image.LANCZOS)

def simge(ad, ciz):
    a = np.asarray(maske(ciz)) / 255.0
    arr = np.dstack([np.ones((N, N, 3)), a])
    Image.fromarray((np.clip(arr, 0, 1) * 255).astype(np.uint8), "RGBA").save(os.path.join(OUT, ad + ".png"))

def utu(d, s):
    # taban: önü sivri ütü gövdesi, üstte sap; altında buhar delikleri
    d.polygon([(36*s, 196*s), (220*s, 196*s), (220*s, 150*s), (150*s, 112*s), (84*s, 112*s)], fill=255)
    d.rounded_rectangle([(108*s, 70*s), (204*s, 94*s)], radius=12*s, fill=255)
    d.rectangle([(118*s, 88*s), (130*s, 116*s)], fill=255); d.rectangle([(188*s, 88*s), (200*s, 150*s)], fill=255)
    for x in (90, 130, 170): d.ellipse([((x-6)*s, 172*s), ((x+6)*s, 184*s)], fill=0)
    for x in (70, 104): d.arc([((x-14)*s, 20*s), ((x+14)*s, 64*s)], 90, 270, fill=255, width=8*s)

def pasta(d, s):
    d.rounded_rectangle([(30*s, 214*s), (226*s, 232*s)], radius=8*s, fill=255)
    for (x0, x1, y0, y1) in [(46, 210, 160, 210), (72, 184, 112, 156), (98, 158, 70, 108)]:
        d.rounded_rectangle([(x0*s, y0*s), (x1*s, y1*s)], radius=12*s, fill=255)
        d.line([((x0+8)*s, (y0+12)*s), ((x1-8)*s, (y0+12)*s)], fill=0, width=5*s)
    for x in (112, 128, 144):
        d.rectangle([((x-4)*s, 38*s), ((x+4)*s, 70*s)], fill=255)
        d.ellipse([((x-7)*s, 18*s), ((x+7)*s, 36*s)], fill=255)

def recel(d, s):
    d.rounded_rectangle([(30*s, 216*s), (226*s, 232*s)], radius=8*s, fill=255)
    for (x0, x1, y0, y1) in [(64, 192, 148, 212), (78, 178, 86, 142), (92, 164, 34, 80)]:
        d.rounded_rectangle([(x0*s, y0*s), (x1*s, y1*s)], radius=14*s, fill=255)
        d.rounded_rectangle([((x0-6)*s, (y0-2)*s), ((x1+6)*s, (y0+12)*s)], radius=6*s, fill=255)
        d.rounded_rectangle([((x0+18)*s, (y0+22)*s), ((x1-18)*s, (y1-14)*s)], radius=6*s, fill=0)

def dondurma(d, s):
    d.rounded_rectangle([(20*s, 214*s), (236*s, 232*s)], radius=8*s, fill=255)
    for x in (70, 186):
        d.pieslice([((x-40)*s, 150*s), ((x+40)*s, 214*s)], 0, 180, fill=255)
        d.ellipse([((x-30)*s, 132*s), ((x+30)*s, 186*s)], fill=255)
    d.rectangle([(122*s, 70*s), (134*s, 216*s)], fill=255)
    d.rounded_rectangle([(78*s, 70*s), (178*s, 82*s)], radius=6*s, fill=255)
    d.pieslice([(98*s, 30*s), (158*s, 74*s)], 0, 180, fill=255)
    d.ellipse([(104*s, 6*s), (152*s, 50*s)], fill=255)

def zimpara(d, s):
    d.rounded_rectangle([(34*s, 176*s), (214*s, 206*s)], radius=8*s, fill=255)
    d.pieslice([(52*s, 90*s), (196*s, 236*s)], 180, 360, fill=255)
    d.ellipse([(86*s, 52*s), (162*s, 104*s)], fill=255)
    d.arc([(196*s, 150*s), (246*s, 230*s)], 270, 90, fill=255, width=9*s)
    for x in (60, 92, 124, 156, 188): d.ellipse([((x-4)*s, 216*s), ((x+4)*s, 224*s)], fill=255)

LISTE = [("utu", utu), ("d3Pasta", pasta), ("d3Recel", recel), ("d3Dondurma", dondurma), ("d2Zimpara", zimpara)]
for ad, fn in LISTE: simge(ad, fn)
print(f"GECE 2 SIMGELER ({len(LISTE)} PNG) TAMAM!")

"""Dunya 2 & Dunya 3 — Dusunce balonu ve gorev karti simgeleri (38 adet 256x256 beyaz siluet PNG).
Mevcut b5_simge.py ile birebir ayni bicim: 256 px, 4x supersampling, RGBA beyaz siluet (Unity'de tintlenir).
Kullanim: python -I dunya23_simge.py <cikti_klasoru>
"""
import sys, os, math
import numpy as np
from PIL import Image, ImageDraw

OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(os.path.abspath(__file__)), "dunya23_simgeler")
os.makedirs(OUT, exist_ok=True)
N, SS = 256, 4

def maske(ciz):
    im = Image.new("L", (N * SS, N * SS), 0)
    d = ImageDraw.Draw(im)
    ciz(d, SS)
    return im.resize((N, N), Image.LANCZOS)

def simge(ad, ciz):
    a = np.asarray(maske(ciz)) / 255.0
    arr = np.dstack([np.ones((N, N, 3)), a])
    Image.fromarray((np.clip(arr, 0, 1) * 255).astype(np.uint8), "RGBA").save(os.path.join(OUT, ad + ".png"))

# ==================== DUNYA 2 (20 SIMGE) ====================

def d2_pompa(d, s):
    d.rounded_rectangle([(68*s, 206*s), (188*s, 234*s)], radius=10*s, fill=255) # taban
    d.rounded_rectangle([(104*s, 96*s), (152*s, 212*s)], radius=10*s, fill=255) # govde
    d.rectangle([(120*s, 54*s), (136*s, 102*s)], fill=255) # mil
    d.rounded_rectangle([(72*s, 32*s), (184*s, 58*s)], radius=12*s, fill=255) # T sap
    d.arc([(146*s, 110*s), (222*s, 206*s)], 270, 90, fill=255, width=10*s) # hortum

def d2_minder(d, s):
    d.rounded_rectangle([(28*s, 84*s), (228*s, 194*s)], radius=48*s, fill=255)
    d.rounded_rectangle([(56*s, 108*s), (200*s, 170*s)], radius=28*s, fill=0)
    d.rounded_rectangle([(72*s, 122*s), (184*s, 156*s)], radius=16*s, fill=255)

def d2_havuz(d, s):
    for y in (110, 146, 182):
        d.rounded_rectangle([(24*s, y*s), (232*s, (y+38)*s)], radius=18*s, fill=255)
        d.line([(36*s, (y+36)*s), (220*s, (y+36)*s)], fill=0, width=5*s)
    # ustte su dalgasi
    for x in (68, 128, 188):
        d.arc([((x-24)*s, 72*s), ((x+24)*s, 104*s)], 180, 360, fill=255, width=8*s)

def d2_parfum(d, s):
    d.rounded_rectangle([(62*s, 96*s), (194*s, 228*s)], radius=30*s, fill=255)
    d.rounded_rectangle([(86*s, 128*s), (170*s, 194*s)], radius=10*s, fill=0)
    d.rectangle([(108*s, 62*s), (148*s, 100*s)], fill=255)
    d.rounded_rectangle([(96*s, 36*s), (160*s, 66*s)], radius=10*s, fill=255)
    # fisfis damlalari
    for dx, dy in [(184, 42), (204, 30), (206, 56)]:
        d.ellipse([((dx-7)*s, (dy-7)*s), ((dx+7)*s, (dy+7)*s)], fill=255)

def d2_uyku_maskesi(d, s):
    d.rounded_rectangle([(24*s, 84*s), (232*s, 178*s)], radius=44*s, fill=255)
    d.polygon([(112*s, 182*s), (144*s, 182*s), (128*s, 152*s)], fill=0)
    d.arc([(54*s, 114*s), (104*s, 150*s)], 0, 180, fill=0, width=8*s)
    d.arc([(152*s, 114*s), (202*s, 150*s)], 0, 180, fill=0, width=8*s)

def d2_firilak(d, s):
    d.rectangle([(120*s, 120*s), (136*s, 236*s)], fill=255)
    cx, cy = 128, 106
    for k in range(4):
        a = k * math.pi / 2
        p1 = (cx + 12*math.cos(a), cy + 12*math.sin(a))
        p2 = (cx + 76*math.cos(a), cy + 76*math.sin(a))
        p3 = (cx + 68*math.cos(a + 0.72), cy + 68*math.sin(a + 0.72))
        d.polygon([(p1[0]*s, p1[1]*s), (p2[0]*s, p2[1]*s), (p3[0]*s, p3[1]*s)], fill=255)
    d.ellipse([(112*s, 90*s), (144*s, 122*s)], fill=0)
    d.ellipse([(118*s, 96*s), (138*s, 116*s)], fill=255)

def d2_valiz(d, s):
    d.rounded_rectangle([(30*s, 74*s), (226*s, 218*s)], radius=22*s, fill=255)
    d.rounded_rectangle([(92*s, 36*s), (164*s, 80*s)], radius=14*s, fill=255)
    d.rounded_rectangle([(106*s, 50*s), (150*s, 78*s)], radius=8*s, fill=0)
    for x in (74, 182):
        d.rectangle([((x-8)*s, 74*s), ((x+8)*s, 218*s)], fill=0)
        d.rectangle([((x-4)*s, 128*s), ((x+4)*s, 162*s)], fill=255)

def d2_gozluk(d, s):
    d.rounded_rectangle([(20*s, 94*s), (114*s, 168*s)], radius=26*s, fill=255)
    d.rounded_rectangle([(142*s, 94*s), (236*s, 168*s)], radius=26*s, fill=255)
    d.rectangle([(104*s, 112*s), (152*s, 130*s)], fill=255)
    d.rounded_rectangle([(38*s, 112*s), (96*s, 150*s)], radius=14*s, fill=0)
    d.rounded_rectangle([(160*s, 112*s), (218*s, 150*s)], radius=14*s, fill=0)

def d2_ruzgar_cani(d, s):
    d.rounded_rectangle([(54*s, 48*s), (202*s, 74*s)], radius=12*s, fill=255)
    d.arc([(108*s, 20*s), (148*s, 58*s)], 180, 360, fill=255, width=8*s)
    for x, h in [(74, 110), (110, 140), (146, 125), (182, 98)]:
        d.rounded_rectangle([((x-10)*s, 84*s), ((x+10)*s, (84+h)*s)], radius=8*s, fill=255)

def d2_gemi(d, s):
    d.polygon([(34*s, 174*s), (222*s, 174*s), (194*s, 220*s), (62*s, 220*s)], fill=255)
    d.rectangle([(122*s, 36*s), (134*s, 176*s)], fill=255)
    d.polygon([(136*s, 44*s), (212*s, 160*s), (136*s, 160*s)], fill=255)
    d.polygon([(120*s, 68*s), (60*s, 160*s), (120*s, 160*s)], fill=255)

def d2_kus_yemligi(d, s):
    d.polygon([(128*s, 30*s), (34*s, 114*s), (222*s, 114*s)], fill=255)
    d.rounded_rectangle([(62*s, 108*s), (194*s, 220*s)], radius=12*s, fill=255)
    d.ellipse([(102*s, 134*s), (154*s, 186*s)], fill=0)
    d.rounded_rectangle([(46*s, 212*s), (210*s, 232*s)], radius=8*s, fill=255)

def d2_tornavida(d, s):
    # capraz tornavida
    d.line([(54*s, 202*s), (126*s, 130*s)], fill=255, width=38*s)
    d.ellipse([(35*s, 183*s), (73*s, 221*s)], fill=255)
    d.line([(126*s, 130*s), (206*s, 50*s)], fill=255, width=12*s)
    d.polygon([(192*s, 36*s), (224*s, 32*s), (220*s, 64*s)], fill=255)

def d2_robot(d, s):
    d.rectangle([(122*s, 24*s), (134*s, 54*s)], fill=255)
    d.ellipse([(114*s, 14*s), (142*s, 40*s)], fill=255)
    d.rounded_rectangle([(74*s, 50*s), (182*s, 114*s)], radius=16*s, fill=255)
    d.ellipse([(94*s, 72*s), (114*s, 92*s)], fill=0)
    d.ellipse([(142*s, 72*s), (162*s, 92*s)], fill=0)
    d.rounded_rectangle([(60*s, 122*s), (196*s, 204*s)], radius=18*s, fill=255)
    d.rounded_rectangle([(90*s, 146*s), (166*s, 180*s)], radius=8*s, fill=0)
    d.rounded_rectangle([(82*s, 204*s), (114*s, 238*s)], radius=8*s, fill=255)
    d.rounded_rectangle([(142*s, 204*s), (174*s, 238*s)], radius=8*s, fill=255)

def d2_boya(d, s):
    d.rounded_rectangle([(56*s, 84*s), (200*s, 228*s)], radius=16*s, fill=255)
    d.rounded_rectangle([(46*s, 72*s), (210*s, 96*s)], radius=10*s, fill=255)
    d.rectangle([(68*s, 126*s), (188*s, 190*s)], fill=0)
    # akan boya damlasi
    d.rounded_rectangle([(96*s, 92*s), (124*s, 152*s)], radius=12*s, fill=255)
    d.rounded_rectangle([(136*s, 92*s), (156*s, 134*s)], radius=8*s, fill=255)
    # ustte firca
    d.rounded_rectangle([(76*s, 42*s), (216*s, 62*s)], radius=8*s, fill=255)

def d2_vantilator(d, s):
    d.ellipse([(52*s, 24*s), (204*s, 176*s)], fill=255)
    d.ellipse([(68*s, 40*s), (188*s, 160*s)], fill=0)
    for k in range(4):
        a = k * math.pi / 2 + 0.4
        cx, cy = 128 + 30*math.cos(a), 100 + 30*math.sin(a)
        d.ellipse([((cx-20)*s, (cy-20)*s), ((cx+20)*s, (cy+20)*s)], fill=255)
    d.rectangle([(118*s, 172*s), (138*s, 212*s)], fill=255)
    d.rounded_rectangle([(76*s, 206*s), (180*s, 234*s)], radius=14*s, fill=255)

def d2_kurabiye(d, s):
    d.ellipse([(34*s, 34*s), (222*s, 222*s)], fill=255)
    for dx, dy in [(90, 92), (160, 88), (124, 134), (86, 162), (164, 158)]:
        d.ellipse([((dx-13)*s, (dy-13)*s), ((dx+13)*s, (dy+13)*s)], fill=0)

def d2_sogan(d, s):
    d.ellipse([(56*s, 94*s), (200*s, 224*s)], fill=255)
    d.polygon([(98*s, 104*s), (158*s, 104*s), (128*s, 44*s)], fill=255)
    d.line([(128*s, 54*s), (104*s, 24*s)], fill=255, width=10*s)
    d.line([(128*s, 54*s), (152*s, 24*s)], fill=255, width=10*s)

def d2_uclu_priz(d, s):
    d.rounded_rectangle([(24*s, 96*s), (232*s, 176*s)], radius=22*s, fill=255)
    for x in (74, 128, 182):
        d.ellipse([((x-18)*s, 118*s), ((x+18)*s, 154*s)], fill=0)
        d.ellipse([((x-8)*s, 132*s), ((x-2)*s, 140*s)], fill=255)
        d.ellipse([((x+2)*s, 132*s), ((x+8)*s, 140*s)], fill=255)

def d2_kara_tahta(d, s):
    d.rounded_rectangle([(26*s, 48*s), (230*s, 206*s)], radius=14*s, fill=255)
    d.rounded_rectangle([(44*s, 66*s), (212*s, 188*s)], radius=6*s, fill=0)
    # icinde ok isareti
    d.line([(72*s, 128*s), (176*s, 128*s)], fill=255, width=12*s)
    d.polygon([(164*s, 98*s), (198*s, 128*s), (164*s, 158*s)], fill=255)

def d2_cadir(d, s):
    d.polygon([(128*s, 36*s), (26*s, 220*s), (230*s, 220*s)], fill=255)
    d.polygon([(128*s, 118*s), (92*s, 220*s), (164*s, 220*s)], fill=0)
    d.line([(106*s, 22*s), (138*s, 56*s)], fill=255, width=10*s)
    d.line([(150*s, 22*s), (118*s, 56*s)], fill=255, width=10*s)

# ==================== DUNYA 3 (18 SIMGE) ====================

def d3_tipa(d, s):
    d.polygon([(78*s, 124*s), (178*s, 124*s), (162*s, 206*s), (94*s, 206*s)], fill=255)
    d.rounded_rectangle([(62*s, 108*s), (194*s, 134*s)], radius=10*s, fill=255)
    d.ellipse([(104*s, 56*s), (152*s, 104*s)], fill=255)
    d.ellipse([(116*s, 68*s), (140*s, 92*s)], fill=0)

def d3_kova(d, s):
    d.polygon([(52*s, 92*s), (204*s, 92*s), (184*s, 228*s), (72*s, 228*s)], fill=255)
    d.rounded_rectangle([(42*s, 82*s), (214*s, 104*s)], radius=10*s, fill=255)
    d.arc([(56*s, 26*s), (200*s, 154*s)], 180, 360, fill=255, width=12*s)

def d3_dedektor(d, s):
    d.ellipse([(32*s, 168*s), (140*s, 228*s)], fill=255)
    d.ellipse([(54*s, 182*s), (118*s, 214*s)], fill=0)
    d.line([(92*s, 182*s), (190*s, 58*s)], fill=255, width=16*s)
    d.rounded_rectangle([(156*s, 42*s), (222*s, 84*s)], radius=12*s, fill=255)
    # sinyal dalgalari
    for r in (24, 44):
        d.arc([((86-r)*s, (150-r)*s), ((86+r)*s, (150+r)*s)], 210, 330, fill=255, width=8*s)

def d3_kum_tepesi(d, s):
    d.pieslice([(22*s, 90*s), (234*s, 290*s)], 180, 360, fill=255)
    d.rounded_rectangle([(20*s, 186*s), (236*s, 216*s)], radius=12*s, fill=255)
    for dx, dy in [(86, 154), (138, 134), (168, 168)]:
        d.ellipse([((dx-7)*s, (dy-7)*s), ((dx+7)*s, (dy+7)*s)], fill=0)

def d3_yengec(d, s):
    d.ellipse([(60*s, 108*s), (196*s, 204*s)], fill=255)
    for sx in (-1, 1):
        cx = 128 + sx*76
        d.ellipse([((cx-26)*s, 62*s), ((cx+26)*s, 114*s)], fill=255)
        d.polygon([(cx*s, 88*s), ((cx-sx*18)*s, 54*s), ((cx+sx*12)*s, 58*s)], fill=0)
        d.line([((128+sx*54)*s, 140*s), ((128+sx*72)*s, 104*s)], fill=255, width=14*s)
        for dy in (160, 182, 200):
            d.line([((128+sx*54)*s, dy*s), ((128+sx*92)*s, (dy+18)*s)], fill=255, width=10*s)
    for sx in (-26, 26):
        d.ellipse([((128+sx-10)*s, 134*s), ((128+sx+10)*s, 154*s)], fill=0)

def d3_palyaco(d, s):
    d.rounded_rectangle([(62*s, 146*s), (194*s, 232*s)], radius=14*s, fill=255)
    d.ellipse([(92*s, 72*s), (164*s, 140*s)], fill=255)
    d.polygon([(94*s, 80*s), (162*s, 80*s), (128*s, 20*s)], fill=255)
    d.ellipse([(116*s, 96*s), (140*s, 120*s)], fill=0)

def d3_radyo(d, s):
    d.rounded_rectangle([(26*s, 84*s), (230*s, 214*s)], radius=24*s, fill=255)
    d.line([(186*s, 86*s), (218*s, 28*s)], fill=255, width=10*s)
    d.rounded_rectangle([(46*s, 108*s), (140*s, 190*s)], radius=10*s, fill=0)
    for y in (126, 148, 170): d.line([(56*s, y*s), (130*s, y*s)], fill=255, width=8*s)
    d.ellipse([(158*s, 144*s), (206*s, 192*s)], fill=0)
    d.rounded_rectangle([(156*s, 108*s), (210*s, 132*s)], radius=6*s, fill=0)

def d3_telsiz(d, s):
    d.rounded_rectangle([(74*s, 84*s), (182*s, 232*s)], radius=22*s, fill=255)
    d.rectangle([(146*s, 24*s), (164*s, 90*s)], fill=255)
    d.rounded_rectangle([(92*s, 104*s), (164*s, 144*s)], radius=8*s, fill=0)
    for y in (166, 186, 206): d.line([(96*s, y*s), (160*s, y*s)], fill=0, width=8*s)

def d3_fincan_kulesi(d, s):
    for y, dx in [(184, 0), (132, 10), (80, -10), (28, 8)]:
        d.rounded_rectangle([((86+dx)*s, y*s), ((166+dx)*s, (y+42)*s)], radius=10*s, fill=255)
        d.arc([((152+dx)*s, (y+6)*s), ((184+dx)*s, (y+36)*s)], 270, 90, fill=255, width=8*s)
        d.rounded_rectangle([((70+dx)*s, (y+42)*s), ((182+dx)*s, (y+50)*s)], radius=4*s, fill=255)

def d3_fanus(d, s):
    d.ellipse([(42*s, 54*s), (214*s, 214*s)], fill=255)
    d.ellipse([(58*s, 70*s), (198*s, 198*s)], fill=0)
    d.rounded_rectangle([(74*s, 36*s), (182*s, 62*s)], radius=12*s, fill=255)
    # icinde minik balik
    d.ellipse([(96*s, 118*s), (156*s, 158*s)], fill=255)
    d.polygon([(148*s, 138*s), (180*s, 116*s), (180*s, 160*s)], fill=255)
    d.rounded_rectangle([(68*s, 204*s), (188*s, 228*s)], radius=10*s, fill=255)

def d3_kumbara(d, s):
    d.ellipse([(40*s, 68*s), (216*s, 204*s)], fill=255)
    d.ellipse([(24*s, 114*s), (64*s, 158*s)], fill=255) # burun
    d.polygon([(78*s, 84*s), (108*s, 42*s), (126*s, 78*s)], fill=255)
    d.rounded_rectangle([(74*s, 186*s), (102*s, 224*s)], radius=8*s, fill=255)
    d.rounded_rectangle([(156*s, 186*s), (184*s, 224*s)], radius=8*s, fill=255)
    d.rounded_rectangle([(108*s, 86*s), (156*s, 100*s)], radius=4*s, fill=0) # para yarigi
    d.ellipse([(76*s, 114*s), (94*s, 132*s)], fill=0)

def d3_ayna(d, s):
    d.ellipse([(60*s, 24*s), (196*s, 160*s)], fill=255)
    d.ellipse([(78*s, 42*s), (178*s, 142*s)], fill=0)
    d.line([(96*s, 116*s), (144*s, 68*s)], fill=255, width=10*s)
    d.rounded_rectangle([(114*s, 154*s), (142*s, 232*s)], radius=12*s, fill=255)

def d3_golge_lamba(d, s):
    d.polygon([(64*s, 36*s), (192*s, 36*s), (214*s, 126*s), (42*s, 126*s)], fill=255)
    d.rectangle([(118*s, 124*s), (138*s, 204*s)], fill=255)
    d.rounded_rectangle([(72*s, 200*s), (184*s, 230*s)], radius=14*s, fill=255)

def d3_tavsan(d, s):
    d.ellipse([(70*s, 112*s), (186*s, 224*s)], fill=255)
    d.ellipse([(82*s, 20*s), (118*s, 134*s)], fill=255)
    d.ellipse([(138*s, 20*s), (174*s, 134*s)], fill=255)
    d.ellipse([(100*s, 148*s), (116*s, 164*s)], fill=0)
    d.ellipse([(140*s, 148*s), (156*s, 164*s)], fill=0)
    d.ellipse([(120*s, 170*s), (136*s, 182*s)], fill=0)

def d3_balina(d, s):
    d.ellipse([(32*s, 86*s), (194*s, 204*s)], fill=255)
    d.polygon([(176*s, 148*s), (234*s, 108*s), (222*s, 168*s), (234*s, 200*s)], fill=255)
    d.ellipse([(68*s, 126*s), (86*s, 144*s)], fill=0)
    d.arc([(82*s, 36*s), (122*s, 96*s)], 240, 360, fill=255, width=10*s)
    d.arc([(118*s, 36*s), (158*s, 96*s)], 180, 300, fill=255, width=10*s)

def d3_tekne(d, s):
    d.polygon([(24*s, 148*s), (232*s, 148*s), (198*s, 210*s), (54*s, 210*s)], fill=255)
    d.rounded_rectangle([(74*s, 88*s), (182*s, 152*s)], radius=14*s, fill=255)
    d.rounded_rectangle([(96*s, 104*s), (160*s, 132*s)], radius=6*s, fill=0)
    d.rounded_rectangle([(112*s, 42*s), (144*s, 92*s)], radius=8*s, fill=255)

def d3_deniz_kabugu(d, s):
    d.pieslice([(26*s, 44*s), (230*s, 248*s)], 200, 340, fill=255)
    d.rounded_rectangle([(94*s, 188*s), (162*s, 218*s)], radius=10*s, fill=255)
    for ang in (-42, -21, 0, 21, 42):
        rad = math.radians(ang)
        d.line([(128*s, 192*s), ((128 + 96*math.sin(rad))*s, (192 - 120*math.cos(rad))*s)], fill=0, width=7*s)

def d3_sapka(d, s):
    d.ellipse([(18*s, 142*s), (238*s, 206*s)], fill=255)
    d.pieslice([(62*s, 58*s), (194*s, 198*s)], 180, 360, fill=255)
    d.rectangle([(62*s, 134*s), (194*s, 152*s)], fill=0)

LISTE = [
    ("d2Pompa", d2_pompa), ("d2Minder", d2_minder), ("d2Havuz", d2_havuz), ("d2Parfum", d2_parfum),
    ("d2UykuMaskesi", d2_uyku_maskesi), ("d2Firilak", d2_firilak), ("d2Valiz", d2_valiz), ("d2Gozluk", d2_gozluk),
    ("d2RuzgarCani", d2_ruzgar_cani), ("d2Gemi", d2_gemi), ("d2KusYemligi", d2_kus_yemligi), ("d2Tornavida", d2_tornavida),
    ("d2Robot", d2_robot), ("d2Boya", d2_boya), ("d2Vantilator", d2_vantilator), ("d2Kurabiye", d2_kurabiye),
    ("d2Sogan", d2_sogan), ("d2UcluPriz", d2_uclu_priz), ("d2KaraTahta", d2_kara_tahta), ("d2Cadir", d2_cadir),
    ("d3Tipa", d3_tipa), ("d3Kova", d3_kova), ("d3Dedektor", d3_dedektor), ("d3KumTepesi", d3_kum_tepesi),
    ("d3Yengec", d3_yengec), ("d3Palyaco", d3_palyaco), ("d3Radyo", d3_radyo), ("d3Telsiz", d3_telsiz),
    ("d3FincanKulesi", d3_fincan_kulesi), ("d3Fanus", d3_fanus), ("d3Kumbara", d3_kumbara), ("d3Ayna", d3_ayna),
    ("d3GolgeLamba", d3_golge_lamba), ("d3Tavsan", d3_tavsan), ("d3Balina", d3_balina), ("d3Tekne", d3_tekne),
    ("d3DenizKabugu", d3_deniz_kabugu), ("d3Sapka", d3_sapka),
]
for ad, fn in LISTE: simge(ad, fn)
print(f"DUNYA 2 & 3 SIMGELER ({len(LISTE)} PNG) TAMAM!")

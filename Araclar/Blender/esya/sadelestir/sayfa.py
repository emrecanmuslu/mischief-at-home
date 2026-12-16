# Önizleme sayfaları (PIL): eşyalar 3x3 ızgara, karakterler ayrı sayfa. python -I sayfa.py <calisma_klasoru>
import sys, os, json
from PIL import Image, ImageDraw, ImageFont
W = sys.argv[1]; R = os.path.join(W, 'resim')
once = json.load(open(os.path.join(W, 'olc_once.json'), encoding='utf-8')); sonra = json.load(open(os.path.join(W, 'olc_sonra.json'), encoding='utf-8'))
def font(n):
    for f in ('C:/Windows/Fonts/segoeui.ttf', 'C:/Windows/Fonts/arial.ttf'):
        if os.path.exists(f): return ImageFont.truetype(f, n)
    return ImageFont.load_default()
F, FB = font(22), font(30)
L = ['Agac', 'Ayi', 'Yumak', 'BuyukSaksi', 'SekerSepeti', 'Akvaryum', 'Kek', 'HortumMakara', 'IslakMendil']
cw, ch = 1000, 520; sayfa = Image.new('RGB', (cw * 3, (ch + 50) * 3 + 70), (40, 40, 40)); d = ImageDraw.Draw(sayfa)
d.text((20, 18), 'Esya sadelestirme - her karede SOL: once, SAG: sonra (ayni aci, Workbench)', fill=(240, 240, 240), font=FB)
for i, ad in enumerate(L):
    x, y = (i % 3) * cw, 70 + (i // 3) * (ch + 50)
    sayfa.paste(Image.open(os.path.join(R, ad + '.png')).convert('RGB'), (x, y + 50))
    a, b = once[ad + '.fbx'], sonra[ad + '.fbx']
    d.text((x + 16, y + 10), '%s   %s -> %s ucgen   (%.0f -> %.0f KB)' % (ad, format(a['tri'], ',').replace(',', '.'), format(b['tri'], ',').replace(',', '.'), a['kb'], b['kb']), fill=(255, 230, 150), font=F)
    d.line([(x + cw // 2, y + 60), (x + cw // 2, y + ch + 40)], fill=(90, 90, 90), width=1)
sayfa.save(os.path.join(W, 'onizleme_1.png'))
# karakterler: her karakter için iki satır (doku, tel), sütunlar: tam/baş/el x önce/sonra
s = 600; kar = [k for k in ('Cocuk', 'Anne') if os.path.exists(os.path.join(R, k + '_once_doku_tam.png'))]
P = Image.new('RGB', (s * 6, 70 + len(kar) * (2 * s + 60)), (40, 40, 40)); d = ImageDraw.Draw(P)
d.text((20, 18), 'Karakter sadelestirme DENEMESI - her ciftte SOL: once, SAG: sonra (bag. pozu; ust satir dokulu, alt satir tel kafes)', fill=(240, 240, 240), font=FB)
bilgi = json.load(open(os.path.join(W, 'karakter_bilgi.json'), encoding='utf-8')) if os.path.exists(os.path.join(W, 'karakter_bilgi.json')) else {}
for j, k in enumerate(kar):
    y0 = 70 + j * (2 * s + 60)
    d.text((16, y0 + 10), '%s   %s' % (k, bilgi.get(k, '')), fill=(255, 230, 150), font=F)
    for r, kip in enumerate(('doku', 'tel')):
        for c, ck in enumerate(('tam', 'bas', 'el')):
            for e, ne in enumerate(('once', 'sonra')):
                f = os.path.join(R, '%s_%s_%s_%s.png' % (k, ne, kip, ck))
                if os.path.exists(f): P.paste(Image.open(f).convert('RGB'), ((c * 2 + e) * s, y0 + 50 + r * s))
    for c in range(1, 6): d.line([(c * s, y0 + 50), (c * s, y0 + 50 + 2 * s)], fill=(200, 200, 200) if c % 2 == 0 else (90, 90, 90), width=3 if c % 2 == 0 else 1)
P.save(os.path.join(W, 'onizleme_2.png'))
print('tamam')

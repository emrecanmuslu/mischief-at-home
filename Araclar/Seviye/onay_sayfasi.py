# -*- coding: utf-8 -*-
"""Onay sayfası: Kontrol/onay_<no>.png (+ _k2) karelerini 10'luk ızgara yapar. python -I onay_sayfasi.py <bas> <son> <cikti.png>"""
import os, sys
from PIL import Image, ImageDraw
K = 'C:/Users/User/Desktop/development/MischiefAtHome_Derleme/Kontrol/'
bas, son, cikti = int(sys.argv[1]), int(sys.argv[2]), sys.argv[3]
kareler = []
for n in range(bas, son + 1):
    for ek in ('', '_k2'):
        p = K + 'onay_%d%s.png' % (n, ek)
        if os.path.exists(p): kareler.append(('%d%s' % (n, ' KAM2' if ek else ''), Image.open(p).convert('RGB')))
w, h, sut = 576, 432, 3
sat = (len(kareler) + sut - 1) // sut
sayfa = Image.new('RGB', (w * sut, (h + 30) * sat), (40, 36, 34))
d = ImageDraw.Draw(sayfa)
for i, (ad, im) in enumerate(kareler):
    x, y = (i % sut) * w, (i // sut) * (h + 30)
    sayfa.paste(im.resize((w, h)), (x, y + 30)); d.text((x + 8, y + 8), ad, fill=(255, 230, 200))
sayfa.save(cikti); print(cikti, len(kareler))

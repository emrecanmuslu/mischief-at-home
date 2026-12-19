# -*- coding: utf-8 -*-
"""Dünya 3 seviyelerini üretir: python -I Araclar/Seviye/d3_uret.py [paket ...] (boş: hepsi)."""
import importlib, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
paketler = [int(a) for a in sys.argv[1:]] or [5, 6, 7, 8]
for n in paketler:
    m = importlib.import_module('d3_paket%d' % n)
    for f in m.SEVIYELER:
        print(os.path.basename(f().yaz()))

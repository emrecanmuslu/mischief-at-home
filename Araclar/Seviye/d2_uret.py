# -*- coding: utf-8 -*-
"""Dünya 2 seviyelerini üretir: python -I Araclar/Seviye/d2_uret.py [paket ...] (boş: hepsi)."""
import importlib, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
paketler = [int(a) for a in sys.argv[1:]] or [1, 2, 3, 4]
for n in paketler:
    m = importlib.import_module('d2_paket%d' % n)
    for f in m.SEVIYELER:
        print(os.path.basename(f().yaz()))

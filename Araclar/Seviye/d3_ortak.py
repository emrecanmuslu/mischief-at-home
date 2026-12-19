# -*- coding: utf-8 -*-
"""Dünya 3 seviye üreticisi — ortak (Aşama 6, 2026-12-19). d2_ortak'ın aynısı; metin önekleri 'd3_<no>.', yazlık temaları T17–T24
(Dunya3_40Bolum_Plani §3.2), yazlık oda adları ve kameraları, yan oda için konuya uygun dekor yerleşimleri."""
import d2_ortak
from d2_ortak import Y, G, GIZLI, M, V3  # noqa: F401

d2_ortak.TEMA.update({
    'T17': ((0.74, 0.90, 0.92), (0.95, 0.97, 0.96), (0.88, 0.92, 0.90), (0.96, 0.78, 0.42), (0.58, 0.84, 0.86)),
    'T18': ((0.94, 0.95, 0.92), (0.76, 0.86, 0.92), (0.82, 0.69, 0.52), (0.36, 0.62, 0.78), None),
    'T19': ((0.96, 0.88, 0.64), (0.95, 0.92, 0.82), (0.78, 0.56, 0.38), (0.80, 0.44, 0.36), (0.92, 0.84, 0.60)),
    'T20': ((0.82, 0.89, 0.94), (0.95, 0.90, 0.84), (0.80, 0.66, 0.50), (0.90, 0.56, 0.46), None),
    'T21': ((0.95, 0.86, 0.76), (0.92, 0.80, 0.68), (0.72, 0.54, 0.38), (0.42, 0.70, 0.66), None),
    'T22': ((0.97, 0.96, 0.92), (0.86, 0.91, 0.94), (0.76, 0.58, 0.40), (0.84, 0.38, 0.52), None),
    'T23': ((0.96, 0.95, 0.90), (0.70, 0.86, 0.94), (0.93, 0.83, 0.60), (0.34, 0.64, 0.80), None),
    'T24': ((0.52, 0.62, 0.78), (0.62, 0.70, 0.82), (0.48, 0.44, 0.38), (0.44, 0.58, 0.72), (0.54, 0.68, 0.76)),
})

# yazlık oda adı → (oda prefabı, kamera, sınır, kamera adı)
_O = d2_ortak.ODA
YAZLIK = {
    'YazlikBanyo': ('Banyo', _O['Banyo'][0], _O['Banyo'][1], ('kam.yazlikBanyo', 'YAZLIK BANYO · KAM 3')),
    'YazlikSalon': ('Salon', _O['Salon'][0], _O['Salon'][1], ('kam.yazlikSalon', 'YAZLIK SALON · KAM 1')),
    'BuyukMutfak': ('Mutfak', _O['Mutfak'][0], _O['Mutfak'][1], ('kam.buyukMutfak', 'BÜYÜKANNE MUTFAĞI · KAM 3')),
    'MisafirOda': ('CocukOdasi', _O['CocukOdasi'][0], _O['CocukOdasi'][1], ('kam.misafir', 'MİSAFİR ODASI · KAM 2')),
    'YazlikAntre': ('Koridor', _O['Koridor'][0], _O['Koridor'][1], ('kam.antre', 'YAZLIK ANTRE · KAM 4')),
    'Veranda': ('Veranda', (-2.3, 2.5, -2.3), (-2.5, 2.5, -2.5, 2.5), ('kam.veranda', 'VERANDA · KAM 7')),
    'PlajAvlu': ('PlajAvlu', (-2.3, 2.5, -2.3), (-2.5, 2.5, -2.5, 2.5), ('kam.plajAvlu', 'PLAJ AVLU · KAM 8')),
}
for _ad in ('Veranda', 'PlajAvlu'):
    _O[_ad] = YAZLIK[_ad][1:]

KAM2 = ((4.7, 2.4, -1.3), (6.0, 0.6, 0.4))


class Seviye(d2_ortak.Seviye):
    def __init__(self, no, ad, oda, sekil, tema_ad, gorev, bitis, simge, tur=0, ozel=0, gece=False):
        taban, kam, sinir, kamAdi = YAZLIK[oda]
        super().__init__(no, ad, taban, sekil, tema_ad, gorev, bitis, simge, tur, ozel, gece)
        self.on = 'd3_%d.' % no
        self.j['gorev'] = M(self.on + 'gorev', gorev)
        self.j['bitisYazisi'] = M(self.on + 'bitis', bitis)
        self.j['kameraYeri'] = V3(*kam); self.j['kameraAdi'] = M(*kamAdi)
        self.j['odaSiniri'] = {'x': sinir[0], 'y': sinir[1], 'z': sinir[2], 'w': sinir[3]}

    def yanOda(self, tema):
        """KAM 2 yan oda kabuğu + konuya uygun yer dekoru (kenarlarda; seviye eşyaları ortada/öndedir)."""
        self.yer(Y('D2_YanOda', 6.0, 0, 0))
        self.yer(*YAN_DEKOR[tema])
        return self


# yan oda yer dekoru (statik mobilya; yuvası/etkileşimi olmayanlar). Duvar dekoru D2_YanOda kurucusunda (YanOdaDekor).
YAN_DEKOR = {
    'veranda': [Y('D3_Sezlong', 7.15, 0, -0.55, 0)],
    'mutfak': [Y('MtfDuvarRafi', 6.9, 1.35, 1.48, 0)],
    'salon': [Y('Koltuk', 7.0, 0, -0.75, 270)],
    'antre': [Y('KrdPortmanto', 7.3, 0, -0.9, 270)],
}

# -*- coding: utf-8 -*-
"""Dünya 2 seviye üreticisi — ortak yardımcılar (Aşama 6, 2026-12-19).

Her seviye kısa bir Python tanımından tam BolumVerisi JSON'una (Assets/_Oyun/SeviyeMetinleri/<ad>.json) çevrilir;
Unity'de "Yaramaz/Seviye metni/Hepsini içe aktar" ile Resources/Bolumler/<ad>.asset kurulur. Varlık yolları "@Assets/…".
"""
import json, os

KOK = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
PREFAB = os.path.join(KOK, 'Assets', '_Oyun', 'Prefablar')
CIKTI = os.path.join(KOK, 'Assets', '_Oyun', 'SeviyeMetinleri')

_yol = {}
for d in ('Esya', 'Mobilya', 'Oyuncak', 'Karakter', 'Oda'):
    for f in os.listdir(os.path.join(PREFAB, d)):
        if f.endswith('.prefab'):
            _yol.setdefault(f[:-7], d)


def P(ad):
    if ad not in _yol:
        raise KeyError('prefab yok: ' + ad)
    return '@Assets/_Oyun/Prefablar/%s/%s.prefab' % (_yol[ad], ad)


def S(ad):
    return '@Assets/_Oyun/Arayuz/Doku/Simgeler/%s.png#%s:Sprite' % (ad, ad)


def V3(x=0.0, y=0.0, z=0.0): return {'x': float(x), 'y': float(y), 'z': float(z)}
def C(r, g, b, a=1.0): return {'r': float(r), 'g': float(g), 'b': float(b), 'a': float(a)}
def M(a='', t=''): return {'anahtar': a, 'turkce': t}
BOS = {'instanceID': 0}

# ---- renk temaları T9–T16 (Dunya2_40Bolum_Plani §3.2)
TEMA = {
    'T9':  ((0.94, 0.85, 0.82), (0.88, 0.77, 0.75), (0.74, 0.56, 0.40), (0.48, 0.62, 0.66), None),
    'T10': ((0.96, 0.91, 0.81), (0.92, 0.84, 0.72), (0.78, 0.52, 0.38), (0.36, 0.60, 0.58), None),
    'T11': ((0.82, 0.88, 0.80), (0.92, 0.93, 0.88), (0.86, 0.84, 0.78), (0.84, 0.56, 0.40), (0.76, 0.85, 0.78)),
    'T12': ((0.86, 0.76, 0.62), (0.76, 0.65, 0.52), (0.62, 0.45, 0.30), (0.74, 0.40, 0.32), None),
    'T13': ((0.84, 0.80, 0.90), (0.92, 0.90, 0.95), (0.70, 0.54, 0.42), (0.90, 0.74, 0.42), (0.80, 0.78, 0.88)),
    'T14': ((0.90, 0.79, 0.54), (0.94, 0.89, 0.77), (0.66, 0.48, 0.34), (0.34, 0.50, 0.62), None),
    'T15': ((0.78, 0.85, 0.90), (0.89, 0.92, 0.94), (0.72, 0.66, 0.60), (0.84, 0.46, 0.38), None),
    'T16': ((0.62, 0.66, 0.78), (0.72, 0.74, 0.82), (0.52, 0.42, 0.35), (0.58, 0.46, 0.68), (0.64, 0.72, 0.78)),
}


def tema(ad):
    a, b, z, h, f = TEMA[ad]
    sup = tuple(round(c * 0.78, 3) for c in z)
    return {'kullan': True, 'duvarA': C(*a), 'duvarB': C(*b), 'zemin': C(*z), 'supurgelik': C(*sup),
            'kapi': C(0, 0, 0, 0), 'hali': C(*h), 'fayans': C(*f) if f else C(0, 0, 0, 0)}


# ---- oda tipleri: kamera, sınır
ODA = {
    'EbeveynOdasi': ((-2.3, 2.5, -2.3), (-2.5, 2.5, -2.5, 2.5), ('kam.ebeveyn', 'EBEVEYN ODASI · KAM 4')),
    'Balkon':       ((-2.05, 2.45, -1.45), (-2.25, 2.25, -1.6, 1.6), ('kam.balkon', 'BALKON · KAM 5')),
    'CatiGaraj':    ((-2.3, 2.55, -2.05), (-2.5, 2.5, -2.25, 2.25), ('kam.cati', 'ÇATI KATI · KAM 6')),
    'Salon':        ((-2.3, 2.5, -2.3), (-2.5, 2.5, -2.5, 2.5), ('kam.salon', 'SALON · KAM 1')),
    'Mutfak':       ((-2.05, 2.5, -2.05), (-2.25, 2.25, -2.25, 2.25), ('kam.mutfak', 'MUTFAK · KAM 3')),
    'Banyo':        ((-1.3, 2.4, -1.3), (-1.5, 1.5, -1.5, 1.5), ('kam.banyo', 'BANYO · KAM 3')),
    'Koridor':      ((-1.0, 2.5, -2.6), (-1.2, 1.2, -2.8, 2.8), ('kam.koridor', 'KORİDOR · KAM 4')),
    'CocukOdasi':   ((-1.8, 2.45, -1.8), (-2.0, 2.0, -2.0, 2.0), ('kam.cocukOdasi', 'ÇOCUK ODASI · KAM 2')),
    'Bahce':        ((-2.3, 2.5, -2.3), (-2.5, 2.5, -2.5, 2.5), ('kam.bahce', 'BAHÇE · KAM 1')),
}


def Y(prefab, x, y, z, aci=0.0, kimlik='', durum='', kilitli=False, olcek=None, renk=None):
    return {'prefab': P(prefab), 'kimlik': kimlik, 'konum': V3(x, y, z), 'aci': float(aci),
            'renk': C(*renk) if renk else C(1, 1, 1, 0), 'kilitli': kilitli, 'durum': durum,
            'olcek': V3(*olcek) if olcek else V3()}


class Seviye:
    """Bir seviyenin tanımı; metin anahtarları 'd2_<no>.' önekiyle üretilir."""

    def __init__(self, no, ad, oda, sekil, tema_ad, gorev, bitis, simge, tur=0, ozel=0, gece=False):
        self.no, self.ad, self.on = no, ad, 'd2_%d.' % no
        odaPrefab = oda if sekil == 'A' else '%s_%s' % (oda, sekil)
        kam, sinir, kamAdi = ODA[oda]
        self.j = {
            'm_Enabled': True, 'm_EditorHideFlags': 0, 'm_Name': ad,
            'm_EditorClassIdentifier': 'Assembly-CSharp::Yaramaz.BolumVerisi',
            'tur': tur, 'ozel': ozel, 'gorev': M(self.on + 'gorev', gorev), 'gorevSimge': S(simge),
            'bitisYazisi': M(self.on + 'bitis', bitis), 'oda': P(odaPrefab),
            'kameraYeri': V3(*kam), 'kameraOdak': V3(), 'kameraAdi': M(*kamAdi),
            'kamera2Yeri': V3(), 'kamera2Odak': V3(), 'kamera2Adi': M(),
            'odaSiniri': {'x': sinir[0], 'y': sinir[1], 'z': sinir[2], 'w': sinir[3]},
            'yerlesimler': [], 'cocukYeri': V3(), 'sabitBaslangic': False, 'cocukAci': 0.0, 'cocukElinde': BOS,
            'gece': gece, 'tema': tema(tema_ad), 'odaDurumu': '', 'caliBoyu': 1.0, 'anneSure': 0.0, 'anneYeri': V3(),
            'ilkDurum': '', 'durumlar': [], 'kazalar': [], 'hizHedef': 0.0, 'ogretEsya': '', 'ogretYer': '',
            'yeniMekanik': False,
        }

    def kamera(self, yer=None, adi=None, odak=None):
        if yer: self.j['kameraYeri'] = V3(*yer)
        if adi: self.j['kameraAdi'] = M(*adi)
        if odak: self.j['kameraOdak'] = V3(*odak)
        return self

    def kamera2(self, yer, odak, anahtar, turkce):
        self.j['kamera2Yeri'] = V3(*yer); self.j['kamera2Odak'] = V3(*odak); self.j['kamera2Adi'] = M(anahtar, turkce)
        return self

    def sinir(self, a, b, c, d):
        self.j['odaSiniri'] = {'x': a, 'y': b, 'z': c, 'w': d}; return self

    def yer(self, *ys):
        self.j['yerlesimler'].extend(ys); return self

    def cocuk(self, x, z, aci=0.0, y=0.0, sabit=False):
        self.j['cocukYeri'] = V3(x, y, z); self.j['cocukAci'] = float(aci); self.j['sabitBaslangic'] = sabit; return self

    def anne(self, sure, x, z):
        self.j['anneSure'] = float(sure); self.j['anneYeri'] = V3(x, 0, z); return self

    def ozellik(self, **kw):
        self.j.update(kw); return self

    # ---- akış
    def T(self, anahtar, turkce):
        return M(self.on + anahtar, turkce) if turkce else M()

    def durum(self, kimlik, simge, hedef='', varinca=0, sureDolunca='', agir=0.0, agirMesafe=2.5, gecis=(), ipucu=(),
              plan='', istek=(), varisHareketi='', yaklasma=0.75, kosar=False, hiz=1.0, renk=(0.85, 0.44, 0.31),
              bitis='', anneKaza='', sure=0.0, sanilan=None, hayvan='', hayvanHedef='', varincaAl='', arama=None,
              aranan='', saklanma=(), bulunca='', buluncaYuksek='', varincaTetik='', gecisTepkisi=''):
        d = {
            'kimlik': kimlik, 'niyetSimge': S(simge), 'niyetRenk': C(*renk), 'hedef': hedef, 'yaklasma': yaklasma,
            'kosar': kosar, 'hizCarpani': hiz, 'varinca': varinca, 'agirCekim': float(agir), 'agirCekimMesafe': float(agirMesafe),
            'hayvan': hayvan, 'hayvanHedef': hayvanHedef, 'hayvanKovalar': False, 'sanilan': S(sanilan) if sanilan else BOS,
            'sure': float(sure), 'sureDolunca': sureDolunca, 'gecisler': [self._g(g) for g in gecis],
            'ipucuEsya': '', 'ipucuYer': '',
            'ipucuAdimlari': [{'esya': e, 'yer': y, 'yazi': self.T('ipucu.%s.%d' % (kimlik, i + 1), t)} for i, (e, y, t) in enumerate(ipucu)],
            'ipucuYazisi': M(), 'planYazisi': self.T('plan.' + kimlik, plan), 'istek': list(istek), 'varincaAl': varincaAl,
            'bedel': False, 'bedelEsya': '', 'bedelSimge': BOS, 'bitis': self.T('bitis.' + kimlik, bitis),
            'varincaTetik': varincaTetik, 'varisHareketi': varisHareketi, 'gecisTepkisi': gecisTepkisi,
            'arama': [{'yer': y, 'simge': S(sg), 'hareket': 'Ara', 'yaricap': 0.75, 'yaklasma': 0.6} for y, sg in (arama or [])], 'aranan': aranan,
            'saklanma': list(saklanma), 'bulunca': bulunca, 'buluncaYuksek': buluncaYuksek, 'anneKaza': anneKaza,
        }
        if not self.j['ilkDurum']: self.j['ilkDurum'] = kimlik
        self.j['durumlar'].append(d)
        return self

    def _g(self, g):
        # g: (olay, esya, yer, sonuc, hedef/kaza, bayraklar dict)
        olay, esya, yer, sonuc, ad = g[:5]
        b = g[5] if len(g) > 5 else {}
        olayNo = {'Konuldu': 0, 'Alindi': 1, 'Dokunuldu': 2, 'Kirildi': 3}[olay]
        sonucNo = {'Sonraki': 0, 'Basari': 1, 'Kaza': 2}[sonuc]
        bitis = b.get('bitis', '')
        return {
            'olay': olayNo, 'esya': esya, 'yer': yer, 'sonuc': sonucNo,
            'sonraki': ad if sonucNo == 0 else '', 'kaza': ad if sonucNo == 2 else '',
            'gizli': b.get('gizli', False), 'hemen': b.get('hemen', False), 'karartir': b.get('karartir', False),
            'alir': b.get('alir', False), 'erken': b.get('erken', False),
            'bitis': self.T('bitis.' + b.get('bitisAnahtar', esya), bitis),
            'bedel': b.get('bedel', False), 'bedelEsya': b.get('bedelEsya', ''), 'bedelSimge': S(b['bedelSimge']) if b.get('bedelSimge') else BOS,
            'bekler': b.get('bekler', False), 'hareket': b.get('hareket', ''),
        }

    def kaza(self, kimlik, yazi, nereye='', kirilan='', iz='', efekt=0, tasi='', alip='', once='', tetik='', yaklasma=0.55):
        self.j['kazalar'].append({
            'kimlik': kimlik, 'yazi': self.T('kaza.' + kimlik, yazi), 'kirilan': kirilan, 'nereye': nereye,
            'yaklasma': yaklasma, 'efekt': efekt, 'tasi': tasi, 'alip': alip, 'once': once, 'basina': False,
            'tetik': tetik, 'tirmanYeri': V3(), 'iz': iz})
        return self

    def yaz(self):
        yol = os.path.join(CIKTI, self.ad + '.json')
        with open(yol, 'w', encoding='utf-8', newline='\n') as f:
            json.dump({'MonoBehaviour': self.j}, f, ensure_ascii=False, indent=4)
        return yol


# kısa yazımlar: geçiş demetleri
def G(olay, esya, yer, sonuc, ad='', **b): return (olay, esya, yer, sonuc, ad, b)
def GIZLI(esya, bitis, yer='cocuk', alir=True): return G('Konuldu', esya, yer, 'Basari', gizli=True, alir=alir, bitis=bitis)

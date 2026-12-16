# olc.py çıktılarını karşılaştırır: üçgen, KB, nesne/mesh adları, sınır kutusu farkı (mm). python -I karsilastir.py once.json sonra.json
import json, sys
a = json.load(open(sys.argv[1], encoding='utf-8')); b = json.load(open(sys.argv[2], encoding='utf-8'))
for k in sorted(b):
    if k not in a: continue
    x, y = a[k], b[k]
    ad = [(p['ad'], p.get('mesh'), p['tur'], p['ebeveyn']) for p in x['parca']] == [(p['ad'], p.get('mesh'), p['tur'], p['ebeveyn']) for p in y['parca']]
    d = [round((y[s][i] - x[s][i]) * 1000, 2) for s in ('min', 'max') for i in range(3)]
    print('%-18s %6d -> %5d  %7.1f -> %6.1f KB  adlar %-5s  kutu farki mm min%s max%s' % (k, x['tri'], y['tri'], x['kb'], y['kb'], 'AYNI' if ad else 'FARK', d[:3], d[3:]))
    print('     ', ', '.join('%s %d->%d' % (p['ad'], p.get('tri') or 0, q.get('tri') or 0) for p, q in zip(x['parca'], y['parca'])))

# FBX envanteri ve primitif prefab ön tespiti (2026-12-18, Aşama 0)

## FBX sayıları (klasör ↔ Ana Rehber)
- mobilya_yenileme 13 · oda_yapilari 18 · kaza_izi 25 · dunya2 30 · dunya3 27 · meta_ev 9 · meta_ev_dekor 14 = **136**, rehberle tutuyor (klasördeki fazla dosyalar README, önizleme ve betik).
- Toplam boyut yaklaşık 5,6 MB (kaza_izi 1,31 · dunya3 1,29 · dunya2 0,92 · oda_yapilari 0,66 · meta_ev 0,62 · mobilya_yenileme 0,40 · meta_ev_dekor 0,39). Her klasörde kaynak betik (.py) var; boyut AAB için sorun değil.

## Eski prefab ↔ yeni FBX eşleşmesi (`Oda_Sekilleri…` §7.1)
- 24 eski prefabın hepsinin hedef FBX dosyası mevcut ve eski prefab dosyası da mevcut; eksik eşleşme yok.
- Eşleşmeyen 38 prefab (B1_Davul, B3_*, Sv8*, Yn*, Tablo, Raf, Lamba, Yastik…) tabloda yok; Aşama 2'de tek tek karar verilir: yeni FBX'i olan varsa değiştirilir, yoksa olduğu gibi kalır (primitifse Blender'a işlenecekler listesine alınır).
- Ön tespit: Kanepe, Koltuk, Yatak, Masa, Sandalye, Dolap prefabları zaten `Modeller/Mobilya/*.fbx` tabanlı olabilir (2 mesh). "Aynıları yeniden yapılmışsa değiştirilir" kararı gereği Aşama 2'de görsel karşılaştırma yapılır (ss), iyileşme yoksa dokunulmaz.
- Çok mesh'li (11–34 parça) olanlar (Televizyon, KrdPortmanto, KrdKonsol, Mtf*, Lavabo, AynaDolabi, Kitaplik, Gardirop, CekmeceliDolap, Klozet, Kuvet, BahceBanki, BahceKumHavuzu, KrdAyakkabilik, KediKulesi) küp birleşimi olan asıl adaylar.

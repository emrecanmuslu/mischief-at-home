#!/bin/sh
# Sadeleştirilen 9 eşyayı esya_modelle.py ile çalışma klasörüne üretir, ölçer, öncesiyle karşılaştırır.
# Kullanım: sh uret_olc.sh <calisma_klasoru>   (calisma_klasoru/once/*.fbx ve olc_once.json hazır olmalı)
W="$1"; B="/c/Program Files/Blender Foundation/Blender 5.3/blender.exe"; T="$(cd "$(dirname "$0")/.." && pwd -W)"
L="Agac Ayi Yumak BuyukSaksi SekerSepeti Akvaryum Kek HortumMakara IslakMendil"
"$B" -b --factory-startup -P "$T/esya_modelle.py" -- "$W/sonra" $L 2>&1 | grep -i "error\|Trace\|\[model\]"
"$B" -b --factory-startup -P "$T/sadelestir/olc.py" -- "$W/olc_sonra.json" $(for n in $L; do echo "$W/sonra/$n.fbx"; done) 2>&1 | grep -i "olc\|error"
python -I "$T/sadelestir/karsilastir.py" "$W/olc_once.json" "$W/olc_sonra.json"

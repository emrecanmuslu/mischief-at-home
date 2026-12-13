using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>Sabit arayüz yazısını seçili dile çevirir (anahtar + Türkçe); dil değişince kendini yeniler.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public class DilYazi : MonoBehaviour
    {
        public string anahtar;
        [TextArea] public string turkce;
        TMP_Text yazi;

        void Awake() { yazi = GetComponent<TMP_Text>(); Dil.Degisti += Yaz; Yaz(); }
        void OnDestroy() => Dil.Degisti -= Yaz;
        void Yaz() { if (yazi != null) yazi.text = Dil.T(anahtar, turkce); }
    }
}

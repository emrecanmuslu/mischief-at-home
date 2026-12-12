using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>Sabit arayüz yazısını açılışta seçili dile çevirir (anahtar + Türkçe).</summary>
    [RequireComponent(typeof(TMP_Text))]
    public class DilYazi : MonoBehaviour
    {
        public string anahtar;
        [TextArea] public string turkce;

        void Start() { GetComponent<TMP_Text>().text = Dil.T(anahtar, turkce); }
    }
}

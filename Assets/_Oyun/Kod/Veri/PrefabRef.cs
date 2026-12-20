using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Yaramaz
{
    /// <summary>
    /// Bölüm verisindeki prefab bağlantısı (Revize 4, kullanıcı kararı 2026-12-20): doğrudan GameObject yerine Addressables adresi
    /// (GUID). Böylece Resources/BolumListesi açılışta 120 bölümün odalarını ve eşyalarını belleğe çekmez; bölüm açılırken yalnız
    /// kendi odası ve eşyaları yüklenir (BolumVarliklari), bölüm değişince bırakılır.
    /// Editörde GameObject'ten örtük dönüşür: kurucu kodu (SahneKurucu) eskisi gibi `prefab = Prefab("…")` yazabilir.
    /// </summary>
    [Serializable]
    public class PrefabRef : AssetReferenceGameObject
    {
        public PrefabRef() : base("") { }
        public PrefabRef(string guid) : base(guid) { }

        /// Bağlantı dolu mu (boş GUID = prefab yok).
        public bool Var => !string.IsNullOrEmpty(AssetGUID);
        public static bool Bos(PrefabRef r) => ReferenceEquals(r, null) || !r.Var;

        /// Boş bağlantı null sayılır (eski kurucu kodundaki `y.prefab == null` denetimleri doğru kalsın); dolu bağlantılar GUID ile karşılaştırılır.
        public static bool operator ==(PrefabRef a, PrefabRef b) => Bos(a) ? Bos(b) : !Bos(b) && a.AssetGUID == b.AssetGUID;
        public static bool operator !=(PrefabRef a, PrefabRef b) => !(a == b);
        public override bool Equals(object o) => o is PrefabRef r ? this == r : ReferenceEquals(o, null) && !Var;
        public override int GetHashCode() => Var ? AssetGUID.GetHashCode() : 0;

#if UNITY_EDITOR
        public static implicit operator PrefabRef(GameObject g)
        {
            if (g == null) return new PrefabRef();
            return new PrefabRef(UnityEditor.AssetDatabase.AssetPathToGUID(UnityEditor.AssetDatabase.GetAssetPath(g)));
        }

        /// Editör kurucuları için (SahneKurucu, SeviyeDenetimi): bağlı prefabın kendisi gibi kullanılabilsin.
        public static implicit operator GameObject(PrefabRef r) => Bos(r) ? null : r.Kaynak;
        public string name => Kaynak != null ? Kaynak.name : "";

        /// Editörde bağlı prefab (yoksa null). Oyun kodunda kullanılmaz: oyunda BolumVarliklari.Prefab.
        public GameObject Kaynak => Var ? UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(UnityEditor.AssetDatabase.GUIDToAssetPath(AssetGUID)) : null;
#endif
    }
}

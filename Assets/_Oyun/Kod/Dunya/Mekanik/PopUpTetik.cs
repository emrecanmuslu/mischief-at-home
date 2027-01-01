using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>Pop-up / mekanik sonucu dünyada görünen nesne (ör. kesilen kurdele: balonlar sepeti uçurur).</summary>
    public interface IMekanikSonucu { void MekanikBitti(string olay); }

    /// <summary>
    /// Dokununca keçe yakın-plan penceresini açan dünya nesnesi (makas, koli bandı, çamaşır makinesi paneli, sebil, termos).
    /// Ön koşul (isteğe bağlı): son olayı "onKosulYer" olan "onKosulEsya" (ör. bardak → muslukYuvasi, makineKapagi → kapali);
    /// sağlanmadıysa nesne sallanır, "Dokunuldu kimlik kosulsuz" yayınlanır. Başarıda "Dokunuldu olayEsya olayYer", taşınca
    /// "Dokunuldu olayEsya tasti" yayınlanır; sonuç nesnesine (etkiKimlik, IMekanikSonucu) haber verilir. Bir kez başarılır.
    /// </summary>
    public class PopUpTetik : MonoBehaviour, IDokunulur, ITestCozum, IBaslangicDurumu, IVarisTepkisi
    {
        public PopUpModu mod;
        [Tooltip("Yayınlanacak olayın eşyası (boş: bu nesnenin kimliği)")]
        public string olayEsya;
        public string olayYer = "tamam";
        public string onKosulEsya, onKosulYer;
        [Tooltip("İkinci ön koşul (gece denetimi 2, 2026-12-28): ör. limonata sebili musluğundaki kurdele kesilmeden (kurdele → kesildi) dolum açılmaz")]
        public string onKosul2Esya, onKosul2Yer;
        [Tooltip("Başarıda haber verilen nesnenin kimliği (IMekanikSonucu)")]
        public string etkiKimlik;
        public float hedefAci = 135f;
        public Vector2 bant = new(0.75f, 0.9f);
        public Color sivi = new(0.98f, 0.62f, 0.22f);
        [Header("Dünya 2/3 pencereleri (2026-12-19)")]
        [Tooltip("Kablo: parlayan (fişi çekilecek) cihaz 0..2; renkler/simgeler virgüllü; tohum: düğüm/labirent düzeni")]
        public int dogru; public string renkler = "kirmizi,mavi,sari", simgeler = "muzik,tv,balik"; public int tohum = 1;
        [Tooltip("Fermuar: sessiz (gece, hızlı çekiş gürültü), aç (yoksa kapat), sıkışık. Vida: yon -1 sök, +1 sık")]
        public bool sessiz, fermuarAc, sikisik; public int yon = -1;
        [Tooltip("Buhar: altındaki ipucu (gulen, pati, kadran) ve açısı; tamBonus: %98 silinirse 'buharTamSilindi'")]
        public string ipucu = "gulen"; public float ipucuAci = 135f; public bool tamBonus;
        [Tooltip("Tahta: hedefler (virgüllü) ve eski okun gösterdiği hedef sırası")]
        public string hedefler = "sandik,pencere,dolap"; public int okEski;
        [Tooltip("Frekans: hedef, gizli kanal, tuzak (0..1; -1 yok)")]
        public float frekans = 0.78f, gizliFrekans = -1f, tuzakFrekans = -1f;
        [Tooltip("Denge: yeşilde tutma süresi, salınım çarpanı; labirentte tuzak bilye")]
        public float kuleSure = 3.5f, salinim = 1f; public bool bilye;
        [Tooltip("Denge görünümü (2026-12-28): \"\" fincan kulesi, pasta, recel, dondurma")]
        public string kuleGorunum = "";
        [Tooltip("Başarıda içinden çıkan eşya (başta gizli; ör. kumbaradaki anahtar, plaj çantasındaki saç kurutma; Dünya 3)")]
        public string cikar;
        [Tooltip("Kadran (2026-12-22, D2-5): gizliHedef işaretsiz hedef (yanlış ayarda 'tasti'); kadranGorunum boş = çamaşır makinesi, 'radyo'")]
        public bool gizliHedef; public string kadranGorunum = "";
        [Tooltip("Bant (D2-10): hedef görseli (kavanoz, hortum, kutu, robot); boş = eski davranış")]
        public string bantHedef = "";
        [Tooltip("Ön koşul (D2-16): bu nesne 'yakin' kimlikli eşyaya yakinMesafe'den (m) yakın değilse pencere açılmaz")]
        public string yakin = ""; public float yakinMesafe = 0.45f;
        [Tooltip("Kes (yeniden, 2026-12-28): kesilecek nesnenin kimliği (durumda \"hedef=\"). Doluysa makas o nesneye sürüklenir; yaklaşınca\n" +
            "hedef parlar, yeşil kesme simgesi çıkar, bırakınca pencere açılır; başka yere bırakılırsa makas yerine döner. Dokunmak pencere açmaz.")]
        public string kesHedef = "";
        [Tooltip("Pompa çeşidi (2026-12-28, ortak sistem): \"\" ya da \"el\" el pompası, \"bisiklet\" ayaklı bisiklet pompası (T sap, hortum, basınç saati). Durumda \"tur=\"")]
        public string pompaTur = "";
        [Tooltip("Kes penceresinin çizimi: fiyonk (saksı kurdelesi), balon (balonlu sepet kurdelesi), camasir (çamaşır ipi), sebil (musluk kurdelesi); boş = eski genel şerit")]
        public string cizim = "";
        [Tooltip("Çeşitlendirme 81–100 (2026-12-28): başarısızlıkta yayınlanacak olay (boş: olayEsya + hata adı). Ör. S94 sulama kabı taşarsa\n" +
            "\"kale sulandi\" (kale çorba olur). Durumda \"hataEsya=\", \"hataYer=\"")]
        public string hataEsya = "", hataYer = "";
        [Tooltip("Sifre/olta: şifre (durumda \"kod=\")")] public string kod = "";
        [Tooltip("Alet şartı (2026-12-29, kullanıcı bulgusu S70: robotun vidası tornavidasız sıkılıyordu): doluysa bu pencere yalnız o\n" +
            "kimlikli alet (tornavida, bant, makas) bu nesneye sürüklenince açılır; dokununca alete yönlendiren balon çıkar. Durumda \"alet=\"")]
        public string alet = "";
        [Tooltip("Vida penceresinin çizimi ve başlığı: priz (priz kutusu kapağı), robot (pil kapağı); boş: olayEsya'dan (prizKapak/robotKapak). Durumda \"vida=\"")]
        public string vidaYeri = "";
        /// Sızıntı (D2-15, A3b): "sizinti=x,y,z" — bantlanacak delik dünyada görünür: bu noktadan su sızar; bantlanınca (olayEsya
        /// olayYer olayı) sızıntı durur, deliğin üstünde bant parçası kalır.
        Vector3? sizinti;
        bool bitti; PopUpAyar ayar; SurukleEsya cikan;
        // sürükle-kes (2026-12-28)
        SurukleEsya makas; Vector3 evKonum; bool yakinda, isaretAcik;
        // sürükle-bırak kalıbı (2026-12-29) makastan tornavida (Vida) ve koli bandına (Bant) da genellendi: "hedef=" doluysa alet
        // hedefe sürüklenir; hedefte bu aleti bekleyen bir pencere varsa (alet=) o açılır, yoksa aletin kendi penceresi.
        bool SurukleKes => !string.IsNullOrEmpty(kesHedef) && (mod == PopUpModu.Kes || mod == PopUpModu.Vida || mod == PopUpModu.Bant);
        string AletAdi => mod == PopUpModu.Vida ? "tornavida" : mod == PopUpModu.Bant ? "bant" : "makas";
        PopUpTetik aletTetik; // bu pencereyi açan alet (sonuçta aleti yerine döndürmek için)
        Etkilesimli KesHedefi => Etkilesimli.Bul(kesHedef);
        /// Pencere başarıyla bitti (bir daha açılmaz).
        public bool Bitti => bitti;
        readonly Dictionary<string, string> son = new();

        string Kimlik => GetComponentInParent<Etkilesimli>() is Etkilesimli e ? e.kimlik : name;

        void Start()
        {
            if (sizinti.HasValue && !string.IsNullOrEmpty(olayEsya))
            {
                var r = GetComponentInChildren<Renderer>();
                SizintiSuyu.Kur(transform.parent, sizinti.Value, olayEsya, string.IsNullOrEmpty(olayYer) ? "bantlandi" : olayYer, r != null ? r.sharedMaterial : null);
            }
            // kara tahta: penceredeki tebeşir çizimi (hedefler + ok) tahtanın yüzünde de görünür, sonuç sahneye yansır (S59, 2026-12-28)
            if (mod == PopUpModu.TahtaCiz && GetComponent<TahtaCizimi>() == null) gameObject.AddComponent<TahtaCizimi>();
            if (!bitti && !string.IsNullOrEmpty(cikar) && Etkilesimli.Bul(cikar) is SurukleEsya c) { cikan = c; c.Sakla(null); c.gameObject.SetActive(false); }
            // alet şartlı pencere: aletin değeceği nokta bu nesnenin yeri (robotun pil kapağı vidası), yalnız robotun sırtı parlar
            if (!string.IsNullOrEmpty(alet) && GetComponent<AletNoktasi>() == null && GetComponent<Etkilesimli>() == null)
                gameObject.AddComponent<AletNoktasi>().parcaAdi = VidaYeri == "robot" ? "Govde" : "";
            if (SurukleKes)
            {
                makas = GetComponent<SurukleEsya>(); evKonum = transform.position;
                // fiyonk çizimli hedefte kesilecek görünür parça yoksa (Seviye 53 saksısı) hedefe hediye fiyonku bağlanır
                var h = KesHedefi;
                if (cizim == "fiyonk" && h != null && h.GetComponentInChildren<IKesimHedefi>() == null) h.gameObject.AddComponent<KesikFiyonk>();
            }
        }

        void OnEnable() { Olaylar.Oldu += Duy; SurukleEsya.Birakildi += Birakildi; }
        void OnDisable() { Olaylar.Oldu -= Duy; SurukleEsya.Birakildi -= Birakildi; if (isaretAcik) { KesimIsareti.Kapat(); isaretAcik = false; } }

        // ---------------- sürükle-kes (Kes yeniden, 2026-12-28) ----------------
        // Kullanıcı bulgusu: makasa dokununca hep aynı genel şerit açılıyor, oyuncu neyi kestiğini anlamıyordu. Artık makas kesilecek
        // nesneye sürüklenir: tutulunca hedef hafifçe parlar, yaklaşınca güçlü parlar + yeşil kesme simgesi + tık; bırakınca o nesneye
        // özel pencere açılır. Başka yere bırakılan makas kavisle yerine döner (sürükle-bırak dili). Update yalnız makas tutulurken iş yapar.
        void Update()
        {
            if (!SurukleKes || makas == null) return;
            bool tut = makas.Tutuluyor && !bitti && !KecePopUp.Acik && (BolumYoneticisi.Etkin == null || BolumYoneticisi.Etkin.Aktif);
            if (!tut) { if (isaretAcik) { KesimIsareti.Kapat(); isaretAcik = false; yakinda = false; } return; }
            var h = KesHedefi; if (h == null) return;
            bool y = HedefeYakin(h);
            if (y && !yakinda) { Ses.Cal(Ses.Tur.Tik, 0.7f, 1.35f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f); }
            yakinda = y; isaretAcik = true;
            KesimIsareti.Guncelle(h, y, AletAdi);
        }

        /// Makas kesim noktasına yakın mı: dünyada 0,38 m ya da ekranda ekran boyunun %7,5'i (parmak kesim noktasının üstünde).
        bool HedefeYakin(Etkilesimli h)
        {
            var p = makas.TutmaNoktasi; var c = KesimIsareti.Nokta(h);
            if ((p - c).sqrMagnitude < 0.38f * 0.38f) return true;
            var kam = Mekanik.Kamera; if (kam == null) return false;
            var a = kam.WorldToScreenPoint(p); var b = kam.WorldToScreenPoint(c);
            if (a.z <= 0f || b.z <= 0f) return false;
            return ((Vector2)a - (Vector2)b).magnitude < Screen.height * 0.075f;
        }

        void Birakildi(SurukleEsya e)
        {
            if (e == null || e != makas || !SurukleKes || bitti) return;
            var h = KesHedefi;
            bool y = h != null && HedefeYakin(h);
            if (isaretAcik) { KesimIsareti.Kapat(); isaretAcik = false; yakinda = false; }
            if (y)
            {
                Titresim.Cal(Titresim.Tur.Hafif, 0.6f);
                var ht = HedefTetik();
                if (ht == null) PencereAc(true);
                else if (!ht.Bitti) ht.AletleAc(this);
                else { Ses.Cal3B(Ses.Tur.Ret, transform.position, 0.5f); } // o vida zaten çevrildi
                if (!KecePopUp.Acik) YerineDon();
            }
            else YerineDon();
        }

        /// Hedefte bu aleti bekleyen pencere (alet= bu aletin kimliği; ör. robotun pil kapağı vidası tornavidayı bekler).
        PopUpTetik HedefTetik()
        {
            var h = KesHedefi; if (h == null) return null;
            string ben = Kimlik;
            foreach (var t in h.GetComponentsInChildren<PopUpTetik>())
                if (t != this && !string.IsNullOrEmpty(t.alet) && t.alet == ben) return t;
            return null;
        }

        /// Alet bu nesneye bırakıldı: pencere açılır (alet şartı sağlandı). Vazgeçilirse alet yerine döner.
        public void AletleAc(PopUpTetik a) { aletTetik = a; PencereAc(true); }

        /// Makas hedefin yanına bırakılmadı (ya da pencere kapatıldı): kısa bekleyip kavisle başladığı yere hoplar.
        void YerineDon()
        {
            if (makas == null) return;
            Tween.Delay(this, 0.35f, t =>
            {
                var m = t.makas;
                if (m == null || m.Tutuluyor || t.bitti || KecePopUp.Acik || !m.gameObject.activeInHierarchy) return;
                if (m.Bulundugu != null && m.Bulundugu.kimlik == "cocuk") return; // çocuğa verildiyse elinden alınmaz
                if ((m.transform.position - t.evKonum).sqrMagnitude < 0.05f * 0.05f) return;
                m.Hopla(t.evKonum + Vector3.up * 0.02f, 0.55f);
            });
        }

        string YonergeMetni => mod switch
        {
            PopUpModu.Vida => VidaYeri == "robot" || (HedefTetik() is PopUpTetik vt && vt.VidaYeri == "robot") ? Dil.T("vida.surukleRobot", "Tornavidayı robotun sırtındaki vidaya sürükle!")
                : VidaYeri == "priz" ? Dil.T("vida.suruklePriz", "Tornavidayı priz kutusunun vidasına sürükle!") : Dil.T("vida.surukle", "Tornavidayı vidaya sürükle!"),
            PopUpModu.Bant => bantHedef switch
            {
                "kavanoz" => Dil.T("bant.surukleKavanoz", "Koli bandını kavanoza sürükle!"),
                "hortum" => Dil.T("bant.surukleHortum", "Koli bandını hortumdaki deliğe sürükle!"),
                "robot" => Dil.T("bant.surukleRobot", "Koli bandını robota sürükle!"),
                "kutu" => Dil.T("bant.surukleKutu", "Koli bandını kutuya sürükle!"),
                _ => Dil.T("bant.surukle", "Koli bandını bantlanacak yere sürükle!"),
            },
            _ => cizim == "camasir" ? Dil.T("kes.surukleIp", "Makası çamaşır ipine sürükle!") : Dil.T("kes.surukle", "Makası kurdeleye sürükle!"),
        };

        /// Vida penceresinin yeri: elle verilmediyse olay eşyasından.
        string VidaYeri => !string.IsNullOrEmpty(vidaYeri) ? vidaYeri : olayEsya == "robotKapak" ? "robot" : olayEsya == "prizKapak" ? "priz" : "";

        /// Alet şartlı nesneye elle dokunuldu: kıpırdar, alet iki kez parlar, "aleti buraya sürükle" balonu.
        void AleteYonlendir()
        {
            Tween.ShakeLocalRotation(transform, new Vector3(0, 0, 7f), 0.3f, 10);
            Ses.Cal3B(Ses.Tur.Ret, transform.position, 0.5f, 1.1f);
            string metin = alet switch
            {
                "tornavida" => Dil.T("vida.aletLazim", "Bunun için tornavida lazım: tornavidayı vidaya sürükle!"),
                "koliBandi" => Dil.T("bant.aletLazim", "Bunun için koli bandı lazım: bandı buraya sürükle!"),
                _ => Dil.T("kes.aletLazim", "Bunun için makas lazım: makası buraya sürükle!"),
            };
            KesimIsareti.Yonerge(Etkilesimli.Bul(alet), transform.position, metin);
        }
        void Duy(Olay o) { if (!string.IsNullOrEmpty(o.esya)) son[o.esya] = o.tur == OlayTuru.Alindi ? null : o.yer; }

        public void Dokun()
        {
            if (bitti || KecePopUp.Acik) return;
            if (BolumYoneticisi.Etkin != null && !BolumYoneticisi.Etkin.Aktif) return;
            if (!string.IsNullOrEmpty(alet)) { AleteYonlendir(); return; }
            if (SurukleKes)
            {
                // sürüklemeden dokunuş: makas kıpırdar, kesilecek yer iki kez parlar, "makası … sürükle" balonu
                Tween.ShakeLocalRotation(transform, new Vector3(0, 0, 9f), 0.35f, 10);
                Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.6f, 1.2f);
                KesimIsareti.Yonerge(KesHedefi, transform.position, YonergeMetni);
                return;
            }
            PencereAc();
        }

        /// surukle: alet hedefe sürüklenip bırakıldı (yakınlık zaten sağlandı; "yakin" şartına ayrıca bakılmaz).
        void PencereAc(bool surukle = false)
        {
            if (bitti || KecePopUp.Acik) return;
            if (BolumYoneticisi.Etkin != null && !BolumYoneticisi.Etkin.Aktif) return;
            if ((!string.IsNullOrEmpty(onKosulEsya) && !(son.TryGetValue(onKosulEsya, out var y) && y == onKosulYer))
                || (!string.IsNullOrEmpty(onKosul2Esya) && !(son.TryGetValue(onKosul2Esya, out var y2) && y2 == onKosul2Yer)))
            {
                Tween.ShakeLocalRotation(transform, new Vector3(0, 0, 7f), 0.3f, 10);
                Ses.Cal3B(Ses.Tur.Ret, transform.position, 0.6f);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, Kimlik, "kosulsuz");
                return;
            }
            if (!surukle && !YakinMi(out var uzakHedef))
            {
                // hedef eşyadan uzak (ör. koli bandı kavanozun yanına götürülmedi): aynı "koşulsuz" tepkisi + hedef kısa parlar
                Tween.ShakeLocalRotation(transform, new Vector3(0, 0, 7f), 0.3f, 10);
                Ses.Cal3B(Ses.Tur.Ret, transform.position, 0.6f);
                if (uzakHedef != null) { uzakHedef.Vurgu(true); Tween.Delay(uzakHedef, 1.2f, h => h.Vurgu(false)); }
                Olaylar.Yayinla(OlayTuru.Dokunuldu, Kimlik, "kosulsuz");
                return;
            }
            ayar = AyarYap();
            if (mod >= PopUpModu.Pompa) KecePopUp.Ac(mod, ayar, Sonuc);
            else KecePopUp.Ac(mod, Sonuc, hedefAci, bant, sivi, ayar);
        }

        /// "yakin" ön koşulu: bu nesne hedef eşyaya yakinMesafe'den yakın mı (hedefin katı çarpıştırıcılarının en yakın noktasına;
        /// çarpıştırıcı yoksa merkezine). Hedef bulunamazsa koşul sağlanmış sayılır (bölüm verisi hatası pencereyi kilitlemesin).
        bool YakinMi(out Etkilesimli hedef)
        {
            hedef = null;
            if (string.IsNullOrEmpty(yakin)) return true;
            hedef = Etkilesimli.Bul(yakin); if (hedef == null || !hedef.gameObject.activeInHierarchy) { hedef = null; return true; }
            var p = transform.position; float en = (hedef.transform.position - p).magnitude;
            foreach (var c in hedef.GetComponentsInChildren<Collider>())
            {
                if (!c.enabled || c.isTrigger || (c is MeshCollider mc && !mc.convex)) continue;
                en = Mathf.Min(en, (c.ClosestPoint(p) - p).magnitude);
            }
            return en <= Mathf.Max(0.05f, yakinMesafe);
        }

        PopUpAyar AyarYap()
        {
            var a = new PopUpAyar
            {
                bant = mod == PopUpModu.Pompa && bant == new Vector2(0.75f, 0.9f) ? new Vector2(0.72f, 0.90f) : bant,
                dogru = dogru, renkler = Liste(renkler), simgeler = Liste(simgeler), tohum = tohum, sessiz = sessiz, ac = fermuarAc, sikisik = sikisik, yon = yon,
                ipucu = ipucu, ipucuAci = ipucuAci, tamBonus = tamBonus, hedefler = Liste(hedefler), okEski = okEski,
                hedef = frekans, gizli = gizliFrekans, tuzak = tuzakFrekans, kuleSure = kuleSure, salinim = salinim, bilye = bilye, kule = kuleGorunum,
                gizliHedef = gizliHedef, kadran = kadranGorunum, bantHedef = bantHedef, hedefKimlik = string.IsNullOrEmpty(olayEsya) ? Kimlik : olayEsya,
                kesCizim = mod == PopUpModu.Kes ? cizim : "",
                pompaTur = mod == PopUpModu.Pompa ? pompaTur : "",
                tur = pompaTur, // yerleşim durumundaki "tur=" her pencerenin çeşidini seçer (2026-12-28)
                kurma = mod == PopUpModu.Kurma && !string.IsNullOrEmpty(pompaTur) ? pompaTur : "kutu",
                kod = kod,
                vidaYeri = mod == PopUpModu.Vida ? VidaYeri : "",
            };
            if (mod == PopUpModu.Dolum && TryGetComponent<SebilIcecek>(out var si)) a.dolumBaslik = si.DolumBaslik;
            var konum = transform.position;
            a.gurultu = m => { var gb = FindFirstObjectByType<GurultuBari>(); if (gb != null) gb.Ekle(m, konum); };
            return a;
        }

        static string[] Liste(string s) => string.IsNullOrEmpty(s) ? new string[0] : s.Split(',');

        /// Yeni pencerelerin varsayılan olay adları (bölüm verisi olayYer'i "tamam" bıraktıysa).
        string BasariOlayi(string ek)
        {
            bool varsayilan = string.IsNullOrEmpty(olayYer) || olayYer == "tamam";
            switch (mod)
            {
                case PopUpModu.BuharSil: if (ek == "tam") return "buharTamSilindi"; break;
                case PopUpModu.TahtaCiz: return string.IsNullOrEmpty(ek) ? (varsayilan ? "okDegisti" : olayYer) : "ok" + char.ToUpperInvariant(ek[0]) + ek.Substring(1);
                case PopUpModu.Frekans: if (ek == "gizli") return "gizliFrekans"; break;
            }
            if (!varsayilan) return olayYer;
            return mod switch
            {
                PopUpModu.Pompa => "sisirildi",
                PopUpModu.Fermuar => fermuarAc ? "fermuarAcik" : "fermuarKapali",
                PopUpModu.Vida => yon < 0 ? "vidaAcildi" : "vidaSikildi",
                PopUpModu.Kablo => "kabloCekildi",
                PopUpModu.BuharSil => "buharSilindi",
                PopUpModu.Frekans => "frekansTuttu",
                PopUpModu.DengeKule => "dengelendi",
                PopUpModu.DengeLabirent => "labirentBitti",
                PopUpModu.Oklava => "toplandi",
                PopUpModu.Sulama => "doldu",
                _ => olayYer,
            };
        }

        /// İçindeki eşya (cikar) kabın üstünde havaya süzülür, oyuncu tutar (DokunEsya içindekiler gibi).
        void Cikar()
        {
            var c = cikan != null ? cikan : Etkilesimli.Bul(cikar) as SurukleEsya;
            if (string.IsNullOrEmpty(cikar) || c == null || c.gameObject.activeSelf) return;
            var p = transform.position;
            c.gameObject.SetActive(true); c.transform.position = p + Vector3.up * 0.1f;
            c.Havada(p + Vector3.up * 0.45f, 0.5f);
            Ses.Cal3B(Ses.Tur.Isilti, p, 0.7f, 1.1f, 10f);
        }

        /// Pencerenin dünyadaki izi (çeşitlendirme 81–100): oklava hamur kırıntılarını kendine toplar (S95); sulama kabı kovaya
        /// su dökmüş görünür (sıçrama, şırıltı).
        void MekanikEtkisi()
        {
            if (mod == PopUpModu.Oklava)
            {
                var hedef = transform.position + Vector3.up * 0.05f; int i = 0;
                foreach (var k in new List<Kirinti>(Kirinti.Hepsi)) if (!k.Temiz) k.Topla(hedef, 0.08f * i++);
                Ses.Cal3B(Ses.Tur.IslakPat, hedef, 0.7f, 0.9f, 8f);
            }
            else if (mod == PopUpModu.Kadran && kadranGorunum == "firin")
            {
                // fırın kapandı: içindeki kızıl ışık söner
                foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name == "FirinIsik") { t.gameObject.SetActive(false); break; }
                Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.8f, 0.7f, 8f);
            }
            else if (mod == PopUpModu.Sulama && Etkilesimli.Bul(string.IsNullOrEmpty(yakin) ? olayEsya : yakin) is Etkilesimli k)
            {
                var p = k.transform.position + Vector3.up * 0.25f;
                Parcacik.Sac(p, new Color(0.62f, 0.84f, 0.98f), 10, 0.4f);
                Dunya23Ses.Cal3B("su_dolum", Ses.Tur.Sur, p, 0.8f, 1.1f, 10f);
            }
        }

        bool devrildi;

        /// Kaza varışı (Kaza.tetik; 2027-01-01 denetimi, 87–120): kule / kumbara / fanus kazası yazıda anlatıldığı gibi dünyada da olur.
        public void CocukVardi() => Devril();

        /// Kule tutmadı ya da çocuk çarptı (S85 bulgusu, 2027-01-01: fincanlar masada sapasağlam kalıyordu). Modele göre:
        /// fincan kulesi: fincanlar ve tabaklar ayrı ayrı savrulup kırılır; reçel kavanozları / kumbara: tek parça düşüp cam ya da
        /// porselen kırığına döner (reçel / bozuk para renkleri); pasta ve dondurma: düşüp yere yapışır, ezilir (şapırtı, kırık yok);
        /// cam fanus: sallanır, su dökülür, balık dışarı sıçrayıp masada çırpınır. Tepsi yerinde kalır. Bir kez olur.
        void Devril()
        {
            if (devrildi) return;
            var model = transform.Find("Model"); if (model == null) return;
            bool Var(string ad) => model.Find(ad) != null;
            // yalnız bilinen modeller (başka bir mekaniğe tetik verilirse radyo vb. kırılmasın)
            if (!(Var("Balik") || Var("FincanMercan") || Var("Krema") || Var("TopVanilya") || Var("ReceKirmizi") || (Var("Burun") && Var("Govde")))) return;
            devrildi = true;
            if (Var("Balik")) { FanusDevril(model); return; }
            float aci = KameraYonu() - (Var("FincanMercan") ? 65f : 0f); // fincan kulesi: üç parça kameraya doğru yelpaze
            if (Var("FincanMercan"))
            {
                int i = 0;
                foreach (var r in model.GetComponentsInChildren<MeshRenderer>())
                {
                    if (r.name.Contains("Tepsi")) continue;
                    var renk = r.name.Contains("Mercan") ? new Color(0.92f, 0.50f, 0.42f) : r.name.Contains("Turkuaz") ? new Color(0.36f, 0.72f, 0.72f) : new Color(0.96f, 0.94f, 0.88f);
                    Savur(new[] { r.transform }, aci + i * 65f, i * 0.09f, 0.18f + 0.06f * i, false, new[] { renk });
                    i++;
                }
            }
            else
            {
                var parcalar = new List<Transform>();
                foreach (Transform c in model) if (!c.name.Contains("Tepsi")) parcalar.Add(c);
                if (Var("Krema") || Var("TopVanilya"))
                {
                    var al = model.Find("Alev"); if (al != null) { al.gameObject.SetActive(false); parcalar.Remove(al); }
                    var renk = Var("Krema") ? new[] { new Color(0.98f, 0.95f, 0.90f), new Color(0.93f, 0.45f, 0.50f) }
                                            : new[] { new Color(0.98f, 0.94f, 0.82f), new Color(0.93f, 0.55f, 0.62f), new Color(0.52f, 0.34f, 0.24f) };
                    Savur(parcalar.ToArray(), aci, 0f, 0.15f, true, renk);
                }
                else if (Var("ReceKirmizi"))
                    Savur(parcalar.ToArray(), aci, 0f, 0.2f, false, new[] { new Color(0.86f, 0.93f, 0.95f), new Color(0.78f, 0.16f, 0.20f), new Color(0.50f, 0.20f, 0.45f), new Color(0.95f, 0.55f, 0.15f) });
                else // kumbara: pembe porselen, bozuk paralar
                    Savur(parcalar.ToArray(), aci, 0f, 0.2f, false, new[] { new Color(0.93f, 0.62f, 0.66f), new Color(0.97f, 0.80f, 0.35f) });
            }
            Ses.Cal3B(Ses.Tur.CarpmaSeramik, transform.position, 0.8f, 1.2f, 14f);
        }

        /// Oyuncunun göreceği yön (kameraya doğru, ±40° rastgele): düşen parça masanın arkasına saklanmasın.
        static float KameraYonu()
        {
            var k = Camera.main; if (k == null) return Random.Range(0f, 360f);
            var y = -k.transform.forward; y.y = 0f;
            return (y.sqrMagnitude > 1e-4f ? Mathf.Atan2(y.x, y.z) * Mathf.Rad2Deg : 0f) + Random.Range(-40f, 40f);
        }

        /// Parçaları tek gövde olarak masadan savurur; çarpınca kırılır (ezik=false) ya da yere yapışıp ezilir (ezik=true).
        void Savur(Transform[] parcalar, float yonAci, float gecik, float yuk, bool ezik, Color[] renkler)
        {
            if (parcalar.Length == 0) return;
            Bounds b = default; bool ilk = true;
            foreach (var p in parcalar) foreach (var r in p.GetComponentsInChildren<Renderer>()) { if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
            if (ilk) return;
            var bas = ezik ? new Vector3(b.center.x, b.min.y, b.center.z) : b.center;
            var pv = new GameObject("Dusen").transform; pv.SetParent(transform.parent, false); pv.position = bas; // bölümle birlikte silinsin
            foreach (var p in parcalar) p.SetParent(pv, true);
            var yon = Quaternion.Euler(0f, yonAci + Random.Range(-20f, 20f), 0f) * Vector3.forward;
            var son = bas + yon * Random.Range(0.6f, 0.85f);
            float zem = DususY(son, bas.y + 0.3f);
            son.y = ezik ? zem : zem + b.extents.y * 0.35f;
            var donus = ezik ? Quaternion.Euler(Random.Range(15f, 30f), Random.Range(0f, 360f), 0f)
                             : Quaternion.Euler(Random.Range(70f, 100f) * (Random.value < 0.5f ? 1f : -1f), Random.Range(0f, 360f), Random.Range(-30f, 30f));
            Tween.Custom(pv, 0f, 1f, 0.55f, (t, v) =>
            {
                t.position = Vector3.Lerp(bas, son, v) + Vector3.up * (Mathf.Sin(v * Mathf.PI) * yuk);
                t.rotation = Quaternion.Slerp(Quaternion.identity, donus, v);
            }, Ease.InQuad, startDelay: gecik).OnComplete(pv, t => { if (ezik) Ezildi(t, zem, renkler); else Kirildi(t, son, renkler); });
        }

        /// Düşen parça yere çarptı: şangırtı, toz ve kırıntı; yerine 4–6 kırık çanak parçası bırakır.
        static void Kirildi(Transform pv, Vector3 nokta, Color[] renkler)
        {
            var zemin = new Vector3(nokta.x, DususY(nokta, nokta.y + 0.2f), nokta.z);
            Ses.Cal3B(Ses.Tur.Kirilma, zemin, 0.9f, Random.Range(0.95f, 1.15f), 18f);
            foreach (var r in renkler) Parcacik.Sac(zemin + Vector3.up * 0.05f, r, 8, 0.55f);
            Titresim.Cal(Titresim.Tur.Sert);
            int n = Random.Range(4, 6) + (renkler.Length > 1 ? 1 : 0);
            for (int k = 0; k < n; k++)
            {
                var p = CocukIzi.Parca(renkler[k % renkler.Length]).transform;
                var ofs = Quaternion.Euler(0f, k * 360f / n + Random.Range(-25f, 25f), 0f) * Vector3.forward * Random.Range(0.05f, 0.18f);
                p.position = zemin + ofs + Vector3.up * 0.008f;
                p.rotation = Quaternion.Euler(Random.Range(-100f, -80f), Random.Range(0f, 360f), 0f);
                p.localScale = Vector3.one * Random.Range(0.9f, 1.3f);
                if (pv.parent != null) p.SetParent(pv.parent, true);
            }
            pv.gameObject.SetActive(false);
        }

        /// Pasta / dondurma yere yapıştı: ıslak şapırtı, krema sıçraması; gövde basılıp yayılır ve öyle kalır.
        static void Ezildi(Transform pv, float zem, Color[] renkler)
        {
            var p = new Vector3(pv.position.x, zem + 0.04f, pv.position.z);
            Ses.Cal3B(Ses.Tur.IslakPat, p, 1f, 0.85f, 16f);
            foreach (var r in renkler) Parcacik.Sac(p, r, 9, 0.6f);
            Titresim.Cal(Titresim.Tur.Orta);
            Tween.Scale(pv, new Vector3(1.3f, 0.42f, 1.3f), 0.14f, Ease.OutQuad);
        }

        /// Cam fanus (S99 "su halıya, balık sıçradı"): fanus sallanır ama kırılmaz; su kenarından halıya dökülür, balık dışarı
        /// sıçrar, masaya düşüp üç kez çırpınır ve orada kalır.
        void FanusDevril(Transform model)
        {
            Tween.ShakeLocalRotation(model, new Vector3(0f, 0f, 16f), 0.9f, 7);
            var su = new Color(0.55f, 0.80f, 0.95f);
            var yon = Quaternion.Euler(0f, KameraYonu(), 0f) * Vector3.forward;
            var agiz = transform.position + Vector3.up * 0.22f;
            var yer = agiz + yon * 0.55f; yer.y = DususY(yer, agiz.y) + 0.02f;
            for (int k = 0; k < 7; k++) Parcacik.Ucur(agiz + Random.insideUnitSphere * 0.04f, yer + Random.insideUnitSphere * 0.12f, su, 0.045f, 0.4f + k * 0.04f, 0.15f);
            Tween.Delay(this, 0.45f, s => { Parcacik.Sac(yer, su, 14, 0.5f); Ses.Cal3B(Ses.Tur.IslakPat, yer, 0.9f, 1f, 14f); });
            Ses.Cal3B(Ses.Tur.Sur, agiz, 0.8f, 1.1f, 12f);
            var balik = model.Find("Balik"); var r = balik != null ? balik.GetComponent<Renderer>() : null;
            if (r == null) return;
            var bas = r.bounds.center;
            var pv = new GameObject("BalikDusen").transform; pv.SetParent(transform.parent, false); pv.position = bas; balik.SetParent(pv, true);
            var yan = Quaternion.Euler(0f, 100f, 0f) * yon;
            var son = bas + yan * 0.28f; son.y = DususY(son, bas.y + 0.2f) + r.bounds.extents.y * 0.5f;
            var sira = Sequence.Create()
                .Chain(Tween.Custom(pv, 0f, 1f, 0.5f, (t, v) => { t.position = Vector3.Lerp(bas, son, v) + Vector3.up * (Mathf.Sin(v * Mathf.PI) * 0.22f); t.rotation = Quaternion.Euler(0f, 0f, v * 90f); }, Ease.Linear))
                .ChainCallback(pv, t => { Ses.Cal3B(Ses.Tur.IslakPat, t.position, 0.6f, 1.5f, 10f); Parcacik.Sac(t.position, su, 5, 0.25f); });
            for (int k = 0; k < 3; k++)
            {
                float y = k % 2 == 0 ? -90f : 90f;
                sira.Chain(Tween.Custom(pv, 0f, 1f, 0.28f, (t, v) => { t.position = son + Vector3.up * (Mathf.Sin(v * Mathf.PI) * 0.05f); t.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-y, y, v)); }, Ease.Linear));
            }
        }

        /// Noktanın altındaki ilk katı yüzeyin yüksekliği (yer ya da masa; çocuk sayılmaz); bulunamazsa 0.
        static float DususY(Vector3 p, float ustY)
        {
            var hits = Physics.RaycastAll(new Vector3(p.x, ustY, p.z), Vector3.down, 4f, ~0, QueryTriggerInteraction.Ignore);
            float en = float.MaxValue, y = 0f;
            foreach (var h in hits) if (h.distance < en && h.collider.GetComponentInParent<Cocuk>() == null) { en = h.distance; y = h.point.y; }
            return y;
        }

        static string HataOlayi(PopUpModu m) => m switch
        {
            PopUpModu.Pompa => "patladi", PopUpModu.Kablo => "yanlisFis", PopUpModu.Frekans => "yanlisFrekans", PopUpModu.DengeKule => "devrildi",
            _ => "tasti",
        };

        /// Yerleşim durumu: "anahtar=deger;..." (her seviyede ayrı prefab kopyası gerekmesin; Dünya 2/3 planı §0.2).
        public void BaslangicDurumu(string durum)
        {
            if (string.IsNullOrEmpty(durum)) return;
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            foreach (var parca in durum.Split(';'))
            {
                int e = parca.IndexOf('='); if (e <= 0) continue;
                string k = parca.Substring(0, e).Trim(), v = parca.Substring(e + 1).Trim();
                float F() => float.TryParse(v, System.Globalization.NumberStyles.Float, ci, out var f) ? f : 0f;
                int I() => int.TryParse(v, out var i) ? i : 0;
                bool B() => v == "1" || v == "true" || v == "evet";
                switch (k)
                {
                    case "mod": if (System.Enum.TryParse<PopUpModu>(v, out var md)) mod = md; break;
                    case "olayEsya": olayEsya = v; break;
                    case "olayYer": olayYer = v; break;
                    case "onKosulEsya": onKosulEsya = v; break;
                    case "onKosulYer": onKosulYer = v; break;
                    case "onKosul2Esya": onKosul2Esya = v; break;
                    case "onKosul2Yer": onKosul2Yer = v; break;
                    case "etkiKimlik": etkiKimlik = v; break;
                    case "hedefAci": hedefAci = F(); break;
                    case "bant": { var b = v.Split(','); if (b.Length == 2 && float.TryParse(b[0], System.Globalization.NumberStyles.Float, ci, out var x) && float.TryParse(b[1], System.Globalization.NumberStyles.Float, ci, out var y)) bant = new Vector2(x, y); break; }
                    case "dogru": dogru = I(); break;
                    case "renk": renkler = v; break;
                    case "simge": simgeler = v; break;
                    case "tohum": tohum = I(); break;
                    case "sessiz": sessiz = B(); break;
                    case "ac": fermuarAc = B(); break;
                    case "sikisik": sikisik = B(); break;
                    case "yon": yon = I() >= 0 ? 1 : -1; break;
                    case "ipucu": ipucu = v; break;
                    case "ipucuAci": ipucuAci = F(); break;
                    case "tam": tamBonus = B(); break;
                    case "hedefler": hedefler = v; break;
                    case "okEski": okEski = I(); break;
                    case "hedef": frekans = F(); kesHedef = v; break; // Frekans: sayı; Kes: kesilecek nesnenin kimliği
                    case "cizim": cizim = v; break;
                    case "tur": pompaTur = v; break;
                    case "gizli": gizliFrekans = F(); break;
                    case "tuzak": tuzakFrekans = F(); break;
                    case "sure": kuleSure = F(); break;
                    case "salinim": salinim = F(); break;
                    case "bilye": bilye = B(); break;
                    case "cikar": cikar = v; break;
                    case "hataEsya": hataEsya = v; break;
                    case "hataYer": hataYer = v; break;
                    case "kod": kod = v; break;
                    case "alet": alet = v; break;
                    case "vida": vidaYeri = v; break;
                    case "gizliHedef": gizliHedef = B(); break;
                    case "kadran": kadranGorunum = v; break;
                    case "kule": kuleGorunum = v; break;
                    case "bantHedef": bantHedef = v; break;
                    case "yakin": yakin = v; break;
                    case "yakinMesafe": yakinMesafe = F(); break;
                    case "sizinti":
                        {
                            var b = v.Split(',');
                            if (b.Length == 3 && float.TryParse(b[0], System.Globalization.NumberStyles.Float, ci, out var sx) && float.TryParse(b[1], System.Globalization.NumberStyles.Float, ci, out var sy)
                                && float.TryParse(b[2], System.Globalization.NumberStyles.Float, ci, out var sz)) sizinti = new Vector3(sx, sy, sz);
                            break;
                        }
                }
            }
        }

        public void TestCoz()
        {
            if (bitti) return;
            if (SurukleKes && HedefTetik() is PopUpTetik ht) { ht.TestCoz(); return; } // alet hedefteki pencereyi açar (robotun vidası)
            if (!string.IsNullOrEmpty(onKosulEsya) && !(son.TryGetValue(onKosulEsya, out var y) && y == onKosulYer)) { Dokun(); return; }
            Sonuc(1);
        }

        void Sonuc(int s)
        {
            string esya = string.IsNullOrEmpty(olayEsya) ? Kimlik : olayEsya;
            var at = aletTetik; aletTetik = null;
            if (s == 0) { if (SurukleKes) YerineDon(); if (at != null) at.YerineDon(); return; }
            string ek = ayar != null ? ayar.ek : null;
            string olay = mod >= PopUpModu.Pompa ? (s > 0 ? BasariOlayi(ek) : HataOlayi(mod)) : s > 0 ? olayYer : "tasti";
            if (s > 0) { bitti = true; Cikar(); MekanikEtkisi(); }
            if (s < 0 && mod == PopUpModu.DengeKule) Devril();
            if (s < 0 && !string.IsNullOrEmpty(hataEsya)) { esya = hataEsya; olay = string.IsNullOrEmpty(hataYer) ? olay : hataYer; }
            if (!string.IsNullOrEmpty(etkiKimlik) && Etkilesimli.Bul(etkiKimlik) is Etkilesimli e)
                foreach (var m in e.GetComponentsInChildren<IMekanikSonucu>()) m.MekanikBitti(olay);
            foreach (var m in GetComponentsInChildren<IMekanikSonucu>()) m.MekanikBitti(olay);
            // sürükle-kes: kesilen nesnenin kendi sonucu da (ör. saksıdaki fiyonk düşer); etkiKimlik ile aynıysa iki kez çağrılmaz
            if (SurukleKes && kesHedef != etkiKimlik && KesHedefi is Etkilesimli kh)
                foreach (var m in kh.GetComponentsInChildren<IMekanikSonucu>()) m.MekanikBitti(olay);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, esya, olay);
        }
    }
}

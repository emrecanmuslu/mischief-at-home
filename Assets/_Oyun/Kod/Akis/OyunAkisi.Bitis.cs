using System.IO;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Yaramaz
{
    /// OyunAkisi parçası (2026-12-16 mimari ayrıştırma): Bölüm tamam: bitiş panosu, ödüller, devam/tekrar/ev.
    public partial class OyunAkisi
    {
        // ---------------- Bölüm tamam ----------------
        bool bitisBekliyor; // bölüm bitti, bitiş panosu gelmek üzere (mola açılmaz)

        void BolumBitti(int kazanilan)
        {
            Dokunma.Kilitli = true; bitisBekliyor = true;
            // sonraki bölümün odası/eşyaları önden yüklenir (Revize 4): "Sonraki"ye basınca bekleme olmaz; Tekrar/harita seçilirse
            // kurulan bölüm dışındaki paket bırakılır (BolumVarliklari.YalnizBunuTut)
            var l = BolumListesi.Ornek;
            if (l != null && bolumNo + 1 < l.bolumler.Length) BolumVarliklari.Hazirla(l.bolumler[bolumNo + 1]);
            // sarsıntı kaza hissi veriyordu (2026-12-15): başarıda kamera yumuşakça yaklaşır (BolumYoneticisi.BasariHissi)
            Ses.Cal(Ses.Tur.Basari);
            Titresim.Cal(Titresim.Tur.Basari);
            // gerçek zamanla (denetim 2026-12-14, iOS): dokunma kilitliyken uygulama arka plana gidip zaman dursa da bitiş gelir
            Tween.Delay(this, 0.9f, t => t.BitisiGoster(kazanilan), useUnscaledTime: true);
        }

        void ZoomGoster(float z)
        {
            if (zoomYazisi != null) zoomYazisi.text = Dil.F("oyun.zoom", "{0}x", z.ToString("0.0"));
        }

        /// Çözümle ilgisiz eşya kırıldı: oda kısa sarsılır (Temiz ev yıldızı gitti); bölüm sürer.
        void HasarGoster(int toplam)
        {
            Tween.ShakeLocalPosition(yonetici.bolumKok, new Vector3(0.03f, 0.03f, 0), 0.2f, 14);
            Titresim.Cal(Titresim.Tur.Uyari);
        }

        bool bitisKapaniyor;

        void BitisiGoster(int kazanilan)
        {
            bitisBekliyor = false;
            bool seriIlk = SeriIlkKez; // galibiyet serisi: yıldız yazılmadan önce (seviye ilk kez mi bitiyor)
            if (duraklatildi) DevamEt(); // güvence: bitiş panosu molanın altında açılmaz
            Tween.StopAll(bitisPaneli); bitisKapaniyor = false;
            Analiz.SeviyeBitti(bolumNo + 1, kazanilan, Mathf.RoundToInt(bolumSure), yonetici != null && yonetici.IpucuKullanildi);
            BolumuKapat();
            var v = Veri;
            // uzun yol yazıları (2026-12-14) iki satıra sığsın: 34 tek satırda üç nokta bırakıyordu
            if (bitisYazisi != null) bitisYazisi.fontSizeMin = Mathf.Min(bitisYazisi.fontSizeMin, 26f);
            if (bitisYazisi != null && v != null) bitisYazisi.text = (yonetici != null && yonetici.BasariYazisi != null ? yonetici.BasariYazisi : v.bitisYazisi).ToString(); // yolun kendi yazısı (gizli çözüm vb.)
            if (faturaYazisi != null)
            {
                int h = yonetici.HasarSayisi;
                faturaYazisi.text = h > 0 ? Dil.F("bitis.hasar", "Kırılan eşya: {0}", h)
                    : yonetici.Bedel ? BedelYazisi() : Dil.T("bitis.temiz", "Ev pırıl pırıl!");
                faturaYazisi.color = h == 0 && !yonetici.Bedel ? new Color(0.30f, 0.52f, 0.36f) : new Color(0.78f, 0.25f, 0.16f);
            }
            BitisDuzen(yonetici.HasarSayisi == 0 && yonetici.Bedel);
            bitisEkrani.gameObject.SetActive(true);
            Tween.Custom(this, 0f, 0.55f, 0.35f, (t, a) => t.karartma.color = KararmaRengi + new Color(0, 0, 0, a), useUnscaledTime: true);
            // bonus seviye (2026-12-14, kullanıcı isteği): altın şerit "Bonus!", bol konfeti (iki yandan da), daha coşkulu yıldızlar
            bool bonusSeviye = v != null && v.ozel == BolumOzel.Bonus;
            // Dünya 1 büyük finali (son seviye, 2026-12-14): bonus gibi coşkulu (altın şerit, iki dalga konfeti), başlık "Büyük final!"
            var liste = BolumListesi.Ornek;
            bool final = liste != null && liste.bolumler.Length > 0 && bolumNo == liste.bolumler.Length - 1;
            bool bonus = bonusSeviye || final;
            var seritKece = bitisSerit != null ? bitisSerit.GetComponent<Kece>() : null;
            if (seritKece != null) { if (!seritOkundu) { seritAsil = seritKece.renk; seritOkundu = true; } seritKece.RenkAyarla(bonus ? new Color(0.91f, 0.68f, 0.24f) : seritAsil); }
            if (bitisBaslik != null) bitisBaslik.text = final ? Dil.T("bitis.final", "Büyük final!") : bonus ? Dil.T("bitis.bonus", "Bonus!") : Dil.T("bitis.baslik", "Harika!");
            if (bitisSerit != null) bitisSerit.localEulerAngles = Vector3.zero;

            bitisPaneli.localScale = Vector3.one;
            Vector2 yer = Vector2.zero;
            bitisPaneli.anchoredPosition = yer + Vector2.down * 2400f;
            var sira = Sequence.Create(useUnscaledTime: true).Chain(Tween.UIAnchoredPosition(bitisPaneli, yer, 0.6f, Ease.OutBack));
            var ay = ArayuzAyarlari.Ornek;
            float t0 = 0.55f;
            for (int i = 0; i < yildizlar.Length; i++)
            {
                var y = yildizlar[i]; int no = i; bool kazandi = i < kazanilan;
                var yuz = y.Find("Yuz")?.GetComponent<Image>();
                if (yuz != null) yuz.color = kazandi ? Color.white : YildizBos; // parlak 3B yıldız renkli çizili (2026-12-14)
                y.localScale = Vector3.zero;
                float z = y.localEulerAngles.z;
                sira.Insert(t0, Tween.Scale(y, kazandi ? Vector3.one : Vector3.one * 0.85f, 0.45f, Ease.OutBack));
                sira.Insert(t0, Tween.LocalEulerAngles(y, new Vector3(0, 0, z - 160), new Vector3(0, 0, z), 0.45f, Ease.OutCubic));
                if (kazandi)
                    sira.InsertCallback(t0 + 0.4f, () =>
                    {
                        Ses.Cal(Ses.Tur.Yildiz, 1f, 1f + no * 0.12f);
                        Titresim.Cal(Titresim.Tur.Orta, 0.5f + no * 0.25f);
                        Tween.PunchScale(bitisPaneli, Vector3.one * (bonus ? 0.05f : 0.03f), 0.25f, 10);
                        if (bonus) // yıldız oturunca bir tur daha döner ve parlar
                        {
                            float zz = y.localEulerAngles.z;
                            Tween.LocalEulerAngles(y, new Vector3(0, 0, zz), new Vector3(0, 0, zz + 360f), 0.5f, Ease.OutCubic);
                            Tween.PunchScale(y, Vector3.one * 0.35f, 0.45f, 6);
                            Ses.Cal(Ses.Tur.Isilti, 0.5f, 1f + no * 0.15f);
                        }
                    });
                t0 += 0.3f;
            }
            BedelRozeti(kazanilan, sira, t0);
            if (odulMiktar != null) odulMiktar.text = "+" + kazanilan;
            odul.localScale = Vector3.zero;
            sira.Insert(t0 + 0.1f, Tween.Scale(odul, Vector3.one, 0.45f, Ease.OutBack));
            Reklam.SeviyeBitti();
            BolumKutlamaHazirla(YildizOku(bolumNo) <= 0); // 8'lik bölümün sonu ilk kez: Devam/Ev'de "Bölüm tamam!"
            int yeni = KayitYildizYaz(bolumNo, kazanilan);
            AcikIlerlet();
            SandikSeridi(sira, t0 + 0.45f, yeni); // sandık çubuğu (2026-12-15)
            SiralamaBitis(kazanilan, sira, t0 + 0.65f); // haftalık puan şeridi (tur8)
            SeriBitis(seriIlk, sira, t0 + 0.3f); // galibiyet serisi bloğu (2026-12-28)
            if (seriOdulEsik > 0) BitisDugmeleri(false); // seri ödülü verilene kadar düğmeler kapalı (sandık akışı gibi)
            // sessiz giriş: izin süreci bittikten sonra (ilk oturumda 1. seviyenin Devam'ında, IzinAdimi; O1: form bekletildiyse o
            // kapanınca); yaş sınırı altında hiç yok (yayın uyumluluğu)
            if (Reklam.IzinTamam && !YasKapisi.Cocuk) Siralama.SessizGiris();
            if (kazanilan >= 3) PuanAday(); // puan isteği adayı (sonra, menü/haritada sorulur)
            // ipucusuz bitirmenin ödülü (kullanıcı kararı 2026-12-14): her seviyede yalnız İLK ipucusuz bitirişte +1 (tekrar oynamak vermez;
            // anahtar "İlerlemeyi sıfırla"da silinmez). Üst sınırdayken verilmez, hak sonraya kalır.
            if (!yonetici.IpucuKullanildi && v != null && Kayit.GetInt(KIpucuOdul + v.name, 0) == 0 && ipucu < EnCokIpucu)
            {
                Kayit.SetInt(KIpucuOdul + v.name, 1); ipucu++; IpucuKaydet();
            }
            IpucuSeriBitir();
            // bonus seviye ödülü (2026-12-14, kullanıcı kararı): ilk bitirişte +1 ipucu (üst sınırı aşabilir: hak edilmiş ödül)
            if (v != null && v.ozel == BolumOzel.Bonus && Kayit.GetInt(KayitBonus + v.name, 0) == 0)
            {
                Kayit.SetInt(KayitBonus + v.name, 1); ipucu++; IpucuKaydet();
                if (faturaYazisi != null)
                {
                    faturaYazisi.text = Dil.T("bitis.bonusIpucu", "Bonus ödülü: +1 ipucu!");
                    faturaYazisi.color = new Color(0.30f, 0.52f, 0.36f);
                    sira.InsertCallback(t0 + 0.5f, () => { Ses.Cal(Ses.Tur.Isilti, 0.8f); Tween.PunchScale(faturaYazisi.transform, Vector3.one * 0.25f, 0.4f, 8); });
                }
            }
            if (odulMiktar != null) odulMiktar.text = "+" + yeni;
            odul.gameObject.SetActive(yeni > 0); // tekrar oynayınca yıldız artmadıysa "+0" gösterilmez
            sira.InsertCallback(t0 + 0.35f, () => { Ses.Cal(Ses.Tur.Odul); yildiz += yeni; Ev.Kazanilan = yildiz; _ = SandikRekor; }); // Evim bakiyesi de (ardışık Devam'da menü tazelemesi yok)
            sira.InsertCallback(0.5f, () => { konfeti.Patlat(bonus); Ses.Cal(Ses.Tur.Konfeti, 0.75f); Ses.Cal(Ses.Tur.Isilti, 0.65f); }); // kullanıcı seçimi 2026-12-13: parti düdüğü + ışıltı
            if (bonus)
            {
                // ikinci dalga: yıldızlar bitince bir kez daha patlar; şerit sallanır
                sira.InsertCallback(t0 + 0.6f, () => { konfeti.Patlat(true); Ses.Cal(Ses.Tur.Konfeti, 0.6f, 1.1f); Titresim.Cal(Titresim.Tur.Basari); });
                if (bitisSerit != null)
                    sira.Insert(t0 + 0.6f, Tween.PunchLocalRotation(bitisSerit, new Vector3(0, 0, 8f), 0.7f, 6));
            }
            BitisYerlestir(kazanilan);
            sira.ChainCallback(() => { Dokunma.Kilitli = false; Tween.Delay(this, 0.35f, a => a.SandikBitisAc(), useUnscaledTime: true); });
        }

        /// Bitiş panosunun dikey düzeni (kullanıcı 2026-12-15: simetri): yalnız görünen satırlar yukarıdan aşağı eşit aralıkla dizilir,
        /// gizli satır (ödül, haftalık şerit) boşluk bırakmaz; pano içeriğe göre boylanır, alt düğmeler DEVAM'a ve kenara yapışmaz.
        /// Panonun ekrana sığma ölçeği (en çok 1): üst tuvalin güvenli alan boyundan kenar payları düşülür; boy taşan parçalar dahil.
        float PanoOlcek(RectTransform pano, float boy)
        {
            float H = Mekanik.TuvalBoyu(pano).y;
            var g = Screen.safeArea; float oran = Screen.height > 0 ? Mathf.Clamp01(g.height / Screen.height) : 1f;
            return Mathf.Clamp((H * oran - 2f * 44f) / Mathf.Max(1f, boy), 0.55f, 1f);
        }

        void BitisYerlestir(int kazanilan)
        {
            if (yildizlar == null || yildizlar.Length < 3) return;
            const float SeritAlt = 95f, Ara = 26f, AltBosluk = 48f;
            float y = -SeritAlt; // panonun tepesine göre
            var ortaY = yildizlar[1];
            float yildizBoy = ortaY.sizeDelta.y;
            float yUst = y - 30f; // yıldızlar şeridin altında biraz nefes
            ortaY.anchoredPosition = new Vector2(ortaY.anchoredPosition.x, yUst - yildizBoy * 0.5f);
            for (int i = 0; i < yildizlar.Length; i++)
                if (i != 1) yildizlar[i].anchoredPosition = new Vector2(yildizlar[i].anchoredPosition.x, ortaY.anchoredPosition.y - 40f);
            y = yUst - yildizBoy - 10f;
            var sirali = new System.Collections.Generic.List<(RectTransform r, float ara)>();
            void Ekle(Component c, float ara) { if (c != null && c.gameObject.activeSelf) sirali.Add(((RectTransform)c.transform, ara)); }
            Ekle(bitisYazisi, 0f); Ekle(faturaYazisi, 0f); Ekle(odul, Ara * 0.5f); Ekle(bitisSeriBlok, Ara); Ekle(sandikSerit, Ara); Ekle(siralamaSerit, 16f); Ekle(devamDugmesi, Ara + 10f);
            foreach (var (r, ara) in sirali)
            {
                y -= ara;
                r.anchoredPosition = new Vector2(0f, y - r.sizeDelta.y * 0.5f);
                y -= r.sizeDelta.y;
            }
            y -= Ara;
            float altBoy = 0f;
            foreach (var d in new Component[] { tekrarDugmesi, evDugmesi })
            {
                if (d == null) continue; var r = (RectTransform)d.transform; altBoy = Mathf.Max(altBoy, r.sizeDelta.y);
            }
            foreach (var d in new Component[] { tekrarDugmesi, evDugmesi })
            {
                if (d == null) continue; var r = (RectTransform)d.transform; r.anchoredPosition = new Vector2(r.anchoredPosition.x, y - altBoy * 0.5f);
            }
            y -= altBoy + AltBosluk;
            float h = -y, ust = h * 0.5f;
            bitisPaneli.sizeDelta = new Vector2(bitisPaneli.sizeDelta.x, h);
            // duyarlı (2026-12-28): kısa ekranda (iPhone SE, tablet oranı) pano güvenli alana sığacak kadar küçülür; şerit tepeden taşar
            bitisPaneli.localScale = Vector3.one * PanoOlcek(bitisPaneli, h + (bitisSerit != null ? bitisSerit.sizeDelta.y : 0f));
            // tepeye göre hesaplananları ortaya göre çevir
            foreach (RectTransform c in bitisPaneli)
            {
                if (c.name == "Golge" || c.name == "Govde" || c.name == "Dikis" || c == bitisBedelRozet) continue;
                if (c == bitisSerit) { c.anchoredPosition = new Vector2(0f, ust); continue; }
                bool dizildi = c == ortaY || System.Array.IndexOf(yildizlar, c) >= 0 || c == (RectTransform)tekrarDugmesi.transform || c == (RectTransform)evDugmesi.transform;
                foreach (var (r, _) in sirali) if (r == c) dizildi = true;
                if (dizildi) c.anchoredPosition += new Vector2(0f, ust);
            }
            if (bitisBedelRozet != null && bitisBedelRozet.gameObject.activeSelf)
            {
                var yz = yildizlar[Mathf.Clamp(kazanilan, 0, yildizlar.Length - 1)];
                bitisBedelRozet.anchoredPosition = yz.anchoredPosition + new Vector2(yz.sizeDelta.x * 0.3f, -yz.sizeDelta.y * 0.28f);
            }
        }

        // ---- bitiş panosu düzeni (2026-12-15): bedel satırı uzun (iki-üç satır), okunur puntoda; pano o kadar uzar, satırın
        // üstündekiler yukarı, altındakiler aşağı yarı yarıya kayar (simetrik). Normal bitişte ilk düzene döner.
        // ilk konumlar çocuğun kendisine göre tutulur (sıra numarasına göre değil): sonradan araya eklenen parça (seri bloğu,
        // 2026-12-28) sıraları kaydırınca Tekrar düğmesi Ev'in konumunu alıp altında kalıyordu (kullanıcı bulgusu 2026-12-28)
        System.Collections.Generic.Dictionary<RectTransform, Vector2> bitisIlk; float bitisIlkBoy, faturaIlkBoy, faturaIlkPunto, bitisYaziIlkBoy;
        const float BedelEk = 64f;

        void BitisDuzen(bool uzun)
        {
            if (faturaYazisi == null) return;
            var fr = faturaYazisi.rectTransform;
            int n = bitisPaneli.childCount;
            if (bitisIlk == null)
            {
                bitisIlk = new System.Collections.Generic.Dictionary<RectTransform, Vector2>(n);
                for (int i = 0; i < n; i++) { var ci = (RectTransform)bitisPaneli.GetChild(i); bitisIlk[ci] = ci.anchoredPosition; }
                bitisIlkBoy = bitisPaneli.sizeDelta.y; faturaIlkBoy = fr.sizeDelta.y; faturaIlkPunto = faturaYazisi.fontSizeMax;
                bitisYaziIlkBoy = bitisYazisi != null ? bitisYazisi.rectTransform.sizeDelta.y : 0f;
            }
            float d = uzun ? BedelEk : 0f, fy = bitisIlk.TryGetValue(fr, out var fi) ? fi.y : fr.anchoredPosition.y;
            for (int i = 0; i < n; i++)
            {
                var c = (RectTransform)bitisPaneli.GetChild(i);
                if (c == fr || c == bitisBedelRozet || c.name == "Golge" || c.name == "Govde" || c.name == "Dikis") continue;
                if (!bitisIlk.TryGetValue(c, out var ilk)) continue; // sonradan eklenen parça: BitisYerlestir dizer
                c.anchoredPosition = ilk + new Vector2(0f, ilk.y > fy ? d * 0.5f : -d * 0.5f);
            }
            bitisPaneli.sizeDelta = new Vector2(bitisPaneli.sizeDelta.x, bitisIlkBoy + d);
            // A4 yazı taşması taraması (2026-12-22, 11 dil): uzun bitiş yazısı en küçük puntoda da sığmazsa yazı kutusu uzar (en çok
            // 160; üç noktayla kesilmez); pano ve satırlar BitisYerlestir'de yeni boya göre dizilir
            if (bitisYazisi != null)
            {
                var br = bitisYazisi.rectTransform;
                float e = Mathf.Max(0f, Mathf.Ceil(Mathf.Min(MetinBoyu(bitisYazisi, br.rect.width), bitisYaziIlkBoy + 160f) - bitisYaziIlkBoy));
                br.sizeDelta = new Vector2(br.sizeDelta.x, bitisYaziIlkBoy + e);
            }
            fr.sizeDelta = new Vector2(fr.sizeDelta.x, faturaIlkBoy + d);
            faturaYazisi.enableAutoSizing = true;
            faturaYazisi.fontSizeMin = 28f;
            faturaYazisi.fontSizeMax = uzun ? 34f : faturaIlkPunto;
        }

        /// Bedelli çözümün satırı (2026-12-15): harcanan eşya adıyla; karartmada ev karanlıkta.
        string BedelYazisi()
        {
            if (!string.IsNullOrEmpty(yonetici.BedelEsya))
                return Dil.F("bitis.bedel", "{0} harcandı, Temiz ev yıldızı gitti. Daha iyisi var!", EsyaBilgisi.Ad(yonetici.BedelEsya, null));
            if (yonetici.Karanlik) return Dil.T("bitis.bedelKaranlik", "Ev karanlıkta kaldı, Temiz ev yıldızı gitti. Daha iyisi var!");
            return Dil.T("bitis.bedelGenel", "Temiz ev yıldızı gitti. Daha iyisi var!");
        }

        /// Bedelli bitişte ilk sönük yıldızın üstüne harcanan eşyanın simgesi konur (yıldızla birlikte belirir).
        void BedelRozeti(int kazanilan, Sequence sira, float t)
        {
            if (bitisBedelRozet == null) return;
            bool goster = yonetici.Bedel && yonetici.HasarSayisi == 0 && kazanilan < yildizlar.Length;
            bitisBedelRozet.gameObject.SetActive(goster);
            if (!goster) return;
            var y = yildizlar[Mathf.Clamp(kazanilan, 0, yildizlar.Length - 1)];
            bitisBedelRozet.anchoredPosition = y.anchoredPosition + new Vector2(y.sizeDelta.x * 0.3f, -y.sizeDelta.y * 0.28f);
            if (bitisBedelSimge != null)
            {
                var s = yonetici.BedelSimge != null ? yonetici.BedelSimge : ampulSprite;
                bitisBedelSimge.sprite = s; bitisBedelSimge.enabled = s != null;
            }
            bitisBedelRozet.localScale = Vector3.zero;
            sira.Insert(t, Tween.Scale(bitisBedelRozet, Vector3.one, 0.35f, Ease.OutBack));
            sira.InsertCallback(t, () => Ses.Cal(Ses.Tur.Ret, 0.4f, 1.1f));
        }

        void BitisiKapat()
        {
            bitisKapaniyor = true;
            Tween.Custom(this, 0.55f, 0f, 0.3f, (t, a) => t.karartma.color = KararmaRengi + new Color(0, 0, 0, a), useUnscaledTime: true);
            Tween.Scale(bitisPaneli, Vector3.zero, 0.28f, Ease.InBack, useUnscaledTime: true).OnComplete(this, t => { t.bitisKapaniyor = false; t.bitisEkrani.gameObject.SetActive(false); });
        }

        /// Bitişten haritaya (Ev düğmesi ve Android geri tuşu aynı yol: seyrek geçiş reklamı da burada denenir).
        void BitistenEve()
        {
            if (sandikAkisi || Mesgul()) return; // bölüm sonu sandığı açıkken geçiş yok (geri tuşu da buradan)
            BitisiKapat();
            BolumKutlamasi(() => IzinAdimi(() => Reklam.GecisDene(acik, HaritayaDon)));
        }

        void Devam()
        {
            if (sandikAkisi || Mesgul()) return; // bölüm sonu sandığı açıkken geçiş yok
            BitisiKapat();
            // seviye arası takvim kancası (2026-12-21'den beri pano açmaz, yalnız Seviye 10 "yarın" notu); sonra reklam denemesi
            // seyrek geçiş reklamı (2026-12-13): yalnız bitiş ekranından sonra, kural uyarsa; kapanınca sonraki seviye
            // A3 ilk oturum (2026-12-22) sırası: Bölüm tamam kutlaması → izin adımı (1. seviye sonu) → Evim köprüsü (3. seviye sonu,
            // OYNA ile kendisi sürer) → ilk hediye takvimi (5. seviye sonu) → bildirim izni kartı (5. seviyeden) → geçiş reklamı
            void Reklamla() { Reklam.GecisDene(acik, SonrakiSeviye); }
            void Bildirim() { if (BildirimIzniSor(Reklamla)) return; Reklamla(); }
            void Takvim() { if (AkisTakvimi(Bildirim)) return; Bildirim(); }
            void Kopru() { if (EvKopruAc()) return; Takvim(); }
            BolumKutlamasi(() => IzinAdimi(Kopru));
        }

        void SonrakiSeviye()
        {
            var l = BolumListesi.Ornek;
            bool son = l == null || bolumNo + 1 >= l.bolumler.Length;
            if (son) { HaritayaDon(); return; }
            // yeni dünya geçişi (2026-12-27): dünyanın son bölümü bitti, yeni dünya açıldı → Bölümler ekranı, kutlama orada
            // (bölüm sonu sandığı Devam'dan önce biter: sandık akışında Devam çalışmaz)
            if (harita != null && harita.YeniDunyaGecisi(acik, bolumNo + 1)) { HaritayaDon(); return; }
            SonrakiSeviyeGec(); // bölüm geçişi kartpostalı kaldırıldı (mobil test 3, kullanıcı kararı 2026-12-22)
        }

        void SonrakiSeviyeGec()
        {
            bolumNo++;
            KayitBolumYaz();
            // Revize 4b (madde 10): haritaya uğramadan, menüden girişle aynı yükleme ekranıyla; sonraki bölümün varlıkları bitiş
            // panosu açılırken önden yüklenmeye başlamıştı (BolumBitti), hazırsa ekran yalnız en kısa süre (~0,7 sn) görünür
            BolumeGir(true);
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Notifications;

namespace Yaramaz
{
    /// <summary>
    /// Yerel geri çağırma bildirimleri (2026-12-16 planı): Unity Mobile Notifications (birleşik API) üstünde ince katman.
    /// Oyun arka plana geçince / kapanınca OyunAkisi adayları verir, burada günde en çok bir bildirim olacak şekilde süzülür,
    /// sessiz saate (22:00–09:00) düşenler sabaha kaydırılır ve planlanır. Oyun açılınca hepsi silinir (oyundayken bildirim yok).
    /// İzin: oyuncu kendi kartımızda "Evet" derse sistem izni istenir; Ayarlar'dan açılıp kapanır.
    /// </summary>
    public static class Bildirimler
    {
        const string KDurum = "bildirim.durum", KSoruldu = "bildirim.soruldu", Kanal = "hatirlatma";
        /// 0: hiç sorulmadı, 1: açık, 2: kapalı (oyuncu "hayır" dedi ya da Ayarlar'dan kapattı).
        public static int Durum { get => Kayit.GetInt(KDurum, 0); private set { Kayit.SetInt(KDurum, value); Kayit.Save(); } }
        public static bool Acik => Durum == 1;
        static bool Destekli => Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer;
        static bool kuruldu;

        /// Bir aday bildirim: ne zaman, tür (analitik + açılışta gidilecek ekran), metin.
        public struct Aday { public DateTime zaman; public string tur, baslik, metin; public int oncelik; }

        public static void Baslat()
        {
            if (kuruldu || !Destekli) return;
            kuruldu = true;
            var a = NotificationCenterArgs.Default;
            a.AndroidChannelId = Kanal;
            a.AndroidChannelName = Dil.T("bildirim.kanal", "Hatırlatmalar");
            a.AndroidChannelDescription = Dil.T("bildirim.kanalAciklama", "Hediye ve sandık hatırlatmaları");
            NotificationCenter.Initialize(a);
            // sistem izni başka yoldan zaten verildiyse kendi kartımızı bir daha sormayız (2026-12-16)
            if (Durum == 0 && SistemIzniVar()) Durum = 1;
        }

        static bool SistemIzniVar()
        {
#if UNITY_ANDROID
            return Unity.Notifications.Android.AndroidNotificationCenter.UserPermissionToPost == Unity.Notifications.Android.PermissionStatus.Allowed;
#elif UNITY_IOS
            return Unity.Notifications.iOS.iOSNotificationCenter.GetNotificationSettings().AuthorizationStatus == Unity.Notifications.iOS.AuthorizationStatus.Authorized;
#else
            return false;
#endif
        }

        /// Kendi kartımızdan sonra: sistem izni istenir, sonuç kaydedilir.
        public static IEnumerator IzinIste(Action<bool> sonuc)
        {
            Kayit.SetString(KSoruldu, DateTime.Now.Ticks.ToString());
            if (!Destekli) { Durum = 1; sonuc?.Invoke(true); yield break; }
            Baslat();
            var r = NotificationCenter.RequestPermission();
            if (r.Status == NotificationsPermissionStatus.RequestPending) yield return r;
            bool evet = r.Status == NotificationsPermissionStatus.Granted;
            Durum = evet ? 1 : 2;
            Analiz.Olay("notif_permission", ("sonuc", evet ? "evet" : "hayir"));
            sonuc?.Invoke(evet);
        }

        /// Oyuncu kartta "Şimdi değil" dedi.
        public static void Reddetti()
        {
            Kayit.SetString(KSoruldu, DateTime.Now.Ticks.ToString());
            Kayit.SetInt("bildirim.ret", Kayit.GetInt("bildirim.ret", 0) + 1); Kayit.Save();
            Analiz.Olay("notif_permission", ("sonuc", "kart_hayir"));
        }

        /// İzin kartı gösterilmeli mi: hiç sorulmadıysa; bir kez reddettiyse 7 gün sonra bir kez daha; sonra hiç.
        public static bool SorulmaliMi
        {
            get
            {
                if (Durum == 0 && Destekli && SistemIzniVar()) Durum = 1; // izin başka yoldan açıksa kart hiç çıkmaz
                if (Durum != 0 || YasKapisi.Cocuk) return false; // 13 yaş altına bildirim izni sorulmaz (2026-12-16)
                int ret = Kayit.GetInt("bildirim.ret", 0); if (ret >= 2) return false;
                if (ret == 0) return true;
                return long.TryParse(Kayit.GetString(KSoruldu, "0"), out long t) && (DateTime.Now - new DateTime(t)).TotalDays >= 7;
            }
        }

        /// Ayarlar düğmesi: açıkken kapatır (planlananlar silinir); kapalıyken izin ister.
        public static void Degistir(MonoBehaviour sahip, Action bitti)
        {
            if (Acik) { Durum = 2; Temizle(); bitti?.Invoke(); return; }
            if (YasKapisi.Cocuk) { bitti?.Invoke(); return; }
            sahip.StartCoroutine(IzinIste(evet => { if (!evet && Destekli) NotificationCenter.OpenNotificationSettings(); bitti?.Invoke(); }));
        }

        /// Adaylardan günde en çok bir tane (aynı güne düşenlerden önceliği yüksek olan), sessiz saat sabaha kayar.
        public static void Planla(List<Aday> adaylar)
        {
            Temizle();
            if (!Acik || YasKapisi.Cocuk || adaylar == null || adaylar.Count == 0) return;
            var gunluk = new SortedDictionary<DateTime, Aday>();
            foreach (var a0 in adaylar)
            {
                var a = a0; a.zaman = SessizSaat(a.zaman);
                if (a.zaman <= DateTime.Now.AddMinutes(30)) continue;
                var gun = a.zaman.Date;
                if (!gunluk.TryGetValue(gun, out var v) || a.oncelik > v.oncelik) gunluk[gun] = a;
            }
            if (!Destekli) { foreach (var a in gunluk.Values) Debug.Log("[Bildirim] " + a.zaman + " " + a.tur + ": " + a.metin); return; }
            Baslat();
            foreach (var a in gunluk.Values)
            {
                var n = new Notification { Title = a.baslik, Text = a.metin, Data = a.tur, Badge = 1 };
                NotificationCenter.ScheduleNotification(n, new NotificationDateTimeSchedule(a.zaman));
            }
        }

        static DateTime SessizSaat(DateTime z)
        {
            if (z.Hour >= 22) return z.Date.AddDays(1).AddHours(10);
            if (z.Hour < 9) return z.Date.AddHours(10);
            return z;
        }

        public static void Temizle()
        {
            if (!Destekli || !kuruldu) return;
            NotificationCenter.CancelAllScheduledNotifications();
            NotificationCenter.CancelAllDeliveredNotifications();
            NotificationCenter.ClearBadge();
        }

        /// Oyunu açan bildirimin türü (yoksa geri çağrılmaz); bir kez okunur. Eskimiş LastRespondedNotification yerine
        /// QueryLastRespondedNotification (Mobile Notifications 2.4+, sorgu yerel tarafta beklenir).
        public static IEnumerator AcanTur(Action<string> sonuc)
        {
            if (!Destekli || !kuruldu) yield break;
            var op = NotificationCenter.QueryLastRespondedNotification();
            yield return op;
            if (op.State != QueryLastRespondedNotificationState.HaveRespondedNotification) yield break;
            var n = op.Notification;
            string tur = n.Data;
            if (n.Identifier.HasValue && Kayit.GetInt("bildirim.sonAcan", 0) == n.Identifier.Value) yield break; // aynısını iki kez sayma
            if (n.Identifier.HasValue) Kayit.SetInt("bildirim.sonAcan", n.Identifier.Value);
            Analiz.Olay("notif_open", ("tur", tur ?? ""));
            if (!string.IsNullOrEmpty(tur)) sonuc?.Invoke(tur);
        }
    }
}

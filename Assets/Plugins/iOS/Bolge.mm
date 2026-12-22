// Mischief at Home — cihazın bölge ayarındaki ülke kodu (2026-12-22, yaş sınırı: AEA/BK/İsviçre'de 16, başka yerde 13).
// C#: Assets/_Oyun/Kod/Arayuz/YasKapisi.cs (Bolge16). İzin gerektirmez; konum, IP ya da SIM bilgisi kullanılmaz.
#import <Foundation/Foundation.h>

extern "C" {

const char *Bolge_Ulke()
{
    NSString *u = [[NSLocale currentLocale] objectForKey:NSLocaleCountryCode];
    return strdup((u ?: @"").UTF8String);
}

}

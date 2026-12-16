// Mischief at Home — bulut kaydı (2026-12-16): ilerleme paketi iCloud anahtar-değer deposunda. C#: Assets/_Oyun/Kod/Cekirdek/BulutKayit.cs
#import <Foundation/Foundation.h>

extern "C" void UnitySendMessage(const char *obj, const char *method, const char *msg);

static NSString *const Anahtar = @"ilerleme";
static bool dinliyor = false;

extern "C" {

void BulutKayit_Baslat()
{
    if (dinliyor) return;
    dinliyor = true;
    NSUbiquitousKeyValueStore *d = [NSUbiquitousKeyValueStore defaultStore];
    [[NSNotificationCenter defaultCenter] addObserverForName:NSUbiquitousKeyValueStoreDidChangeExternallyNotification object:d
        queue:[NSOperationQueue mainQueue] usingBlock:^(NSNotification *n) { UnitySendMessage("BulutKayitAlici", "Degisti", ""); }];
    [d synchronize];
}

const char *BulutKayit_Oku()
{
    NSString *s = [[NSUbiquitousKeyValueStore defaultStore] stringForKey:Anahtar];
    return strdup((s ?: @"").UTF8String);
}

void BulutKayit_Yaz(const char *json)
{
    NSUbiquitousKeyValueStore *d = [NSUbiquitousKeyValueStore defaultStore];
    [d setString:[NSString stringWithUTF8String:json] forKey:Anahtar];
    [d synchronize];
}

// GEÇİCİ test sıfırlaması (2026-12-16): buluttaki ilerlemeyi siler
void BulutKayit_Sil()
{
    NSUbiquitousKeyValueStore *d = [NSUbiquitousKeyValueStore defaultStore];
    [d removeObjectForKey:Anahtar];
    [d synchronize];
}

}

// Mischief at Home — Game Center haftalık sıralama (2026-12-14). C# tarafı: Assets/_Oyun/Kod/Cekirdek/Siralama.cs
// Tekrarlayan (haftalık) sıralama tablosu iOS 14 GameKit API'siyle: puan gönder, oyuncunun sırasını ve yakınındakileri yükle,
// Apple'ın kendi penceresini aç. Sonuçlar ana iş parçacığında UnitySendMessage ile "SiralamaAlici" nesnesine gelir.
#import <GameKit/GameKit.h>

extern UIViewController *UnityGetGLViewController(void);
extern "C" void UnitySendMessage(const char *obj, const char *method, const char *msg);

static void Bildir(const char *yontem, NSString *m)
{
    NSString *kopya = m ?: @"";
    dispatch_async(dispatch_get_main_queue(), ^{ UnitySendMessage("SiralamaAlici", yontem, kopya.UTF8String); });
}

/// NSError yutulmaz (2026-12-14): konsola yazılır ve C#'a "Hata" olarak gider (Debug.Log + Crashlytics izi).
static void HataBildir(NSString *yer, NSError *hata)
{
    if (hata == nil) return;
    NSString *m = [NSString stringWithFormat:@"%@: %@ (%ld) %@", yer, hata.domain, (long)hata.code, hata.localizedDescription ?: @""];
    NSLog(@"[Siralama] %@", m);
    Bildir("Hata", m);
}

@interface SiralamaKapatici : NSObject <GKGameCenterControllerDelegate>
@end
@implementation SiralamaKapatici
- (void)gameCenterViewControllerDidFinish:(GKGameCenterViewController *)vc { [vc dismissViewControllerAnimated:YES completion:nil]; }
@end
static SiralamaKapatici *kapatici;

extern "C" {

void Siralama_Giris()
{
    GKLocalPlayer.localPlayer.authenticateHandler = ^(UIViewController *vc, NSError *hata) {
        if (vc != nil) { [UnityGetGLViewController() presentViewController:vc animated:YES completion:nil]; return; }
        HataBildir(@"giris", hata);
        Bildir("Giris", GKLocalPlayer.localPlayer.isAuthenticated ? @"1" : @"0");
    };
}

bool Siralama_Girisli() { return GKLocalPlayer.localPlayer.isAuthenticated; }

void Siralama_PuanGonder(const char *kimlik, long long puan)
{
    if (!GKLocalPlayer.localPlayer.isAuthenticated) { Bildir("PuanSonuc", @"0"); return; }
    if (@available(iOS 14.0, *))
    {
        NSString *k = [NSString stringWithUTF8String:kimlik];
        [GKLeaderboard submitScore:(NSInteger)puan context:0 player:GKLocalPlayer.localPlayer leaderboardIDs:@[k]
                 completionHandler:^(NSError *hata) { HataBildir(@"puan", hata); Bildir("PuanSonuc", hata ? @"0" : @"1"); }];
    }
    else Bildir("PuanSonuc", @"0");
}

/// Oyuncunun sırası + iki üstü, iki altı (5 satır) ve haftanın bitişi; JSON olarak "Yakin"e gelir (hata: boş metin).
void Siralama_Yakin(const char *kimlik)
{
    if (!GKLocalPlayer.localPlayer.isAuthenticated) { Bildir("Yakin", @""); return; }
    if (@available(iOS 14.0, *))
    {
        NSString *k = [NSString stringWithUTF8String:kimlik];
        [GKLeaderboard loadLeaderboardsWithIDs:@[k] completionHandler:^(NSArray<GKLeaderboard *> *tablolar, NSError *hata) {
            if (hata != nil || tablolar.count == 0) { HataBildir(@"tablo", hata); if (hata == nil) Bildir("Hata", @"tablo: bulunamadi"); Bildir("Yakin", @""); return; }
            GKLeaderboard *lb = tablolar.firstObject;
            double bitis = lb.startDate != nil ? lb.startDate.timeIntervalSince1970 + lb.duration : 0;
            [lb loadEntriesForPlayerScope:GKLeaderboardPlayerScopeGlobal timeScope:GKLeaderboardTimeScopeAllTime range:NSMakeRange(1, 1)
                        completionHandler:^(GKLeaderboardEntry *ben, NSArray<GKLeaderboardEntry *> *ilk, NSInteger toplam, NSError *h2) {
                if (h2 != nil) { HataBildir(@"sira", h2); Bildir("Yakin", @""); return; }
                NSInteger sira = ben != nil ? ben.rank : 0;
                NSInteger bas = MAX(1, sira > 2 ? sira - 2 : 1);
                [lb loadEntriesForPlayerScope:GKLeaderboardPlayerScopeGlobal timeScope:GKLeaderboardTimeScopeAllTime range:NSMakeRange(bas, 5)
                            completionHandler:^(GKLeaderboardEntry *ben2, NSArray<GKLeaderboardEntry *> *liste, NSInteger toplam2, NSError *h3) {
                    HataBildir(@"yakin", h3);
                    NSMutableArray *satirlar = [NSMutableArray array];
                    NSString *benim = GKLocalPlayer.localPlayer.gamePlayerID;
                    for (GKLeaderboardEntry *g in liste)
                        [satirlar addObject:@{ @"s": @(g.rank), @"ad": g.player.displayName ?: @"", @"p": @(g.score),
                                               @"ben": @([g.player.gamePlayerID isEqualToString:benim]) }];
                    NSDictionary *d = @{ @"sira": @(sira), @"puan": @(ben != nil ? ben.score : 0), @"toplam": @(h3 == nil ? toplam2 : toplam),
                                         @"bitis": @(bitis), @"liste": satirlar };
                    NSData *j = [NSJSONSerialization dataWithJSONObject:d options:0 error:nil];
                    Bildir("Yakin", j != nil ? [[NSString alloc] initWithData:j encoding:NSUTF8StringEncoding] : @"");
                }];
            }];
        }];
    }
    else Bildir("Yakin", @"");
}

void Siralama_Goster(const char *kimlik)
{
    if (@available(iOS 14.0, *))
    {
        NSString *k = [NSString stringWithUTF8String:kimlik];
        GKGameCenterViewController *vc = [[GKGameCenterViewController alloc] initWithLeaderboardID:k playerScope:GKLeaderboardPlayerScopeGlobal timeScope:GKLeaderboardTimeScopeAllTime];
        if (kapatici == nil) kapatici = [SiralamaKapatici new];
        vc.gameCenterDelegate = kapatici;
        [UnityGetGLViewController() presentViewController:vc animated:YES completion:nil];
    }
}

}

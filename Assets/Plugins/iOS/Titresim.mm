// Mischief at Home — dokunsal tepki (Taptic Engine). C# tarafı: Assets/_Oyun/Kod/Cekirdek/Titresim.cs
#import <UIKit/UIKit.h>

static UIImpactFeedbackGenerator *darbeler[3];
static UISelectionFeedbackGenerator *secim;
static UINotificationFeedbackGenerator *bildirim;

static UIImpactFeedbackGenerator *Darbe(int tur)
{
    if (tur < 0 || tur > 2) tur = 0;
    if (darbeler[tur] == nil)
    {
        UIImpactFeedbackStyle s = tur == 0 ? UIImpactFeedbackStyleLight : tur == 1 ? UIImpactFeedbackStyleMedium : UIImpactFeedbackStyleHeavy;
        if (@available(iOS 13.0, *)) { if (tur == 0) s = UIImpactFeedbackStyleSoft; else if (tur == 1) s = UIImpactFeedbackStyleRigid; }
        darbeler[tur] = [[UIImpactFeedbackGenerator alloc] initWithStyle:s];
    }
    return darbeler[tur];
}

extern "C" {

void Titresim_Secim()
{
    if (secim == nil) secim = [[UISelectionFeedbackGenerator alloc] init];
    [secim selectionChanged];
    [secim prepare];
}

void Titresim_Darbe(int tur, float guc)
{
    UIImpactFeedbackGenerator *g = Darbe(tur);
    if (@available(iOS 13.0, *)) [g impactOccurredWithIntensity:(CGFloat)guc];
    else [g impactOccurred];
    [g prepare];
}

void Titresim_Bildirim(int tur)
{
    if (bildirim == nil) bildirim = [[UINotificationFeedbackGenerator alloc] init];
    UINotificationFeedbackType t = tur == 0 ? UINotificationFeedbackTypeSuccess : tur == 1 ? UINotificationFeedbackTypeWarning : UINotificationFeedbackTypeError;
    [bildirim notificationOccurred:t];
}

}

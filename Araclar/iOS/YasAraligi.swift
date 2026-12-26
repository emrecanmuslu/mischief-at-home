// Apple Declared Age Range köprüsü (A3d yayın uyumluluğu, 2026-12-22).
// Bu dosya Assets dışında durur: yalnız YARAMAZ_APPLE_YAS_ARALIGI derleme sembolü açıkken DerlemeAraci onu Xcode projesine
// (UnityFramework hedefi) kopyalar, DeclaredAgeRange çatısını zayıf bağlar ve com.apple.developer.declared-age-range yetkisini ekler.
// C# tarafı: Assets/_Oyun/Kod/Cekirdek/YasSinyali.cs (AppleSaglayici).
//
// 2026-12-26: isEligibleForAgeFeatures iOS 26.2'de geldi (Apple belgesi: `var isEligibleForAgeFeatures: Bool { get async throws }`,
// iOS 26.2+); requestAgeRange(ageGates:_:_:in:) iOS 26.0+. Bu yüzden köprü iOS 26.2+ ister; 26.0–26.1'de pencere açılmaz.
// Davranış: iOS 26.2 altında ya da kişi düzenlenen bir bölgede değilse (isEligibleForAgeFeatures == false) hiçbir pencere açmadan
// (-1, -1) döner. Düzenlenen bölgede sistemin paylaşım sayfası açılır (yaş eşikleri 13 ve 18); paylaşılırsa (alt, üst) sınırları,
// paylaşılmazsa ya da hata olursa (-1, -1) döner. Sınır yoksa -1 (alt yoksa 13 altı demektir: alt = 0 gönderilir).
// Geri çağrı ana iş parçacığında yapılır.

import Foundation
import UIKit
#if canImport(DeclaredAgeRange)
import DeclaredAgeRange
#endif

public typealias YasAraligiGeri = @convention(c) (Int32, Int32) -> Void

@_cdecl("YasAraligi_Iste")
public func YasAraligi_Iste(_ geri: @escaping YasAraligiGeri) {
#if canImport(DeclaredAgeRange)
    if #available(iOS 26.2, *) {
        Task { @MainActor in
            let (alt, ust) = await yasAraligiSor()
            geri(alt, ust)
        }
        return
    }
#endif
    DispatchQueue.main.async { geri(-1, -1) }
}

#if canImport(DeclaredAgeRange)
@available(iOS 26.2, *)
@MainActor
private func yasAraligiSor() async -> (Int32, Int32) {
    do {
        let uygun = try await AgeRangeService.shared.isEligibleForAgeFeatures
        guard uygun else { return (-1, -1) }
        guard let vc = ustDenetleyici() else { return (-1, -1) }
        let yanit = try await AgeRangeService.shared.requestAgeRange(ageGates: 13, 18, in: vc)
        switch yanit {
        case let .sharing(aralik):
            // alt sınır yoksa kişi en küçük eşiğin (13) altındadır
            let alt: Int32 = aralik.lowerBound.map { Int32($0) } ?? 0
            let ust: Int32 = aralik.upperBound.map { Int32($0) } ?? -1
            return (alt, ust == -1 && aralik.lowerBound == nil ? 12 : ust)
        case .declinedSharing:
            return (-1, -1)
        @unknown default:
            return (-1, -1)
        }
    } catch {
        return (-1, -1)
    }
}

@MainActor
private func ustDenetleyici() -> UIViewController? {
    let pencere = UIApplication.shared.connectedScenes
        .compactMap { $0 as? UIWindowScene }
        .flatMap { $0.windows }
        .first { $0.isKeyWindow }
    var vc = pencere?.rootViewController
    while let ust = vc?.presentedViewController { vc = ust }
    return vc
}
#endif

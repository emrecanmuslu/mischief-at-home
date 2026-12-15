using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Gerçek sabun baloncuğu (2026-12-15 telefon testi: eski baloncuklar opak beyaz top, "köpük gibi"): tek ortak parçacık sistemi,
    /// kameraya dönük saydam baloncuk dokusu (ince film gökkuşağı kenarı + parıltı; Resources/Efekt). Üflenince hızla çıkar,
    /// havada yavaşlayıp salınarak süzülür, ömrü bitince incecik halka + damlacıkla "pıt" diye patlar. Update yok (Unity
    /// parçacık sistemi), en çok 160 baloncuk. Seviye 6 şişe, Seviye 10/26 halka ve saç kurutma kullanır.
    /// </summary>
    public static class Baloncuk
    {
        static ParticleSystem ps;

        /// 'adet' baloncuk: 'nokta'dan 'hiz' (m/sn) yönünde çıkar; yayilma: hız sapması; boy: çap aralığı (m).
        public static void Ufle(Vector3 nokta, Vector3 hiz, int adet, float yayilma = 0.25f, float boyEnAz = 0.035f, float boyEnCok = 0.085f, bool patlamaSesi = true)
        {
            var s = Sistem(); if (s == null) return;
            var ep = new ParticleSystem.EmitParams { applyShapeToPosition = false, startColor = Color.white };
            for (int i = 0; i < adet; i++)
            {
                ep.position = nokta + Random.insideUnitSphere * 0.03f;
                ep.velocity = hiz + Random.insideUnitSphere * yayilma;
                ep.startSize = Random.Range(boyEnAz, boyEnCok);
                float omur = Random.Range(2.2f, 4.2f); ep.startLifetime = omur;
                s.Emit(ep, 1);
                // patlama sesi: her üç baloncuktan biri, ömrü bitince yaklaşık yerinde (havuzlu 3B ses, kısık, tiz)
                if (patlamaSesi && Random.value < 0.34f)
                {
                    var p = nokta + hiz.normalized * 0.6f + Vector3.up * 0.5f;
                    Tween.Delay(omur, () => Ses.Cal3B(Ses.Tur.Tik, p, 0.18f, Random.Range(1.9f, 2.3f), 6f));
                }
            }
        }

        static ParticleSystem Sistem()
        {
            if (ps != null) return ps;
            var mat = Resources.Load<Material>("Efekt/Baloncuk"); var patMat = Resources.Load<Material>("Efekt/BaloncukPat");
            if (mat == null) return null;
            var g = new GameObject("Baloncuklar"); g.SetActive(false);
            ps = g.AddComponent<ParticleSystem>();
            var m = ps.main; m.playOnAwake = false; m.loop = false; m.maxParticles = 160; m.duration = 1f;
            m.simulationSpace = ParticleSystemSimulationSpace.World; m.startSpeed = 0f; m.gravityModifier = -0.012f; // hafifçe yükselir
            var em = ps.emission; em.enabled = false;
            var sh = ps.shape; sh.enabled = false;
            // havada yavaşlar (üfleme hızı söner), sonra rastgele salınır
            var lv = ps.limitVelocityOverLifetime; lv.enabled = true; lv.limit = 0.22f; lv.dampen = 0.06f;
            var nz = ps.noise; nz.enabled = true; nz.strength = 0.22f; nz.frequency = 0.55f; nz.scrollSpeed = 0.25f; nz.damping = true; nz.quality = ParticleSystemNoiseQuality.Medium;
            // doğarken şişer, sona doğru hafif gerilir (patlamadan önce)
            var sol = ps.sizeOverLifetime; sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.35f), new Keyframe(0.05f, 1f), new Keyframe(0.93f, 1.04f), new Keyframe(1f, 1.14f)));
            var r = g.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Billboard; r.sharedMaterial = mat;
            r.sortMode = ParticleSystemSortMode.Distance; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            r.minParticleSize = 0f; r.maxParticleSize = 0.5f;
            if (patMat != null)
            {
                // patlama: baloncuk boyunda incecik halka + damlacıklar, 0,14 sn'de genişleyip söner
                var pg = new GameObject("Patlama"); pg.transform.SetParent(g.transform, false);
                var pp = pg.AddComponent<ParticleSystem>();
                var pm = pp.main; pm.playOnAwake = false; pm.loop = false; pm.startLifetime = 0.14f; pm.startSpeed = 0f; pm.startSize = 1.05f; pm.maxParticles = 40;
                pm.simulationSpace = ParticleSystemSimulationSpace.World;
                var pe = pp.emission; pe.rateOverTime = 0f; pe.SetBursts(new[] { new ParticleSystem.Burst(0f, 1) });
                var psh = pp.shape; psh.enabled = false;
                var ps2 = pp.sizeOverLifetime; ps2.enabled = true; ps2.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 1.5f));
                var pc = pp.colorOverLifetime; pc.enabled = true;
                var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
                pc.color = gr;
                var pr = pg.GetComponent<ParticleSystemRenderer>(); pr.sharedMaterial = patMat; pr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                var sub = ps.subEmitters; sub.enabled = true; sub.AddSubEmitter(pp, ParticleSystemSubEmitterType.Death, ParticleSystemSubEmitterProperties.InheritSize);
            }
            g.SetActive(true); ps.Play();
            return ps;
        }
    }
}

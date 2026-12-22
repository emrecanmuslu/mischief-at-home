# -*- coding: utf-8 -*-
# Camasir kurutma makinesi (2026-12-22, Seviye 77 / D2-34): "kurutucunun fisini cek" gorevindeki fisli kurutucu. Yan odada (banyo)
# arka duvarda, uclu prizin saginda durur; arkasindan cikan mavi fis kablosu yerde duvar dibinden prizin mavi fisine (Fis2) gider.
# Camasir makinesiyle (esya_modelle.py: CamasirMakinesi) ayni aile: 60 cm genislik, yuvarlak koseli beyaz govde, ust panel; ondan
# ayiran cizgiler: buyuk yuvarlak kapak (kalin cerceve, isli cam, ardinda renkli camasirlar), su haznesi cekmecesi (damla isareti),
# tek buyuk program dugmesi + turuncu sicak hava isareti, altta havalandirma izgarasi. Yerinde durur (suruklenmez, acilmaz).
# Yardimcilar esya_modelle.py'den gelir. Olcu metre, taban z=0, on yuz Blender -Y (Unity -z), orijin taban ortasi.
# Calistir: blender -b --factory-startup --python Araclar/Blender/kurutma_makinesi/uret_kurutma_makinesi.py
#   -> KurutmaMakinesi.fbx (bu klasor), kurutma_makinesi.blend, onizleme/*.png
import bpy, math, os, sys
from mathutils import Vector, Matrix

BURA = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(BURA, '..', 'esya'))
import esya_modelle as em
from esya_modelle import kutu, torna, halka, elips, boru, donustur, birlestir, _one, _oy, temizle

em.CIKIS = BURA

KAPI_Z = 0.42          # kapak merkezi yuksekligi
ON = -0.29             # govde on yuzu

# Kablonun bittigi yer: prizin mavi fisinin (Fis2) kablo ucu, makine orijinine gore (Blender x, y, z).
# Yerlesim: makine yan oda yerel (0.85, 0, 1.27), priz (0.2, 0, 1.4) -> fis ucu (-0.605, 0.195, 0.065).
FIS_UCU = (-0.605, 0.195, 0.065)


def chaikin(P, n=3):
    P = [Vector(p) for p in P]
    for _ in range(n):
        Q = [P[0]]
        for a, b in zip(P, P[1:]): Q += [a * 0.75 + b * 0.25, a * 0.25 + b * 0.75]
        Q.append(P[-1]); P = Q
    return [tuple(p) for p in P]


def kurutma_makinesi():
    # ---- govde: 60 x 58 x 81.5 cm (ayakla 84), kapak arkasinda tambur boslugu
    g = kutu('Govde', (0.6, 0.58, 0.815), (0, 0, 0.025 + 0.4075), 0.12, 4)
    c = torna('kesici', [(0, 0), (0.15, 0), (0.15, 0.42), (0, 0.42)], 40, False); _one(c, 0.09)
    donustur(c, (0, 0, KAPI_Z)); _oy(g, c)
    for sx in (-1, 1):
        for sy in (-1, 1):
            torna('Ayak', [(0, 0), (0.022, 0), (0.025, 0.012), (0.02, 0.03), (0, 0.03)], 10).data.transform(Matrix.Translation((sx * 0.24, sy * 0.22, 0)))
    # tambur: koyu celik, cift cidarli (ic yuzu gorunur); dipte renkli camasirlar (isli camdan secilir)
    o = torna('Tambur', [(0, 0), (0.149, 0), (0.149, 0.37), (0.153, 0.374), (0.153, 0.38), (0.143, 0.38), (0.143, 0.008), (0, 0.008)], 36)
    _one(o, 0.085); donustur(o, (0, 0, KAPI_Z))
    for x, y, z, r, s, ad in ((-0.05, -0.09, -0.088, 0.062, (1.3, 1.2, 0.62), 'Camasir1'), (0.06, -0.04, -0.092, 0.056, (1.25, 1.2, 0.58), 'Camasir2'),
                              (0.0, 0.02, -0.096, 0.07, (1.5, 1.3, 0.52), 'Camasir1'), (0.035, -0.14, -0.078, 0.042, (1.3, 0.9, 0.6), 'Camasir3'),
                              (-0.08, -0.02, -0.07, 0.04, (1.1, 1.3, 0.62), 'Camasir2')):
        elips(ad, r, (x, y, KAPI_Z + z), s, 7, 12, 0)
    # ---- kapak (yerinde, acilmaz): kalin plastik cerceve, ince krom halka, isli cam kubbe, sagda kulp, solda mentese
    o = torna('KapakCerceve', [(0.118, 0.0), (0.178, 0.0), (0.192, 0.008), (0.196, 0.022), (0.19, 0.036), (0.172, 0.046), (0.14, 0.046), (0.124, 0.036),
                        (0.116, 0.018), (0.118, 0.0)], 36)
    _one(o, ON - 0.002); donustur(o, (0, 0, KAPI_Z))
    o = halka('Krom', 0.158, 0.006, 40, 6); _one(o, ON - 0.046); donustur(o, (0, 0, KAPI_Z))
    o = torna('Cam', [(0, -0.026), (0.06, -0.022), (0.1, -0.012), (0.122, 0.0), (0.122, 0.02), (0.1, 0.024), (0.06, 0.03), (0, 0.032)], 32)
    _one(o, ON - 0.004); donustur(o, (0, 0, KAPI_Z))
    kutu('Kulp', (0.028, 0.03, 0.1), (0.186, ON - 0.034, KAPI_Z), 0.6, 3)
    kutu('Mentese', (0.036, 0.026, 0.085), (-0.188, ON - 0.012, KAPI_Z), 0.5, 3)
    # ---- ust panel: tam genislik gri bant
    kutu('Panel', (0.58, 0.016, 0.135), (0, ON - 0.006, 0.755), 0.35, 3)
    # su haznesi cekmecesi (sol) + tutamak oyugu + mavi damla isareti
    kutu('Hazne', (0.2, 0.014, 0.092), (-0.175, ON - 0.015, 0.755), 0.35, 3)
    kutu('HazneKulp', (0.11, 0.006, 0.016), (-0.175, ON - 0.023, 0.728), 0.6, 2)
    o = torna('Damla', [(0, 0), (0.007, 0.0015), (0.0105, 0.007), (0.009, 0.0135), (0.0045, 0.0195), (0, 0.025)], 14)
    donustur(o, (-0.175, ON - 0.0225, 0.752), (0, 0, 0), (1, 0.35, 1))
    # buyuk program dugmesi (sag orta), tutamak, turuncu ibre; cevresinde program noktalari
    DX, DZ = 0.115, 0.755
    o = torna('Dugme', [(0, 0), (0.046, 0), (0.047, 0.006), (0.044, 0.024), (0.038, 0.031), (0, 0.032)], 32); _one(o, ON - 0.014); donustur(o, (DX, 0, DZ))
    kutu('Tutamak', (0.016, 0.022, 0.072), (DX, ON - 0.05, DZ), 0.6, 3)
    kutu('Ibre', (0.007, 0.006, 0.022), (DX, ON - 0.062, DZ + 0.022), 0.5, 2)
    for i in range(7):
        a = math.radians(-120 + i * 40)
        kutu('Cizgi', (0.006, 0.004, 0.006), (DX + math.sin(a) * 0.058, ON - 0.0145, DZ + math.cos(a) * 0.058), 0.3, 1)
    # iki kucuk dugme + yesil isik (dugmenin solunda)
    for x in (-0.005, 0.03):
        o = torna('Dugme2', [(0, 0), (0.011, 0), (0.011, 0.005), (0.008, 0.009), (0, 0.01)], 14); _one(o, ON - 0.014); donustur(o, (x, 0, 0.74))
    elips('Isik', 0.0065, (0.012, ON - 0.0145, 0.785), (1, 0.6, 1), 6, 12, 0)
    # sicak hava isareti (sagda): uc kivrik turuncu dalga
    for k in (-1, 0, 1):
        P = [(0.235 + k * 0.016 + math.sin(t * math.pi * 1.6) * 0.0045, ON - 0.0145, 0.728 + t * 0.052) for t in [i / 8 for i in range(9)]]
        boru('Isi', P, 0.0032, 6)
    # ---- alt havalandirma izgarasi (kurutucuyu camasir makinesinden ayirir)
    for i in range(5):
        kutu('Izgara', (0.34, 0.008, 0.009), (0, ON - 0.002, 0.065 + i * 0.022), 0.3, 1)
    # ---- arkadan cikan fis kablosu: arka yuzde lastik cikis, yerde duvar dibinden prizin mavi fisine
    elips('KabloCikis', 0.016, (-0.17, 0.292, 0.11), (1, 0.6, 1), 6, 8, 0)
    fx, fy, fz = FIS_UCU
    P = [(fx - 0.003, fy - 0.01, fz + 0.004), (fx + 0.005, fy + 0.02, fz - 0.015), (fx + 0.015, fy + 0.045, 0.024), (fx + 0.035, 0.262, 0.0068),
         (-0.52, 0.285, 0.0068), (-0.44, 0.300, 0.0068), (-0.33, 0.304, 0.0068), (-0.23, 0.305, 0.0072), (-0.19, 0.305, 0.03),
         (-0.175, 0.302, 0.075), (-0.17, 0.296, 0.105)]
    boru('Kablo', chaikin(P, 2), 0.0065, 6)
    for ad in ('Govde', 'Ayak', 'Cizgi', 'Dugme2', 'Isi', 'Izgara', 'Camasir1', 'Camasir2'): birlestir(ad)


# onizleme renkleri (yalniz .blend ve onizleme goruntusu icin; FBX malzemesiz cikar, Unity'de SahneKurucu boyar)
RENK = {
    'Govde': (0.95, 0.95, 0.94), 'Ayak': (0.25, 0.25, 0.27), 'Tambur': (0.42, 0.43, 0.46), 'Camasir1': (0.92, 0.56, 0.38),
    'Camasir2': (0.45, 0.62, 0.82), 'Camasir3': (0.96, 0.86, 0.55), 'KapakCerceve': (0.86, 0.87, 0.88), 'Krom': (0.78, 0.8, 0.83),
    'Cam': (0.32, 0.36, 0.42), 'Kulp': (0.6, 0.62, 0.66), 'Mentese': (0.6, 0.62, 0.66), 'Panel': (0.82, 0.84, 0.86),
    'Hazne': (0.92, 0.92, 0.91), 'HazneKulp': (0.6, 0.62, 0.66), 'Damla': (0.36, 0.62, 0.86), 'Dugme': (0.6, 0.62, 0.66),
    'Tutamak': (0.72, 0.74, 0.77), 'Ibre': (0.92, 0.5, 0.28), 'Cizgi': (0.35, 0.36, 0.4), 'Dugme2': (0.6, 0.62, 0.66),
    'Isik': (0.95, 0.62, 0.3), 'Isi': (0.92, 0.5, 0.28), 'Izgara': (0.55, 0.57, 0.6), 'KabloCikis': (0.3, 0.31, 0.33),
    'Kablo': (0.24, 0.56, 0.84),
}


def boya():
    for o in bpy.context.scene.objects:
        if o.type != 'MESH': continue
        ad = o.name.split('.')[0]; r = RENK.get(ad, (0.8, 0.8, 0.8))
        m = bpy.data.materials.new('M_' + ad); m.diffuse_color = (*r, 1); m.use_nodes = True
        b = m.node_tree.nodes.get('Principled BSDF')
        if b: b.inputs['Base Color'].default_value = (*r, 1); b.inputs['Roughness'].default_value = 0.5
        o.data.materials.clear(); o.data.materials.append(m)


def onizle():
    sc = bpy.context.scene
    sc.render.engine = 'BLENDER_WORKBENCH'; sc.display.shading.light = 'STUDIO'; sc.display.shading.color_type = 'MATERIAL'
    sc.display.shading.show_shadows = True; sc.display.shading.show_cavity = True
    sc.render.resolution_x = 900; sc.render.resolution_y = 900; sc.render.film_transparent = False
    sc.world = bpy.data.worlds.new('W') if sc.world is None else sc.world
    cam = bpy.data.objects.new('Kam', bpy.data.cameras.new('Kam')); sc.collection.objects.link(cam); sc.camera = cam
    cam.data.lens = 50
    os.makedirs(os.path.join(BURA, 'onizleme'), exist_ok=True)
    hedef = Vector((-0.15, 0, 0.38))
    for ad, yer in (('on34', (-1.35, -2.0, 1.35)), ('on', (0.0, -2.4, 0.7)), ('kablo', (-1.4, -0.7, 0.9)), ('kam2', (-2.4, -2.9, 2.6))):
        cam.location = yer; d = hedef - Vector(yer); cam.rotation_euler = d.to_track_quat('-Z', 'Y').to_euler()
        sc.render.filepath = os.path.join(BURA, 'onizleme', 'KurutmaMakinesi_' + ad + '.png')
        bpy.ops.render.render(write_still=True)
    bpy.data.objects.remove(cam, do_unlink=True)


if __name__ == '__main__':
    temizle(); kurutma_makinesi()
    tri = 0
    dg = bpy.context.evaluated_depsgraph_get()
    for o in bpy.context.scene.objects:
        me = o.evaluated_get(dg).to_mesh(); me.calc_loop_triangles(); tri += len(me.loop_triangles); o.evaluated_get(dg).to_mesh_clear()
    em.disa_aktar('KurutmaMakinesi')
    print('[ucgen] KurutmaMakinesi', tri, 'ucgen,', len(bpy.context.scene.objects), 'parca')
    for o in sorted(bpy.context.scene.objects, key=lambda o: o.name):
        me = o.evaluated_get(dg).to_mesh(); me.calc_loop_triangles(); print('   ', o.name, len(me.loop_triangles)); o.evaluated_get(dg).to_mesh_clear()
    boya(); onizle()
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(BURA, 'kurutma_makinesi.blend'))

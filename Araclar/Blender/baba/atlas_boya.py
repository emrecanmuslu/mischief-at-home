# baba atlasını yeniden boya: şerit bölgesi -> hedef renk (parlaklık değişimi korunur)
from PIL import Image
import sys, json
def boya(src, dst, harita):
    im=Image.open(src).convert('RGB'); px=im.load()
    for (x0,y0,x1,y1),hedef in harita:
        bolge=[sum(px[x,y])/3 for x in range(x0,x1,8) for y in range(y0,y1,8)]; ort=sum(bolge)/len(bolge) or 1
        for x in range(x0,x1):
            for y in range(y0,y1):
                r,g,b=px[x,y]; k=((r+g+b)/3)/ort; k=0.75+0.25*k if ort>200 else k
                px[x,y]=tuple(max(0,min(255,int(c*k))) for c in hedef)
    im.save(dst)
if __name__=='__main__':
    boya(sys.argv[1], sys.argv[2], [tuple(map(tuple,h)) for h in json.loads(sys.argv[3])])

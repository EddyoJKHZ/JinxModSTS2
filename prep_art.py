#!/usr/bin/env python3
"""
prep_art.py - turn ONE source image into every size/file the Jinx mod needs.

Usage (run from anywhere; point --mod at the folder that contains 'images'):
  python prep_art.py card   jinx_strike   my_art.png
  python prep_art.py power  fishbones_power my_icon.png
  python prep_art.py relic  trusty_guns   my_relic.png
  python prep_art.py potion jinx_fizzy_pop my_potion.png

Default --mod is  JinxMod/JinxMod  (relative to where you run it, i.e. the project root).
Needs Pillow:  pip install pillow
"""
import argparse, os, sys
from PIL import Image, ImageFilter

def load(p): return Image.open(p).convert("RGBA")

def cover(im, w, h):
    """Scale to fill w x h, then center-crop (no stretching)."""
    s = max(w / im.width, h / im.height)
    im = im.resize((max(w, round(im.width * s)), max(h, round(im.height * s))), Image.LANCZOS)
    l, t = (im.width - w) // 2, (im.height - h) // 2
    return im.crop((l, t, l + w, t + h))

def contain(im, w, h):
    """Scale to fit inside w x h on a transparent canvas (no stretching)."""
    s = min(w / im.width, h / im.height)
    im = im.resize((max(1, round(im.width * s)), max(1, round(im.height * s))), Image.LANCZOS)
    out = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    out.paste(im, ((w - im.width) // 2, (h - im.height) // 2), im)
    return out

def silhouette(im, grow):
    """Solid white copy of the image's shape, grown by `grow` px (matches the template outlines)."""
    a = im.getchannel("A").point(lambda v: 255 if v > 20 else 0)
    if grow > 0:
        a = a.filter(ImageFilter.MaxFilter(grow * 2 + 1))
    white = Image.new("RGBA", im.size, (255, 255, 255, 255))
    white.putalpha(a)
    return white

def save(im, path):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    im.save(path)
    print("wrote", path, im.size)

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("kind", choices=["card", "power", "relic", "potion"])
    ap.add_argument("name", help="lowercase id WITHOUT mod prefix, e.g. jinx_strike")
    ap.add_argument("src")
    ap.add_argument("--mod", default=os.path.join("JinxMod", "JinxMod"))
    a = ap.parse_args()
    img = os.path.join(a.mod, "images")
    if not os.path.isdir(img):
        sys.exit(f"Can't find {img}. Run from the project root or pass --mod.")
    n, src = a.name.lower(), load(a.src)

    if a.kind == "card":
        big = cover(src, 1000, 760)
        save(big, os.path.join(img, "card_portraits", "big", n + ".png"))
        save(big.resize((250, 190), Image.LANCZOS), os.path.join(img, "card_portraits", n + ".png"))
    elif a.kind == "power":
        save(contain(src, 256, 256), os.path.join(img, "powers", "big", n + ".png"))
        save(contain(src, 64, 64), os.path.join(img, "powers", n + ".png"))
    elif a.kind == "relic":
        big, small = contain(src, 256, 256), contain(src, 94, 94)
        save(big, os.path.join(img, "relics", "big", n + ".png"))
        save(small, os.path.join(img, "relics", n + ".png"))
        save(silhouette(small, 1), os.path.join(img, "relics", n + "_outline.png"))
    elif a.kind == "potion":
        p = contain(src, 256, 256)
        save(p, os.path.join(img, "potions", n + ".png"))
        save(silhouette(p, 6), os.path.join(img, "potions", "outline", n + ".png"))

if __name__ == "__main__":
    main()

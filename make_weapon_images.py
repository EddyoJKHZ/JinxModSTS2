from PIL import Image
import argparse

ap = argparse.ArgumentParser()
ap.add_argument("powpow")
ap.add_argument("fishbones")
ap.add_argument("--powpow-scale", type=float, default=1.0)
ap.add_argument("--fish-scale", type=float, default=1.0)
ap.add_argument("--combat", default=r"JinxMod\images\combat\jinx_combat.png")
ap.add_argument("--out", default=r"JinxMod\images\combat")
a = ap.parse_args()

H = Image.open(a.combat).height

def make(src, scale, name):
    im = Image.open(src).convert("RGBA")
    im = im.crop(im.getbbox())                        # trim empty edges
    h = round(H * scale)                              # her height inside the canvas
    w = round(im.width * h / im.height)
    im = im.resize((w, h), Image.LANCZOS)
    canvas = Image.new("RGBA", (w, H), (0, 0, 0, 0))  # canvas is always H tall
    canvas.paste(im, (0, H - h))                      # feet stay at the bottom
    canvas.save(rf"{a.out}\{name}")
    print("wrote", name, w, "x", H, "(she is", h, "tall)")

make(a.powpow, a.powpow_scale, "jinx_powpow.png")
make(a.fishbones, a.fish_scale, "jinx_fishbones.png")
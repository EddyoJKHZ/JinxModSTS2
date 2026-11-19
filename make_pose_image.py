from PIL import Image
import argparse

ap = argparse.ArgumentParser()
ap.add_argument("src")
ap.add_argument("--name", default="jinx_zapper.png")
ap.add_argument("--scale", type=float, default=1.0)
ap.add_argument("--combat", default=r"JinxMod\images\combat\jinx_combat.png")
ap.add_argument("--out", default=r"JinxMod\images\combat")
a = ap.parse_args()

H = Image.open(a.combat).height
im = Image.open(a.src).convert("RGBA")
im = im.crop(im.getbbox())
h = round(H * a.scale)
w = round(im.width * h / im.height)
im = im.resize((w, h), Image.LANCZOS)
canvas = Image.new("RGBA", (w, H), (0, 0, 0, 0))
canvas.paste(im, (0, H - h))
canvas.save(rf"{a.out}\{a.name}")
print("wrote", a.name, w, "x", H, "(she is", h, "tall)")
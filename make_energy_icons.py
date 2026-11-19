from PIL import Image
import sys

src = Image.open(sys.argv[1]).convert("RGBA")
for name, size in (("big_energy.png", 74), ("text_energy.png", 24)):
    out = src.resize((size, size), Image.LANCZOS)
    out.save(rf"JinxMod\images\charui\{name}")
    print("wrote", name, size)
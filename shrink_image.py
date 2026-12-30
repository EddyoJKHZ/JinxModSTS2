import sys, os, shutil
from PIL import Image

path = sys.argv[1] if len(sys.argv) > 1 else "image.png"
backup = os.path.splitext(path)[0] + "_original.png"
if not os.path.exists(backup):
    shutil.copy(path, backup)

im = Image.open(backup).convert("RGB")
w = 1280
while True:
    t = im.copy()
    t.thumbnail((w, w))
    t.save(path, optimize=True)
    size = os.path.getsize(path)
    print(f"{t.size[0]}x{t.size[1]}  {size/1024:.0f} KB")
    if size < 900_000 or w < 400:
        break
    w -= 160
print("Done. Final size:", f"{os.path.getsize(path)/1024:.0f} KB")

from PIL import Image, ImageDraw, ImageFilter

SRC = "jinx_map_marker.jpg"                      # your downloaded image
OUT = r"JinxMod/images/charui/map_marker_char_name.png"
TOL = 40        # how different from the background a pixel may be and still be removed (raise if white specks remain)

im = Image.open(SRC).convert("RGBA")
w, h = im.size
for pt in [(0, 0), (w - 1, 0), (0, h - 1), (w - 1, h - 1)]:
    ImageDraw.floodfill(im, pt, (0, 0, 0, 0), thresh=TOL)

# trim a 1px halo left by JPEG compression
a = im.getchannel("A").filter(ImageFilter.MinFilter(3))
im.putalpha(a)

# crop to the subject, centre it, and fit it into 128x128 with a small margin
im = im.crop(im.getchannel("A").getbbox())
side = max(im.size)
sq = Image.new("RGBA", (side, side), (0, 0, 0, 0))
sq.paste(im, ((side - im.width) // 2, (side - im.height) // 2))
sq = sq.resize((116, 116), Image.LANCZOS)
final = Image.new("RGBA", (128, 128), (0, 0, 0, 0))
final.paste(sq, (6, 6))
final.save(OUT)
print("saved", OUT)
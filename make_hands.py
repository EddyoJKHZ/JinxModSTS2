# Jinx's hand for the multiplayer relic screen. 400x800 canvas, arm enters from the bottom.
# Pointing: fingertip at (163,10). Fight poses: wrist at about y=600 (the shake pivot is (197,600)).
# Style after Jinx's reference: black fingerless glove, gold knuckle studs, thin fingers with
# rounded nails (pink/blue), purple ribbed sleeve.
from PIL import Image, ImageDraw
import math, sys, os
S = 3
W, H = 400, 800
OUT = sys.argv[1] if len(sys.argv) > 1 else "."

SKIN=(246,226,206,255); SHADE=(214,184,160,255); LINE=(34,22,42,255)
GLOVE=(58,54,68,255); GLOVE_HI=(84,78,98,255); GLOVE_D=(40,36,50,255); GOLD=(222,176,70,255)
PURPLE=(132,96,176,255); PURPLE_D=(98,66,140,255)
PINK=(238,100,160,255); BLUE=(70,160,205,255); TEAL=(70,196,190,255)
OL = 6
FW = 26                                   # finger width
NAIL = {"index":PINK, "middle":BLUE, "ring":PINK, "pinky":BLUE, "thumb":TEAL}

def P(p): return (p[0]*S, p[1]*S)

def capsule(d, a, b, w, fill, grow=0):
    r = (w/2 + grow) * S
    d.line([P(a), P(b)], fill=fill, width=int(2*r))
    for c in (a, b):
        x, y = P(c); d.ellipse((x-r, y-r, x+r, y+r), fill=fill)

def rrect(d, box, r, fill, grow=0):
    x0,y0,x1,y1 = [v*S for v in box]; g = grow*S
    d.rounded_rectangle((x0-g, y0-g, x1+g, y1+g), radius=r*S+g, fill=fill)

def circle(d, c, r, fill):
    x, y = P(c); rr = r*S
    d.ellipse((x-rr, y-rr, x+rr, y+rr), fill=fill)

def along(base, ang, dist):
    a = math.radians(ang)
    return (base[0] + dist*math.sin(a), base[1] - dist*math.cos(a))

def nail(d, tip, ang, color, w=17, grow=0):
    # rounded almond nail on the end of the finger: a short capsule that sits a little past the fingertip
    capsule(d, along(tip, ang, -9), along(tip, ang, 9), w, color, grow=grow)

def render(pose):
    point = (pose == "point")
    cx = 220 if point else 200            # glove centre (pointing: index finger lands on x=163)
    L = {"index":142, "middle":158, "ring":146, "pinky":116}
    if point:
        wy = 33 + L["index"] + (170-14)   # fingertip centre at y=33, so the nail's outer edge is at y~10
    else:
        wy = 600
    ptop = wy - 170
    xs = {"index":cx-57, "middle":cx-19, "ring":cx+19, "pinky":cx+57}
    ang = {"index":-6, "middle":-1, "ring":4, "pinky":10}
    if pose == "paper":
        ext = ["index","middle","ring","pinky"]
    elif pose == "rock":
        ext = []
    elif pose == "scissors":
        ext = ["index","middle"]; ang.update({"index":-9, "middle":9})
    else:
        ext = ["index"]; ang["index"] = 0

    fingers = [(n, (xs[n], ptop+14), ang[n], L[n]) for n in xs if n in ext]
    curled = [n for n in xs if n not in ext]

    # thumb: (base, angle, length)
    th = {"paper":((cx-58, wy-48), -50, 92), "point":((cx-60, wy-60), -28, 78),
          "scissors":((cx-60, wy-62), -22, 70), "rock":((cx-60, wy-62), -12, 62)}[pose]
    th_base, th_ang, th_len = th
    th_tip = along(th_base, th_ang, th_len)

    tube = (cx-50, wy-30, cx+52, wy+96)
    sleeve_top = wy + 86
    sleeve = (cx-68, sleeve_top, cx+70, 830)
    palm = (cx-77, ptop, cx+77, wy)

    img = Image.new("RGBA", (W*S, H*S), (0,0,0,0))
    d = ImageDraw.Draw(img)

    # ---- outlines ----
    for n, b, a, ln in fingers:
        t = along(b, a, ln)
        capsule(d, b, t, FW if n != "pinky" else FW-3, LINE, grow=OL)
    capsule(d, th_base, th_tip, 30, LINE, grow=OL)
    rrect(d, palm, 30, LINE, grow=OL)
    rrect(d, tube, 10, LINE, grow=OL)
    rrect(d, sleeve, 10, LINE, grow=OL)
    for n in curled:
        x = xs[n]; rrect(d, (x-16, ptop-38, x+16, ptop+16), 15, LINE, grow=OL)
    for n, b, a, ln in fingers:
        nail(d, along(b, a, ln), a, LINE, grow=3)
    nail(d, th_tip, th_ang, LINE, w=17, grow=3)

    # ---- fills ----
    for n, b, a, ln in fingers:
        t = along(b, a, ln)
        capsule(d, b, t, FW if n != "pinky" else FW-3, SKIN)
        for f in (0.45, 0.75):
            c = (b[0]+(t[0]-b[0])*f, b[1]+(t[1]-b[1])*f)
            capsule(d, (c[0]-8, c[1]), (c[0]+8, c[1]), 3, SHADE)
        nail(d, t, a, NAIL[n])
    capsule(d, th_base, th_tip, 30, SKIN)
    nail(d, th_tip, th_ang, TEAL)
    for n in curled:
        x = xs[n]
        rrect(d, (x-16, ptop-38, x+16, ptop+16), 15, SKIN)
        capsule(d, (x-8, ptop-12), (x+8, ptop-12), 3, SHADE)
    rrect(d, tube, 10, GLOVE)
    rrect(d, palm, 30, GLOVE)
    rrect(d, (cx-69, ptop+8, cx+69, ptop+26), 9, GLOVE_HI)
    rrect(d, (cx-56, sleeve_top-18, cx+58, sleeve_top+2), 6, GLOVE_HI)
    rrect(d, sleeve, 10, PURPLE)
    x = sleeve[0] + 12
    while x < sleeve[2] - 6:
        capsule(d, (x, sleeve_top+8), (x, 830), 4, PURPLE_D); x += 14
    for n in xs:
        sx, sy = xs[n], ptop + 34
        circle(d, (sx, sy), 10, LINE); circle(d, (sx, sy), 8, GOLD); circle(d, (sx-2, sy-2), 3, (255,236,170,255))
    for sx in (cx-38, cx, cx+38):
        capsule(d, (sx, ptop+58), (sx, ptop+120), 3, GLOVE_D)
    capsule(d, (cx-60, wy-26), (cx+60, wy-26), 3, GLOVE_D)
    return img.resize((W, H), Image.LANCZOS)

if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    for pose, name in (("point","pointing"),("rock","rock"),("paper","paper"),("scissors","scissors")):
        render(pose).save(os.path.join(OUT, f"jinx_arm_{name}.png"))
        print("saved", name)

import argparse, os, shutil
from PIL import Image

ap = argparse.ArgumentParser()
ap.add_argument("src", help="your transparent PNG of Jinx")
ap.add_argument("--height", type=float, default=400, help="height in game units (try 300-500)")
ap.add_argument("--flip", action="store_true", help="mirror the picture (use if she faces left)")
ap.add_argument("--breath", type=float, default=0.02, help="breathing stretch, 0.02 = 2 percent (0 turns it off)")
ap.add_argument("--sway", type=float, default=0.012, help="sideways sway in radians (0 turns it off)")
ap.add_argument("--period", type=float, default=3.2, help="seconds for one full breath")
ap.add_argument("--mod", default="JinxMod")
a = ap.parse_args()

w, h = Image.open(a.src).size
s = a.height / h
bw = w * s * 0.8
os.makedirs(os.path.join(a.mod, "images", "combat"), exist_ok=True)
os.makedirs(os.path.join(a.mod, "scenes"), exist_ok=True)
shutil.copyfile(a.src, os.path.join(a.mod, "images", "combat", "jinx_combat.png"))

P, q = a.period, a.period / 4
sx, sy = s * (1 - a.breath / 2), s * (1 + a.breath)
flip = "\nflip_h = true" if a.flip else ""

scene = f'''[gd_scene load_steps=5 format=3]

[ext_resource type="Texture2D" path="res://JinxMod/images/combat/jinx_combat.png" id="1_tex"]

[sub_resource type="Animation" id="Animation_idle"]
resource_name = "idle"
length = {P:.2f}
loop_mode = 1
tracks/0/type = "value"
tracks/0/imported = false
tracks/0/enabled = true
tracks/0/path = NodePath("Visuals/Sprite:scale")
tracks/0/interp = 1
tracks/0/loop_wrap = true
tracks/0/keys = {{
"times": PackedFloat32Array(0, {P / 2:.2f}, {P:.2f}),
"transitions": PackedFloat32Array(-2, -2, -2),
"update": 0,
"values": [Vector2({s:.5f}, {s:.5f}), Vector2({sx:.5f}, {sy:.5f}), Vector2({s:.5f}, {s:.5f})]
}}
tracks/1/type = "value"
tracks/1/imported = false
tracks/1/enabled = true
tracks/1/path = NodePath("Visuals/Sprite:rotation")
tracks/1/interp = 1
tracks/1/loop_wrap = true
tracks/1/keys = {{
"times": PackedFloat32Array(0, {q:.2f}, {2 * q:.2f}, {3 * q:.2f}, {P:.2f}),
"transitions": PackedFloat32Array(-2, -2, -2, -2, -2),
"update": 0,
"values": [0.0, {a.sway:.4f}, 0.0, {-a.sway:.4f}, 0.0]
}}

[sub_resource type="Animation" id="Animation_die"]
resource_name = "die"
length = 1.1
tracks/0/type = "value"
tracks/0/imported = false
tracks/0/enabled = true
tracks/0/path = NodePath("Visuals/Sprite:rotation")
tracks/0/interp = 1
tracks/0/loop_wrap = false
tracks/0/keys = {{
"times": PackedFloat32Array(0, 0.1, 1.0),
"transitions": PackedFloat32Array(1, 2, 1),
"update": 0,
"values": [0.0, 0.07, -1.5]
}}
tracks/1/type = "value"
tracks/1/imported = false
tracks/1/enabled = true
tracks/1/path = NodePath("Visuals/Sprite:scale")
tracks/1/interp = 1
tracks/1/loop_wrap = false
tracks/1/keys = {{
"times": PackedFloat32Array(0, 1.0),
"transitions": PackedFloat32Array(1, 1),
"update": 0,
"values": [Vector2({s:.5f}, {s:.5f}), Vector2({s:.5f}, {s:.5f})]
}}
tracks/2/type = "value"
tracks/2/imported = false
tracks/2/enabled = true
tracks/2/path = NodePath("Visuals/Sprite:modulate")
tracks/2/interp = 1
tracks/2/loop_wrap = false
tracks/2/keys = {{
"times": PackedFloat32Array(0, 1.0),
"transitions": PackedFloat32Array(1, 1),
"update": 0,
"values": [Color(1, 1, 1, 1), Color(0.55, 0.55, 0.62, 1)]
}}

[sub_resource type="AnimationLibrary" id="AnimationLibrary_idle"]
_data = {{
"idle": SubResource("Animation_idle"),
"die": SubResource("Animation_die")
}}

[node name="JinxVisuals" type="Node2D"]

[node name="Visuals" type="Node2D" parent="."]
unique_name_in_owner = true

[node name="Sprite" type="Sprite2D" parent="Visuals"]
scale = Vector2({s:.5f}, {s:.5f})
texture = ExtResource("1_tex")
offset = Vector2(0, {-h / 2:.1f}){flip}

[node name="Bounds" type="Control" parent="."]
unique_name_in_owner = true
layout_mode = 3
anchors_preset = 0
offset_left = {-bw / 2:.1f}
offset_top = {-a.height:.1f}
offset_right = {bw / 2:.1f}
offset_bottom = 0.0

[node name="IntentPos" type="Marker2D" parent="."]
unique_name_in_owner = true
position = Vector2(0, {-a.height - 20:.1f})

[node name="CenterPos" type="Marker2D" parent="."]
unique_name_in_owner = true
position = Vector2(0, {-a.height / 2:.1f})

[node name="AnimationPlayer" type="AnimationPlayer" parent="."]
libraries = {{
"": SubResource("AnimationLibrary_idle")
}}
autoplay = "idle"
'''
with open(os.path.join(a.mod, "scenes", "jinx_visuals.tscn"), "w", newline="\n") as f:
    f.write(scene)
print("wrote scene for a", a.height, "unit tall Jinx")

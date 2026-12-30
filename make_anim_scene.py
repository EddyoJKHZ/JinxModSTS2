# Generates JinxMod/scenes/jinx_visuals.tscn with an AnimatedSprite2D ("Anim") that plays the cut-out clips.
import os,glob
ROOT=os.path.dirname(os.path.abspath(__file__))
ANIM=os.path.join(ROOT,'JinxMod/images/combat/anim')
AX,AY=334,458           # feet anchor inside each frame (pixels)
LOOPS={'idle1','idle2'}
NAMES={'idle1':'shop_idle','idle2':'idle'}   # clip folder -> animation name
clips=sorted(d for d in os.listdir(ANIM) if os.path.isdir(os.path.join(ANIM,d)))
ext=[];frames={}
n=1
for c in clips:
    ids=[]
    for f in sorted(glob.glob(f'{ANIM}/{c}/*.png')):
        ext.append(f'[ext_resource type="Texture2D" path="res://JinxMod/images/combat/anim/{c}/{os.path.basename(f)}" id="f{n}"]')
        ids.append(f'f{n}');n+=1
    frames[c]=ids
sf=[]
for c in clips:
    fr=', '.join('{\n"duration": 1.0,\n"texture": ExtResource("%s")\n}'%i for i in frames[c])
    sf.append('{\n"frames": [%s],\n"loop": %s,\n"name": &"%s",\n"speed": 20.0\n}'%(fr,'true' if c in LOOPS else 'false',NAMES.get(c,c)))
steps=len(ext)+2
LEGACY='''
[sub_resource type="Animation" id="Animation_idle"]
resource_name = "idle"
length = 3.20
loop_mode = 1
tracks/0/type = "value"
tracks/0/imported = false
tracks/0/enabled = true
tracks/0/path = NodePath("Visuals/Sprite:scale")
tracks/0/interp = 1
tracks/0/loop_wrap = true
tracks/0/keys = {
"times": PackedFloat32Array(0, 1.60, 3.20),
"transitions": PackedFloat32Array(-2, -2, -2),
"update": 0,
"values": [Vector2(0.23768, 0.23768), Vector2(0.23530, 0.24243), Vector2(0.23768, 0.23768)]
}

[sub_resource type="Animation" id="Animation_die"]
resource_name = "die"
length = 1.1
tracks/0/type = "value"
tracks/0/imported = false
tracks/0/enabled = true
tracks/0/path = NodePath("Visuals/Sprite:rotation")
tracks/0/interp = 1
tracks/0/loop_wrap = false
tracks/0/keys = {
"times": PackedFloat32Array(0, 0.1, 1.0),
"transitions": PackedFloat32Array(1, 2, 1),
"update": 0,
"values": [0.0, 0.07, -1.5]
}

[sub_resource type="AnimationLibrary" id="AnimationLibrary_idle"]
_data = {
"idle": SubResource("Animation_idle"),
"die": SubResource("Animation_die")
}
'''
out=f'''[gd_scene load_steps={steps+6} format=3]

[ext_resource type="Texture2D" path="res://JinxMod/images/combat/jinx_combat.png" id="1_tex"]
'''+'\n'.join(ext)+'''

[sub_resource type="SpriteFrames" id="SpriteFrames_jinx"]
animations = ['''+', '.join(sf)+''']
'''+LEGACY+'''

[node name="JinxVisuals" type="Node2D"]

[node name="Visuals" type="Node2D" parent="."]
unique_name_in_owner = true

[node name="Sprite" type="Sprite2D" parent="Visuals"]
visible = false
scale = Vector2(0.23768, 0.23768)
texture = ExtResource("1_tex")
offset = Vector2(0, -568.0)

[node name="Anim" type="AnimatedSprite2D" parent="Visuals"]
sprite_frames = SubResource("SpriteFrames_jinx")
animation = &"idle"
autoplay = "idle"
centered = false
offset = Vector2(-%d, -%d)

[node name="Bounds" type="Control" parent="."]
unique_name_in_owner = true
layout_mode = 3
anchors_preset = 0
offset_left = -83.7
offset_top = -270.0
offset_right = 83.7
offset_bottom = 0.0

[node name="IntentPos" type="Marker2D" parent="."]
unique_name_in_owner = true
position = Vector2(0, -290.0)

[node name="CenterPos" type="Marker2D" parent="."]
unique_name_in_owner = true
position = Vector2(0, -135.0)

[node name="AnimationPlayer" type="AnimationPlayer" parent="."]
libraries = {
"": SubResource("AnimationLibrary_idle")
}
'''%(AX,AY)
open(os.path.join(ROOT,'JinxMod/scenes/jinx_visuals.tscn'),'w').write(out)
print('frames',n-1)

# ---- Shop scene: only the calm idle, converted by BaseLib into the game's merchant character ----
MS=1.25   # shop size multiplier (tweak)
ids=frames['idle1']
ext2=[f'[ext_resource type="Texture2D" path="res://JinxMod/images/combat/anim/idle1/{i:03d}.png" id="m{i}"]' for i in range(len(ids))]
fr2=', '.join('{\n"duration": 1.0,\n"texture": ExtResource("m%d")\n}'%i for i in range(len(ids)))
m=f'''[gd_scene load_steps={len(ids)+2} format=3]

'''+'\n'.join(ext2)+f'''

[sub_resource type="SpriteFrames" id="SpriteFrames_shop"]
animations = [{{
"frames": [{fr2}],
"loop": true,
"name": &"shop_idle",
"speed": 20.0
}}]

[node name="JinxMerchant" type="Node2D"]

[node name="Anim" type="AnimatedSprite2D" parent="."]
scale = Vector2({MS}, {MS})
sprite_frames = SubResource("SpriteFrames_shop")
animation = &"shop_idle"
autoplay = "shop_idle"
centered = false
offset = Vector2(-{AX}, -{AY})
'''
open(os.path.join(ROOT,'JinxMod/scenes/jinx_merchant.tscn'),'w').write(m)
print('merchant frames',len(ids))

# Generates JinxMod/skins/<skin>_frames.tres from JinxMod/images/combat/anim_<skin>/<clip>/NNN.png
# usage: python3 make_skin_frames.py arcane
import os,glob,sys
ROOT=os.path.dirname(os.path.abspath(__file__))
skin=sys.argv[1]
base=os.path.join(ROOT,f'JinxMod/images/combat/anim_{skin}')
LOOPS={'idle','shop_idle'}
ALIASES={'zapper':['zapper1','zapper2'],'hit':['block']}   # one folder can feed several animation names
ext=[];ids={};n=1
for clip in sorted(d for d in os.listdir(base) if os.path.isdir(os.path.join(base,d))):
    ids[clip]=[]
    for f in sorted(glob.glob(f'{base}/{clip}/*.png')):
        ext.append(f'[ext_resource type="Texture2D" path="res://JinxMod/images/combat/anim_{skin}/{clip}/{os.path.basename(f)}" id="f{n}"]')
        ids[clip].append(f'f{n}');n+=1
anims=[]
for clip,fr in ids.items():
    for name in ALIASES.get(clip,[clip]):
        frames=', '.join('{\n"duration": 1.0,\n"texture": ExtResource("%s")\n}'%i for i in fr)
        anims.append('{\n"frames": [%s],\n"loop": %s,\n"name": &"%s",\n"speed": 20.0\n}'%(frames,'true' if name in LOOPS else 'false',name))
out=f'[gd_resource type="SpriteFrames" load_steps={len(ext)+1} format=3]\n\n'+'\n'.join(ext)+'\n\n[resource]\nanimations = ['+', '.join(anims)+']\n'
open(os.path.join(ROOT,f'JinxMod/skins/{skin}_frames.tres'),'w').write(out)
print(skin,'frames',n-1,'animations',len(anims))

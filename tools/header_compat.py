# names Decomp emits that the stock headers lack
for _i in range(64, 1000):
    globals().setdefault("pos%d" % _i, _i); globals().setdefault("s%d" % _i, _i); globals().setdefault("reg%d" % _i, reg0 + _i)
from header_skills import *
import header_skills as _h
for _k in [k for k in dir(_h) if k.startswith("knows_") and k.endswith("_1")]:
    for _i in range(11, 16): globals()[_k[:-1] + str(_i)] = getattr(_h, _k) * _i
party_set_marshall = 1604
pf_town, pf_castle, pf_village = 0x406400, 0x405400, 0x204400
sokf_weapon_knock_back_collision = 0x10000000
from header_music import *
from header_parties import *
from header_skins import *
from header_scene_props import *
from header_mission_templates import *
from header_items import *
from header_presentations import *

import json, sys
from PIL import Image, ImageDraw, ImageFont
sys.path.insert(0, ".")
from post import beauty
rep = {r["name"]: r for r in json.load(open("out/build_report.json"))}
font = lambda s, b=False: ImageFont.truetype(f"/usr/share/fonts/truetype/dejavu/DejaVuSans{'-Bold' if b else ''}.ttf", s)
TITLE = dict(Chlorella="Chlorella vulgaris", Arthrospira="Arthrospira (Limnospira) platensis", Haematococcus="Haematococcus pluvialis")
ATTACK = dict(Chlorella="Autospore Barrage", Arthrospira="Phycocyanin Pulse", Haematococcus="Astaxanthin Flare")
S, HEAD, FOOT = 520, 90, 50
for key, title in TITLE.items():
    sheet = Image.new("RGB", (S * 4 + 120, HEAD + S * 4 + FOOT), (6, 10, 18))
    d = ImageDraw.Draw(sheet)
    d.text((24, 22), f"{title}  -  four growth forms (v3 review)", font=font(36, True), fill=(225, 250, 242))
    for c, stage in enumerate(("Micro", "Developing", "Mature", "Legendary")):
        name = f"BV_{key}_{c + 1}_{stage}"
        for r, view in enumerate(("front", "side", "threequarter", "attack1")):
            sheet.paste(beauty(f"prev/{name}_{view}.png", key, S), (120 + c * S, HEAD + r * S))
        d.text((120 + c * S + 20, HEAD + 10), f"{rep[name]['nickname']}  ·  {stage}", font=font(28, True), fill=(235, 250, 245))
    for r, label in enumerate(("FRONT", "SIDE", "3/4", "ATTACK")):
        d.text((16, HEAD + r * S + S // 2), label, font=font(22, True), fill=(150, 225, 205))
    d.text((24, HEAD + S * 4 + 12), f"Attack: {ATTACK[key]} (fictional game ability). Body plans are fiction layered on real cell features. "
           "Backdrop and bloom are added in these images only.", font=font(22), fill=(170, 195, 200))
    sheet.save(f"out/{key}_sheet.jpg", quality=90)
    frames = [beauty(f"prev/BV_{key}_4_Legendary_gif{i:02d}.png", key, 360) for i in range(19)]
    frames[0].save(f"out/{key}_legendary_attack.gif", save_all=True, append_images=frames[1:], duration=83, loop=0)

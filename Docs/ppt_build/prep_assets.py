from pathlib import Path
from PIL import Image, ImageDraw

ROOT = Path(r"D:\1\项目\unity_game")
OUT = ROOT / "Docs" / "ppt_assets"
OUT.mkdir(parents=True, exist_ok=True)


def rounded(im, radius):
    im = im.convert("RGBA")
    mask = Image.new("L", im.size, 0)
    d = ImageDraw.Draw(mask)
    d.rounded_rectangle((0, 0, im.width - 1, im.height - 1), radius=radius, fill=255)
    im.putalpha(mask)
    return im


def shot(src, dst, w=1600, h=720, radius=22):
    im = Image.open(ROOT / src).convert("RGB")
    # center-crop to 20:9-ish then resize to exact target (sources are 2400x1080)
    target_ratio = w / h
    ratio = im.width / im.height
    if ratio > target_ratio:
        nw = int(im.height * target_ratio)
        x = (im.width - nw) // 2
        im = im.crop((x, 0, x + nw, im.height))
    elif ratio < target_ratio:
        nh = int(im.width / target_ratio)
        y = (im.height - nh) // 2
        im = im.crop((0, y, im.width, y + nh))
    im = im.resize((w, h), Image.LANCZOS)
    rounded(im, radius).save(OUT / dst)
    print(dst, im.size)


def sprite(src, dst, scale, trim=True):
    im = Image.open(ROOT / src).convert("RGBA")
    if trim:
        box = im.getbbox()
        if box:
            im = im.crop(box)
    im = im.resize((im.width * scale, im.height * scale), Image.NEAREST)
    im.save(OUT / dst)
    print(dst, im.size)


shot("Logs/boss_build_menu.png", "shot_menu.png")
shot("Logs/tree_stage1_sparse2.png", "shot_stage1.png")
shot("Logs/levelselect.png", "shot_stage2.png")
shot("Logs/shield_enemy.png", "shot_stage3.png")
shot("Logs/boss_arena_check.png", "shot_boss.png")
shot("Logs/boss2_stage.png", "shot_stage1_fight.png")

for i in range(1, 6):
    im = Image.open(ROOT / f"Assets/Art/Generated/level_preview{i}.png").convert("RGB")
    im = im.resize((768, 432), Image.NEAREST)
    rounded(im, 10).save(OUT / f"preview{i}.png")
    print(f"preview{i}.png", im.size)

sprite("Assets/Art/Generated/boss_idle.png", "boss.png", 10)
sprite("Assets/Art/Generated/boss_fire.png", "boss_fire.png", 10)
sprite("Assets/Art/Generated/shield.png", "shield.png", 18)
sprite("Assets/Art/Generated/flyer_a.png", "flyer.png", 18)
sprite("Assets/Art/Generated/player_idle.png", "player.png", 14)
sprite("Assets/Art/Generated/enemy.png", "enemy.png", 14)

for name in ["menu_button_green", "menu_button_red", "menu_button_orange",
             "menu_button_pause_square", "joystick_base", "joystick_knob",
             "button_fire_round", "button_jump_round", "menu_panel"]:
    im = Image.open(ROOT / f"Assets/Art/UI/{name}.png").convert("RGBA")
    im.save(OUT / f"{name}.png")
    print(f"{name}.png", im.size)

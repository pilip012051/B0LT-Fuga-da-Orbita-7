"""Gera toda a pixel art original do jogo B0LT (16 px = 1 unidade na Unity)."""
import os, sys, math, random
from PIL import Image

OUT = sys.argv[1]
random.seed(7)

P = {
    'k': (20, 22, 38, 255),     # contorno
    'w': (232, 238, 245, 255),  # branco
    'g': (150, 163, 184, 255),  # cinza
    'd': (86, 97, 115, 255),    # cinza escuro
    'c': (62, 230, 255, 255),   # ciano
    'C': (160, 248, 255, 255),  # ciano claro
    'b': (47, 93, 138, 255),    # azul
    'o': (255, 155, 61, 255),   # laranja
    'y': (255, 214, 90, 255),   # amarelo
    'r': (255, 64, 88, 255),    # vermelho
    'R': (150, 24, 48, 255),    # vermelho escuro
    'm': (58, 66, 92, 255),     # metal
    'M': (82, 92, 124, 255),    # metal claro
    'n': (36, 40, 62, 255),     # metal escuro
    'p': (120, 70, 200, 255),   # roxo
}

def img(w, h):
    return Image.new('RGBA', (w, h), (0, 0, 0, 0))

def px(im, x, y, c):
    if 0 <= x < im.width and 0 <= y < im.height:
        im.putpixel((x, y), P[c] if isinstance(c, str) else c)

def rect(im, x, y, w, h, c):
    for i in range(x, x + w):
        for j in range(y, y + h):
            px(im, i, j, c)

def box(im, x, y, w, h, fill, line='k'):
    rect(im, x, y, w, h, line)
    rect(im, x + 1, y + 1, w - 2, h - 2, fill)

def save(im, rel):
    path = os.path.join(OUT, rel)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    im.save(path)

# ---------------- ROBÔ B0LT ----------------
def robot(bob=0, legs=(0, 0), arm=0, antenna='c', eye=True, pose='stand'):
    im = img(16, 16)
    y0 = bob
    # antena
    px(im, 7, 0 + y0, antenna); px(im, 7, 1 + y0, 'k'); px(im, 7, 2 + y0, 'd')
    # cabeça
    box(im, 3, 2 + y0, 10, 7, 'w')
    rect(im, 4, 7 + y0, 8, 1, 'g')
    # visor
    rect(im, 6, 4 + y0, 6, 2, 'k')
    if eye:
        rect(im, 9, 4 + y0, 2, 2, 'c'); px(im, 10, 4 + y0, 'C')
    # pescoço + corpo
    rect(im, 6, 9 + y0, 4, 1, 'd')
    box(im, 4, 9 + y0, 8, 4, 'g')
    rect(im, 5, 10 + y0, 6, 1, 'w')
    px(im, 7, 11 + y0, 'o'); px(im, 8, 11 + y0, 'c')
    # braço (frente)
    ay = 10 + y0 + arm
    rect(im, 11, ay, 2, 3, 'k'); px(im, 11, ay + 1, 'd')
    # braço (trás)
    rect(im, 3, 10 + y0 - arm, 2, 3, 'k'); px(im, 4, 11 + y0 - arm, 'd')
    # pernas
    if pose == 'climb':
        l1, l2 = legs
        rect(im, 5, 13 + l1, 2, 3 - l1, 'k'); rect(im, 9, 13 + l2, 2, 3 - l2, 'k')
        px(im, 5, 14, 'd') if l1 == 0 else None
    else:
        a, b2 = legs
        rect(im, 5 + a, 13, 2, 2, 'k'); rect(im, 5 + a, 15, 3, 1, 'k')
        rect(im, 9 + b2, 13, 2, 2, 'k'); rect(im, 9 + b2, 15, 3, 1, 'k')
        px(im, 5 + a, 13, 'd'); px(im, 9 + b2, 13, 'd')
    return im

def robot_climb(phase):
    im = img(16, 16)
    # de costas: cabeça e corpo sem visor
    px(im, 7, 0, 'c'); px(im, 7, 1, 'k'); px(im, 7, 2, 'd')
    box(im, 3, 2, 10, 7, 'w'); rect(im, 4, 7, 8, 1, 'g'); rect(im, 5, 4, 6, 1, 'g')
    box(im, 4, 9, 8, 4, 'g'); rect(im, 6, 10, 4, 2, 'd')
    up = 1 if phase == 0 else -1
    rect(im, 1, 8 + up, 2, 4, 'k'); rect(im, 13, 8 - up, 2, 4, 'k')
    rect(im, 5, 13 - up if up > 0 else 13, 2, 3, 'k'); rect(im, 9, 13, 2, 3 - (1 if up > 0 else 0), 'k')
    return im

frames = {
    'idle_0': robot(0, (0, 0), 0, 'c'),
    'idle_1': robot(1, (0, 0), 0, 'o'),
    'walk_0': robot(0, (-1, 1), 1),
    'walk_1': robot(1, (0, 0), 0),
    'walk_2': robot(0, (1, -1), -1),
    'walk_3': robot(1, (0, 0), 0),
    'run_0': robot(0, (-2, 2), 1),
    'run_1': robot(1, (-1, 1), 0),
    'run_2': robot(0, (2, -2), -1),
    'run_3': robot(1, (1, -1), 0),
    'jump_0': robot(0, (-1, 1), -1),
    'fall_0': robot(0, (1, 0), 1),
    'hurt_0': robot(0, (0, 0), 0, 'r', eye=False),
    'climb_0': robot_climb(0),
    'climb_1': robot_climb(1),
}
for n, im in frames.items():
    save(im, f'Player/bolt_{n}.png')

# ---------------- INIMIGOS ----------------
def crawler(f):
    im = img(16, 16)
    # domo
    for x in range(3, 13):
        top = 6 if 5 <= x <= 10 else 7
        rect(im, x, top, 1, 12 - top, 'k')
    rect(im, 5, 7, 6, 4, 'p'); rect(im, 4, 8, 8, 3, 'p'); rect(im, 6, 7, 3, 1, (170, 120, 240, 255))
    # olho
    rect(im, 8 + f, 8, 2, 2, 'r'); px(im, 9 + f, 8, 'y')
    # esteira
    box(im, 2, 11, 12, 4, 'd')
    for i in range(3 + f, 13, 2):
        px(im, i, 12, 'g')
    px(im, 7, 5, 'k'); px(im, 7, 4, 'r' if f == 0 else 'R')
    return im

def flyer(f):
    im = img(16, 16)
    # hélice
    if f == 0:
        rect(im, 2, 1, 12, 1, 'g')
    else:
        rect(im, 5, 1, 6, 1, 'g')
    rect(im, 7, 2, 2, 2, 'k')
    # corpo
    box(im, 3, 4, 10, 8, 'm')
    rect(im, 4, 5, 8, 1, 'M')
    rect(im, 5, 7, 6, 3, 'k'); rect(im, 7, 7, 2, 2, 'r'); px(im, 7, 7, 'y')
    # garras
    px(im, 4, 12, 'k'); px(im, 4, 13, 'k'); px(im, 11, 12, 'k'); px(im, 11, 13, 'k')
    px(im, 3 + f, 14, 'k'); px(im, 12 - f, 14, 'k')
    return im

def explode(f):
    im = img(16, 16)
    r = 2 + f * 2
    for x in range(16):
        for y in range(16):
            d = math.hypot(x - 7.5, y - 7.5)
            if abs(d - r) < 1.1:
                px(im, x, y, 'y' if f < 2 else 'o')
            elif d < r - 1 and f < 2:
                px(im, x, y, 'w')
    return im

for f in range(2):
    save(crawler(f), f'Enemies/crawler_{f}.png')
    save(flyer(f), f'Enemies/flyer_{f}.png')
for f in range(3):
    save(explode(f), f'FX/explode_{f}.png')

# ---------------- TILES ----------------
def metal_block():
    im = img(16, 16)
    rect(im, 0, 0, 16, 16, 'm')
    rect(im, 0, 0, 16, 1, 'M'); rect(im, 0, 0, 1, 16, 'M')
    rect(im, 0, 15, 16, 1, 'n'); rect(im, 15, 0, 1, 16, 'n')
    for (x, y) in [(2, 2), (13, 2), (2, 13), (13, 13)]:
        px(im, x, y, 'n'); px(im, x - 1, y - 1, 'M')
    rect(im, 5, 7, 6, 1, 'n'); rect(im, 5, 8, 6, 1, 'M')
    return im

def metal_top():
    im = metal_block()
    rect(im, 0, 0, 16, 3, 'b'); rect(im, 0, 0, 16, 1, 'c')
    for x in range(0, 16, 4):
        px(im, x + 1, 1, 'C')
    return im

def platform():
    im = img(16, 16)
    rect(im, 0, 0, 16, 5, 'k')
    rect(im, 0, 1, 16, 3, 'M'); rect(im, 0, 1, 16, 1, 'c')
    for x in range(0, 16, 4):
        rect(im, x + 1, 2, 2, 1, 'o')
    return im

def mover():
    im = img(16, 16)
    rect(im, 0, 0, 16, 6, 'k')
    rect(im, 0, 1, 16, 4, 'd'); rect(im, 0, 1, 16, 1, 'y')
    for x in range(0, 16, 4):
        rect(im, x, 2, 2, 2, 'k'); rect(im, x + 2, 2, 2, 2, 'y')
    return im

def ladder():
    im = img(16, 16)
    rect(im, 3, 0, 2, 16, 'k'); rect(im, 11, 0, 2, 16, 'k')
    px(im, 3, 0, 'g'); px(im, 11, 0, 'g')
    for y in (2, 7, 12):
        rect(im, 5, y, 6, 2, 'o'); rect(im, 5, y + 1, 6, 1, (190, 100, 30, 255))
    return im

def spikes():
    im = img(16, 16)
    rect(im, 0, 13, 16, 3, 'n'); rect(im, 0, 13, 16, 1, 'M')
    for s in range(4):
        cx = s * 4
        for i in range(4):
            h = 7 - abs(i - 1.5) * 4
            for yy in range(int(h)):
                px(im, cx + i, 12 - yy, 'w' if i < 2 else 'g')
        px(im, cx + 1, 5, 'r')
    return im

def emitter():
    im = img(16, 16)
    box(im, 2, 0, 12, 9, 'd')
    rect(im, 3, 1, 10, 1, 'g')
    box(im, 5, 8, 6, 4, 'R'); rect(im, 6, 9, 4, 2, 'r')
    return im

def beam(on):
    im = img(16, 16)
    if on:
        rect(im, 5, 0, 6, 16, (255, 64, 88, 90))
        rect(im, 6, 0, 4, 16, (255, 64, 88, 200))
        rect(im, 7, 0, 2, 16, (255, 220, 230, 255))
    else:
        for y in range(0, 16, 4):
            rect(im, 7, y, 2, 2, (255, 64, 88, 150))
    return im

def door(open_):
    im = img(16, 32)
    box(im, 0, 0, 16, 32, 'm')
    rect(im, 1, 1, 14, 2, 'M')
    if open_:
        rect(im, 3, 4, 10, 27, (10, 12, 22, 255))
        for y in range(6, 30, 3):
            rect(im, 4, y, 8, 1, (62, 230, 255, 110))
        rect(im, 6, 1, 4, 2, 'c')
    else:
        rect(im, 3, 4, 5, 27, 'd'); rect(im, 8, 4, 5, 27, 'd')
        rect(im, 7, 4, 2, 27, 'k')
        for y in range(8, 30, 6):
            rect(im, 3, y, 10, 1, 'o')
        rect(im, 6, 1, 4, 2, 'r')
    return im

def beacon(on):
    im = img(16, 32)
    rect(im, 4, 26, 8, 6, 'k'); rect(im, 5, 27, 6, 4, 'd')
    rect(im, 7, 10, 2, 16, 'k'); rect(im, 7, 12, 1, 12, 'g')
    col = 'c' if on else 'R'
    box(im, 4, 3, 8, 8, col)
    rect(im, 6, 5, 3, 3, 'C' if on else 'r')
    if on:
        for (x, y) in [(2, 6), (13, 6), (8, 1), (2, 2), (13, 2)]:
            px(im, x, y, 'C')
    return im

def cell(f):
    im = img(16, 16)
    widths = [8, 6, 2, 6]
    w = widths[f]
    x0 = 8 - w // 2
    rect(im, 7, 2, 2, 2, 'k')
    if w <= 2:
        rect(im, 7, 4, 2, 10, 'k'); rect(im, 7, 5, 1, 8, 'c')
        return im
    box(im, x0, 3, w, 11, 'c')
    rect(im, x0 + 1, 4, 1, 9, 'C')
    if w >= 6:
        rect(im, x0 + 2, 7, w - 4, 1, 'y'); rect(im, 7, 6, 1, 3, 'y')
    return im

def heart(size=16):
    pat = [
        "..kk...kk..",
        ".krrk.krrk.",
        "krwrrkrrrrk",
        "krrrrrrrrrk",
        "krrrrrrrrrk",
        ".krrrrrrrk.",
        "..krrrrrk..",
        "...krrrk...",
        "....krk....",
        ".....k.....",
    ]
    im = img(size, size)
    ox = (size - 11) // 2; oy = (size - 10) // 2
    for j, row in enumerate(pat):
        for i, ch in enumerate(row):
            if ch != '.':
                px(im, ox + i, oy + j, ch)
    return im

def spark():
    im = img(4, 4)
    rect(im, 1, 0, 2, 4, 'w'); rect(im, 0, 1, 4, 2, 'w')
    return im

save(metal_block(), 'Tiles/metal_block.png')
save(metal_top(), 'Tiles/metal_top.png')
save(platform(), 'Tiles/platform.png')
save(mover(), 'Tiles/mover.png')
save(ladder(), 'Tiles/ladder.png')
save(spikes(), 'Tiles/spikes.png')
save(emitter(), 'Tiles/laser_emitter.png')
save(beam(True), 'Tiles/laser_on.png')
save(beam(False), 'Tiles/laser_warn.png')
save(door(False), 'Objects/door_closed.png')
save(door(True), 'Objects/door_open.png')
save(beacon(False), 'Objects/checkpoint_off.png')
save(beacon(True), 'Objects/checkpoint_on.png')
for f in range(4):
    save(cell(f), f'Objects/cell_{f}.png')
save(heart(16), 'Objects/heart_pickup.png')
save(spark(), 'FX/spark.png')

# ---------------- FUNDOS (parallax) ----------------
def bg_far():
    W, H = 512, 192
    im = Image.new('RGBA', (W, H), (8, 10, 24, 255))
    # estrelas
    for _ in range(280):
        x, y = random.randrange(W), random.randrange(H)
        c = random.choice([(200, 220, 255, 255), (120, 140, 200, 255), (62, 230, 255, 255)])
        im.putpixel((x, y), c)
    # planeta
    for x in range(W):
        for y in range(H):
            d = math.hypot(x - 380, y - 60)
            if d < 34:
                shade = 1 - (x - 346) / 90
                c = (int(70 + 60 * shade), int(40 + 30 * shade), int(120 + 70 * shade), 255)
                if (y // 6) % 2 == 0 and d < 33:
                    c = (c[0] + 15, c[1] + 10, c[2] + 15, 255)
                im.putpixel((x, y), c)
    return im

def bg_mid():
    W, H = 128, 192
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    # estrutura da estação: vigas e janelas
    col = (26, 30, 52, 255); col2 = (34, 40, 66, 255); lt = (62, 230, 255, 70)
    for x in range(0, W):
        for y in range(H):
            if x % 64 < 10 or y > 150 or y < 18:
                im.putpixel((x, y), col)
            elif x % 64 in (10, 11):
                im.putpixel((x, y), col2)
    for y in range(18, 150, 2):
        im.putpixel((5, y), (255, 155, 61, 60)); im.putpixel((69, y), (255, 155, 61, 60))
    for x in range(0, W, 2):
        im.putpixel((x, 152), lt); im.putpixel((x, 16), lt)
    for x in range(20, 54):
        for y in range(160, 176):
            im.putpixel((x, y), col2 if (x + y) % 7 else (62, 230, 255, 90))
    return im

save(bg_far(), 'Background/bg_far.png')
save(bg_mid(), 'Background/bg_mid.png')

# ---------------- UI / logo ----------------
def logo():
    letters = {
        'B': ["1110", "1001", "1110", "1001", "1110"],
        '0': ["0110", "1011", "1101", "1001", "0110"],
        'L': ["1000", "1000", "1000", "1000", "1111"],
        'T': ["11111", "00100", "00100", "00100", "00100"],
    }
    s = 6
    word = "B0LT"
    W = sum(len(letters[c][0]) + 1 for c in word) * s + s
    im = img(W, 7 * s)
    x = s // 2
    for ch in word:
        g = letters[ch]
        for j, row in enumerate(g):
            for i, v in enumerate(row):
                if v == '1':
                    for a in range(s):
                        for b in range(s):
                            col = P['c'] if b < s - 2 else P['b']
                            px(im, x + i * s + a, s + j * s + b, col)
        x += (len(g[0]) + 1) * s
    return im

save(logo(), 'UI/logo.png')
save(heart(16), 'UI/icon_heart.png')
save(cell(0), 'UI/icon_cell.png')
print('ok')

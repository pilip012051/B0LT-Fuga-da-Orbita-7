"""Renderiza cada mapa ASCII com os sprites (prévia das fases para o README e o relatório)."""
import sys, os
from PIL import Image
ART = sys.argv[1]; LV = sys.argv[2]; OUT = sys.argv[3]
os.makedirs(OUT, exist_ok=True)
L = lambda p: Image.open(os.path.join(ART, p + '.png')).convert('RGBA')
spr = {'=': L('Tiles/platform'), 'H': L('Tiles/ladder'), '^': L('Tiles/spikes'), 'o': L('Objects/cell_0'),
       'h': L('Objects/heart_pickup'), 'E': L('Enemies/crawler_0'), 'F': L('Enemies/flyer_0'), 'L': L('Tiles/laser_emitter'),
       'P': L('Player/bolt_idle_0')}
top, blk, mover = L('Tiles/metal_top'), L('Tiles/metal_block'), L('Tiles/mover')
far, mid = L('Background/bg_far'), L('Background/bg_mid')
beam = L('Tiles/laser_on')
for i in range(1, 5):
    rows = [r.rstrip('\n') for r in open(os.path.join(LV, f'Level{i}.txt'), encoding='utf-8') if r.strip('\n')]
    H = len(rows); W = max(len(r) for r in rows)
    at = lambda x, r: rows[r][x] if 0 <= r < H and x < len(rows[r]) else '#'
    im = Image.new('RGBA', (W * 16, H * 16), (8, 10, 24, 255))
    for x in range(0, W * 16, far.width): im.alpha_composite(far, (x, 32))
    for x in range(0, W * 16, mid.width): im.alpha_composite(mid, (x, 64))
    for r in range(H):
        for x in range(W):
            c = at(x, r); p = (x * 16, r * 16)
            if c == '#': im.alpha_composite(top if r > 0 and at(x, r - 1) != '#' else blk, p)
            elif c == 'H' and at(x, r - 1) == '=': im.alpha_composite(spr['H'], (x * 16, (r - 1) * 16))
            if c == 'L':
                rr = r + 1
                while rr < H and at(x, rr) not in '#=':
                    im.alpha_composite(beam, (x * 16, rr * 16)); rr += 1
            if c in spr: im.alpha_composite(spr[c], p)
            elif c in 'MV':
                for k in range(3): im.alpha_composite(mover, ((x + k) * 16, r * 16))
            elif c == 'C': im.alpha_composite(L('Objects/checkpoint_off'), (x * 16, (r - 1) * 16))
            elif c == 'X': im.alpha_composite(L('Objects/door_closed'), (x * 16, (r - 1) * 16))
    im = im.resize((im.width * 2, im.height * 2), Image.NEAREST)
    im.convert('RGB').save(os.path.join(OUT, f'fase{i}_mapa.png'))
    print(i, W, H)

"""Sintetiza efeitos sonoros e trilhas chiptune originais para o B0LT."""
import os, sys, wave
import numpy as np

OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)
SR = 44100
rng = np.random.default_rng(3)

def save(name, x, vol=0.8):
    x = np.asarray(x, dtype=np.float64)
    peak = np.max(np.abs(x)) or 1
    x = x / peak * vol
    data = (x * 32767).astype('<i2')
    with wave.open(os.path.join(OUT, name + '.wav'), 'wb') as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR)
        w.writeframes(data.tobytes())

def t_(d):
    return np.arange(int(SR * d)) / SR

def sweep(f0, f1, d, kind='square', duty=0.5):
    t = t_(d)
    f = np.geomspace(f0, f1, len(t))
    ph = np.cumsum(f) / SR
    if kind == 'square':
        return np.where((ph % 1) < duty, 1.0, -1.0)
    if kind == 'tri':
        return 2 * np.abs(2 * (ph % 1) - 1) - 1
    return np.sin(2 * np.pi * ph)

def env(n, a=0.005, r=None, d=None):
    e = np.ones(n)
    na = max(1, int(a * SR)); e[:na] = np.linspace(0, 1, na)
    e *= np.linspace(1, 0, n) ** (1.5 if r is None else r)
    return e

def tone(f, d, kind='square', duty=0.5, r=1.5):
    x = sweep(f, f, d, kind, duty)
    return x * env(len(x), r=r)

# ---- efeitos ----
j = sweep(260, 760, 0.14, 'square', 0.25); save('sfx_jump', j * env(len(j), r=1.2), 0.5)
c = np.concatenate([tone(988, 0.06, duty=0.25, r=0.6), tone(1480, 0.12, duty=0.25)]); save('sfx_collect', c, 0.5)
n = rng.uniform(-1, 1, int(SR * 0.32)); h = sweep(520, 90, 0.32, 'square') * 0.6 + n * 0.4
save('sfx_hurt', h * env(len(h), r=1.0), 0.6)
s = sweep(220, 50, 0.16, 'square') + rng.uniform(-1, 1, int(SR * 0.16)) * 0.3; save('sfx_stomp', s * env(len(s), r=2), 0.65)
cp = np.concatenate([tone(f, 0.08, 'tri', r=0.8) for f in (523, 659, 784, 1047)]); save('sfx_checkpoint', cp, 0.6)
ex = np.concatenate([tone(f, 0.1, 'square', 0.25, 0.7) for f in (392, 494, 587, 784, 988, 1175)] + [tone(1568, 0.4, 'square', 0.25)]); save('sfx_exit', ex, 0.5)
go = np.concatenate([tone(f, 0.22, 'tri', r=0.6) for f in (392, 330, 262, 196)] + [tone(131, 0.6, 'tri')]); save('sfx_gameover', go, 0.6)
lz = sweep(1800, 1700, 0.25, 'sine') * (0.6 + 0.4 * np.sin(2 * np.pi * 40 * t_(0.25))); save('sfx_laser', lz * env(len(lz), r=1), 0.25)
hp = np.concatenate([tone(f, 0.07, 'square', 0.5, 0.6) for f in (660, 880, 1320)]); save('sfx_heart', hp, 0.5)
ui = tone(1200, 0.05, 'square', 0.25, 1); save('sfx_ui', ui, 0.4)

# ---- trilhas ----
def note_freq(m):
    return 440.0 * 2 ** ((m - 69) / 12)

def render(bpm, bars, bass, lead, arp_chords, drums=True, lead_duty=0.25, pad=False):
    beat = 60 / bpm
    step = beat / 4  # semicolcheia
    total = int(SR * step * 16 * bars)
    out = np.zeros(total)
    def add(start_step, dur_steps, f, kind, vol, duty=0.5, r=1.0):
        s0 = int(start_step * step * SR)
        x = sweep(f, f, dur_steps * step, kind, duty); x = x * env(len(x), r=r) * vol
        e = min(total, s0 + len(x)); out[s0:e] += x[:e - s0]
    for bar in range(bars):
        chord = arp_chords[bar % len(arp_chords)]
        root = chord[0]
        for k in range(16):
            st = bar * 16 + k
            # baixo
            if bass[k % len(bass)]:
                add(st, 2, note_freq(root - 24 + bass[k % len(bass)] - 1), 'tri', 0.55, r=0.8)
            # arpejo
            if pad:
                if k % 8 == 0:
                    for m in chord:
                        add(st, 8, note_freq(m), 'tri', 0.12, r=0.5)
            else:
                add(st, 1, note_freq(chord[k % len(chord)] + 12), 'square', 0.08, 0.125, 1.5)
            # bateria
            if drums:
                if k % 4 == 0:
                    s0 = int(st * step * SR); kd = sweep(150, 40, 0.12, 'sine') * env(int(SR * 0.12), r=2) * 0.8
                    out[s0:s0 + len(kd)] += kd[:total - s0]
                if k % 8 == 4:
                    s0 = int(st * step * SR); nz = rng.uniform(-1, 1, int(SR * 0.1)) * env(int(SR * 0.1), r=2.5) * 0.35
                    out[s0:s0 + len(nz)] += nz[:total - s0]
                if k % 2 == 1:
                    s0 = int(st * step * SR); hh = rng.uniform(-1, 1, int(SR * 0.025)) * env(int(SR * 0.025), r=3) * 0.12
                    out[s0:s0 + len(hh)] += hh[:total - s0]
        # melodia
        mel = lead[bar % len(lead)]
        for (pos, dur, m) in mel:
            if m:
                add(bar * 16 + pos, dur, note_freq(m), 'square', 0.18, lead_duty, 0.9)
    return out

# Progressão Am - F - C - G
chords = [[57, 60, 64], [53, 57, 60], [48, 52, 55], [55, 59, 62]]
bass = [1, 0, 0, 1, 0, 0, 1, 0, 1, 0, 0, 1, 0, 0, 13, 0]
lead = [
    [(0, 3, 76), (4, 2, 74), (6, 2, 72), (8, 4, 76), (12, 4, 79)],
    [(0, 3, 77), (4, 2, 76), (6, 2, 72), (8, 6, 69)],
    [(0, 3, 72), (4, 2, 74), (6, 2, 76), (8, 4, 79), (12, 2, 76), (14, 2, 74)],
    [(0, 6, 74), (8, 2, 71), (10, 2, 74), (12, 4, 79)],
    [(0, 2, 81), (2, 2, 79), (4, 4, 76), (8, 2, 77), (10, 2, 76), (12, 4, 72)],
    [(0, 4, 77), (4, 4, 81), (8, 8, 76)],
    [(0, 2, 72), (2, 2, 76), (4, 2, 79), (6, 2, 84), (8, 4, 83), (12, 4, 79)],
    [(0, 8, 74), (8, 4, 71), (12, 4, 74)],
]
save('music_game', render(126, 8, bass, lead, chords), 0.55)

menu_lead = [[(0, 8, 76), (8, 8, 72)], [(0, 8, 77), (8, 8, 69)], [(0, 8, 79), (8, 8, 76)], [(0, 16, 74)]]
save('music_menu', render(84, 8, [1, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0], menu_lead, chords, drums=False, lead_duty=0.5, pad=True), 0.5)

chords2 = [[57, 60, 64], [56, 59, 64], [53, 57, 60], [52, 56, 59]]
lead2 = [
    [(0, 2, 69), (2, 2, 72), (4, 2, 76), (6, 2, 81), (8, 4, 80), (12, 4, 76)],
    [(0, 2, 76), (2, 2, 75), (4, 4, 76), (8, 4, 80), (12, 4, 83)],
    [(0, 4, 81), (4, 4, 77), (8, 4, 72), (12, 4, 77)],
    [(0, 4, 76), (4, 4, 80), (8, 8, 83)],
]
save('music_boss', render(140, 8, bass, lead2, chords2), 0.55)
print('ok')

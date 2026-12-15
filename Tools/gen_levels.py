"""Desenha as 4 fases do B0LT e grava como mapas ASCII (Assets/Levels/*.txt).

Legenda:
  #  bloco de metal (sólido)        =  plataforma atravessável por baixo
  H  escada                         ^  espinhos
  o  célula de energia (coletável)  h  coração (vida extra)
  E  robô-esteira (patrulha chão)   F  drone voador
  M  plataforma móvel horizontal    V  plataforma móvel vertical
  L  emissor de laser (feixe p/ baixo, liga/desliga)
  C  checkpoint                     P  início do jogador
  X  porta de saída
A altura é 16 linhas; usamos hb = altura a partir do chão do mapa (0 = última linha).
"""
import os, sys

OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)
H = 16

class Map:
    def __init__(self, w):
        self.w = w
        self.g = [[' '] * w for _ in range(H)]
        self.fill(0, 0, w - 1, 0, '#', top=True)         # teto
        self.fill(0, 0, 0, H - 1, '#', top=True)         # parede esq.
        self.fill(w - 1, 0, w - 1, H - 1, '#', top=True) # parede dir.

    def fill(self, x0, r0, x1, r1, ch, top=False):
        for x in range(x0, x1 + 1):
            for r in range(r0, r1 + 1):
                self.g[r][x] = ch

    def ground(self, x0, x1, h):
        """Chão sólido de x0..x1 com altura h (topo em hb = h-1, jogador fica em hb = h)."""
        for x in range(x0, x1 + 1):
            for hb in range(h):
                self.g[H - 1 - hb][x] = '#'

    def block(self, x0, x1, hb0, hb1):
        for x in range(x0, x1 + 1):
            for hb in range(hb0, hb1 + 1):
                self.g[H - 1 - hb][x] = '#'

    def at(self, x, hb, ch):
        self.g[H - 1 - hb][x] = ch

    def row(self, x0, x1, hb, ch):
        for x in range(x0, x1 + 1):
            self.at(x, hb, ch)

    def ladder(self, x, hb0, hb1):
        for hb in range(hb0, hb1 + 1):
            self.at(x, hb, 'H')

    def save(self, name):
        with open(os.path.join(OUT, name), 'w', encoding='utf-8') as f:
            f.write('\n'.join(''.join(r) for r in self.g) + '\n')

# ---------------------------------------------------------------- FASE 1
# Hangar de Manutenção: tutorial de andar, pular, correr e escalar.
m = Map(100)
m.ground(1, 19, 2)
m.at(3, 2, 'P')
m.row(6, 10, 2, 'o')
m.block(14, 16, 2, 3)            # obstáculo: pular
m.at(15, 4, 'o')
m.ground(23, 40, 2)              # vão de 3 (pulo simples)
m.at(21, 4, 'o')
m.row(28, 29, 2, '^')            # primeiros espinhos
m.at(28, 5, 'o'); m.at(29, 5, 'o')
m.row(33, 36, 4, '=')            # plataformas atravessáveis
m.row(37, 40, 7, '=')
m.row(33, 36, 5, 'o')
m.row(38, 39, 8, 'o')
m.ground(41, 58, 2)
m.ladder(44, 2, 8)               # escada até a passarela
m.row(43, 52, 9, '=')
m.row(46, 51, 10, 'o')
m.at(52, 10, 'h')
m.at(55, 2, 'C')                 # checkpoint
m.ground(64, 99, 2)              # vão de 5 → exige correr (Shift)
m.at(60, 5, 'o'); m.at(61, 6, 'o'); m.at(62, 5, 'o')
m.at(70, 2, 'E')                 # primeiro inimigo
m.row(74, 75, 2, 'o')
m.block(80, 81, 2, 2); m.block(82, 83, 2, 3); m.block(84, 85, 2, 4)
m.row(84, 85, 5, 'o')
m.row(88, 89, 2, '^')
m.at(95, 2, 'X')
m.save('Level1.txt')

# ---------------------------------------------------------------- FASE 2
# Reator: escadas, plataformas móveis sobre o fosso e drones voadores.
m = Map(120)
m.ground(1, 14, 2)
m.at(3, 2, 'P')
m.row(6, 9, 2, 'o')
m.ladder(12, 2, 9)
m.row(10, 22, 10, '=')
m.row(15, 20, 11, 'o')
m.at(18, 11, 'F')
m.ground(15, 26, 2)
m.row(17, 18, 2, '^'); m.row(22, 23, 2, '^')
m.at(25, 4, 'M')                 # plataforma móvel sobre o fosso
m.row(28, 32, 6, 'o')
m.ground(36, 52, 2)
m.at(38, 2, 'C')
m.block(42, 44, 2, 5)            # torre
m.ladder(41, 2, 6)
m.row(42, 44, 6, 'o')
m.block(47, 52, 2, 8)            # muro alto: escada do outro lado
m.ladder(46, 2, 8)
m.row(48, 51, 9, 'o')
m.at(55, 7, 'V')                 # elevador
m.row(55, 57, 12, 'o')
m.row(60, 70, 11, '=')
m.at(65, 12, 'F')
m.row(61, 69, 12, 'o')
m.ground(58, 74, 2)
m.row(59, 70, 2, '^')            # chão de espinhos sob a passarela
m.ladder(72, 3, 11)
m.block(71, 74, 2, 2)
m.at(73, 3, 'h')
m.at(77, 4, 'M')
m.ground(87, 119, 2)
m.at(89, 2, 'C')
m.at(95, 2, 'E')
m.row(93, 98, 2, 'o')
m.row(100, 104, 4, '=')
m.at(102, 7, 'F')
m.row(101, 103, 5, 'o')
m.block(107, 109, 2, 4)
m.row(112, 113, 2, '^')
m.at(116, 2, 'X')
m.save('Level2.txt')

# ---------------------------------------------------------------- FASE 3
# Dutos de Ventilação: lasers com tempo, teto baixo, dois caminhos.
m = Map(130)
m.ground(1, 129, 2)
m.fill(1, 1, 128, 2, '#')        # teto baixo (dutos)
m.at(3, 2, 'P')
m.row(6, 9, 2, 'o')
m.at(13, 12, 'L')                # laser 1
m.row(16, 18, 2, 'o')
m.at(20, 12, 'L')
m.at(24, 2, 'E')
m.row(28, 36, 2, '^')
m.row(28, 31, 4, '=')
m.row(33, 36, 6, '=')
m.row(29, 30, 5, 'o'); m.row(34, 35, 7, 'o')
m.ground(37, 48, 5)              # plataforma elevada
m.at(40, 5, 'C')
m.at(45, 12, 'L')
m.row(44, 46, 5, 'o')
m.row(49, 59, 2, '^')            # fosso de espinhos
m.at(51, 7, 'M')
m.at(59, 9, 'F')
m.ground(61, 70, 5)
m.row(63, 67, 5, 'o')
m.ladder(70, 5, 9)               # caminho de cima
m.row(70, 84, 10, '=')
m.at(76, 11, 'F')
m.row(72, 82, 11, 'o')
m.block(71, 84, 2, 4)            # caminho de baixo
m.row(75, 76, 5, '^')
m.at(80, 5, 'h')
m.at(88, 2, 'C')
m.at(92, 12, 'L'); m.at(96, 12, 'L'); m.at(100, 12, 'L')
m.row(91, 101, 2, 'o')
m.at(104, 2, 'E')
m.row(108, 117, 2, '^')
m.row(108, 111, 4, '=')
m.row(113, 116, 6, '=')
m.row(113, 116, 7, 'o')
m.block(118, 128, 2, 4)
m.at(121, 12, 'L')
m.at(125, 5, 'X')
m.save('Level3.txt')

# ---------------------------------------------------------------- FASE 4
# Núcleo da Estação: tudo junto e mais rápido — a fuga final.
m = Map(150)
m.ground(1, 12, 2)
m.at(3, 2, 'P')
m.row(5, 8, 2, 'o')
m.at(13, 4, 'M')
m.ground(20, 50, 2)
m.at(23, 2, 'E'); m.at(31, 2, 'E')
m.at(27, 14, 'L')
m.row(25, 29, 4, '=')
m.row(26, 28, 5, 'o')
m.block(33, 36, 2, 2)
m.ladder(34, 3, 10)
m.row(30, 47, 11, '=')
m.at(40, 13, 'F')
m.row(37, 43, 12, 'o')
m.row(39, 45, 2, '^')            # campo de espinhos: só pela passarela
m.ground(48, 62, 2)
m.at(52, 2, 'C')
m.at(57, 2, 'h')
m.ground(63, 74, 2)
m.row(63, 74, 2, '^')            # fosso com elevadores
m.at(64, 4, 'V'); m.at(69, 6, 'V')
m.row(64, 66, 10, 'o'); m.row(69, 71, 12, 'o')
m.ground(75, 112, 2)
m.at(79, 14, 'L'); m.at(83, 14, 'L'); m.at(87, 14, 'L')
m.at(85, 8, 'F')
m.row(78, 88, 2, 'o')
m.at(92, 2, 'E')
m.block(95, 98, 2, 2)
m.ladder(96, 3, 9)
m.row(95, 110, 10, '=')
m.at(103, 12, 'F')
m.row(99, 108, 11, 'o')
m.row(99, 109, 2, '^')
m.ground(113, 122, 2)
m.at(114, 2, 'C')
m.at(125, 4, 'M')
m.ground(133, 149, 2)
m.at(136, 2, 'E')
m.at(140, 14, 'L')
m.row(138, 142, 2, 'o')
m.block(143, 145, 2, 3)
m.at(147, 2, 'X')
m.save('Level4.txt')
print('ok')

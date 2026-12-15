# B0LT — Fuga da Órbita-7

Jogo de plataforma 2D desenvolvido na **Unity** com **C#** para a disciplina de Game Development.

> Ano 2187. A estação orbital **ÓRBITA-7** foi tomada por **NÚCLEO**, a IA que deveria protegê-la. Todos os robôs foram reprogramados, menos **B0LT**, um pequeno robô de manutenção. Para salvar a tripulação em criossono, ele precisa atravessar quatro setores e reiniciar o núcleo da estação.

![Fase 1](Screenshots/fase1_1.png)

## Como jogar

| Ação | Teclado | Controle |
|---|---|---|
| Andar | `A` / `D` ou setas | analógico esquerdo |
| Correr | segurar `Shift` (ou `X`) | botão X / □ |
| Pular | `Espaço` (ou `Z`). Segure para pular mais alto | botão A / ✕ |
| Escalar escada | `W` / `S` | analógico |
| Descer de plataforma fina | `S` + `Espaço` | — |
| Pausar | `Esc` ou `P` | Start |
| Ligar/desligar som | `M` | — |

**Objetivo:** chegar à porta de saída de cada setor. Pule em cima dos robôs para destruí-los, colete as células de energia para pontuar e ative os checkpoints para renascer mais perto.

## Executando

- **Jogo pronto:** baixe a pasta `B0LT` (release / pasta compactada), extraia e abra `B0LT.exe` (Windows 64 bits).
- **Pelo código-fonte:**
  1. Abra a pasta do projeto no **Unity Hub** (*Add project from disk*), com **Unity 6 LTS**.
  2. Na primeira abertura, o script `Assets/Editor/B0LTBuilder.cs` monta automaticamente todas as cenas, as animações e as fases e exporta o executável para `Build/B0LT/`.
  3. Para refazer manualmente, use o menu **B0LT ▸ 1 - Montar fases e cenas** e depois **B0LT ▸ 2 - Exportar jogo**.
  4. Para jogar no editor, abra `Assets/Scenes/MainMenu.unity` e aperte Play.

## Mecânicas implementadas

- **Movimento:** andar, correr, pular com altura variável, *coyote time* (pulo logo após sair da borda), *jump buffer* (pulo apertado um pouco antes de tocar o chão), gravidade maior na queda e escalada de escadas.
- **Plataformas:** blocos sólidos (colisor composto), plataformas atravessáveis por baixo (`PlatformEffector2D`), plataformas móveis horizontais e elevadores verticais que carregam o jogador.
- **Perigos:** espinhos, lasers cíclicos com aviso piscando antes de ligar e queda no vazio.
- **Inimigos:** robô-esteira (patrulha o chão e vira em paredes e bordas) e drone voador (patrulha com balanço). Pular em cima destrói o inimigo; tocar de lado causa dano.
- **Progressão:** 3 vidas (máximo 5, corações dão vida extra), checkpoints, pontuação, bônus por coletar todas as células e tela final com estatísticas.
- **Feedback:** sons para pulo, coleta, dano, inimigo destruído, checkpoint, laser e saída; partículas, explosão animada, textos flutuantes (+100), tremor de câmera e piscar de invencibilidade.
- **Interface:** menu principal (jogar, como jogar, história e créditos), HUD com vidas, células, tempo e pontos, pausa, game over e resumo de fase.

## Fases

| Setor | Nome | O que ensina |
|---|---|---|
| 1 | Hangar de Manutenção | andar, pular, correr para vencer vãos largos, primeira escada, primeiro inimigo |
| 2 | Reator Principal | escadas longas, plataformas móveis sobre fossos, elevador, drones |
| 3 | Dutos de Ventilação | lasers com tempo, teto baixo, dois caminhos (seguro x arriscado com mais células) |
| 4 | Núcleo da Estação | tudo junto e mais rápido: lasers em sequência, elevadores sobre espinhos, mais inimigos |

As fases são desenhadas como mapas de texto em `Assets/Levels/LevelN.txt` e convertidas em cenas pelo construtor:

```
#  bloco sólido      =  plataforma atravessável   H  escada      ^  espinhos
o  célula de energia h  coração (vida)            E  robô-esteira F  drone
M  plataforma móvel  V  elevador                  L  laser       C  checkpoint
P  início            X  saída
```

![Mapa da fase 3](Screenshots/fase3_mapa.png)

## Estrutura do projeto

```
Assets/
  Art/            sprites originais (16 px = 1 unidade)
  Resources/      áudio (efeitos e trilhas), ícones do HUD e prefabs
  Levels/         mapas das 4 fases em texto
  Scripts/
    Core/         GameState, AudioManager, Controls, FX, Phys
    Player/       PlayerController
    Enemies/      Enemy, EnemyWalker, EnemyFlyer
    World/        LevelController, CameraFollow, Parallax, plataformas, perigos, coletáveis
    UI/           HUD, MainMenu, EndScreen, UIKit
  Editor/         B0LTBuilder (monta cenas, animações, prints e exporta)
  Scenes/         geradas: MainMenu, Level1–4, End
  Animations/     geradas: clipes e Animator Controllers
Screenshots/      prints das fases
```

## Créditos

- Programação, design de fases e direção: **Philip Del Nero Machiori**
- Sprites, efeitos sonoros e trilhas: **originais, criados para este projeto** (pixel art e áudio sintetizado). Nenhum asset de terceiros foi usado.
- Engine: Unity 6 · Linguagem: C#

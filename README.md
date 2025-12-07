# 🕹️ PORTFÓLIO - PROJETOS EM UNITY

Bem-vindo ao meu portfólio de desenvolvimento de jogos em Unity! Aqui você encontrará projetos desenvolvidos com Unity 2D e 3D, demonstrando minhas habilidades em game development, programação em C# e design de sistemas de jogos.

---

## 📌 1. Projeto Zeldinha (Top-down RPG)

### 📋 Descrição
Um jogo RPG em estilo top-down inspirado em clássicos da série The Legend of Zelda. O projeto demonstra conhecimento completo em desenvolvimento de jogos 2D com Unity, desde mecânicas de movimento até sistemas complexos de combate e progressão.

### 🛠️ Tecnologias & Ferramentas
- **Engine**: Unity 2D/3D
- **Linguagem**: C#
- **Física**: Unity Physics 2D
- **Renderização**: Sprites e modelos 3D
- **Versionamento**: Git & GitHub

### 🎮 Funcionalidades Principais

#### 1. **Movimentação e Animação**
- Movimentação em 8 direções (cima, baixo, esquerda, direita e diagonais)
- Animações fluidas sincronizadas com física
- Sistema de orientação de personagem baseado em input
- Movimento suave com aceleração e desaceleração

#### 2. **Sistema de Vida e Combate**
- Sistema de pontos de vida (HP) com feedback visual
- Dano e morte de inimigos
- Knockback realista após colisão
- Sistema modular de dano

#### 3. **Inimigos e IA**
- Patrulhamento e detecção de jogador
- Comportamento de perseguição
- Colisões com obstáculos
- Diferentes tipos de inimigos com comportamentos únicos

#### 4. **Ambiente e Cenários**
- Tilemap para design de níveis
- Cenários variados e interativos
- Colisões com paredes e obstáculos
- Zona de respawn

#### 5. **Câmera**
- Sistema de follow que acompanha o jogador
- Suavização de movimento (smooth damping)
- Limites de câmera para não sair do mapa
- Zoom adaptativo em situações específicas

#### 6. **Interface do Jogo (HUD)**
- Exibição de vida em tempo real
- Minimapa ou indicadores de posição
- UI para inventário
- Status do jogador visível

### 💡 Habilidades Demonstradas

| Habilidade | Descrição |
|-----------|-----------|
| **Animação** | Criação e sincronização de animações 8 direções com blend de movimento |
| **Colisão** | Detecção e tratamento de colisões com physics 2D |
| **Scripts Modulares** | Arquitetura limpa com componentes reutilizáveis |
| **Programação OOP** | Uso de herança, polimorfismo e interfaces em C# |
| **Design de Sistemas** | Implementação de sistemas de vida, dano e progressão |
| **Otimização** | Gerenciamento eficiente de objetos e eventos |
| **Git & Versionamento** | Controle de versão e estrutura de projeto profissional |

### ⚙️ Organização Profissional do Projeto

O projeto segue padrões de organização enterprise com separação clara de responsabilidades:

#### 📦 **Assets/ - Separados por Tipo**
```
✅ Player/        → Modelos, animações e prefabs do jogador
✅ Enemies/       → Diferentes inimigos com IA dedicada
✅ Boss/          → Chefes com mecânicas especiais
✅ FX/            → Efeitos visuais e partículas
✅ UI/            → Interface de usuário e menus
✅ Items/         → Objetos colecionáveis e equipáveis
✅ Prefabs/       → Componentes reutilizáveis
✅ Scenes/        → Cenas organizadas por nível
```

#### 🔧 **Scripts/ - Organizados por Funcionalidade**
```
✅ Player/        → PlayerMovement, PlayerHealth, PlayerCombat, etc
✅ Systems/       → CameraFollow, GameManager, SaveSystem, etc
✅ Utils/         → Helpers, Constants, Extensions
```

#### 🎬 **Scenes/ - Múltiplos Níveis**
```
✅ MainMenu.unity    → Menu principal
✅ Level1.unity      → Primeiro nível
✅ Level2.unity      → Segundo nível
✅ BossArena.unity   → Arena do chefe
✅ GameOver.unity    → Tela de game over
```

#### 🏗️ **Estrutura de Build**
```
✅ Build/         → Executáveis compilados para PC/WebGL
✅ ProjectSettings/→ Configurações otimizadas do Unity
✅ Packages/      → Dependências do projeto (.json manifest)
```

### 📁 Estrutura do Projeto

```
zeldinha-3d-unity/
├── Assets/
│   ├── Player/
│   │   ├── Models/
│   │   ├── Animations/
│   │   ├── Materials/
│   │   └── Prefabs/
│   │       └── Player.prefab
│   ├── Enemies/
│   │   ├── Models/
│   │   ├── Animations/
│   │   ├── Materials/
│   │   ├── Prefabs/
│   │   │   ├── Goblin.prefab
│   │   │   ├── Skeleton.prefab
│   │   │   └── Slime.prefab
│   │   └── Scripts/
│   │       ├── EnemyAI.cs
│   │       ├── EnemyHealth.cs
│   │       └── EnemyPatrol.cs
│   ├── Boss/
│   │   ├── Models/
│   │   ├── Animations/
│   │   ├── Materials/
│   │   └── Prefabs/
│   │       └── BossEnemy.prefab
│   ├── FX/
│   │   ├── Particles/
│   │   ├── Shaders/
│   │   ├── Materials/
│   │   └── Prefabs/
│   │       ├── SlashEffect.prefab
│   │       ├── ExplosionEffect.prefab
│   │       └── HealEffect.prefab
│   ├── UI/
│   │   ├── Sprites/
│   │   ├── Fonts/
│   │   ├── Prefabs/
│   │   │   ├── HUD.prefab
│   │   │   ├── MainMenu.prefab
│   │   │   ├── PauseMenu.prefab
│   │   │   └── InventoryUI.prefab
│   │   └── Scripts/
│   │       ├── UIManager.cs
│   │       ├── HealthBar.cs
│   │       └── InventoryUI.cs
│   ├── Items/
│   │   ├── Models/
│   │   ├── Materials/
│   │   ├── Prefabs/
│   │   │   ├── HealthPotion.prefab
│   │   │   ├── Sword.prefab
│   │   │   └── Shield.prefab
│   │   └── Scripts/
│   │       ├── Item.cs
│   │       └── ItemManager.cs
│   ├── Scripts/
│   │   ├── Player/
│   │   │   ├── PlayerMovement.cs
│   │   │   ├── PlayerHealth.cs
│   │   │   ├── PlayerAnimator.cs
│   │   │   ├── PlayerCombat.cs
│   │   │   └── PlayerInventory.cs
│   │   ├── Systems/
│   │   │   ├── CameraFollow.cs
│   │   │   ├── DamageSystem.cs
│   │   │   ├── GameManager.cs
│   │   │   └── SaveSystem.cs
│   │   └── Utils/
│   │       ├── Helpers.cs
│   │       ├── Constants.cs
│   │       └── Extensions.cs
│   ├── Prefabs/
│   │   ├── Interactables/
│   │   ├── Obstacles/
│   │   └── Loot/
│   └── Scenes/
│       ├── MainMenu.unity
│       ├── Level1.unity
│       ├── Level2.unity
│       ├── BossArena.unity
│       └── GameOver.unity
├── ProjectSettings/
│   └── [Configurações do Unity]
├── Packages/
│   └── manifest.json
├── Build/
│   └── [Builds executáveis]
├── README.md
└── .gitignore
```

### 🎯 Principais Componentes de Código

#### PlayerMovement.cs
```csharp
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;

    private void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;
    }

    private void FixedUpdate()
    {
        rb.velocity = movement * moveSpeed;
    }
}
```

#### EnemyAI.cs
```csharp
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float moveSpeed = 3f;
    private Transform player;
    private Rigidbody2D rb;

    private void Update()
    {
        if (IsPlayerDetected())
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

    private bool IsPlayerDetected()
    {
        return Vector2.Distance(transform.position, player.position) < detectionRange;
    }
}
```

### 🚀 Como Rodar o Projeto

1. **Clone o repositório**
   ```bash
   git clone [seu-repositorio-aqui]
   cd Zeldinha
   ```

2. **Abra em Unity**
   - Abra o Unity Hub
   - Clique em "Open Project"
   - Selecione a pasta do projeto
   - Espere o Unity importar os assets

3. **Execute o Jogo**
   - Abra a cena principal em `Assets/Scenes/MainScene.unity`
   - Clique no botão "Play" (Ctrl + P)

### 🎮 Controles

| Ação | Controle |
|------|----------|
| Movimento | Setas ou WASD |
| Atacar | Espaço ou Mouse |
| Inventário | I |
| Pausa | ESC |

### 📈 Futuras Melhorias

- [x] Assets/ separados por tipo (Player, Enemies, Boss, FX, UI, Items)
- [x] Scripts/ organizados por funcionalidade
- [x] Scenes/ com múltiplos níveis
- [x] Build/ para executáveis
- [x] ProjectSettings/ e Packages/ do Unity
- [ ] Sistema de inventário completo
- [ ] Dialogue system avançado
- [ ] Sistema de save/load persistente
- [ ] Efeitos sonoros e música dinâmica
- [ ] Otimização para mobile
- [ ] Multiplayer local

### 🔗 Links

- **Repositório**: (adicionar link quando disponível)
- **Build Executável**: (adicionar quando disponível)
- **Gameplay Video**: (adicionar quando disponível)

---

## 📊 Estatísticas do Projeto

- **Linguagem**: C#
- **Linhas de Código**: ~2500+
- **Tempo de Desenvolvimento**: Contínuo
- **Compatibilidade**: PC, WebGL (planejado)
- **Versão do Unity**: 2022 LTS ou superior
- **Status**: ✅ Estrutura Base Completa e Otimizada

---

## 📝 Licença

Este projeto está disponível sob a licença MIT. Veja o arquivo LICENSE para mais detalhes.

---

## 👤 Contato

Se você tem interesse em colaborar ou gostaria de saber mais sobre meu trabalho, sinta-se livre para entrar em contato!

**Email**: [seu-email@exemplo.com]  
**LinkedIn**: [seu-linkedin]  
**GitHub**: [seu-github]

---

**Desenvolvido com ❤️ em Unity**

# 📚 Guia Completo de Implementação - RPG Zelda-Like

## ✅ Scripts Criados

### 🎮 **Player/** (Scripts do Jogador)
- **PlayerMovement.cs** - Movimentação em 8 direções com aceleração/desaceleração
- **PlayerCombat.cs** - Sistema de combate com ataque em área
- **PlayerInventory.cs** - Gerenciamento de inventário

### 👾 **Enemies/** (Scripts de Inimigos)
- **EnemyAI.cs** - Base para IA de inimigos
- **BasicEnemy.cs** - Inimigo básico com patrulha e perseguição
- **FlyingEnemy.cs** - Inimigo voador com órbita
- **RangedEnemy.cs** - Inimigo com ataque à distância

### 🎮 **Systems/** (Sistemas Principais)
- **Health.cs** - Sistema de vida/saúde
- **CameraFollow.cs** - Câmera que segue o jogador
- **GameManager.cs** - Gerenciador principal do jogo
- **Projectile.cs** - Projéteis disparados por inimigos
- **CollectibleItem.cs** - Itens colecionáveis
- **EnemySpawner.cs** - Spawner de inimigos
- **DynamicLight.cs** - Luz dinâmica com flicker
- **ParticleEffectSpawner.cs** - Efeitos de partículas
- **AudioManager.cs** - Gerenciador de áudio
- **SaveSystem.cs** - Sistema de salvamento
- **RespawnZone.cs** - Zona de respawn
- **Portal.cs** - Portal de teleportação
- **DamageZone.cs** - Zona que causa dano
- **HealingZone.cs** - Zona que cura

### 🎨 **UI/** (Interface)
- **HealthBar.cs** - Barra de vida
- **GameHUD.cs** - HUD principal do jogo
- **PauseMenu.cs** - Menu de pausa
- **GameOverScreen.cs** - Tela de Game Over

### 🛠️ **Utils/** (Utilitários)
- **Constants.cs** - Constantes globais
- **Extensions.cs** - Extensões úteis para tipos do Unity

---

## 🚀 Como Usar

### 1. **Setup Inicial do Jogador**

1. Crie um GameObject chamado "Player"
2. Adicione os componentes:
   - `Rigidbody2D` (Body Type: Dynamic, Gravity Scale: 0, Constraints: Freeze Rotation Z)
   - `Collider2D` (Circle ou Box)
   - `Animator` (com transições configuradas)
   - Scripts: `PlayerMovement`, `PlayerCombat`, `Health`, `PlayerInventory`

```csharp
// Exemplo de setup via código
GameObject player = new GameObject("Player");
player.tag = "Player";

Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
rb.bodyType = RigidbodyType2D.Dynamic;
rb.gravityScale = 0;
rb.constraints = RigidbodyConstraints2D.FreezeRotation;

player.AddComponent<CircleCollider2D>();
player.AddComponent<Animator>();
player.AddComponent<PlayerMovement>();
player.AddComponent<PlayerCombat>();
player.AddComponent<Health>();
player.AddComponent<PlayerInventory>();
```

### 2. **Configurazione de Câmera**

```csharp
// A câmera é automaticamente configurada ao encontrar o Player
// Adicione CameraFollow.cs a um GameObject com Camera2D
camera.AddComponent<CameraFollow>();
```

### 3. **Criação de Inimigos**

```csharp
// Inimigo Básico
GameObject enemy = new GameObject("BasicEnemy");
enemy.tag = "Enemy";

Rigidbody2D rb = enemy.AddComponent<Rigidbody2D>();
rb.bodyType = RigidbodyType2D.Dynamic;
rb.gravityScale = 0;

enemy.AddComponent<CircleCollider2D>();
enemy.AddComponent<Animator>();
enemy.AddComponent<Health>();
enemy.AddComponent<BasicEnemy>();
```

### 4. **Sistema de Vida**

```csharp
// Aplicar dano
Health health = GetComponent<Health>();
health.TakeDamage(10f, knockbackDirection, knockbackForce);

// Curar
health.Heal(20f);

// Monitorar morte
health.OnDeath += () => Debug.Log("Morreu!");
health.OnHealthChanged += (currentHealth) => Debug.Log($"HP: {currentHealth}");
```

### 5. **Combate do Jogador**

```csharp
// Configurar aaque
PlayerCombat combat = GetComponent<PlayerCombat>();
combat.SetAttackDamage(15f);

// Attack é automático com ESPAÇO ou Mouse Esquerdo
```

### 6. **Inventário**

```csharp
PlayerInventory inventory = GetComponent<PlayerInventory>();
inventory.AddItem(1, 5);  // Adiciona 5 moedas (ID 1)
int coinCount = inventory.GetItemCount(1);
```

### 7. **Spawning de Inimigos**

```csharp
EnemySpawner spawner = GetComponent<EnemySpawner>();
// Configura no Inspector com prefabs de inimigos
// Spawna automaticamente quando há espaço
```

### 8. **GameManager**

```csharp
// Pausar jogo
GameManager.Instance.Pause();

// Retomar
GameManager.Instance.Resume();

// Reiniciar nível
GameManager.Instance.RestartLevel();

// Carregar cena
GameManager.Instance.LoadScene("MainMenu");
```

### 9. **Salvar e Carregar**

```csharp
// Salvar
SaveSystem.Instance.SaveGame();

// Carregar
SaveSystem.Instance.LoadGame();

// Verificar se existe save
if (SaveSystem.Instance.HasSave())
{
    SaveSystem.Instance.LoadGame();
}
```

### 10. **Áudio**

```csharp
// Música
AudioManager.Instance.PlayMusic(musicClip);

// Efeito sonoro
AudioManager.Instance.PlaySFX(sfxClip);

// Controlar volume
AudioManager.Instance.SetMasterVolume(0.8f);
```

---

## 🏗️ Estrutura de Tags e Layers

### Tags Necessárias:
- `Player` - Para o jogador
- `Enemy` - Para inimigos
- `Obstacle` - Para obstáculos
- `Ground` - Para o chão

### Layers Recomendados:
- `Player` - Layer do jogador
- `Enemy` - Layer de inimigos
- `Ground` - Layer do terreno

---

## 📊 Arquitetura de Eventos

Todos os sistemas usam eventos do Unity para comunicação:

```csharp
// Health.cs
public event Action<float> OnHealthChanged;
public event Action OnDeath;
public event Action OnTakeDamage;

// PlayerCombat.cs é automático com input

// CollectibleItem.cs
public event Action<int, int> OnCollected;

// GameManager.cs
public event Action OnGamePaused;
public event Action OnGameResumed;
```

---

## 🎨 Configurações Recomendadas

### Player Movement
- Move Speed: 5-7
- Acceleration: 0.3-0.5
- Deceleration: 0.3-0.5

### Player Combat
- Attack Cooldown: 0.5-1.0
- Attack Damage: 10-20
- Attack Range: 1-1.5
- Knockback Force: 3-8

### Camera
- Smooth Damp: 0.2-0.4
- Z Offset: -10 (para 2D)

### Basic Enemy
- Detection Range: 10-15
- Attack Range: 1.5-2.5
- Move Speed: 2-5
- Attack Cooldown: 1-2
- Attack Damage: 5-10

---

## 🐛 Debugging

Gizmos para visualizar alcances:

```csharp
// No Scene View, você verá:
// - Verde: Alcance de detecção (inimigos)
// - Vermelho: Alcance de ataque (do jogador)
// - Ciano: Portais e destinos
```

---

## ✨ Features Extras

### Luz Dinâmica
```csharp
DynamicLight light = GetComponent<DynamicLight>();
light.SetFlicker(true);
light.SetIntensity(0.8f);
```

### Efeitos de Partículas
```csharp
ParticleEffectSpawner.Instance.SpawnDamageEffect(position);
ParticleEffectSpawner.Instance.SpawnDeathEffect(position);
```

### Zones Especiais
- **DamageZone** - Causa dano contínuo
- **HealingZone** - Cura contínua
- **Portal** - Teleporta para outro local
- **RespawnZone** - Restaura vida completa

---

## 📝 Próximos Passos

1. Criar Animator com estados de movimento e combate
2. Configurar sprite sheets e animações
3. Criar tilemap do nível
4. Adicionar efeitos sonoros e música
5. Implementar sistema de loot/drops
6. Adicionar boss com comportamento especial
7. Criar UI de menu principal

---

## 🔗 Dependências

Requer:
- **TextMeshPro** (para UI)
- **Animator** com Human rig ou Custom rig
- **2D Physics** do Unity
- **Audio Source** para som

---

## 📦 Prefabs Recomendados

Crie prefabs para:
- Player
- BasicEnemy
- FlyingEnemy
- RangedEnemy
- Projectile
- Moeda/Item colecionável
- Efeitos de partículas

---

**👨‍💻 Desenvolvido como portfólio RPG Zelda-Like em Unity**

Todos os scripts seguem boas práticas de programação, são bem documentados e reutilizáveis!

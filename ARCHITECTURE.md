# 🏗️ Arquitetura e Fluxo do Sistema

## Diagrama de Dependências

```
┌─────────────────────────────────────────────────────────────┐
│                    GameManager (Singleton)                  │
│                  (Gerencia estado do jogo)                  │
└────────────────────────────┬────────────────────────────────┘
                             │
              ┌──────────────┼──────────────┐
              │              │              │
              ▼              ▼              ▼
        ┌─────────┐    ┌──────────┐   ┌─────────┐
        │ Player  │    │ Enemies  │   │  Camera │
        └─────────┘    └──────────┘   └─────────┘
              │              │              │
         ┌────┴────┐    ┌────┴────┐        │
         │          │    │         │        │
         ▼          ▼    ▼         ▼        ▼
     Movement   Combat Health   EnemyAI  CameraFollow
     Inventory  Damage  Events   Patrol
     
```

## Fluxo de Inicialização

```
1. Scene Loads
   ↓
2. GameManager.Awake()
   │ ├─ Verifica singleton
   │ └─ DontDestroyOnLoad
   ↓
3. Todos componentes Awake()
   │ ├─ Player components inicializam
   │ ├─ Enemy components inicializam
   │ └─ Systems (Camera, Audio, etc)
   ↓
4. GameManager.Start()
   │ └─ Encontra Player Object
   ↓
5. Outros Start()
   │ ├─ Health se inscreve em eventos
   │ ├─ CameraFollow encontra Player
   │ └─ Enemies se registram
   ↓
6. Game Loop (Update/LateUpdate/FixedUpdate)
```

## Ciclo de Vida do Combate

```
PlayerCombat.Update()
   ├─ HandleAttackInput()
   │  └─ Input → PerformAttack()
   │     ├─ Physics2D.OverlapCircleAll()
   │     │  └─ Procura inimigos em range
   │     └─ DetectAndDamageEnemies()
   │        └─ enemyHealth.TakeDamage()
   │           ├─ Reduz HP
   │           ├─ Aplica knockback
   │           ├─ Invoca OnTakeDamage
   │           ├─ Invoca OnHealthChanged
   │           └─ Verifica se morreu
   │              └─ Invoca OnDeath
   └─ UpdateAttackCooldown()
```

## Sistema de Vida - Fluxo de Eventos

```
Health Component:
   ├─ OnTakeDamage
   │  └─ Listeners:
   │     ├─ ParticleEffectSpawner.SpawnDamageEffect()
   │     └─ AudioManager.PlaySFX()
   │
   ├─ OnHealthChanged
   │  └─ Listeners:
   │     ├─ HealthBar.UpdateHealthBar()
   │     └─ GameHUD.UpdateCoinText()
   │
   └─ OnDeath
      └─ Listeners:
         ├─ ParticleEffectSpawner.SpawnDeathEffect()
         ├─ AudioManager.PlaySFX()
         ├─ PlayerMovement.SetCanMove(false)
         └─ GameOverScreen.ShowGameOver()
```

## IA de Inimigos - Máquina de Estados

```
┌─────────────────────────────────────┐
│         EnemyAI.UpdateState()       │
└─────────────────────────────────────┘
              │
              ├─ distanceToPlayer <= attackRange
              │  └─ STATE: Attack
              │     └─ Executa ataque
              │
              ├─ distanceToPlayer <= detectionRange
              │  └─ STATE: Chase
              │     └─ Move towards player
              │
              ├─ distanceToPlayer > detectionRange
              │  └─ STATE: Patrol
              │     └─ Move between points
              │
              └─ health.IsAlive == false
                 └─ STATE: Dead
                    └─ Stop movement
```

## Fluxo de Input

```
Update() Frame:
   │
   ├─ PlayerMovement.GetInput()
   │  ├─ Input.GetAxis("Horizontal")
   │  ├─ Input.GetAxis("Vertical")
   │  └─ Normaliza diagonal
   │
   ├─ PlayerCombat.HandleAttackInput()
   │  ├─ Input.GetKeyDown(KeyCode.Space)
   │  └─ Input.GetMouseButtonDown(0)
   │
   └─ GameManager.HandlePauseInput()
      └─ Input.GetKeyDown(KeyCode.Escape)

FixedUpdate() Frame:
   │
   └─ PlayerMovement.ApplyMovement()
      ├─ Calcula velocidade
      └─ rigidbody.velocity = newVelocity
```

## Sistema de Salvamento

```
SaveGame()
   ├─ Encontra Player
   ├─ Coleta dados:
   │  ├─ Posição (x, y)
   │  ├─ Vida atual
   │  └─ Inventário (moedas)
   ├─ Serializa para JSON
   └─ PlayerPrefs.SetString()

LoadGame()
   ├─ PlayerPrefs.GetString()
   ├─ Desserializa JSON
   ├─ Executa restaurações:
   │  ├─ Transform.position
   │  ├─ Health.SetMaxHealth()
   │  └─ Inventory.AddItem()
   └─ Debug.Log("Carregado!")
```

## Fluxo de Câmera

```
LateUpdate() (executado após todos Update)
   │
   └─ CameraFollow.LateUpdate()
      ├─ CalculaTargetPosition()
      │  ├─ target.position + offset
      │  └─ z = -10
      │
      ├─ Se useConfiner:
      │  └─ ConfineCamera()
      │     ├─ Calcula limites
      │     └─ Clamp posição
      │
      └─ Vector3.SmoothDamp()
         └─ transform.position = suave
```

## Sistema de Áudio

```
AudioManager (Singleton)
   │
   ├─ PlayMusic(clip)
   │  ├─ musicSource.clip = clip
   │  ├─ musicSource.loop = true
   │  └─ musicSource.Play()
   │
   ├─ PlaySFX(clip)
   │  └─ sfxSource.PlayOneShot(clip)
   │
   └─ SetVolume()
      ├─ UpdateaMusicVolume()
      └─ UpdateSFXVolume()
```

## Integrações Principais

### Player → Systems
```
PlayerMovement:
   ├─ → rigidbody.velocity (Physics)
   ├─ → animator.SetFloat (Animation)
   └─ → Health.OnDeath (Listen)

PlayerCombat:
   ├─ → Health.TakeDamage (Enemies)
   ├─ → ParticleEffectSpawner (Effects)
   ├─ → animator.SetBool (Animation)
   └─ → Audio (SFX)

PlayerInventory:
   └─ → CollectibleItem.AddItem()
```

### Enemies → Systems
```
EnemyAI:
   ├─ → rigidbody.velocity
   ├─ → animator.SetFloat
   └─ → Health.TakeDamage

BasicEnemy:
   ├─ → Player.Health.TakeDamage
   └─ → animator.SetBool

RangedEnemy:
   └─ → Instantiate(projectile)

FlyingEnemy:
   ├─ → rigidbody.velocity (órbita)
   └─ → Player.Health.TakeDamage
```

### Systems → UI
```
Health:
   ├─ OnHealthChanged → HealthBar.UpdateHealthBar()
   └─ OnDeath → GameOverScreen.ShowGameOver()

GameManager:
   ├─ OnGamePaused → PauseMenu.ShowPausePanel()
   └─ OnGameResumed → PauseMenu.HidePausePanel()

CollectibleItem:
   └─ OnCollected → GameHUD.UpdateCoinText()
```

## Ordem de Execução Detalhada

### Initialization Phase
```
1. Awake()
   ├─ GameManager.Awake() → Singleton setup
   ├─ Player components Awake()
   ├─ Enemy components Awake()
   └─ System components Awake()

2. Start()
   ├─ Health.Start() → Se inscreve em eventos
   ├─ EnemyAI.Start() → Encontra Player
   ├─ CameraFollow.Start() → Encontra Player
   ├─ GameManager.Start() → Inicializa game
   └─ UI components Start() → Setup
```

### Game Loop Phase (cada frame)
```
1. Input Events
   └─ OnGUI(), Update() priority events

2. Update()
   ├─ PlayerMovement.Update() → GetInput()
   ├─ PlayerCombat.Update() → HandleAttackInput()
   ├─ EnemyAI.Update() → UpdateState()
   ├─ Health.Update() → invincibilityTimer
   ├─ GameManager.Update() → HandlePause()
   └─ Animators updated

3. Physics Simulation
   └─ FixedUpdate()
      ├─ PlayerMovement.FixedUpdate() → ApplyMovement()
      ├─ Physics2D.Simulate()
      └─ Collision callbacks

4. LateUpdate()
   ├─ CameraFollow.LateUpdate() → SmoothDamp()
   └─ Particle systems update

5. Rendering
   └─ OnRenderObject()
```

---

## Padrões de Comunicação

### 1. **Direct Reference**
```csharp
// Quando precisa acessar diretamente
PlayerMovement movement = GetComponent<PlayerMovement>();
movement.SetCanMove(false);
```

### 2. **Events/Delegates**
```csharp
// Para notificações
health.OnDeath += () => ShowGameOver();
```

### 3. **Singleton**
```csharp
// Acesso global
GameManager.Instance.Pause();
AudioManager.Instance.PlaySFX(clip);
```

### 4. **Tags/FindGameObject**
```csharp
// Para descobrir GameObjects em runtime
GameObject player = GameObject.FindGameObjectWithTag("Player");
```

---

## Performance Considerations

```
Optimization Points:
├─ Physics2D.OverlapCircleAll() → Usado apenas em ataque
├─ GameObject.FindGameObjectWithTag() → Cached em Start()
├─ animator.SetFloat() → Otimizado por frame
└─ Rigidbody.velocity → Preferível a AddForce() aqui

Garbage Collection:
├─ Evita Instantiate em Update()
├─ Object pooling para projéteis/efeitos
└─ Sem LINQ em loops críticos
```

---

Esta arquitetura oferece:
- ✅ **Modularidade** - Componentes independentes
- ✅ **Reutilizabilidade** - Fácil copiar para outros projetos
- ✅ **Extensibilidade** - Adicionar novos inimigos/sistemas
- ✅ **Performance** - Sem alocações desnecessárias
- ✅ **Manutenibilidade** - Código limpo e bem organizado

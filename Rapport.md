# Rapport du projet C#: Tower Defense

Participant : Florian JURQUET 24092

## 1. Introduction

Mon projet est un jeu de type Tower Defense, développé en C# avec Avalonia UI. Les ennemis se déplacent depuis une case d'apparition jusqu'à la base du joueur. Ce dernier gagne de l'or en éliminant les ennemis, qu'il peut ensuite utiliser pour construire, améliorer et vendre des tours. La partie se termine par une victoire (lorsque toutes les vagues d'ennemis ont été éliminées) ou une défaite (lorsque la base est détruite). Les meilleurs scores sont sauvegardés.

Contraintes a respecté lors de la conception:

- Le jeu doit fonctionner en temps réel et la logique du jeu doit être séparée de l'interface utilisateur (architecture MVVM), afin de pouvoir être testée indépendamment d'Avalonia.
- Il doit être possible d'ajouter de nouvelles tours, de nouveaux ennemis, de nouvelles vagues ou de nouvelles cartes sans modifier le code existant.
- Au moins deux patrons de conception (design patterns) doivent être utilisés, ainsi que les principes SOLID.

### Contenu

- 3 types de tours : basic (tir sur une seule cible), area (dégâts de zone) et slow (ralentit les ennemis).
- Possibilité de construire, améliorer (jusqu'au niveau 3) et vendre des tours (remboursement de 70 % du prix), avec un système économique basé sur l'or.
- 5 types d'ennemis : normal, fast (rapide), tank (résistant), flyer (vole directement vers la base) et un boss.
- 3 stratégies de ciblage, modifiables pour chaque tour pendant la partie : Closest (ennemi le plus proche), Strongest (ennemi le plus puissant) et Weakest (ennemi le plus faible).
- Victoire (toutes les vagues ont été éliminées) et défaite (base détruite).
- Sauvegarde persistante des meilleurs scores (vague atteinte, victoire ou défaite, or dépensé, date).
- Fonctionnalité supplémentaire : un boss immunisé au ralentissement, possédant beaucoup de points de vie et capable de détruire la base en un seul coup.
- Bouton de redémarrage disponible après une partie.
- Les cartes peuvent être modifiées dans `Map1.json`, de nouveaux ennemis peuvent être créés dans `EnemyType.json`, de nouvelles tours dans `TowerType.json` et de nouvelles vagues dans `Wave.json`.
- Les scores sont sauvés dans `scores.json` dans `%AppData%`, en dehors des fichiers contenant le code car il est mis à jour pedant la partie.

## 2. Fonctionnalité supplémentaire : Le Boss

J'ai choisi d'intégrer un boss car, grâce à notre architecture, il est défini uniquement dans le `EnemyType.json`. Aucune nouvelle classe n'est nécessaire, cela prouve l'extenssiblitié du projet

```json
{
  "type": "boss",
  "health": 60,
  "speed": 3,
  "reward": 150,
  "damage": 100,
  "color": "Navy",
  "size": 30,
  "immuneToSlow": true
}
```

Il apparaît seul à la fin de la dernière vague (`Wave.json`, vague 11). Il se distingue des autres ennemis de trois manières :

- Beaucoup de points de vie (60)
- Immunité à la tour de ralentissement : la méthode `Slow()` s'arrête immédiatement si `ImmuneToSlow` est à `true`.
- Dégâts de 100, l'intégralité des points de vie de la base. Autrement dit, s'il atteint la base, la partie est perdue.

Dans `Enemy.cs`

```csharp
public void Slow(double factor, double duration)
{
    if (ImmuneToSlow) return;
    Speed = baseSpeed * factor;
    slowTimer = duration;
}
```

Le joueur doit donc économiser son or et améliorer les tours spécialisées dans les dégâts, car le ralentissement est inutile contre cet ennemi.

## 3. Diagramme de classe

```mermaid
classDiagram
    direction LR

    class GameEngine {
        +double time
        +List~Enemy~ Enemies
        +List~Tower~ Towers
        +Wallet Wallet
        +GameBase gamebase
        +Wave Wave
        +GameState State
        +Update(deltaTime)
        +CanBuild(row, column) bool
        +BuildTower(type, row, column) Tower
        +UpgradeTower(tower)
        +SellTower(tower)
        +GetTower(row, column) Tower
    }

    class GameMap {
        +List~Tile~ tiles
        +GetTile(row, column) Tile
        +GetPath() List~Tile~
    }
    class Tile {
        +int Row
        +int Column
        +TileType Type
    }
    class TileType {
        <<enumeration>>
        Track
        Buildable
        Spawn
        Base
    }
    class LoadMap {
        +Load(filepath) GameMap
    }

    class Wave {
        +int WaveNumber
        +bool AllSpawned
        +Update(deltaTime) string
    }
    class LoadWave {
        +Load(filepath) WaveData
    }

    class Wallet {
        +int Gold
        +int TotalSpent
        +CanAfford(price) bool
        +Spend(price)
        +Earn(amount)
    }
    class GameBase {
        +int Health
        +bool IsDestroyed
        +TakeDamage(damage)
    }
    class GameState {
        <<enumeration>>
        Playing
        Won
        Lost
    }

    class Enemy {
        +double X
        +double Y
        +double Speed
        +int Health
        +int MaxHealth
        +int GoldReward
        +int Damage
        +bool ReachedBase
        +bool EnemyDead
        +Update(deltaTime)
        +TakeDamage(damage)
        +Slow(factor, duration)
    }
    class EnemyFactory {
        -Dictionary definitions
        -Dictionary movements
        +Create(type) Enemy
    }
    class EnemyDefinition {
        +string type
        +int health
        +double speed
        +int reward
        +int damage
        +string movement
    }
    class MovementStrat {
        <<interface>>
        +Move(enemy, deltaTime)
    }
    class PathMovement
    class FlyingMovement

    class Tower {
        +int Row
        +int Column
        +double Range
        +int Damage
        +double Reload
        +int Level
        +TargetingStrat targeting
        +Update(deltaTime, enemies)
        +CanUpgrade() bool
        +Upgrade()
        +SellPrice() int
        +InRange(enemy) bool
    }
    class TowerFactory {
        -Dictionary definitions
        -Dictionary attacks
        +Types List~string~
        +Create(type, row, column) Tower
        +GetCost(type) int
    }
    class TowerDefinition {
        +string type
        +string attack
        +int cost
        +double range
        +int damage
        +double reload
    }
    class AttackStrat {
        <<interface>>
        +Fire(tower, target, enemies)
    }
    class SingleAttack
    class AreaAttack
    class SlowAttack
    class TargetingStrat {
        <<interface>>
        +string Name
        +Choose(tower, enemies) Enemy
    }
    class ClosestTargeting
    class StrongestTargeting
    class WeakestTargeting

    class ScoreRepository {
        <<interface>>
        +Load() List~ScoreEntry~
        +Add(entry)
    }
    class ScoreRepositoryJson
    class ScoreEntry {
        +int Wave
        +string Result
        +int GoldSpent
        +string Date
    }

    class MainViewModel {
        +ObservableCollection towersview
        +ObservableCollection enemiesview
        +StartGame()
        +SelectTile(tile)
        +BuildTower()
        +UpgradeSelectedTower()
        +SellSelectedTower()
        +ChangeTargeting()
        +OnTick()
    }
    class TileViewModel
    class TowerViewModel
    class EnemyViewModel
    class MainWindow

    GameEngine *-- Wallet
    GameEngine *-- GameBase
    GameEngine *-- Wave
    GameEngine o-- Tower
    GameEngine o-- Enemy
    GameEngine --> GameState
    GameEngine --> EnemyFactory
    GameEngine --> TowerFactory
    GameEngine --> GameMap

    GameMap o-- Tile
    Tile --> TileType
    LoadMap ..> GameMap : creates
    LoadWave ..> Wave : data for

    EnemyFactory ..> Enemy : creates
    EnemyFactory ..> EnemyDefinition : reads
    Enemy --> MovementStrat
    MovementStrat <|.. PathMovement
    MovementStrat <|.. FlyingMovement

    TowerFactory ..> Tower : creates
    TowerFactory ..> TowerDefinition : reads
    Tower --> TargetingStrat
    Tower --> AttackStrat
    AttackStrat <|.. SingleAttack
    AttackStrat <|.. AreaAttack
    AttackStrat <|.. SlowAttack
    TargetingStrat <|.. ClosestTargeting
    TargetingStrat <|.. StrongestTargeting
    TargetingStrat <|.. WeakestTargeting

    ScoreRepository <|.. ScoreRepositoryJson
    ScoreRepositoryJson ..> ScoreEntry

    MainViewModel --> GameEngine
    MainViewModel --> ScoreRepository
    MainViewModel o-- TileViewModel
    MainViewModel o-- TowerViewModel
    MainViewModel o-- EnemyViewModel
    MainWindow ..> MainViewModel : binds to
```

`GameEngine` constitue l'élément central du jeu (gestion de l'argent, de la base, des vagues, des tours et des ennemis).
Les trois interfaces (`MovementStrat`, `AttackStrat`, `TargetingStrat`) regroupent les comportements qui peuvent être interchangeables. Les deux "Factories" permettent de créer les objets tours et enemies à partir des fichiers `.json`.
Les `ViewModels` constituent le seul lien entre la logique du jeu et la fenêtre (interface utilisateur).

## 4. Diagramme de séquence

Lors de la construction d'une tour.

```mermaid
sequenceDiagram
    actor P as Player
    participant V as MainWindow
    participant VM as MainViewModel
    participant Eng as GameEngine
    participant TF as TowerFactory
    participant W as Wallet

    P->>V: click on a tile
    V->>VM: SelectTile(tile)
    P->>V: click BUILD
    V->>VM: BuildTower()
    VM->>Eng: CanBuild(row, column)
    Eng-->>VM: true / false
    VM->>Eng: CanAffordTower(type)
    Eng-->>VM: true / false
    alt cannot build or not enough gold
        VM-->>V: message ("Terrain inconstructible" / "Pas assez d'or")
    else
        VM->>Eng: BuildTower(type, row, column)
        Eng->>TF: Create(type, row, column)
        TF-->>Eng: new Tower
        Eng->>W: Spend(cost)
        Eng-->>VM: Tower
        VM->>VM: towersview.Add(new TowerViewModel)
        VM-->>V: message "Tour construite"
    end
```

## 5. Diagramme d'activité

```mermaid
flowchart TD
    Start([Lancement du jeu]) --> Load[Chargement de la carte, des vagues et des définitions d'ennemis et de tours]
    Load --> Init[Création d'un nouveau GameEngine<br/>or, vie de la base et vagues réinitialisés]
    Init --> Loop{État = En cours ?}

    Loop -- oui --> Tick[Tick du timer : Update deltaTime]
    Tick --> Spawn{La vague indique<br/>qu'un ennemi est attendu ?}
    Spawn -- oui --> Create[EnemyFactory crée l'ennemi]
    Spawn -- non --> Move
    Create --> Move[Déplacement de chaque ennemi<br/>chemin ou vol]
    Move --> Shoot[Chaque tour : choisit une cible<br/>et tire si rechargée]
    Shoot --> Clean[Traitement des ennemis]

    Clean --> Dead{Ennemi mort ?}
    Dead -- oui --> Gold[Le joueur gagne la récompense]
    Dead -- non --> Arrived{Ennemi arrivé<br/>à la base ?}
    Arrived -- oui --> Damage[La base subit les dégâts de l'ennemi]
    Arrived -- non --> Check
    Gold --> Check
    Damage --> Check

    Check{Base détruite ?}
    Check -- oui --> Lost[État = Défaite]
    Check -- non --> AllDone{Tous les ennemis envoyés<br/>et aucun en vie ?}
    AllDone -- oui --> Won[État = Victoire]
    AllDone -- non --> Display[Le ViewModel rafraîchit l'écran]
    Display --> Input{Action du joueur ?}
    Input -- construire / améliorer / vendre / ciblage --> Rules[Le moteur vérifie l'or et les règles]
    Rules --> Loop
    Input -- aucune --> Loop

    Lost --> Save[Arrêt du timer et sauvegarde du score]
    Won --> Save
    Save --> End{Clic sur REJOUER ?}
    End -- oui --> Init
    End -- non --> Quit([Fermeture du jeu])
```

## 6. Design Patterns

### 6.1. Strategy Pattern

J'ai utilisé un pattern de stratégie avec des interfaces sur le ciblage, l'attaque et le déplacement.

| Stratégie   | Interface      | Implémentations                                        | Utilisée par |
| ----------- | -------------- | ------------------------------------------------------ | ------------ |
| Ciblage     | TargetingStrat | ClosestTargeting, StrongestTargeting, WeakestTargeting | Tower        |
| Attaque     | AttackStrat    | SingleAttack, AreaAttack, SlowAttack                   | Tower        |
| Déplacement | MovementStrat  | PathMovement, FlyingMovement                           | Enemy        |

Au départ, mes classes décidaient tout elles-mêmes. `Tower.Update` tirait toujours sur le premier ennemi de la liste, et `Enemy.Update` ne savait que suivre le chemin. Pour ajouter une nouvelle règle (viser l'ennemi le plus faible, toucher plusieurs ennemis à la fois, faire voler un ennemi), il aurait fallu ajouter des `if / else` dans `Tower` ou `Enemy`, et modifier du code qui fonctionnait déjà.

Pour remédier à ce problème, j'ai déplacé chaque comportement dans sa propre petite classe, derrière une interface. `Tower` et `Enemy` ne décident plus comment faire. Ils appellent seulement le comportement qu'on leur a donné.

```csharp
Enemy target = targeting.Choose(this, enemies);
if (target != null)
{
    attack.Fire(this, target, enemies);
    timer = 0;
}
```

Avantages:

- **Flexible** : le joueur peut changer le ciblage pendant la partie, et chaque tour a son propre ciblage.
- **Facile à étendre** : un nouveau comportement est une nouvelle classe et `Tower` et `Enemy` ne sont
  pas modifiées.
- **Simple à partager** : les stratégies ne gardent aucune donnée, donc un seul objet peut être
  utilisé par toutes les tours.

### 6.2. Factory pattern

`EnemyFactory.Create(type)` et `TowerFactory.Create(type, row, column)` construisent les objets à partir des définitions lues dans les fichiers `TowerType.json` et `EnemyType.json`.

Sans "factory", `GameEngine` devrait savoir construire chaque ennemi et chaque tour. Chaque nouvel ennemi ou nouvelle tour nous obligerait à modifier le moteur de jeu. Avec la "factory", les définitions sont lu une seule fois et l'objet est construit à la demande. Le moteur donne seulement un nom de type.

Par exempls, pour la tour `"slow"`, la "factory" lit ses informations dans `TowerType.json` (coût, portée, recharge...). Elle lit aussi le mot `"attack": "slow"` et donne à la tour le bon comportement : `SlowAttack`. Le code qui demande une tour n'a rien à écrire.

```csharp
TowerDefinition definition = definitions[type];
return new Tower(row, column, definition, attacks[definition.attack]);
```

Avantages:

- **Moteur simple** : `GameEngine` dit seulement `Create(type)`. Il ne connaît ni les information des .json ni les classes.
- **Facile à étendre** : un nouveau type est seulement à créer dans `TowerType.json` ou `EnemyType.json`.
- **Lien avec Strategy Pattern** : la factory donne aussi la bonne Strategy (déplacement ou attaque) aux nouvaux objets.

### 6.3. MVVM et Repository

J'utilise aussi le pattern **_MVVM_**, qui garde `GameLogic` sans aucune référence à Avalonia, comme ça je peux tester le code C# uniquement.

J'utilise également une **_Repository_** avec `ScoreRepository`, qui cache le fichier `scores.json` au jeu.

## 7. Principes SOLID

Rappel: **S**ingle Responability, **O**pen/Closed, **L**iskov Substitution, **I**nterface Segregation et **D**ependency Inversion

### 7.1. Open / Closed

Le principe établi que le code est ouvert à l'extension mais fermé à la modification du code existant.

Si on ne respecte pas ce principe, l'ajout d'une nouvelle tour, d'un nouvel ennemi ou d'une nouvelle vague aurait nécessité de modifier les classes GameEngine, Tower ou Enemy, avec le risque d'introduire des erreurs dans les fonctionnalités déjà opérationnelles.

Ici, le contenu (types d'ennemis, de tours, vagues) du jeu est défini sous forme de données dans une fichier `.json`et les comportements (attaque, ciblage, déplacement) sont gérés par des interfaces :

| Ce que je souhaite ajouter          | Ce que je dois faire                                              | Code existant à modifier                     |
| ----------------------------------- | ----------------------------------------------------------------- | -------------------------------------------- |
| Un nouvel ennemi (boss, flyer...)   | Ajouter l'énnemi dans `EnemyType.json`                            | Aucun                                        |
| Une nouvelle tour                   | Ajouter la tour dans `TowerType.json`                             | Aucun                                        |
| Une nouvelle vague                  | Modifier ou ajouter `Wave.json`                                   | Aucun                                        |
| Une nouvelle attaque ou déplacement | Créer une nouvelle classe implémentant l'interface correspondante | Une ligne d'enregistrement dans la "factory" |

### 7.2. Dependency Inversion

Selon le principe, une classe ne doit pas dépendre directement d'une autre classe précise, mais plutôt d'une interface qui définit ce qu'elle doit faire.

Si la classe `Tower` faisait directement appel à `SlowAttack` ou `ClosestTargeting`, il serait impossible d'utiliser un autre type d'attaque ou de ciblage sans devoir modifier son code.

Comment nous respectons ce principe. La classe `Tower` dépend des interfaces `AttackStrat` et `TargetingStrat`, tandis que la classe `Enemy` dépend de l'interface `MovementStrat`.

De son côté, le `ViewModel` utilise l'interface `ScoreRepository` pour accéder aux scores sauvegardés, sans connaître les détails de leur stockage.

## 8. Extensibilité

### Ajout d'une nouvelle tour: Sniper

Si nous utilisons une attaque "single" ou "area" déjà defini, je peux ajouter une nouvelle tour dans `TowerType.json` sans modifier de code.

```json
{
  "type": "sniper",
  "attack": "single",
  "cost": 120,
  "range": 5,
  "damage": 4,
  "reload": 2.5,
  "color": "Red",
  "effect": 0,
  "radius": 0,
  "upgradeCost": 80,
  "maxLevel": 3
}
```

Le bouton `TYPE DE TOUR` va parcourir tous les types de tour définis dans le fichier `TowerType.json`. Je pourrais ainsi choisir cette tour et la placer dans le jeu.

## 9. Conclusion

Le Tower Defense est complet et jouable, comprenant une carte et des vagues définies dans des fichiers, trois types de tours avec des fonctionnalités de construction, d'amélioration et de vente, ainsi que cinq types d'ennemis (dont un ennemi volant et un boss). Le jeu intègre également un système de points de vie pour la base, des conditions de victoire et de défaite, des stratégies de ciblage modifiables pendant la partie et une sauvegarde persistante des scores.

La logique du jeu est couverte par 20 tests unitaires (`dotnet test`), qui couvres les contionnalitées les plus importantes comme le porte-feuille, les enemies et la logique du `GameEngine`. L'architecture MVVM a permis de maintenir la logique du jeu indépendante d'Avalonia, rendant ainsi possibles les tests unitaires.

Le principal objectif du projet est le développement d'une architecture qui facilite évoluer et l'enrichissement du jeu. Grâce au `Strategy Patterns` pour gérer les comportements, à `Factory` pour la création des objets et aux fichiers `.json` pour définir le contenu du jeu, l'ajout d'un nouvel ennemi, d'une nouvelle tour ou d'un boss n'a nécessité aucune modification du code C# existant.

## 10. Utilisation de l'IA

Ce projet à été réalisé par Florian Jurquet, avec l'assistance du Large Language Model Claude by Anthorpic dans sa version gratuite (2026).
L'intelligence artificielle a été utilisée comme outil dans les domaines suivants:

- Compréhension du projet: aide à la compréhension de l'architecture et de la structure générale du projet.
- Tests unitaires: l'IA a réalisé les tests dans le projet `TowerDefenseApp.Tests`.
- Débogage: relacture du code dans le cas d'erreurs durant le développement du projet.
- Rédaction du rapport: reformulation de certains paragraphes et a réalisé des diagrammes Mermaid (supervisé par moi même).

Je tiens à préciser que l'ensemble du travail a été réalisé sous ma supervision. Aucune tâche n'a été automatisée ou exécutée de manière autonome par une intelligence artificielle.

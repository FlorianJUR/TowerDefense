# Rapport du projet C#: Tower Defense

Participant : Florian JURQUET 24092

## 1. Introduction

Mon projet est un jeu de type Tower Defense, développé en C# avec Avalonia UI. Les ennemis se déplacent depuis une case d'apparition jusqu'à la base du joueur. Ce dernier gagne de l'or en éliminant les ennemis, qu'il peut ensuite utiliser pour construire, améliorer et vendre des tours. La partie se termine par une victoire (lorsque toutes les vagues d'ennemis ont été éliminées) ou une défaite (lorsque la base est détruite). Les meilleurs scores sont sauvegardés.

Contraintes a respecté lors de la conception:

- Le jeu doit fonctionner en temps réel et la logique du jeu doit être séparée de l'interface utilisateur (architecture MVVM), afin de pouvoir être testée indépendamment d'Avalonia.
- Il doit être possible d'ajouter de nouvelles tours, de nouveaux ennemis, de nouvelles vagues ou de nouvelles cartes sans modifier le code existant.
- Au moins deux patrons de conception (design patterns) doivent être utilisés, ainsi que les principes SOLID.

## Contenu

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

## Fonctionnalité supplémentaire : Le Boss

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

```C#
    public void Slow(double factor, double duration)
    {
        if (ImmuneToSlow) return;
        Speed = baseSpeed * factor;
        slowTimer = duration;
    }
```

Must contain:

- Introduction with a general context OK
- Desciption of the additionnal functionnality (ex: boss, map editor, infinit mode, ...) OK
- Class diagramme
- Sequence diagramme
- Activity diagramme
- Description (must be justify) of at least 2 design pattterns and the problemes they resolve
- Description (must be justify) of at least 2 SOLID principles and the problemes they resolve
- A extensibility demonstration : how to add a new tower/enemy type
- Conclusion

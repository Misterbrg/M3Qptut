# Présentation du jeu

[nom car je l'ai plus] est un jeu de Tower Defense dans un univers médieval-fantastique. Le joueurconstruit et améliore ses défenses pour protéger sa base contre différentes vagues d'enemies. La mécanique centrale repose sur la fusion de tours : combiner deux tours permet d'obtenir une nouvelle unité dotée de caractéristiques et de capacités propres.

## Mécaniques prévues

- Construction de tours et gestion des ressources.
- Fusion de tours à partir de recettes.
- Attaques, stratégies de ciblage et effets de statut.
- Ennemis capables d'attaquer les tours et la base.
- Progression par vagues, expérience et système de cartes.
- Modificateurs positifs et négatifs influençant la partie.

## Environnement de développement

- Moteur : Unity 6.3 LTS
- Langage : C#
- Gestion de versions : Git et GitHub
- Architecture : programmation orientée objet, organisée à partir des diagrammes UML du projet.

## Ouvrir le projet

1. Cloner le dépôt Git.
2. Ouvrir Unity Hub et ajouter le dossier racine du projet.
3. Utiliser la version de Unity indiquée.
4. Attendre la fin de l'importation des ressources et de la résolution des packages.
5. Ouvrir une scène disponible dans Assets/Games/Scenes/.

## Organisation du projet

Les ressources développées par l'équipe sont regroupées dans `Game/M3Q/.` Les ressources externes importées manuellement sont placées dans Assets/ExternalAssets/.
```text
Assets/
├── Game/
│   ├── Scripts/
│   │   ├── Core/
│   │   ├── Towers/
│   │   │   ├── Attacks/
│   │   │   ├── Fusion/
│   │   │   └── Targeting/
│   │   ├── Enemies/
│   │   │   ├── Movement/
│   │   │   └── Attacks/
│   │   ├── Combat/
│   │   │   ├── Damage/
│   │   │   └── StatusEffects/
│   │   ├── Waves/
│   │   ├── Cards/
│   │   ├── GameModifiers/
│   │   ├── Resources/
│   │   ├── Progression/
│   │   ├── Building/
│   │   ├── Level/
│   │   ├── UI/
│   │   └── Utilities/
│   ├── VisualAssets/
│   │   ├── Models/
│   │   │   ├── Towers/
│   │   │   ├── Enemies/
│   │   │   └── Environment/
│   │   ├── Materials/
│   │   ├── Textures/
│   │   ├── Animations/
│   │   ├── Shaders/
│   │   └── VFX/
│   ├── Audio/
│   │   ├── Music/
│   │   ├── SFX/
│   │   ├── Ambience/
│   │   └── Mixers/
│   ├── Prefabs/
│   │   ├── Towers/
│   │   ├── Enemies/
│   │   ├── Projectiles/
│   │   ├── Environment/
│   │   ├── Buildings/
│   │   ├── VFX/
│   │   ├── UI/
│   │   └── Managers/
│   ├── ScriptableObjects/
│   │   ├── Towers/
│   │   ├── FusionRecipes/
│   │   ├── Enemies/
│   │   ├── Waves/
│   │   ├── Cards/
│   │   ├── GameModifiers/
│   │   ├── StatusEffects/
│   │   └── Levels/
│   ├── Scenes/
│   │   ├── Menus/
│   │   ├── Levels/
│   │   └── Tests/
│   ├── UI/
│   │   ├── Icons/
│   │   ├── Sprites/
│   │   ├── Fonts/
│   │   └── Layouts/
│   ├── Settings/
│   │   ├── Rendering/
│   │   ├── Input/
│   │   └── Game/
│   ├── Editor/
│   └── Tests/
│       ├── EditMode/
│       └── PlayMode/
└── ExternalAssets/
```

| Dossier | Contenu |
| --- | --- |
| `Scripts` | Classes C# et logique de jeu, réparties par système. |
| `VisualAssets` | Modèles 3D, matériaux, textures, animations, shaders et effets visuels. |
| `Audio` | Musiques, effets sonores, ambiances et mixeurs. |
| `Prefabs` | Objets Unity réutilisables, notamment les tours, ennemis et projectiles. |
| `ScriptableObjects` | Instances des données configurables du jeu. Les classes C# associées restent dans Scripts. |
| `Scenes` | Menus, niveaux et scènes dédiées aux essais. |
| `UI` | Ressources graphiques et dispositions des interfaces. |
| `Settings` | Ressources de configuration propres à M3Q. Les paramètres généraux Unity restent dans ProjectSettings. |
| `Editor` | Outils et scripts destinés à l'éditeur Unity. |
| `Tests` | Tests automatisés Edit Mode et Play Mode. |
| `ExternalAssets` | Ressources externes importées manuellement. Les packages gérés par Unity restent gérés par le Package Manager. |

Cette arborescence constitue une base évolutive. Elle peut être adaptée collectivement lorsque les besoins du projet ou les diagrammes UML évoluent.


## Conventions de développement

Les conventions suivantes constituent une base proposée pour harmoniser le travail de l'équipe :

- Utiliser l'anglais pour les noms des dossiers, fichiers, classes et ressources techniques.
- Respecter les noms et responsabilités des classes définies dans les diagrammes UML.
- Utiliser un fichier principal par classe publique et le nom de celle-ci pour le fichier, notamment pour les composants Unity.
- Utiliser PascalCase pour les noms de classes, méthodes publiques et dossiers.
- Respecter les préfixes définis dans les UML (par exemple `CTower` et `EGameModifierType`).
- Éviter les scripts regroupant plusieurs responsabilités indépendantes.
- Placer les données configurables dans les ScriptableObjects lorsque cela correspond à l'architecture.
- Tester les fonctionnalités indépendamment avant leur intégration aux scènes principales.
- Commenter les décisions techniques et les comportements complexes lorsque nécessaire.

## Travail collaboratif avec Git

- Récupérer les dernières modifications avant de commencer une tâche.
- Créer une branche dédiée à chaque fonctionnalité ou correction.
- Effectuer des commits réguliers, ciblés et accompagnés de messages explicites.
- Vérifier que le projet compile et que les changements fonctionnent avant de demander leur intégration.
- Éviter les modifications simultanées d'une même scène ou d'un même prefab sans coordination.
- Conserver les fichiers `.meta` avec leurs ressources correspondantes afin de préserver les références Unity.
- Versionner les dossiers `Assets/`, `Packages/` et `ProjectSettings/`.
- Exclure les dossiers générés par Unity, notamment `Library/`, `Temp/`, `Logs/` et `Obj/`, à l'aide d'un fichier `.gitignore` adapté.

Exemples de noms de branches :

- `feature/tower-fusion`
- `feature/enemy-movement`
- `fix/target-selection`

## Ressources externes

Toute ressource importée manuellement depuis une source externe doit être identifiable et, dans la mesure du possible, regroupée par asset dans `ExternalAssets/`.

Avant utilisation, vérifier les conditions de licence et conserver les informations nécessaires à l'attribution : auteur, origine, licence et éventuelles restrictions.

## Équipe

Projet réalisé par Quentin, Maëva, Matthieu et Maxence.

## État du projet

Le projet est actuellement en phase de configuration technique et de préparation de l'architecture. Les fonctionnalités décrites dans ce document sont prévues et ne sont pas présentées comme déjà implémentées.

# Arcane Towers

Одиночна гра в жанрі real-time tactical: дві лінії, башти й король, колода з 6 карт, енергія та AI-суперник. Матч триває 4 хвилини.

**Рушій:** Unity 6000.6.5f1 (Universal 2D)

## Запуск

1. Відкрийте проєкт у Unity 6000.6.5f1.
2. Відкрийте сцену `Assets/Scenes/[назва сцени]`.
3. Натисніть Play.

[Якщо є збірка: запустіть `Build/ArcaneTowers.app` (або .exe).]

## Керування

- Виберіть карту в нижній панелі (клік по ній).
- Війська: натисніть кнопку LEFT або RIGHT, щоб вибрати лінію.
- Заклинання: виберіть карту, потім клікніть на арену в потрібну точку.
- Після кінця матчу кнопка Restart починає нову гру.

## Правила

- Матч: 4 хвилини. Енергія: максимум 10, старт 5, +1 за 2 с (перші 3 хвилини), +1 за 1 с (остання хвилина).
- Колода: 6 карт (4 у руці, 2 в черзі).
- Король 3000 HP, дві башти по 1500 HP; башти атакують наземних і повітряних.
- Перемога: знищення ворожого Короля. По таймеру перемагає той, у кого зруйновано більше веж, потім більше сумарне HP веж; інакше нічия.
- Карти: Воїн, Лучник, Голем, Дрон (війська), Fireball (шкода по області), Heal (лікування по області).

## Архітектура

- `GameManager`: таймер, умови перемоги, екран результату.
- `EnergySystem`, `CardSystem`: енергія, колода, рука й черга.
- `PlayerController`: вибір карт, розіграш на лінії та заклинань.
- `AIController`: суперник, грає за тими ж правилами.
- `UnitFactory`, `Unit`, `UnitMovement`, `UnitCombat`: спавн, рух по waypoint, бій.
- `Health`, `Tower`: здоров'я, башти та їхня атака.
- `SpellCaster`, `Vfx`, `OneShotAnim`, `ArrowProjectile`: заклинання, ефекти, стріли.
- `GameAudio`: музика і звукові ефекти.
- Дані юнітів і карт: ScriptableObject (`UnitData`, `CardData`).

## Credits (асети та ліцензії)

**Графіка**

- Tiny Swords (Free Pack): Pixel Frog, https://pixelfrog-assets.itch.io/tiny-swords
- 2D Pixel Art Golems Asset Pack (Free Version): MonoPixelArt, https://monopixelart.itch.io/golems-pack. Використано без змін; за умовами автора вільне використання в комерційних і некомерційних проєктах, без перепродажу, поширення й модифікації.
- Drone: Vivicat, https://vivicat.itch.io/drone-sprite-sheet. Дозволено використання в комерційних і некомерційних проєктах і модифікації. Червона версія для ворожої команди створена перефарбуванням (hue shift) оригіналу.

**Музика**

- "Winning Loop": nakaradaalexander, https://pixabay.com/sound-effects/musical-winning-loop-228639/ (Pixabay Content License). Використана як фонова музика в циклі.

**Звукові ефекти**

- Kenney Impact Sounds (клік по карті, поява юніта): Kenney, https://kenney.nl/assets/impact-sounds, CC0.
- Pixabay (Pixabay Content License):
  - Fireball: "Explosion Sound Effect", dragon-studio
  - Heal: "Holy Healing Spell", coghezzi
  - Атака дрона: "Laser", freesound_community
  - Атака Голема: "Boulder Impact", dragon-studio
  - Стріла: "Arrow Impact", freesound_community
  - Меч: "Sword Hit", freesound_community
  - Падіння башти: "Stones Falling", freesound_community
  - Перемога: "Victory Fanfare 1", phatphrogstudio
  - Поразка: "One Last Defeat", eiklo

## Автор

[Романюк Максим], [група:ІПЗ-33].

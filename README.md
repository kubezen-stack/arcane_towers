# Arcane Towers

Одиночна гра в жанрі real-time tactical: дві лінії, башти й король, колода з 6 карт, енергія та AI-суперник. Матч триває 4 хвилини.

**Рушій:** Unity 6000.6.5f1 (Universal 2D)

## Можливості

- 4 арени на вибір у головному меню (карусель зі стрілками): Green Meadow, Autumn, Lava, Arcane Realm
- 3 рівні складності ШІ: Easy, Normal, Hard
- Спеціальна здібність: Голем вибухає при смерті
- Динамічна музика: в останню хвилину матчу змінюється на швидший трек
- Ефекти: удар, руйнування башти, Fireball, Heal, іскри на аренах; анімований екран результату зі зірками

## Запуск

1. Відкрийте проєкт у Unity 6000.6.5f1.
2. Відкрийте сцену `Assets/Scenes/MainMenu` і натисніть Play.
3. Оберіть арену та складність, натисніть PLAY.

## Керування

- Виберіть карту в нижній панелі (клік по ній). Підпис NEXT показує наступну карту.
- Війська: натисніть кнопку LEFT або RIGHT, щоб вибрати лінію.
- Заклинання: виберіть карту, потім клікніть на арену в потрібну точку.
- Меню: стрілки `<` `>` (або клавіші ← →) змінюють арену, кнопки EASY / NORMAL / HARD задають складність.
- Після кінця матчу: PLAY AGAIN починає нову гру на тій самій арені, MENU повертає в головне меню.

## Правила

- Матч: 4 хвилини. Енергія: максимум 10, старт 5, +1 за 2 с (перші 3 хвилини), +1 за 1 с (остання хвилина).
- Колода: 6 карт (4 у руці, 2 в черзі).
- Король 3000 HP, дві башти по 1500 HP; башти атакують наземних і повітряних.
- Перемога: знищення ворожого Короля. По таймеру перемагає той, у кого зруйновано більше веж, потім більше сумарне HP веж; інакше нічия.
- Карти: Воїн, Лучник, Голем, Дрон, Скелет (війська), Fireball (шкода по області), Heal (лікування по області).
- Голем при смерті вибухає: шкодить усім навколо, по будівлях слабше.
- Зірки на екрані результату: кількість знищених веж ворога (мінімум 1 за перемогу).

## Арени

| Арена | Вигляд |
|---|---|
| Green Meadow | зелений луг із річкою |
| Autumn | жовто-оранжева земля, осінні дерева, гарбузи |
| Lava | темна скеля з лавовими озерами та вогняними іскрами |
| Arcane Realm | фіолетова бруківка, кристали, магічні іскри |

Арени задаються ScriptableObject `ArenaData` (земля, річка, колір світла, іскри, група декору), тому нову арену можна додати без змін у коді.

## Рівні складності ШІ

| | Easy | Normal | Hard |
|---|---|---|---|
| Інтервал між діями | 3,0 с | 1,5 с | 1,0 с |
| Шанс пропустити хід | 35% | 10% | 0% |
| Швидкість енергії | ×0,7 | ×1,0 | ×1,3 |
| Використання заклинань | рідко | часто | завжди, коли вигідно |

ШІ кидає Fireball по скупченню ваших юнітів (важчі юніти мають більшу вагу), Heal на групу своїх поранених, економить енергію під заклинання та частіше захищає лінію, де тиснуть ворожі війська.

## Архітектура

- `GameManager`: таймер, умови перемоги, екран результату.
- `EnergySystem`, `CardSystem`: енергія, колода, рука й черга.
- `PlayerController`: вибір карт, розіграш на лінії та заклинань.
- `AIController`: суперник, грає за тими ж правилами; рівні складності, вибір заклинань і лінії.
- `UnitFactory`, `Unit`, `UnitMovement`, `UnitCombat`: спавн, рух по waypoint, бій, вибух Голема.
- `Health`, `Tower`: здоров'я, башти та їхня атака.
- `SpellCaster`, `Vfx`, `OneShotAnim`, `ArrowProjectile`: заклинання, ефекти, стріли.
- `GameAudio`: музика (з переходом в останню хвилину) і звукові ефекти.
- `MainMenu`, `ArenaData`, `ArenaApplier`, `ArenaSelection`, `ArenaSparkles`, `AIDifficulty`: меню, арени та вибір складності.
- `ResultScreen`, `GameHUD`: інтерфейс, створений кодом.
- Дані юнітів, карт і арен: ScriptableObject (`UnitData`, `CardData`, `ArenaData`).

## Використання ШІ

- Код розроблено за допомогою Claude (проєктування, реалізація, пошук помилок); весь код я перевірив, протестував і можу пояснити.
- Картки вибору арен та елементи екрана результату згенеровані ШІ (ChatGPT) і обрізані.
- [Додайте все, що ще було згенеровано ШІ.]

## Credits (асети та ліцензії)

**Графіка**

- Tiny Swords (Free Pack): Pixel Frog, https://pixelfrog-assets.itch.io/tiny-swords
- 2D Pixel Art Golems Asset Pack (Free Version): MonoPixelArt, https://monopixelart.itch.io/golems-pack. Використано без змін; за умовами автора вільне використання в комерційних і некомерційних проєктах, без перепродажу, поширення й модифікації.
- Drone: Vivicat, https://vivicat.itch.io/drone-sprite-sheet. Дозволено використання в комерційних і некомерційних проєктах і модифікації. Червона версія для ворожої команди створена перефарбуванням (hue shift) оригіналу.
- Free Skeleton Warrior: Penusbmic, https://penusbmic.itch.io/free-skeleton-warrior. Версія з синіми очима створена перефарбуванням.
- Roboden Tileset: Iskander "quasilyte", https://quasilyte.itch.io/roboden-tileset (CC0). Земля та лавові озера арени Lava.
- Autumn Forest: Marie Pepo, https://marie-pepo.itch.io/autumn-forest. Земля, дерева, камені арени Autumn (перефарбовано, перекомпоновано).
- Purple Dungeon Tileset: Spriteshift, https://spriteshift.itch.io/purple-dungeon-tileset (CC0). Земля арени Arcane Realm.
- Glowing Crystals: frakassets, https://frakassets.itch.io/glowing-crystals-shrine. Кристали арени Arcane Realm.
- Для деяких плиток змінено колір скриптом (hue shift, Python/Pillow).

**Музика**

- "Winning Loop": nakaradaalexander, https://pixabay.com/sound-effects/musical-winning-loop-228639/ (Pixabay Content License). Фонова музика в циклі.
- Трек останньої хвилини: "battle-march action loop", haydensayshi123 (Freesound) / freesound_community, https://pixabay.com/sound-effects/musical-battle-march-action-loop-6935/ (Pixabay Content License).
- Меню: "Fantasy" — APALONBeats, Pixabay (Pixabay Content License), https://pixabay.com/music/fantasy-dreamy-childrens-fantasy-633813/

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

**Інтерфейс**

- Картки арен і елементи екрана результату згенеровано ШІ (ChatGPT).

## Автор

[Романюк Максим], [група:ІПЗ-33]

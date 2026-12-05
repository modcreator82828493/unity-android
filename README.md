# unity android (Unity 6.3)

Ragdoll-песочница в стиле Melon Playground: квадратные мелоны, которые стоят и ломаются от ударов,
меню из 9 предметов (шар, ящик, бочка, наковальня, доска, бомба, шина, шарик, арбуз).

## Как открыть
1. Unity Hub -> Add -> Add project from disk -> папка `unity-android`. Версия: Unity 6.3 LTS (6000.3.x).
2. Дождись импорта. Демо-сцена `Assets/Scenes/Main.unity` создастся и откроется сама
   (если нет: меню **Melon -> Create Demo Scene**).
3. Нажми Play.

Управление: HAND - таскать мышью, остальные кнопки внизу - выбрать предмет и кликнуть по карте.
NEW - новый мелон (на ПК ещё Space), CLEAR - убрать всех.

## Сборка APK
1. В Unity Hub у своей Unity 6.3: Install modules -> **Android Build Support** с **OpenJDK** и **Android SDK & NDK Tools**.
2. Меню **Melon -> Build Android APK**, выбери куда сохранить.
3. Первая сборка долгая, потом быстрее. APK кинь на телефон и установи.

## Фон
Скрипт `BackgroundScenery` (объект **Background**): небо, блочные горы, облака и солнце. Цвет неба и количество облаков меняются в Inspector.
Если сцена уже была создана раньше, пересоздай её: **Melon -> Create Demo Scene**.

## Настройки
- `Spawner` -> Ragdoll Spawner: Break Force / Break Torque (прочность суставов), Skin Texture.
- `StandController`: Impact Limit (с какой силы удара мелон обмякает), Limp Time.
- `Bomb`: Power и Radius взрыва.

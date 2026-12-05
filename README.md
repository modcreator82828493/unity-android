# unity android (Unity 6.3)

Ragdoll-песочница в стиле Melon Playground: квадратные мелоны, которые стоят, ломаются от ударов,
меню из 9 предметов (шар, ящик, бочка, наковальня, доска, бомба, шина, шарик, арбуз).

## Как открыть на ПК
1. В Unity Hub: Add -> Add project from disk -> выбери папку `unity-android`.
2. Версия редактора: Unity 6.3 LTS (6000.3.x). Если Hub предложит другую 6000.3, соглашайся.
3. Дождись импорта (подтянется пакет Input System).
4. Меню сверху: **Melon -> Create Demo Scene**. Сцена соберётся сама и откроется.
5. Нажми Play.

Управление: HAND - таскать мышью, остальные кнопки внизу - выбрать предмет и кликнуть по карте.
NEW - новый мелон (на ПК ещё Space), CLEAR - убрать всех.

## Сборка APK самому на ПК
1. В Unity Hub у установленной Unity 6.3: Install modules -> **Android Build Support** с галочками **OpenJDK** и **Android SDK & NDK Tools**.
2. Открой проект, сделай **Melon -> Create Demo Scene**.
3. Меню **Melon -> Build Android APK**, выбери куда сохранить.
4. Первая сборка долгая (IL2CPP, Gradle), потом быстрее. Готовый APK кинь на телефон и установи (разреши установку из неизвестных источников).

## Настройки
- `Spawner` -> Ragdoll Spawner: Break Force / Break Torque (прочность суставов), Skin Texture.
- `StandController`: Impact Limit (с какой силы удара мелон обмякает), Limp Time.
- `Bomb`: Power и Radius взрыва.

## Сборка APK через GitHub Actions
Нужны секреты `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`
(https://game.ci/docs/github/activation). Запусти Actions -> Build Android -> Run workflow.
APK будет в Artifacts. Версия Unity берётся из ProjectSettings/ProjectVersion.txt.

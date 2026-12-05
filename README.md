# unity android

Android-проект на Unity 2022.3: ragdoll-песочница в стиле Melon Playground (большой куб-карта, человечек-ragdoll, перетаскивание касанием).
Текстура человечка: поле `Skin Texture` в `RagdollBuilder`.

## Сборка APK через GitHub Actions
1. Залей проект в репозиторий GitHub.
2. В Settings → Secrets and variables → Actions добавь секреты:
   - `UNITY_LICENSE` (содержимое .ulf файла лицензии)
   - `UNITY_EMAIL`
   - `UNITY_PASSWORD`
   Как получить лицензию: https://game.ci/docs/github/activation
3. Запусти Actions → Build Android → Run workflow.
4. APK скачай из Artifacts (`unity-android-apk`).

Сцена и настройки Android создаются автоматически скриптом `Assets/Editor/BuildScript.cs`.
Открывать в Unity Hub можно версией 2022.3.45f1.

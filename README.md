# Tooded App по методичке

В проекте используется **WinForms .NET 8**, **EF Core 8.0.6** и **SQL Server Express LocalDB**. Для пункта 7 выбран вариант **A (LocalDB)** и публикация **Self-contained, win-x64**. В решении два проекта — `Tooded_EFCore` и `ToodedInstaller`.

## 1. Запуск и создание базы

1. В Visual Studio Installer проверь компоненты **«Разработка классических приложений .NET»** и **SQL Server Express LocalDB**.
2. В Visual Studio 2022 открой **Extensions → Manage Extensions**, установи **Microsoft Visual Studio Installer Projects 2022** и перезапусти Visual Studio.
3. Открой `Tooded_EFCore.sln`. Если нужно, нажми правой кнопкой на `Tooded_EFCore` и выбери **Set as Startup Project**. Нажми **F5**.
4. При первом запуске `Database.Migrate()` создаст `Tooded_DB` в `(localdb)\MSSQLLocalDB` и применит две миграции. **InitialCreate** создаёт таблицы товаров и категорий с тремя начальными категориями. **LisaKasutajad** добавляет таблицу пользователей. Программа создаёт два учебных аккаунта, если таблица пуста.
5. Чтобы вручную выполнить шаг `Update-Database` из задания, открой **Tools → NuGet Package Manager → Package Manager Console**, выбери **Default project: Tooded_EFCore** и выполни `Update-Database`. Затем открой **View → SQL Server Object Explorer → (localdb)\MSSQLLocalDB → Databases → Tooded_DB → Tables**. Миграции уже лежат в папке `Migrations`.

## 2. Проверка приложения

| Роль | Логин | Пароль |
| --- | --- | --- |
| Администратор | `admin@admin.ee` | `admin123` |
| Покупатель | `kasutaja@pood.ee` | `kasutaja123` |

1. Войди администратором, открой **Tootehaldus**. Добавь товар без картинки и второй товар с картинкой через **Vali pilt**. Измени цену через **Uuenda**. Проверь обработку количества `abc` и удаление через **Kustuta**.
2. Закрой управление товарами, открой **Pood** и добавь товар через **Lisa korvi**. Закрой магазин и открой **Ostukorv ja arve**. Проверь итог и нажми **Genereeri PDF**. Картинки хранятся в `%LOCALAPPDATA%\ToodedApp\Images`, счета в `%LOCALAPPDATA%\ToodedApp\Arved`.
3. Проверь отказ при неверном пароле, затем войди покупателем. Кнопка **Tootehaldus** должна быть неактивна. Проверь, что закрытие главного меню завершает программу.
4. Для теста отправки, как в пункте 4.2, создай [пароль приложения Gmail](https://support.google.com/accounts/answer/185833). В `ArveForm.cs` заполни константы `saatja` и `rakenduseParool`, запусти программу, создай PDF и отправь его себе через **Saada e-postiga**. Перед публикацией исходников верни значения-заглушки.

## 3. Сборка MSI в Visual Studio

1. В **Solution Explorer** нажми правой кнопкой на `Tooded_EFCore` → **Publish**. Выбери профиль **InstallerWinX64**, проверь **Release**, **win-x64**, **Self-contained** и нажми **Publish**.
2. Открой **File System** проекта `ToodedInstaller`. В **Application Folder** проверь, что добавлен **Publish Items from Tooded_EFCore**, а **PublishProfilePath** указывает на `Properties\PublishProfiles\InstallerWinX64.pubxml`. Ярлыки указывают на **Publish Items** в **User’s Desktop** и в папке **Tooded App** внутри **User’s Programs Menu**.
3. Выбери конфигурацию **Release**, нажми правой кнопкой на `ToodedInstaller` → **Build**. MSI должен появиться в `ToodedInstaller\Release\ToodedInstaller.msi`.
4. На другом компьютере с Windows x64 установи **SQL Server Express LocalDB** до запуска приложения. Установи MSI и открой ярлык **Tooded App**. Для этой сборки .NET включён в пакет. На первом запуске база создаётся автоматически.

Сборка и публикация приложения проверены. Сборку Setup Project, установку MSI и запуск с LocalDB нужно проверить на Windows.

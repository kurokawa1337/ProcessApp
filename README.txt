Структура:
ParentApp - головний процес, зчитує шлях до файлу та слово для пошуку, запускає ChildApp
ChildApp - дочірній процес, отримує аргументи (шлях до файлу, слово) і виводить кількість входжень слова у файл

Порядок збірки та запуску:

1. Зібрати ChildApp:
   cd ChildApp
   dotnet build -c Release

2. Зібрати ParentApp:
   cd ParentApp
   dotnet build -c Release

3. Скопіювати ChildApp.exe (та супутні файли з bin\Release\net8.0) в папку з ParentApp.exe,
   щоб ParentApp міг знайти дочірній процес поруч із собою.

4. Запустити ParentApp.exe, ввести шлях до файлу та слово для пошуку.

Приклад:
Шлях до файлу: E:\someFolder\text.txt
Слово: bicycle

# Банківська система

Навчальний проєкт на C# / .NET 10 для лабораторних №2–8.

- BankingSystem — консольні лабораторні №2–5.
- BankingSystem.Core — рахунки, банківські правила та збереження.
- BankingSystem.Wpf — віконна програма для №6–8.
- BankingSystem.Tests — модульні тести.

Відкрийте BankingSystem.sln у Visual Studio. Для запуску вікна призначте BankingSystem.Wpf стартовим проєктом і натисніть F5.

```powershell
dotnet run --project BankingSystem.Wpf
```

Перевірка: `dotnet test BankingSystem.Tests`.

Для консолі: `dotnet run --project BankingSystem`. Демонстрації: додайте `-- lab3`, `-- lab4` або `-- lab5`.

Папки bin, obj і .vs створюються автоматично інструментами розробки.

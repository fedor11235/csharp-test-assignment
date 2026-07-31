# C# Test Assignment

Решение состоит из трёх задач:

1. Сжатие и восстановление строк методом run-length encoding.
2. Потокобезопасный статический счётчик с параллельным чтением и эксклюзивной записью.
3. Консольная нормализация двух форматов логов в единый tab-separated формат.

## Требования

- .NET 8 SDK

## Проверка

```bash
dotnet test tests/CSharpAssignment.Tests/CSharpAssignment.Tests.csproj
```

## Использование консольного приложения

```bash
dotnet run --project src/CSharpAssignment/CSharpAssignment.csproj -- compress aaabbccccde
dotnet run --project src/CSharpAssignment/CSharpAssignment.csproj -- decompress a3b2c4de
dotnet run --project src/CSharpAssignment/CSharpAssignment.csproj -- normalize input.log output.log
```

Нормализованный лог содержит пять полей, разделённых табуляцией:

```text
Date    Time    LogLevel    CallingMethod    Message
```

Дата приводится к `DD-MM-YYYY`, время сохраняется в исходном виде. Для первого формата поле `CallingMethod` остаётся пустым, потому что оно отсутствует во входной записи.


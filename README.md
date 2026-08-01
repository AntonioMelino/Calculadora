# Calculadora

Calculadora de escritorio para Windows construida con **C# y Windows Forms (.NET Framework 4.8)**. Permite realizar las cuatro operaciones aritméticas básicas mediante botones o teclado, con manejo de errores y soporte para coma o punto como separador decimal.

## Características

- Operaciones básicas: suma, resta, multiplicación y división.
- Entrada por **mouse** (botones en pantalla) o por **teclado** (números, operadores, `Enter`, `Backspace`, `Esc`).
- Acepta `,` o `.` como separador decimal, normalizando internamente a formato invariante.
- Manejo de errores: división por cero y entradas inválidas muestran un mensaje en pantalla en lugar de romper la aplicación.
- Botón de limpiar (`C`) que reinicia el estado de la calculadora.

## Requisitos

- Windows
- [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48)
- Visual Studio 2019 o superior (recomendado) para compilar/depurar

## Cómo ejecutar

1. Clona el repositorio:
   ```bash
   git clone https://github.com/AntonioMelino/Calculadora.git
   ```
2. Abre `Calculadora.sln` con Visual Studio.
3. Compila y ejecuta el proyecto (`F5`).

También puedes compilar desde la línea de comandos con MSBuild:
```bash
msbuild Calculadora.csproj /p:Configuration=Release
```

## Controles de teclado

| Tecla                         | Acción                  |
|-------------------------------|-------------------------|
| `0`-`9` (teclado numérico o principal) | Ingresar dígito         |
| `+`, `-`, `*`, `/`             | Operadores              |
| `.` o `,` (numpad o principal) | Separador decimal       |
| `Enter`                        | Calcular resultado (`=`)|
| `Backspace`                     | Borrar último carácter  |
| `Esc`                           | Limpiar pantalla        |

## Estructura del proyecto

```
Calculadora/
├── Program.cs              # Punto de entrada de la aplicación
├── Form1.cs                # Lógica de la calculadora (UI + operaciones)
├── Form1.Designer.cs       # Diseño generado del formulario
├── Form1.resx               # Recursos del formulario
└── Properties/              # Configuración y metadatos del ensamblado
```

## Licencia

Este proyecto no tiene una licencia definida todavía. Si quieres reutilizarlo o distribuirlo, considera agregar una (por ejemplo, MIT).

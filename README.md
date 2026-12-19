# KaizenLang

<p align="center">
  <img src="KaizenLang/Resources/assets/LOGO_KAIZEN.png" alt="KaizenLang logo" width="170" />
</p>

<p align="center">
  <a href="https://kaizen-project-xi.vercel.app"><strong>Try it in your browser</strong></a> (no installation required)
</p>

[![CI](https://github.com/esteban-jgs/kaizen-project/actions/workflows/ci.yml/badge.svg)](https://github.com/esteban-jgs/kaizen-project/actions/workflows/ci.yml)
![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)
![Platforms: Windows IDE and web](https://img.shields.io/badge/Platform-Windows%20%7C%20Web-0078D6)

Educational programming language written in C# with its own lexer, parser, semantic analysis and interpreter. It comes with a Windows IDE and a web playground that runs the same compiler in the browser.

Built for the Programming Paradigms course at Universidad Nacional de Costa Rica (UNA). The IDE and the playground are in Spanish.

<p align="center">
  <img src="KaizenLang/documentation/playground.png" alt="Web playground running a factorial program, with its output" width="860" />
</p>

## The language

```kz
gear factorial(gear n) ying
    if (n <= 1) ying
        return 1;
    yang
    return n * factorial(n - 1);
yang

chainsaw<gear> numbers = [1, 2, 3, 4, 5];
for (gear i = 0; i < length(numbers); i++) ying
    output(numbers[i] + "! = " + factorial(numbers[i]));
yang
```

Blocks open with `ying` and close with `yang`, and every variable has a type:

| Type | Meaning |
| --- | --- |
| `gear` | Integer |
| `shikai` | Float |
| `bankai` | Higher precision decimal |
| `shin` | Boolean |
| `grimoire` | String |
| `chainsaw<T>` | Array |
| `hogyoku<T>` | Matrix |

It also has `if`, `while`, `do-while`, `for`, functions with recursion, and the built-ins `input`, `output` and `length`.

## Features

- **Clear errors:** lexical, syntax and semantic errors are reported with their line and column.
- **Semantic analysis:** checks declarations, type compatibility, function arguments and collections before running.
- **Windows IDE:** syntax highlighting, line numbers, snippet menus and a quick guide. `F5` runs and `F6` compiles.
- **Web playground:** Blazor WebAssembly app with the programs from `examples/` ready to load.
- **Command-line tools:** run files or snippets without opening the IDE.
- **Tests:** an xUnit suite that runs on GitHub Actions together with the build and a format check.

## Architecture

```mermaid
flowchart LR
    A[Source code] --> B[Lexer]
    B --> C[Parser]
    C --> D[AST]
    D --> E[Semantic analysis]
    E --> F[Interpreter]
    F --> G[Output]
```

The compiler lives in `KaizenLang.Core`, which does not depend on the interface. The IDE, the playground and the command-line tools all use that same library.

## Getting started

The [playground](https://kaizen-project-xi.vercel.app) needs no installation. To run the project locally you need Windows and the [.NET 9 SDK](https://dotnet.microsoft.com/download) (9.0.321 or a newer 9.0 version).

```powershell
git clone https://github.com/esteban-jgs/kaizen-project.git
cd kaizen-project/KaizenLang
dotnet run --project src/KaizenLang.App/KaizenLang.App.csproj
```

Other commands, from the same folder:

```powershell
# Run a program from the command line
dotnet run --project tools/IDERunner/IDERunner.csproj -- examples/test-12-programa-completo.txt

# Run the web playground locally
dotnet run --project src/KaizenLang.Web/KaizenLang.Web.csproj

# Run the tests
dotnet test KaizenLang.sln
```

## Known limitations

- Functions must be declared before they are called.
- Loops stop after 10,000 iterations with a warning.
- Recursion is limited to 100 calls in the IDE and 40 in the playground, where the browser has a smaller stack.
- The IDE stops a program after 5 seconds, and the playground after 2,000,000 evaluation steps.
- `input()` reads values separated by spaces, not full lines.

## Project structure

```text
KaizenLang/
├── src/
│   ├── KaizenLang.Core/   # lexer, parser, semantic analysis and interpreter
│   ├── KaizenLang.UI/     # windows and controls of the IDE
│   ├── KaizenLang.App/    # entry point of the IDE
│   └── KaizenLang.Web/    # web playground
├── tools/                 # command-line runners and tests
├── examples/              # sample programs
├── documentation/         # language document (Spanish)
└── Resources/             # logo and icons
```

The full description of the language is in [`KaizenDocumentation.md`](KaizenLang/documentation/KaizenDocumentation.md) and in [PDF](KaizenLang/documentation/KaizenDocumentation.pdf), in Spanish.

## Academic context

- **Course:** Programming Paradigms, Universidad Nacional de Costa Rica, II 2025
- **Instructor:** Josías Ariel Chaves Murillo
- **Authors:** Esteban Granados Sibaja and [Juan Carlos Camacho Solano](https://github.com/JuanCaUNA)

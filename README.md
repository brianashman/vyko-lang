# Vyko.Lang

**Vyko.Lang** is an experimental C# programming-language implementation built with ANTLR4. Vyko source files use the `.vko` extension.

> **Status:** Experimental / Early Development

## Current Language Grammar

A program is a sequence of variable declarations and integrity commands:

```text
program
    : (variableDeclaration | integrityCommand)* EOF
    ;
```

Whitespace is ignored. Identifiers start with a letter or underscore and may contain letters, digits, and underscores.

### Variable declarations

Declare a variable with `let`, an identifier, `=`, and an expression:

```text
let source = "C:\Projects"
let retryCount = 3
let adjustedCount = retryCount + 2
```

Expressions support numeric literals, identifiers, strings, parentheses, and the following arithmetic operators:

```text
let value = 10 * (2 + 3)
```

Operator precedence is defined by the ANTLR grammar. Multiplication and division are accepted alongside addition and subtraction.

### Integrity commands

Integrity commands use a colon before the mode and braces around the command body:

```text
integrity: createbaseline {
    sourcePath: "C:\Projects"
    recursive: true
    storage: local outputPath: "C:\Baseline"
}
```

The supported modes are:

- `createbaseline`
- `monitorbaseline`

### Integrity options

An integrity command body may contain variable declarations and integrity options in any order:

| Option | Syntax | Values |
|--------|--------|--------|
| Source path | `sourcePath: <path>` | A string or `$<identifier>` |
| Recursive | `recursive: <value>` | `true` or `false` |
| Storage | `storage: <provider>` | `local`, `filesystem`, `console`, or `azure` |
| Storage options | `storageOptions: <provider>` | Alias of `storage` syntax |

A path variable is referenced with `$`:

```text
let source = "C:\Projects"

integrity: createbaseline {
    sourcePath: $source
    recursive: true
    storage: console
}
```

#### Local storage

Both `local` and `filesystem` select the local storage provider. An optional output path is declared directly after the provider:

```text
storage: local {
    outputPath: "C:\Baseline"
}

storage: filesystem {
    outputPath: "C:\Baseline"
}
```

#### Azure storage

Azure storage requires a brace-delimited options block. `storageAccount` and `containerName` may appear in either order:

```text
storage: azure {
    storageAccount: "vykoaccount"
    containerName: "baselines"
}
```

#### Console storage

Console storage has no additional options:

```text
storage: console
```

## Complete Example

```text
let source = "C:\Projects"

integrity: createbaseline {
    let label = "initial-baseline"
    sourcePath: $source
    recursive: true
    storage: azure {
        storageAccount: "vykoaccount"
        containerName: "baselines"
    }
}

integrity: monitorbaseline {
    sourcePath: "C:\Projects"
    recursive: false
    storage: local {
        outputPath: "C:\Baseline"
    }
}
```

> **Grammar detail:** `recursive` currently accepts only the literal `true` or `false`. It does not yet accept `$recursiveScan`, even though the general path-value rule is used only for `sourcePath`.

## Parsing API

`VykoParserService.Parse` reads a `.vko` file and returns an ANTLR parse tree:

```csharp
var service = new VykoParserService();
VykoParser.ProgramContext tree = service.Parse("example.vko");
```

Parsing throws `InvalidOperationException` when the grammar reports syntax errors.

The parser service also includes `PrintTest`, which builds and prints variable-declaration AST nodes found in the parse tree.

## Project Structure

```text
Vyko.Lang/
├── Vyko.Lang/
│   ├── Syntax/          # ANTLR4 .g4 grammar files
│   ├── Parsing/         # Parser service and AST builder
│   └── AST/             # Expression and statement nodes
├── Vyko.CLI/            # Command-line entry point
├── Vyko.Lang.slnx       # Visual Studio solution
├── LICENSE.txt
└── README.md
```

## Technology Stack

| Component | Technology |
|-----------|------------|
| Implementation language | C# |
| Framework | .NET 11 |
| Parser generator | ANTLR4 |
| Grammar format | `.g4` |
| Source extension | `.vko` |

## Development Status

- [x] ANTLR4 grammar split across modular `.g4` files
- [x] Variable declarations and arithmetic expressions
- [x] Integrity create/monitor command grammar
- [x] Local, filesystem, console, and Azure storage grammar
- [x] File parsing with syntax-error reporting
- [ ] Expression evaluation and variable resolution
- [ ] AST coverage for integrity commands
- [ ] Symbol and type validation
- [ ] Full command execution
- [ ] Stable command-line workflow
- [ ] Automated grammar tests

Vyko.Lang is not intended for production use. Syntax and internal APIs may change.

## Building

Open `Vyko.Lang.slnx` in Visual Studio or build both projects from the repository root:

```powershell
dotnet build Vyko.Lang\Vyko.Lang.csproj
dotnet build Vyko.CLI\Vyko.CLI.csproj
```

## License

This project is licensed under the MIT License. See [LICENSE.txt](LICENSE.txt).

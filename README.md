# Vyko.Lang

**Vyko.Lang** is an experimental programming language project built with C# and ANTLR4.

The project focuses on exploring programming language design, grammar development, parsing, semantic analysis, and interpretation.

Vyko uses the `.vko` file extension for its source files.

> **Status:** Experimental / Early Development

## Overview

Vyko.Lang began as an experiment in developing custom language syntax using ANTLR4 grammar files (`.g4`).

The project aims to explore the fundamental components of programming language development, including lexical analysis, parsing, expression evaluation, variable management, and execution.

The language currently focuses on structured commands and configuration syntax, with plans to explore more general-purpose programming constructs.

## Features

The following capabilities are currently being explored:

- Custom syntax defined using ANTLR4
- Structured commands and nested configuration blocks
- Variable declarations and references
- Arithmetic expressions and operator precedence
- String and numeric literals
- Optional configuration parameters
- Storage-provider-specific configuration syntax
- Modular grammar definitions
- Custom `.vko` source files

**Note:** These features represent experimental grammar functionality. Parsing, validation, and execution support may be incomplete.

## Example Syntax

```text
let source = "C:\Projects"

integrity {
    mode = createbaseline

    options {
        sourcePath = $source
        recursive = true
        storage = local
    }
}
```

This example demonstrates the intended syntax for variable references, structured commands, and configuration options.

The syntax is subject to change as development progresses.

## Technology Stack

| Component | Technology |
|-----------|------------|
| Implementation Language | C# |
| Framework | .NET |
| Parser Generator | ANTLR4 |
| Grammar Format | `.g4` |
| Source File Extension | `.vko` |

## Project Structure

The intended project organization is:

```text
Vyko.Lang/
├── Vyko.Lang/          # Language implementation
│   ├── G4/             # ANTLR4 grammar definitions
│   └── Parsing/        # Parsing infrastructure
├── Vyko.Cli/           # Command-line interface
└── Vyko.Lang.Tests/    # Automated tests
```

The structure may evolve as the project develops.

## Development Goals

### Phase 1: Grammar Development

- [x] Define basic command syntax
- [x] Implement nested configuration grammar rules
- [x] Define variable declaration syntax
- [x] Define arithmetic expression syntax
- [x] Explore modular grammar organization
- [ ] Expand language syntax
- [ ] Improve syntax error reporting

### Phase 2: Parsing and Semantic Analysis

- [ ] Develop parsing infrastructure
- [ ] Implement variable resolution
- [ ] Introduce symbol tables
- [ ] Validate variable types and references
- [ ] Detect duplicate or conflicting declarations
- [ ] Implement semantic error reporting

### Phase 3: Interpretation

- [ ] Implement expression evaluation
- [ ] Support variable assignment and retrieval
- [ ] Interpret structured commands
- [ ] Introduce execution contexts
- [ ] Implement runtime error handling

### Phase 4: Tooling

- [ ] Develop a command-line interface
- [ ] Support execution of `.vko` files
- [ ] Add automated grammar tests
- [ ] Explore syntax highlighting
- [ ] Investigate language server support

## Design Philosophy

Vyko.Lang is developed with an emphasis on:

**Learning through implementation**

Language features are explored and implemented incrementally to develop a deeper understanding of parsing and programming language internals.

**Modularity**

Grammar definitions and language components should remain organized and independently maintainable.

**Extensibility**

The language should support the introduction of new syntax and functionality without requiring extensive redesign.

**Clarity**

Language syntax should remain understandable and predictable.

## Development Status

Vyko.Lang is in early experimental development.

The project is not currently intended for production use. Language syntax, features, and internal architecture may change without compatibility guarantees.

## License

A license has not yet been selected.

# Formatting And Style

## EditorConfig

Use `.editorconfig` for formatting and analyzer settings.

EditorConfig rules:

- Use four spaces for indentation in C#.
- Use file-scoped namespaces unless existing code uses block namespaces.
- Keep line length readable.
- Prefer explicit accessibility for public and internal types.
- Keep generated files out of hand-written style enforcement where appropriate.

## .NET Analyzers And StyleCop

Analyzer rules:

- Enable nullable reference types.
- Treat analyzer warnings seriously.
- Suppress analyzer warnings only with a clear reason.
- Keep public GraphQL contract changes intentional and reviewed.
- Do not silence warnings by weakening types.

## Nullable Reference Types

Nullability is part of the GraphQL contract.

Nullability rules:

- Align C# nullability with GraphQL field nullability.
- Use nullable types for fields that can legitimately be absent.
- Avoid using `!` null-forgiving operators in resolver code unless framework initialization requires it.
- Validate non-null input fields before business operations.

## File Organization

File organization rules:

- Prefer one public type per file.
- Keep small nested helper types only when they are private to the owning type.
- Group GraphQL types by domain area.
- Keep resolver-specific helper methods private.
- Avoid large mixed-purpose files.

## General Style Rules

Style rules:

- Prefer immutable `record` types for GraphQL contracts.
- Prefer `sealed` classes when inheritance is not intended.
- Use primary constructors when they improve clarity.
- Use collection expressions where they improve readability and the target framework supports them.
- Use pattern matching when it makes conditions clearer.
- Keep comments focused on non-obvious decisions.

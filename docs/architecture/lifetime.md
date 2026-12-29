# Ownership, limits and failure paths

[← Bosak.Schema architecture](../ARCHITECTURE.md)

Keep the session alive while reading its documents. The native facade serializes work and can reject overlapping calls.

<a id="architecture-scope"></a>

## Resource ownership

```mermaid
flowchart TD
    A["Host"]
    B["Native session"]
    C["Compiled query"]
    D["Document"]
    E["Snapshot"]
    F["Native input"]
    A --> B
    B --> C
    B --> D
    D --> E
    D --> F
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A external
    class B,C,D,E,F current
```

<p class="fytala-figure-caption"><strong>Resource ownership.</strong> Each document has a snapshot and captured input. Closing the session revokes all registrations.</p>

**Implementation** · [NativeSchemaSession.cs](../../src/Bosak.Schema/Assessment/NativeSchemaSession.cs) · [NativeDecimalSessionCore.cs](../../src/Bosak.Schema/Assessment/NativeDecimalSessionCore.cs)

<a id="architecture-withdrawal"></a>

## Close during use

```mermaid
flowchart TD
    A["Open input"]
    B["Enter lease"]
    C["Active work"]
    D["Release lease"]
    E["Drained"]
    F["Close input"]
    G["Reject new use"]
    A --> B
    B --> C
    C --> D
    D -->|last lease| E
    A --> F
    F --> G
    F -.->|once idle| E
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,B,C,D,E,F current
    class G external
```

<p class="fytala-figure-caption"><strong>Close during use.</strong> Closure rejects further use. Outstanding leases must leave before the input is drained.</p>

**Implementation** · [NativeSchemaInput.cs](../../src/Bosak.Schema/Assessment/NativeSchemaInput.cs) · [NativeCleanup.cs](../../src/Bosak.Schema/Assessment/NativeCleanup.cs)

<a id="architecture-budgets"></a>

## Independent resource limits

```mermaid
flowchart TD
    A["Session options"]
    B["Document count"]
    C["Cache and results"]
    D["Numeric limits"]
    E["Text budgets"]
    F["Path depth"]
    A --> B
    A --> C
    A --> D
    A --> E
    A --> F
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A external
    class B,C,D,E,F current
```

<p class="fytala-figure-caption"><strong>Independent resource limits.</strong> Enabling four child indexes does not expand unrelated numeric, cache or output budgets.</p>

The root path is empty. The default admits up to three child indexes. The fourth index requires the session option. Preserve the option when recreating the session.

**Implementation** · [NativeSchemaSessionOptions.cs](../../src/Bosak.Schema/Assessment/NativeSchemaSessionOptions.cs) · [NativeSchemaNodeDataSession.cs](../../src/Bosak.Schema/Assessment/NativeSchemaNodeDataSession.cs)

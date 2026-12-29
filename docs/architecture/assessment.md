# Native assessment and typed reads

[← Bosak.Schema architecture](../ARCHITECTURE.md)

Trace one decimal from XML input to an application value. Keep the assessment clock and timezone explicit when comparing runs.

<a id="architecture-capture"></a>

## Capture the input

```mermaid
flowchart TD
    A["Instance text"]
    B["NativeSchemaInput"]
    C["Captured nodes"]
    D["Strict assessment"]
    E["Episode clock"]
    F["Compiled model"]
    A --> B
    B --> C
    C --> D
    E --> D
    F --> D
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,E,F external
    class B,C,D current
```

<p class="fytala-figure-caption"><strong>Capture the input.</strong> The input owns the captured node identities. The episode supplies the date, time and implicit timezone.</p>

**Implementation** · [NativeSchemaInput.cs](../../src/Bosak.Schema/Assessment/NativeSchemaInput.cs) · [NativeSchemaProvider.cs](../../src/Bosak.Schema/Assessment/NativeSchemaProvider.cs)

<a id="architecture-local-keys"></a>

## Scope a local key to its owner

```mermaid
flowchart TD
    A["Owner A"]
    B["Child code 7"]
    C["Set A contains 7"]
    D["Second code 7 in A"]
    E["Duplicate key"]
    F["Owner B"]
    G["Child code 7 in B"]
    H["Set B contains 7"]
    A --> B
    B --> C
    A --> D
    D --> E
    C -->|already present| E
    F --> G
    G -->|independent| H
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,B,C,D,F,G,H current
    class E external
```

<p class="fytala-figure-caption"><strong>Scope a local key to its owner.</strong> Each occurrence gets its own ordinal string set. Repeating the value under the same owner fails. The other owner starts with an empty set.</p>

For this local key profile, the selector visits matching child elements and the field is a required attribute. Missing fields fail the constraint. Two owners can share a compiled child type without sharing the set of observed keys.

**Implementation** · [NativeLocalStringKeys.cs](../../src/Bosak.Schema/Assessment/NativeLocalStringKeys.cs)

<a id="architecture-publication"></a>

## Publish a document

```mermaid
flowchart TD
    A["Assessment"]
    B["Complete valid evidence"]
    C["Open snapshot"]
    D["Register document"]
    E["Return to caller"]
    F["Release partial resources"]
    A -->|valid| B
    B --> C
    C -->|admitted| D
    D --> E
    A -->|refusal| F
    C -->|admission failure| F
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,B,C,D,F current
    class E external
```

<p class="fytala-figure-caption"><strong>Publish a document.</strong> The owner transfers the input and snapshot together. A failed transfer releases the temporary resources.</p>

**Implementation** · [NativeDecimalSessionCore.cs](../../src/Bosak.Schema/Assessment/NativeDecimalSessionCore.cs) · [NativeCleanup.cs](../../src/Bosak.Schema/Assessment/NativeCleanup.cs)

<a id="architecture-typed-read"></a>

## Read an assessed decimal

```mermaid
flowchart TD
    A["Document read"]
    B["Select facts"]
    C["Query operation"]
    D["Verify evidence"]
    E["Decimal value"]
    F["Application"]
    A --> B
    B --> C
    C --> D
    D --> E
    E --> F
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,F external
    class B,D,E current
    class C platform
```

<p class="fytala-figure-caption"><strong>Read an assessed decimal.</strong> The operation reads the assessed value from the selected node. The exact decimal keeps its coefficient and scale.</p>

An exact decimal value and its XML spelling answer different questions. Preserve the source when spelling matters. A decimal projection alone cannot recover whitespace or the original lexical form.

**Implementation** · [NativeSchemaDocument.cs](../../src/Bosak.Schema/Assessment/NativeSchemaDocument.cs) · [NativeSessionRunner.cs](../../src/Bosak.Schema/Assessment/NativeSessionRunner.cs)

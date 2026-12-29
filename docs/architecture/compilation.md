# Compilation and resource resolution

[← Bosak.Schema architecture](../ARCHITECTURE.md)

The descriptor service and native sessions accept different resource policies. Select the policy at the entry point.

<a id="architecture-factory"></a>

## Descriptor compilation

```mermaid
flowchart LR
    A["SchemaServices"]
    B["SchemaCompiler"]
    C["Compile options"]
    D["Component model"]
    E["Resource resolver"]
    A --> B
    C --> B
    B --> D
    B -.->|references| E
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,E external
    class B,C,D current
```

<p class="fytala-figure-caption"><strong>Descriptor compilation.</strong> The compiler uses the requested version and resolution policy. References do not grant unrestricted filesystem access.</p>

**Implementation** · [SchemaServices.cs](../../src/Bosak.Schema/SchemaServices.cs) · [SchemaCompiler.cs](../../src/Bosak.Schema/Compilation/SchemaCompiler.cs) · [RestrictedSchemaFileResolver.cs](../../src/Bosak.Schema/Compilation/RestrictedSchemaFileResolver.cs)

<a id="architecture-catalog"></a>

## Closed native catalog

```mermaid
flowchart TD
    A["Root URI"]
    B["Look up document"]
    C["Resolve references"]
    D["Assembled schema"]
    E["NativeDecimalSchema"]
    F["Refusal"]
    A --> B
    B --> C
    C -->|closed set| D
    D --> E
    B -->|missing root| F
    C -->|unsupported reference| F
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,F external
    class B,C,D,E current
```

<p class="fytala-figure-caption"><strong>Closed native catalog.</strong> A supplied URI identifies a catalog entry. The application supplies the document texts.</p>

**Implementation** · [NativeSchemaSession.cs](../../src/Bosak.Schema/Assessment/NativeSchemaSession.cs) · [NativeDecimalSchema.cs](../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs)

<a id="architecture-assertions"></a>

## Evaluate a recorded assertion

```mermaid
flowchart TD
    A["Descriptor"]
    B["Assertion and namespaces"]
    C["Expression checks"]
    D["XPath evaluation"]
    E["Findings"]
    F["Candidate element"]
    A --> B
    B --> C
    C -->|allowed| D
    F -->|context| D
    C -->|refused| E
    D -->|result or error| E
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,B,C,E current
    class D platform
    class F external
```

<p class="fytala-figure-caption"><strong>Evaluate a recorded assertion.</strong> The validation service caches compiled assertions per service. Refused expressions and evaluation errors remain distinguishable from violated assertions.</p>

**Implementation** · [XsdValidationService.cs](../../src/Bosak.Schema/Validation/XsdValidationService.cs) · [SchemaAwareXslt.cs](../../src/Bosak.Schema/SchemaAwareXslt.cs)

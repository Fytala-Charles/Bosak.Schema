<div align="center">
  <img src="../assets/logos/fytala-logo-color-dark.svg" width="100" alt="Fytala Bosak.Schema architecture">
  <br><br><h1>Bosak.Schema architecture</h1>
  <p>Choose a schema service, follow its evidence and identify the lifetime owner</p>
</div>

Bosak.Schema is one assembly. Choose a service by the result you need. A compiled descriptor, an assertion finding and an owned native document offer different guarantees.

<a id="architecture-routes"></a>

## Choose the service

```mermaid
flowchart TD
    A["Application"]
    B["SchemaServices"]
    C["Native sessions"]
    D["SchemaAwareXslt"]
    E["Compiled descriptors and findings"]
    F["Owned document"]
    G["XsltCompiler"]
    A -->|inspect or check| B
    A -->|assess XML| C
    A -->|transform| D
    B --> E
    C --> F
    D --> G
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A external
    class B,C,D,E,F current
    class G platform
```

<p class="fytala-figure-caption"><strong>Choose the service.</strong> The XSLT helper configures a compiler. It does not hand the transformation an assessed native document.</p>

<a id="architecture-components"></a>

## Inside the assembly

```mermaid
flowchart TD
    A["Compilation"]
    B["Model"]
    C["Validation"]
    D["Bosak XPath"]
    E["Assessment"]
    F["Core schema contracts"]
    A -->|descriptors| B
    B --> C
    C -->|assertions| D
    E -->|native evidence| F
    E -->|query sessions| D
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,B,C,E current
    class D,F platform
```

<p class="fytala-figure-caption"><strong>Inside the assembly.</strong> Model describes schema components. Assessment has its own bounded compiler and input representation.</p>

The assembly consumes the XPath API, providers, XSLT and XQuery packages. Core defines the shared contracts. Native implementation details stay in Schema. The service factories do not require activation.

<a id="architecture-native"></a>

## Native session lifecycle

```mermaid
flowchart TD
    A["Schema text or catalog"]
    B["Create session"]
    C["Assess XML"]
    D["Owned document"]
    E["Read or export"]
    F["Dispose document"]
    G["Dispose session"]
    A --> B
    B --> C
    C -->|valid| D
    D --> E
    E --> F
    F -->|next input| C
    B -.->|close all| G
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,G external
    class B,C,D,E,F current
```

<p class="fytala-figure-caption"><strong>Native session lifecycle.</strong> A session retains a compiled plan. Each valid input gets its own document and evidence. Closing the owner also closes its outstanding documents.</p>

<a id="architecture-outcomes"></a>

## Interpret the result at its stage

```mermaid
flowchart TD
    A["Request"]
    B["Compile schema"]
    C["Assess instance"]
    D["Valid"]
    E["Invalid"]
    F["Unsupported"]
    A --> B
    B -->|supported| C
    B -->|rejected schema| E
    B -->|outside profile| F
    C --> D
    C -->|constraint failed| E
    C -->|outside profile| F
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A external
    class B,C,D,E,F current
```

<p class="fytala-figure-caption"><strong>Interpret the result at its stage.</strong> Record both stage and outcome. Unsupported leaves the validity question open. A valid instance is valid within the selected profile.</p>

<a id="architecture-ownership"></a>

## Who issued the value

```mermaid
flowchart TD
    A["Compiled provider"]
    B["Bound advisor"]
    C["Assessment origin"]
    D["Node facts"]
    E["Typed value"]
    F["Captured input"]
    A --> B
    B --> C
    C --> D
    D --> E
    F --> C
    F --> D
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,B,C,D,E current
    class F external
```

<p class="fytala-figure-caption"><strong>Who issued the value.</strong> Issuance ties the evidence to a specific provider and input. Recompiling identical schema text does not recreate that identity.</p>

<a id="architecture-reads"></a>

## Choose the native read shape

```mermaid
flowchart TD
    A["Application"]
    B["NativeSchemaSession"]
    C["NativeSchemaNodeDataSession"]
    D["Scalar and item reads"]
    E["Node paths and attributes"]
    F["Caller"]
    A -->|scalar facade| B
    A -->|node facade| C
    B --> D
    C --> E
    D --> F
    E --> F
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,F external
    class B,C,D,E current
```

<p class="fytala-figure-caption"><strong>Choose the native read shape.</strong> Choose the facade before assessment. Both return owned documents and expose bounded operations.</p>

A caller cannot switch an already assessed document between sessions. See [the path option decision](ADR-065-four-step-paths.md) for depth and width limits.

## Explore the design

- [Compilation and resource resolution](architecture/compilation.md)
- [Native assessment and typed reads](architecture/assessment.md)
- [Ownership, limits and failure paths](architecture/lifetime.md)
- [Integration guide](INTEGRATION.md) · [Feature registry](FEATURE_REQUESTS.md)
- [Development record](DEVELOPMENT_HISTORY.md) · [Archived architecture and activity log](ARCHITECTURE_HISTORY.md)

---

(c) Fytala

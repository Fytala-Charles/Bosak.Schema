# Signed beta.12 XSLT workload protocol

16 December 2026. Recorded before execution. This is a diagnostic comparison of existing APIs. No specification adoption, engine changes, gate changes or new supported behavior.

[Plan](plan.json) SHA-256 over LF bytes is `4262282c2233557f00487b17fdb0e9b8e6470c21004813cd3cda9d7255a1ae6e`. Authored fixtures require a type from a sibling include. Use the same UTF-8 bytes through both native closed catalogs and the restricted XSLT compiler. Only the base URI differs. Use the signed [package and dependencies](../BETA12-PUBLICATION.json) from source `8430f069f86a9b903d3e5d9508267bdaaf3ce770`. Compare native assessment with strict copy validation. Require matching XML for successful copies. Record actual diagnostic phase, acquisition and any discrepancy without rewriting the expectations.

The XSLT limit applies per file. The native session limit concerns simultaneous open documents. Exercise each independently. In fresh processes measure first compile, 100 repeated operations, retained document and disposal. Expect the second native document to be refused while the first is held, and re-admitted after disposal. The XML is small and synthetic. No timing threshold or production budget is implied.

# Fixed-one same-name positions

The isolated single-text compiler accepts distinct local sequence positions with the same expanded name when each position occurs exactly once and shares the same canonical named declaration type. Their ordered conditional tables must agree on the exact test text, in-scope namespaces, base context, canonical target types and implicit declared fallback. Each position consumes one physical element, selects its governing type independently and retains its own original declaration.

The original `cta0042` schema and instance pass through both single-text facades and export the same XML. The frozen structural replay changes only those two facade trials, from Unsupported to Valid. Each facade now has 82 matches and 47 Unsupported results. The other 256 trials are identical to the previous candidate. Qualified catalog composition remains outside this experiment.

- [Experimental adoption](ADOPTION.json)
- [Original fixture identities](../../cta-preflight/ORIGINAL-INPUTS.json)
- [Qualification](QUALIFICATION.json)

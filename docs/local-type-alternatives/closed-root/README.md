# Local type alternatives in a closed root catalog

Both native catalog facades reuse the single-text conditional type compiler when the validated catalog contains only its root document and assembly finds no active composition directive or default-group context. A self-include remains outside the slice, even when cycle detection prevents a second document from being visited.

The unchanged `cta0042` schema and instance compile and assess Valid through both catalog facades. Both export XML equal to the original. In the frozen structural replay, those two catalog trials are the only changes across 258 trials per candidate. [Original fixture hashes](../../cta-preflight/ORIGINAL-INPUTS.json) · [Experimental adoption](ADOPTION.json) · [Qualification](QUALIFICATION.json)

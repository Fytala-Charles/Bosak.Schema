# Linear foreign integer import chains

The bounded conditional catalog supports a linear import chain of up to eight documents. Each document has a distinct target namespace and imports only its immediate successor. Foreign declarations remain named integer restrictions with inclusive bounds. Each source leaves deeper namespaces unbound.

The authored controls assess an eight-document chain and reject an attribute that violates the terminal bound. They also check an intermediate binding to a deeper namespace and a nine-document catalog.

[Experimental adoption](ADOPTION.json) · [Request](REQUEST.json) · [Baseline](BASELINE.json) · [Results](RESULTS.json) · [Qualification](QUALIFICATION.json)

# Published beta.3 conformance baseline

The NuGet repository-signed Bosak.Schema 0.56.0-beta.3 package matched all 756 single-document and beta-scope replay observations and all 50 recovered-catalog observations from candidate qualification. The original vc004 positive case and open205 positive and negative cases meet their expected outcomes through both catalog facades. Eight original recovered instances remain unsupported through both facades. [Replay identity and totals](SUMMARY.json)

Six instances stop at the named-simple-type limit for chameleon includes: the wild011 and wild012 pairs, ctE018 and ctE019. The schE4 and anyURI_a002 instances stop at the absolute namespace URI requirement.

## Next conformance target

Choose wild011. Moving its unchanged eden declaration into the including schema in a diagnostic copy lets both facades accept the original positive instance and reject the original negative instance. The control retains the wildcard's original notNamespace tokens. The unchanged catalog still needs bounded projection of a chameleon global element with an inline empty complex type and an attribute wildcard. Preserve original source identity and evaluate ##targetNamespace against the including namespace. Require the unchanged positive and negative fixtures to match before recording an admission.

The analogous wild012 control still refuses its element wildcard during native compilation. Treat it as a separate follow-up. [Wildcard controls](wildcard-controls.json)

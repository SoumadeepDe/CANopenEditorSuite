# Local AI efficiency · parity follow-up

[Attempt log](delegation.jsonl) · [Prior phases](../DELEGATION_LOG.md)

The centralized launcher supplied six finished generations for six distinct assignments. Five influenced the delivered work after correction, one was rejected and zero were applied verbatim. Success on this definition was **5/6 = 83.3%**. There were seven attempts including a 120 s lock deferral on A. The retry ran after release. Twelve additional work packages were handled directly. A rejected patch rewritten by Codex is counted once under B. These packages vary substantially in size.

| Measured model | Input | Output | Inference seconds | Revised | Rejected |
|---|---:|---:|---:|---:|---:|
| qwen3.8:27b | 2,064 | 6,606 | 430.167 | 3 | 1 |
| north-mini-code-1.0:latest | 1,370 | 1,890 | 50.724 | 2 | 0 |
| Total | 3,434 | 8,496 | 480.891 | 5 | 1 |

Launcher jobs.jsonl supplied the measured counters. Separate reasoning tokens are unknown. Thinking characters cannot be added to output tokens. Elapsed includes admission and possible loading. Supervision estimates in minutes in the log are rough engineering effort equivalents for prompts, reading, review and correction, about 16.5 minutes summed, with at least factor-of-two uncertainty. They are not measured elapsed or monetary costs. Direct task reasons appear in the corrections field. Work stayed local through the requested role configuration. No worker had repository write access.

## Implementation attribution

Estimate **about 7%** of delivered implementation by equal-sized task units, low confidence. Count B, D, E, F and C02–C10 as 13 implementation or test packages. Exclude audit, planning, reporting, packaging and independent verification. Credit half of E for the retained XAML structure, one quarter of D for test structure and one eighth of F for the edge case and clone test outline. All other code units received zero local credit. That gives 0.875 / 13 or 6.7%. Giving those three drafts respectively 0.25/0.125/0 and 0.75/0.5/0.25 would yield 2.9–11.5%. This sensitivity range depends on subjective contribution weights. It measures neither line authorship nor hours worked. The local assistants contributed useful drafts but did not deliver the majority of production implementation. The backend proposal would have overwritten unrelated fields and tests referenced unavailable APIs. Transactional edits, independent UI inspection and the integration of existing uncommitted changes warranted direct ownership.

## Cloud counterfactual

Only token_count events in this session's local rollout were read for usage. No credentials, message contents or external telemetry services were needed. The last cumulative checkpoint before this request was 19:51:57 UTC, followed by the first parity event at 22:48:56 on 18 December 2026. At 23:58:30 UTC the measured delta was 17,491,754 input including 17,144,976 cached, plus 41,086 output including 1,476 reasoning. Total reported tokens were 17,532,840, or 387,864 excluding cached input. This partial interval includes prior-context replay, planning, delegation prompts, response inspection, integration, corrections, debugging, tests, reporting work and native verification to that point. Later final checks and the closing report are outside the checkpoint. Counts include repeated context and are unsuitable as a proxy for subscription usage.

Savings (%) = 100 × (cloud-only baseline − delegated-workflow cloud tokens) / cloud-only baseline. **No defensible percentage, bounds or per-success savings**. Equivalent cloud-only planning, direct implementation, verification and reporting were not measured. Historical runs had other scopes, model contexts and cache behavior. The rejected patch required both supervision and replacement. Measuring the length of accepted text would omit reasoning, cache reuse and iterations. There is no matched control to distinguish a small saving from a net increase. A future controlled comparison should use comparable small independent tickets with the same source context and acceptance tests, bracket each with usage counters, stratify by task class and report both cached and uncached totals. Use the paired distribution to report scenarios only after repeated measurements.

## Historical context

| Phase | Local input / output | Seconds | Basis |
|---|---:|---:|---|
| 3 | 6,150 / 250 | 18.72 | Two timed requests, one failed, one revised analysis |
| 4 | 4,926 / 51,591 | 1,758.322 | Reported elapsed including failed generation, eight revised contributions |
| 4.5 redesign | 3,437 / 8,510 | 407.769 | Five metered jobs, one further interruption without counters |
| 4.5 parity | 3,434 / 8,496 | 480.891 | Six generations, inference excludes lock wait |

The fastest useful contributions here were the North inventory and template. XAML structure was reusable. B consumed 232.049 seconds, almost half of all inference, without a safe patch. F correctly identified the UInt16 conversion of CO_stringLengthMin in eds.cs, but its proposed test assumed missing methods. Preserve opaque XML and review that projection separately before enabling string edits. Future code assignments should include actual signatures, fixtures and negative invariants. Historical timings use different bases and cannot establish a speedup.

## Persistent standard

The existing global instruction block and local-ai policy source now require efficiency reporting. The schema and report template are in ~/.local/share/local-ai/reports/delegation-v1.schema.json and ~/.local/share/local-ai/reports/efficiency-v1.md. Applied without replacing prior instructions. Schema keys and dispositions were checked against the attempt file. These are engineering records outside the application and EDF.

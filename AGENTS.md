# CANopenEditorSuite engineering policy

This policy applies throughout the repository. Follow [CONTRIBUTING.md](CONTRIBUTING.md).

## Engineering responsibility

Codex serves as the senior software engineer. Own the design, scope, integration,
independent verification, and final report. Keep architectural decisions and
high-risk changes under direct review.

## Local delegation

Prioritize minimizing cloud tokens over turnaround time. Default to local Ollama
through Craft Anything for routine analysis and programming. Use
**Qwen3-Coder-30B** (`qwen3-coder:30b`) first. For substantial tasks, identify
delegable work before reading large files or drafting code in Codex. Delegate
source tracing, build log triage, fixture analysis, test and patch drafts,
routine refactoring, documentation and preliminary review.

1. Check `craft-anything-cli ai list` to confirm the selected backend is enabled
   and points to local Ollama at `http://127.0.0.1:11434/v1`.
2. Give the worker a bounded question, relevant excerpts, constraints, and an
   expected output. Exclude secrets. Request a proposal without tool use, file
   changes, or further delegation.
3. Always name the backend explicitly. For example, run
   `craft-anything-cli chat --backend Qwen3-Coder-30B 'Suggest three edge cases for parsing a hexadecimal CANopen object index. Answer briefly without tools or further delegation.'`
4. Allow slow local requests to finish. If a response misses the task, narrow
   the prompt once when useful. Prefer verified local **Qwen3-Coder-Next**
   for harder tasks or as a fallback. Avoid repeating known failure patterns.
   Use Codex directly when local work is unsuitable, fails verification, or
   would cost more cloud tokens to coordinate than to do directly. Never invoke Codex
   recursively, including through the Craft Anything `Codex` backend, a CLI
   subprocess, or a worker.

Keep bulk data local. Use shell filters to feed relevant, sanitized excerpts
directly to workers. Capture verbose output locally and bring back only the
needed findings, source references, proposed diffs and failing test details.
Request concise answers or patch-only output. Batch related questions when
they share context. Avoid copying entire files, logs or worker transcripts into
Codex or independently redrafting work that passes review.

## Verification and records

Independently check every delegated result against the requirements and
repository. Trace claims to source, review proposed changes line by line, and
compile and test affected code. Check relevant edge cases and regressions.
Report any checks that could not run and the remaining uncertainty.

For each delegation that influences a decision, implementation, or test, record
the task, backend, outcome (accepted, revised, rejected, or failed), and
verification evidence in the task summary or existing work log. Include
significant failed attempts. Record local input and output tokens when reported.
For substantial tasks, summarize local usage and explain any significant work
that stayed in Codex. Do not equate local tokens with cloud tokens saved.
Keep entries brief and omit sensitive data.

## License and approvals

Maintain GPL-3.0 compliance under [License-GPLv3.txt](License-GPLv3.txt).
Preserve copyright and license notices. Check the provenance and license
compatibility of third-party code, assets, and dependencies before inclusion.

Obtain explicit user approval before each of the following actions, whether
performed directly or through a tool or worker.

- Creating a commit
- Pushing to a remote
- Installing system dependencies

Approval to commit does not authorize a push.

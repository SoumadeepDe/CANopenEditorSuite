# CANopenEditorSuite engineering policy

This policy applies throughout the repository. Follow [CONTRIBUTING.md](CONTRIBUTING.md).

## Engineering responsibility

Codex serves as the senior software engineer. Own the design, scope, integration,
independent verification, and final report. Keep architectural decisions and
high-risk changes under direct review.

## Local delegation

Delegate suitable routine analysis and programming to local Ollama models through
Craft Anything. Use **Qwen3-Coder-30B** (`qwen3-coder:30b`) as the primary worker.
Good candidates include tracing a small code path, identifying edge cases,
drafting unit tests, and proposing a focused patch.

1. Check `craft-anything-cli ai list` to confirm the selected backend is enabled
   and points to local Ollama at `http://127.0.0.1:11434/v1`.
2. Give the worker a bounded question, relevant excerpts, constraints, and an
   expected output. Exclude secrets. Request a proposal without tool use, file
   changes, or further delegation.
3. Always name the backend explicitly. For example, run
   `craft-anything-cli chat --backend Qwen3-Coder-30B 'Suggest three edge cases for parsing a hexadecimal CANopen object index. Answer briefly without tools or further delegation.'`
4. If the primary worker is unavailable or unsuitable, use another verified
   local Ollama backend or handle the task directly. Never invoke Codex
   recursively, including through the Craft Anything `Codex` backend, a CLI
   subprocess, or a worker.

Minimize cloud token use by keeping bulk analysis local and carrying forward
only relevant findings and evidence. Skip delegation when its overhead exceeds
the benefit. Preserve correctness, maintainability, and test coverage.

## Verification and records

Independently check every delegated result against the requirements and
repository. Trace claims to source, review proposed changes line by line, and
compile and test affected code. Check relevant edge cases and regressions.
Report any checks that could not run and the remaining uncertainty.

For each delegation that influences a decision, implementation, or test, record
the task, backend, outcome (accepted, revised, rejected, or failed), and
verification evidence in the task summary or existing work log. Include
significant failed attempts. Keep entries brief and omit sensitive data.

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

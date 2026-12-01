# Requirements and Test Analysis

This guide defines the requirements-driven, risk-based, context-dependent quality workflow. It is the primary reference for deciding **what to test and why**, before [Testing Standards](Unit-Testing-Standards.md) defines how to implement tests. It applies to new features, changed requirements, bug fixes, existing functionality discovered during development, and relevant technical or operational changes. The examples are illustrative, not product requirements or a mandatory physical folder layout.

## 1. Lifecycle and decision gate

```mermaid
flowchart TD
  Need[New or changed requirement / discovery / defect] --> Basis[Establish test basis]
  Basis --> Review[Static requirements review]
  Review --> Decision{Expected behavior agreed?}
  Decision -->|No| Clarify[Record and resolve open decisions]
  Clarify --> Basis
  Decision -->|Yes| Risk[Review product risks]
  Risk --> BB[Black-box test analysis]
  BB --> Level[Select test levels and evidence]
  Level --> Supplement[White-box and experience-based analysis as relevant]
  Supplement --> Implement[Implement and execute selected tests]
  Implement --> QA[Review, CI, regression and acceptance]
  QA -->|New requirement or gap discovered| Basis
```

The workflow is a logical dependency, not a waterfall or a requirement to create eight separate documents. Iterate within a story or increment; keep documentation proportionate to scope, complexity and risk. Do not skip an activity merely because a change is small: review the existing artifacts and record the relevant change or why no additional analysis is needed. Existing approved requirements, risks and cases should be reused rather than duplicated.

| Activity                        | Required outcome before dependent work                                                                                                        |
| ------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------- |
| 1. Requirements                 | Identify authoritative requirements, acceptance criteria or technical specification, stable references and observable expected behavior.      |
| 2. Requirements review          | Identify ambiguity, conflicts, missing rules, feasibility and testability issues; resolve material uncertainty or explicitly mark it pending. |
| 3. Product risk analysis        | Assess likelihood, product impact, priority, mitigation, residual risk and required test evidence. |
| 4. Black-box analysis           | Derive positive, negative and edge cases from the agreed specification; identify expected outcomes independently of code.                     |
| 5. Test level selection         | Allocate cases to levels and decide manual/automated evidence, dependencies, environment and rationale.                                       |
| 6. White-box analysis           | Supplement specification cases with meaningful structural gaps where justified; link to technical behavior or risk.                           |
| 7. Experience-based testing     | Consider relevant error patterns, exploration and checklists; capture reproducible findings and worthwhile regression cases.                  |
| 8. Continuous quality assurance | Review, run selected tests, record results, regressions, residual risks and acceptance evidence.                                              |

### New requirements discovered during programming

Do not treat existing code as the specification or silently promote a discovered behavior to an approved requirement.

1. Determine whether the discovery is an existing requirement clarification, a new/changed requirement, a defect, or an implementation-specific test condition.
2. Find the authoritative source. If missing, record a proposed requirement or technical contract with its rationale and observable expectation. Raise material uncertainties with the responsible decision-maker; record the resolution. Do not invent business rules, security policy, limits, permissions or expected error status codes.
3. For every new/changed requirement, follow the lifecycle above: review, assess risks, derive relevant specification cases, allocate test levels, and document any relevant supplementary analysis. Update affected existing artifacts and tests, not just add a new case.
4. Before writing the associated executable test, document the test case in the black-box analysis or another appropriate test design artifact (technical specification, white-box analysis, exploratory/regression record or equivalent). Link the case to the test basis and relevant risks; specify inputs, conditions, expected result and selected level. If a suitable case already exists, reference it instead of recreating it.
5. If an expected result is materially unresolved, leave it pending and report the blocker. Continue independent, agreed work; do not write an authoritative regression assertion for a guess. A documented, explicitly provisional characterization or exploratory check may help understand legacy behavior, but does not establish approved product behavior.

A technical test for serialization, transaction rollback, resource cleanup or an implementation-specific branch need not create an artificial business requirement. Its test basis can be an agreed architecture/design contract, provider-independent guarantee, risk mitigation or defect report. For a defect, establish the intended behavior independently of the defect, document the failing case before writing a regression test, then fix and verify. TDD remains compatible: establish and document the case first, then Red → Green → Refactor.

## 2. Requirements and static review

Use the Software Requirements Specification (SRS), functional and non-functional requirements, User Stories, Acceptance Criteria, functional specifications and agreed technical contracts. A story expresses need and value; acceptance criteria define observable conditions of satisfaction. Neither a method name nor OpenAPI alone defines the complete business behavior. Use OpenAPI for HTTP contract verification, domain/functional requirements for business behavior, and architectural/program specifications for technical behavior.

Assign or reuse stable requirement identifiers (e.g. FR-001, NFR-001, US-001/AC-01 or existing backlog IDs). Group by feature. Record description, scope, expected result, related criteria, dependencies and decisions as relevant. Define preconditions, roles, permission boundaries, input units/formats, null/empty semantics, inclusive/exclusive limits, state transitions, error outcomes and side effects. For quality requirements define the measure, target, measurement window, environment, data volume, load and pass/fail threshold as applicable. Terms such as “fast”, “secure” and “user-friendly” are not sufficient test oracles by themselves.

Static review is examination without executing the product. Review requirements and related design before deriving tests; repeat after changes. Identify duplicates, contradictory rules, undefined terms, missing alternatives, ambiguities, feasibility, testability, traceability and unapproved assumptions. Choose informal review, walkthrough, peer/technical review or formal inspection according to risk. Keep a finding log with source, severity, decision, owner and status. High-priority findings may block valid verification; medium findings need clarification; low findings may improve clarity. Severity definitions may be adapted. A finding being recorded or rejected does not automatically mean the proposed behavior was approved. Update the authoritative source when resolved and propagate its change to test cases.

## 3. Product risk analysis

Distinguish product risks (failures or quality issues affecting users, data, security, operations or the product) from project risks (schedule, staffing, budget or coordination). Both may matter, but product risk determines the technical testing effort. A risk is not a requirement or a test result.

Describe cause, potential failure and impact. Assess likelihood and product impact, identify affected requirements, decide treatment and prioritize evidence. Use the existing project's agreed scale. A 1–5 probability × 1–5 impact score is an optional example: probability from very unlikely to very likely in the relevant operational context; impact from insignificant inconvenience to critical loss of security, integrity, availability or essential functionality. Define what those levels mean for the actual product before scoring. Do not let a low numerical score override critical impact, compliance, uncertainty or stakeholder priorities. No universal thresholds or fixed scores are imposed.

For each relevant risk, record ID, affected requirements, cause/failure/impact, likelihood, impact, priority, mitigation(s), owner, status, verification evidence and residual risk where relevant. Identify which mitigations are prevention/design, which require testing, and which require operational or stakeholder evidence. Reassess after findings, changed requirements and releases. Risk treatment may be mitigate, avoid, transfer, accept or monitor; distinguish active treatment from terminal closure. Deferred/accepted risks require a recorded rationale and appropriate ownership/approval; a passing test alone does not prove a risk is eliminated. A project may keep a separate project risk register.

Typical risk areas to consider, not a mandatory checklist of requirements: authorization and privacy, validation, domain correctness, data integrity/atomicity, concurrency, external service failures, performance/scalability, reliability/recovery, usability/accessibility and deployment compatibility.

## 4. Black-box test analysis (primary test design)

Derive cases from the reviewed specification, not code branches. Choose techniques by behavior and risk; not every requirement needs every technique. Preserve explicit expected results for each input or dataset, including rejection, error representation, observable state and absence of unintended changes where relevant.

| Technique | Use when | Record |
| --- | --- | --- |
| Equivalence Partitioning (EP) | Inputs, outputs or conditions fall into groups expected to behave alike | Partition ID, valid/invalid group, representative input, expected outcome. |
| Boundary Value Analysis (BVA) | Ordered ranges or limits have likely off-by-one defects | Lower/upper boundaries, nearest neighbors, inclusivity, units and expected outcome for each case. Choose two- or three-value analysis as appropriate; omit impossible inputs with reason. |
| Decision Table Testing | Combinations of rules/roles/conditions produce different actions | Conditions, possible combinations, feasible rules, action/result; mark impossible and irrelevant combinations explicitly. |
| State Transition Testing | Outcome depends on state, events or transition history | Initial state, event, guard, next state, expected action; valid and invalid transitions, important sequences. |
| Use Case Testing | Actors perform complete workflows or alternative paths | Actor, preconditions, steps, main/alternative/exception flows, observable postconditions. |

Positive, negative and edge cases are complementary. A valid input can legitimately return an empty collection or a denied action under an authorization rule; classify the input and expected behavior accurately rather than assuming every negative result is invalid input. Derive null, empty, whitespace, missing fields, duplicate values, time zones, precision, overflow and other unusual cases only where relevant and specified. Do not repeat every possible value within an equivalent partition without justification. If different values need different outcomes, split the partition or document the boundary.

A black-box analysis can support unit, component, integration, system, E2E or acceptance tests. Black-box does not mean browser-only. A case may be verified at multiple levels when each level proves a distinct risk or contract.

## 5. Test strategy and level selection

Select the least expensive reliable test that can detect the relevant failure, while accounting for risks and dependencies. Allocate cases to one or more appropriate levels and record why. Testing every technique and level for every feature is neither required nor useful.

| Level | Primary evidence | Typical examples |
| --- | --- | --- |
| Unit | A deterministic unit of behavior, isolated from other tests and real volatile infrastructure | Domain rules, application decisions, validation, algorithms. |
| Component | Focused UI or component behavior with controlled dependencies | Angular rendering, events, form states, error handling. Component and unit tests can overlap in terminology. |
| Integration | Actual cooperation across selected boundaries | API serialization/auth/status, EF mapping and SQL constraints, generated client contract, external service integration. |
| System | Behavior of the integrated system in a relevant environment | Functional flows, security, performance, recovery, interoperability. Not necessarily UI-driven. |
| End-to-End (E2E) | Complete critical journey through the running UI, API and required dependencies | Playwright user workflow from action to visible/persisted outcome. A system-test technique/scope, not a substitute for every lower level. |
| Acceptance | Agreement with user, stakeholder or operational needs | UAT, OAT, agreed acceptance scenarios; may use automated evidence plus actual stakeholder validation. |

Use the following strategy concepts as reasoning tools, not additional mandatory documents:

- **V-model:** requirements ↔ acceptance; functional specification ↔ system; architecture/interface design ↔ integration; program specification ↔ unit/component. Plan tests early and refine iteratively, not only after coding.
- **Test Pyramid:** prefer many fast focused tests, fewer expensive integrated/browser tests when appropriate. No fixed ratio; integration-heavy applications may need different distribution.
- **Agile Testing Quadrants:** technology-facing/supporting team (Q1, unit/component); business-facing/supporting team (Q2, stories, examples and functional tests); business-facing/critiquing product (Q3, exploratory, usability and UAT); technology-facing/critiquing product (Q4, performance, security and reliability). Quadrants guide coverage, not sequence.
- **Shift-left:** review requirements, risks, designs and contracts early; use CI for prompt feedback. System and operational testing still matter.
- **Verification and Validation:** verification checks agreed specifications; validation checks actual stakeholder needs. Passing automated tests does not establish stakeholder acceptance or absence of all defects.

See [Testing Standards](Unit-Testing-Standards.md) for implementation, naming, test doubles, integration and Playwright practices.

## 6. White-box and experience-based supplements

After deriving primary cases, inspect relevant implementation/design for uncovered error paths, branches, exceptional cases and risks. If implementation reveals a missing behavior, follow the discovery gate in section 1 before writing its test. Do not assert private methods, incidental call order, EF internals or unreachable branches merely to increase coverage.

| White-box technique | Purpose |
| --- | --- |
| Statement coverage | Identify executable statements never exercised; does not establish correct results or branch coverage. |
| Decision/branch coverage | Exercise relevant decision outcomes, including true/false and alternatives; inspect conditions and failure paths. |
| Modified Condition/Decision Coverage (MC/DC) | Demonstrate each atomic condition independently affects the overall decision outcome under the applicable MC/DC definition. Consider for sufficiently complex/high-risk decisions or required standards; document feasible combinations and justification. |

Use coverage reports as diagnostics, not arbitrary targets. Coverage is structural evidence, not requirement coverage or proof of correctness. For supplementary cases document the condition/path, why the primary cases are insufficient, expected observable behavior, selected level and associated requirement, risk or technical contract. Prefer reuse of existing cases if they already exercise the branch.

Experience-based testing may complement both approaches: error guessing uses known defects and failure patterns; exploratory testing uses a focused charter, timebox when useful, observations and follow-up; checklist-based testing uses relevant known controls or failure modes. Record findings, environment and reproducible steps. Exploratory learning is allowed before definitive expectations are known, but a new authoritative automated case must be documented and grounded before implementation. Add regression tests for important findings after reviewing the intended behavior.

## 7. Non-functional and acceptance test planning

Choose quality attributes according to requirements and product risk. Use representative environments, test data and explicit pass/fail criteria. Examples of areas to assess:

| Area | Evidence to consider |
| --- | --- |
| Security | Authenticated vs anonymous access, role/ownership/tenant authorization, input manipulation, XSS/injection protections, safe errors, secrets and sensitive data handling; use authorized isolated targets. |
| Usability/accessibility | Representative users, tasks and devices, keyboard/focus, labels, responsiveness, error recovery and agreed usability measures; qualitative findings where appropriate. |
| Performance | Agreed latency percentile/threshold, throughput, data size, environment and workload; distinguish response time from browser loading. |
| Load and stress | Normal/peak load versus beyond expected capacity; spike and endurance/soak where justified. Measure resource consumption, failures and recovery. |
| Reliability and recovery | Availability goals, failure handling, restore exercises, data loss limits and recovery time objectives when specified. |
| Concurrency | Races, duplicate requests, lost updates, consistency, transaction/isolation guarantees and contention under realistic overlap. |

Avoid using production as an uncontrolled test target. Use safe, approved environments and synthetic or authorized masked data; document limitations when environment realism differs. Do not invent numerical targets. UAT verifies user/stakeholder needs using realistic workflows and agreed criteria; OAT verifies deployment, monitoring, recovery, support and operations when relevant. Record participant/owner, version, scenarios, result/evidence, open findings and acceptance or rejection. Automated E2E tests can support UAT but cannot substitute for stakeholder acceptance when required.

## 8. Traceability and documentation templates

Use existing project artifacts (version-controlled Markdown, backlog items or linked test management records). Prefer one authoritative source per fact. An example structure for file-based documentation is `Requirements.md` (or SRS/stories), `Requirements-Review.md`, `Product-Risk-Analysis.md`, `Black-Box-Test-Analysis.md` and `Test-Plan-and-Traceability.md`; use white-box analysis, exploratory notes or acceptance records when needed. These are suggested names, not required folders/files. Extend existing artifacts rather than duplicate them. If no relevant artifact exists, create the smallest useful documented record before test implementation. Keep stable IDs; cases may be grouped in one table and parameterized rows may use sub-IDs or explicit dataset references.

Suggested fields for reusable records:

| Artifact                         | Minimal useful fields                                                                                                                                                                                                    |
| -------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Requirement                      | ID, source/story/AC, requirement statement, observable acceptance, status/decision reference.                                                                                                                            |
| Review finding                   | ID, requirement reference, issue/ambiguity, priority, resolution or open question, owner/status.                                                                                                                         |
| Risk                             | ID, requirement/contract links, failure and product impact, likelihood/impact/priority, mitigation, owner/status, residual risk.                                                                                         |
| Black-box analysis               | Case/group ID, requirement/AC, technique, partition/boundary/rule or flow, preconditions, inputs, expected result, applicable risk IDs.                                                                                  |
| Supplementary analysis           | Case ID, basis (technical contract/risk/defect or requirement), technique, uncovered condition, expected outcome and rationale.                                                                                          |
| Test allocation and traceability | Case ID, requirement/contract and applicable risk IDs (or explicit not applicable with reason), chosen level(s), implementation path/class/method or manual procedure, status/evidence and exclusions where significant. |

Example: neutral record-name rule (illustrative only). Assume the reviewed requirement states that a name of 2–10 UTF-16 code units inclusive is accepted; null is rejected. This length convention is only an illustrative agreed decision, not a general rule for names. All other input characteristics are deliberately outside this example.

**Requirement and review**

| ID | Specification / finding | Decision |
| --- | --- | --- |
| FR-001 / AC-01 | Accept names with length 2–10 UTF-16 code units inclusive; reject null or lengths outside the range. | Illustrative agreed requirement. |
| REV-001 | Are 2 and 10 inclusive? Is null permitted? | Inclusive; null rejected. FR-001 clarified. |

**Product risk**

| ID | Failure / impact | Priority | Mitigation |
| --- | --- | --- | --- |
| PR-001 | Invalid names accepted or valid boundary values rejected; inconsistent records or blocked workflows. | Illustrative medium | Domain validation and boundary tests; API rejection evidence where relevant. |

**Black-box analysis** (EP and three-value boundary analysis; lengths in UTF-16 code units, using simple ASCII test strings)

| Case ID | Partition | Input lengths / values | Expected result |
| --- | --- | --- | --- |
| TC-001 | Too short | 0, 1 | Reject |
| TC-002 | Valid | 2, 3, 6, 9, 10 | Accept |
| TC-003 | Too long | 11, 12 | Reject |
| TC-004 | Missing | null | Reject |

All cases link FR-001/AC-01 and PR-001. Adjacent values cover both boundaries; the group identifiers can be mapped to parameterized tests with explicitly recorded values.

**Test allocation** (planned examples, not executed tests)

| Requirement | Risk | Case | Level | Implementation / evidence |
| --- | --- | --- | --- | --- |
| FR-001 | PR-001 | TC-002 | Unit | `RecordNameRulesTests.Validate_WhenLengthIsAllowed_ShouldAcceptName` — theory, values 2/3/6/9/10. |
| FR-001 | PR-001 | TC-001, TC-003 | Unit | `RecordNameRulesTests.Validate_WhenLengthIsOutsideRange_ShouldThrowBadRequestException` — theory. |
| FR-001 | PR-001 | TC-004 | Unit | `RecordNameRulesTests.Validate_WhenNameIsNull_ShouldThrowBadRequestException`. |
| FR-001 | PR-001 | TC-003 (11) | API integration | `CreateRecordEndpointTests.Create_WhenNameIsTooLong_ShouldReturnBadRequest` — assuming HTTP 400 is agreed in the API contract. |

The example unit tests prove the business rule; the selected API test proves that the real HTTP boundary rejects invalid input. A full browser journey for every length would duplicate evidence at greater cost; add UI feedback/acceptance coverage if required by its own criteria or risk. Do not imply this illustrative rule exists in a real product.

Traceability may be many-to-many. Maintain forward and backward links so changes identify affected cases and tests, and a test can be traced back to a legitimate basis. Map manual cases and results as well as automated ones. Record status accurately (planned, implemented, passed/failed, blocked, deferred, not applicable); a test file is not execution evidence. Keep traceability current in the same change as affected requirements and tests. For significant exclusions record the rationale, remaining risk and required approval where applicable; never silently mark uncovered behavior as verified.

## 9. Continuous quality assurance and completion

Use static requirements/design/code reviews, appropriate .NET analyzers and Angular/TypeScript linting, security/dependency analysis when relevant, automated regression and continuous testing. Run fast deterministic tests frequently; run appropriate integration and browser checks in CI, and heavier tests in suitable scheduled or release environments according to risk. Review failed tests instead of disabling them silently. Keep test data, fixtures and SQL schema reproducible. See [Azure DevOps and CI/CD](../Operations/Azure-DevOps-and-CICD.md).

Before declaring work complete, verify the agreed requirements and acceptance criteria are covered by evidence or justified exclusions; affected risks are addressed or explicitly owned; cases, implementation and documentation agree; selected tests and checks have actually run or limitations are reported; relevant regression and stakeholder acceptance are recorded. Do not confuse a passing CI run with proof of all requirements or business acceptance. Update analysis when new defects, requirements or risks are discovered.

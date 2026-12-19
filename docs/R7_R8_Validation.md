# R7 & R8 — Execution and Reliability Validation

**Project:** Datamate Hospitality Automation PoC  
**Date:** 19 December 2026  
**Tested source commit:** a2fec1c  
**Environment:** Windows 11 Azure VM

## R7 — Visible and Silent Execution

| Requirement | Result |
|---|---|
| Visible UiPath execution | Passed |
| Execution through Python control panel | Passed |
| Automatic application startup using dotnet run | Passed |
| Scheduled execution | Passed |
| Silent execution | Unsupported in the current PoC |

### Known limitations

- UiPath requires foreground interaction with the simulated Hospitality application.
- User interaction during automation may interfere with execution.
- Silent mode is disabled in the control panel.
- The verified startup method launches the simulated application using `dotnet run` before executing the UiPath package.
- Actual Datamate application compatibility remains unverified.

**Conclusion:** R7 is complete within the supported visible execution scope. Silent execution is deferred to future development.

## R8 — Reliability and Duplicate Prevention

| Requirement | Result |
|---|---|
| Single PDF processor instance | Passed |
| File stability checks before processing | Implemented |
| SHA-256 duplicate PDF detection | Passed |
| PDF data and totals validation | Passed |
| Retry handling for transient processing failures | Implemented |
| Execution error capture | Passed |
| Prevention of overlapping control panel executions | Implemented |
| Three consecutive scheduled executions | Passed |
| Pause and resume | Passed |
| Latest report selection by export timestamp | Passed |
| Repeated billing-to-dashboard updates | Passed |

### End-to-End Validation Results

| Metric | Initial | First Billing Update | Second Billing Update |
|---|---:|---:|---:|
| Total Sales (INR) | 38,200 | 38,800 | 40,300 |
| Total Quantity | 96 | 98 | 101 |
| Report Rows | 6 | 7 | 8 |

Both billing updates produced the expected dashboard values.

### Known limitations

- An intermittent UiPath Save selector failure was observed. Subsequent executions succeeded.
- Duplicate detection prevents repeated storage of identical PDF files, not all logically equivalent reports.
- The 60-second scheduling interval begins after the previous execution finishes.
- The control panel must remain running for continuous scheduling.
- PDF delivery has been verified locally. Azure storage delivery remains unverified.
- Consistency between the committed UiPath source and the tested published package (1.0.2) requires final verification.

**Conclusion:** R8 reliability mechanisms are implemented, with core reliability and integration tests successfully completed. Remaining limitations are recorded for final submission.

## Validation Basis

Results are based on executed tests, terminal outputs, screenshots and operator-confirmed results. Independent video verification was not performed.

No production-readiness or unattended execution capability is claimed.
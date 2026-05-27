# Loan Intake Flow Analysis

## Legacy Implementation Overview
- **UI**: WebForms (`LoanApplication.aspx`). Uses a massive `MultiView` control for a wizard-like experience.
- **State Management**: Highly coupled to `Session["LoanDraft"]` and ViewState. State is implicitly saved between tab clicks.
- **Draft Handling**: Temporary data is stored in Session. If the user closes the browser, the draft is lost unless explicitly saved to a temporary DB table.
- **Attachment Handling**: Synchronous file uploads directly into the DB2 database (`LOAN_DOCS` table as BLOBs).

## Modernization Strategy
- **UX**: React-based Stepper component.
- **State**: Redux/Zustand for client-side form state across steps.
- **Draft Handling**: "Optimistic Auto-Save". Changes are pushed to a `Draft` endpoint in the background, persisting the JSON payload to a temporary key-value store or draft table to survive browser refreshes.
- **Attachment Handling**: Shift to an abstraction (`IStorageService`). Files are uploaded to object storage (e.g., S3/MinIO), and only metadata/URIs are saved in DB2.
- **Submission**: Final explicit `SubmitApplicationCommand` moves the state from `Draft` to `Submitted`.

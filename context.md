# 📋 PROJECT CONTEXT

> 🔄 **Project State Tracker**
> 
> 📅 **Last Updated**: 2026-01-15
> 
> ⚠️ **CRITICAL**: Read this file first when starting a new session.

---

## 🎯 Project: Shortcut (KeyMapper Utility)

**Description**: A lightweight Windows desktop application (WPF/.NET 8) to remap keys and create shortcuts/macros.
**Architecture**: MVVM (CommunityToolkit.Mvvm), Low-level Keyboard Hook (User32.dll), Material Design UI.
**Current Phase**: **PHASE 0 (REVISITED) & 3** (Workflow Alignment & Verification).

---

## 📌 CURRENT STATE

### 1. Workflow Alignment (Priority)
We are aligning the project with the `v4.0` stateful workflow. This requires retro-active creation of missing documentation:
-   `docs/user-stories.md`
-   `docs/data-model.md`
-   `docs/ui-specs.md`
-   `docs/test-cases.md`

### 2. Features Implemented
-   **Core**: Low-level keyboard hook (intercepts keys globally).
-   **Mapping Logic**: 
    -   Synchronous execution (No delays).
    -   1 Trigger Key -> Sequence of Target Keys (Batch mapping).
-   **UI (Main Window)**:
    -   **Batch Entry Area**: 5 independent rows for fast mapping.
    -   **DataGrid**: Lists active mappings.
    -   **System Tray**: Background operation support.

### 3. Recent Changes
-   **Tasks Updated**: Added Phase 0 documentation tasks to `task.md`.
-   **Refactored to Batch UI**: Replaced "Add Mapping" popup with 5 inline rows.
-   **Simplified Logic**: Removed "Delay" and "Macro Sequence" complexity.
-   **UI Finalization**: Compact Window (420px), Standardized Terminology (Action/Key), Balanced Layout (1.3* vs 1*).
-   **Core Features**: Single Instance enforcement (Mutex).

---

## 📊 PROGRESS SUMMARY

| Phase | Status | Description |
|-------|--------|-------------|
| **Phase 0** | 🔄 In Progress | Adding missing docs (User Stories, Test Cases) |
| **Phase 1** | ✅ Done | MVP (Hook, MVVM, Basic Mapping) |
| **Phase 2** | ✅ Done | UI Polish & Batch Entry Refactor |
| **Phase 3** | ⏳ Pending | Verification & Walkthrough |

---

## ⚠️ KNOWN ISSUES / TODO
-   [ ] **Documentation Gap**: Missing detailed specs required by standard workflow.
-   [ ] **Validation**: Ensure circular mapping prevention (Key A -> Key B -> Key A).
-   [ ] **Performance**: Monitor hook latency during rapid typing.

---

## 🔄 RESTART INSTRUCTIONS

1.  **Read this file** (`context.md`).
2.  **Check `task.md`** for active items.
3.  **Run Application**: `Shortcut.exe` to verify state.

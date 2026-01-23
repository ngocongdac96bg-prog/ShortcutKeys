# Task Tracking - Shortcut (KeyMapper Utility)

## Phase 0: Discovery & Analysis (Workflow Alignment)
- [ ] Create `docs/user-stories.md` (BA: User Stories + Acceptance Criteria)
- [ ] Create `docs/data-model.md` (Tech Lead: JSON Schema/Models)
- [ ] Create `docs/ui-specs.md` (Tech Lead: UI Layout & Component Specs)
- [ ] Create `docs/test-cases.md` (Tester Lead: Functional & UI Tests)
- [x] Create directory structure `docs/` <!-- id: 0 -->
- [x] Create `docs/PRD.md` <!-- id: 1 -->
- [x] Create `docs/TECH_SPEC.md` <!-- id: 2 -->
- [x] Translate docs to Vietnamese <!-- id: 3 -->

## Phase 1: Core Implementation (MVP)
- [x] Initialize WPF Project & Solution <!-- id: 4 -->
- [x] Install Core Dependencies (`CommunityToolkit.Mvvm`, `MaterialDesignThemes`) <!-- id: 5 -->
- [x] Implement Low-level Keyboard Hook (`User32`, `KeyboardHookService`) <!-- id: 6 -->
- [x] Implement Mapping Logic (`MappingService`) <!-- id: 7 -->
- [x] Implement Persistence (`ProfileService`, `profiles.json`) <!-- id: 8 -->
- [x] Implement MVVM Core (`MainViewModel`) <!-- id: 9 -->
- [x] Implement Main UI (Toggle, Profile Selector, DataGrid) <!-- id: 10 -->
- [x] Implement "Add/Delete Mapping" Features <!-- id: 11 -->
- [x] Implement System Tray & Background Operation <!-- id: 12 -->
- [x] Verify System Tray functionality <!-- id: 13 -->

## Phase 2: Macro Support & UI Refactor
- [x] Refactor Models (`ActionStep`, `KeyMap`) <!-- id: 15 -->
- [x] Simplify `ActionStep` (Remove Delay support) <!-- id: 19 -->
- [x] Refactor "Add Macro" Dialog (Remove Delay UI, specific logic) <!-- id: 20 -->
- [x] Update `MappingService` (Remove Delay execution) <!-- id: 21 -->
- [x] Refactor Main UI (Remove Profile Selector) <!-- id: 17 -->
- [x] Implement Batch Input Rows (5 independent rows) <!-- id: 22 -->
- [x] Refactor Batch Input to Dynamic List (ItemsControl)
- [x] Debug DataGrid Trigger Column blank issue <!-- id: 26 -->
- [x] Implement Delete All with Confirmation <!-- id: 27 -->
- [/] Limit DataGrid Height (MaxHeight=200) <!-- id: 28 -->
- [x] Center Window on Startup <!-- id: 25 -->
- [x] Compact Window Width (360px)
- [x] Tune Input Column Widths (1.3* vs 1*)
- [x] Compact Mode Optimization (420px, 40px Height)
- [x] Implement Key Capture Logic for Batch Rows <!-- id: 23 -->
- [x] Remove popup dialogs <!-- id: 24 -->
- [x] Implement Single Instance (Mutex) logic

## Phase 3: Verification & Alignment
- [ ] Verify all User Stories (Manual/Automated)
- [ ] Verify all Test Cases
- [ ] Create `walkthrough.md` (Proof of work)

## Future
- [ ] Cloud Sync

# Batch Mapping UI Refactor Plan

## Goal
Replace the "Add Mapping" popup with a **Batch Entry Area** on the main screen, allowing users to enter up to 5 separate mappings (Target <--- Trigger) simultaneously and save them all at once.

## Proposed Changes

### 1. ViewModels
#### [NEW] `Shortcut/ViewModels/InputRowViewModel.cs`
- Helper class to represent one row of input.
- Properties:
  - `Key? TriggerKey`
  - `List<Key>? TargetKeys`
  - `string TriggerDisplay` (for UI)
  - `string TargetDisplay` (for UI)
- Method: `Clear()`

#### [MODIFY] `Shortcut/ViewModels/MainViewModel.cs`
- Add `ObservableCollection<InputRowViewModel> InputRows`.
- Initialize with 5 empty rows in Constructor.
- Add `SaveAllCommand`:
  - Iterates `InputRows`.
  - If valid (Trigger + Target exist) -> Create `KeyMap` -> Add to `Mappings`.
  - Clear valid rows after saving.
- Add `ClearAllInputsCommand`: Resets all 5 rows.

### 2. View
#### [MODIFY] `Shortcut/MainWindow.xaml`
- Remove "Add Mapping" Button.
- Add **Batch Input Section** (above DataGrid):
  - `ItemsControl` bound to `InputRows`.
  - `ItemTemplate`:
    - Grid with 3 Columns: `[Target Box] [Arrow Text] [Trigger Box]`.
    - `TextBox`es handle `PreviewKeyDown`.
- Add "Save All" and "Clear All" buttons below the list.

### 3. Logic (Code Behind)
#### [MODIFY] `Shortcut/MainWindow.xaml.cs`
- Implement `OnPreviewKeyDown` for the batch input boxes.
- Logic:
  - Determine if the source is a Trigger box or Target box (via `Tag` or `DataContext`?).
  - Find the corresponding `InputRowViewModel`.
  - Generic handler: `HandleInput(InputRowViewModel row, bool isTrigger, KeyEventArgs e)`.
  - Update VM properties directly.

## Verification Plan
1.  **Launch**: App shows 5 empty input rows.
2.  **Input**:
    -   Row 1: Click Target -> Press `Ctrl+C`. Click Trigger -> Press `c`.
    -   Row 2: Click Target -> Press `Ctrl+V`. Click Trigger -> Press `v`.
3.  **Save**: Click "SAVE ALL".
    -   DataGrid updates with 2 new items.
    -   Row 1 and Row 2 inputs clear.
4.  **Execute**:
    -   Press `c` -> Should act as Copy.
    -   Press `v` -> Should act as Paste.

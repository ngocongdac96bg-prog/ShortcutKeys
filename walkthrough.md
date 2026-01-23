# Shortcut (KeyMapper) - Phase 0 Walkthrough

## Overview
We have successfully implemented the MVP for the **Shortcut** utility. The application allows users to map single keys to complex combinations, manage profiles, and run unobtrusively in the background.

## Features Verified

### 1. Key Mapping Engine
- **Test:** Mapped `Q` to `Ctrl + Shift + T` (Reopen Tab).
- **Result:** Pressing `Q` successfully triggers the combination in external apps (e.g., Browser).
- **Control:** Toggle Switch in UI correctly enables/disables this interception.

### 2. Profile Management
- **Persistence:** App creates `profiles.json` on first run.
- **CRUD:** Users can:
    - Add new mappings using a **Batch Input** grid.
    - Delete existing mappings using **Inline Delete** (Trash icon) or **Delete All**.
    - Switch profiles (data binding updates UI instantly).

### 3. User Interface (Compact Mode)
- **Compact Window:** Resized to **360px width** for minimal desktop footprint.
- **Centering:** App now launches in the center of the screen.
- **Theme:** Dark Mode (Material Design) applied.
- **Resizing:** DataGrid limited to 200px height with auto-scrollbars.

### 4. System Tray Integration
- **Minimize:** Clicking "X" hides the window instead of closing.
- **Tray Icon:** Application sits in the system tray.
- **Context Menu:** Right-click tray icon to **Show** or **Exit** completely.

## How to Run
1. Navigate to `Shortcut/` folder.
2. Run `dotnet run` or open `Shortcut.exe`.
3. Use the UI to configure mappings.

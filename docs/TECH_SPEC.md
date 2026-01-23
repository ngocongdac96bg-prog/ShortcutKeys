# Tài liệu Đặc tả Kỹ thuật (TECH_SPEC)
**Tên dự án:** Shortcut (KeyMapper Utility)
**Công nghệ:** .NET 8, WPF
**Kiến trúc:** MVVM Source Generators (CommunityToolkit.Mvvm)

## 1. Stack Công nghệ
- **Ngôn ngữ:** C# 12, XAML.
- **Framework:** .NET 8.0 (Hỗ trợ dài hạn - LTS).
- **UI Framework:** WPF (Windows Presentation Foundation).
- **UI Library:** MaterialDesignInXamlToolkit (Nuget).
- **Thư viện MVVM:** CommunityToolkit.Mvvm (Microsoft).
- **Ghi log:** Serilog (Tùy chọn cho Phase 0) / System.Diagnostics.Debug.
- **Định dạng dữ liệu:** System.Text.Json.

## 2. Tổng quan Kiến trúc
Ứng dụng tuân theo mô hình **Model-View-ViewModel (MVVM)** để tách biệt logic giao diện khỏi nghiệp vụ, kết hợp với **Service Layer** cho các tương tác hệ điều hành cấp thấp.

```mermaid
graph TD
    UI[WPF View (MainWindow)] <--> VM[MainViewModel]
    VM <--> MS[MappingService]
    VM <--> PS[ProfileService]
    MS <--> KHCl[KeyboardHookClient]
    KHCl -- User32.dll --> OS[Windows OS]
    PS <--> IO[Hệ thống File (profiles.json)]
```

### 2.1. Các thành phần cốt lõi

#### A. KeyboardHookClient (Tầng Hạ tầng)
- **Vai trò:** Chặn đầu vào bàn phím toàn cục sử dụng Windows API.
- **Triển khai:**
  - P/Invoke `SetWindowsHookEx` với `WH_KEYBOARD_LL` (Low-Level Keyboard Hook).
  - Hàm callback `LowLevelKeyboardProc` để lọc phím.
  - **Logic quan trọng:**
    - NẾU `ShortcutMode == ACTIVE` VÀ `Key nằm trong ActiveMap`:
      - Trả về `1` (Nuốt phím - không cho OS xử lý).
      - Kích hoạt `SendInput` (Mô phỏng tổ hợp phím đầu ra).
    - NGƯỢC LẠI:
      - Trả về `CallNextHookEx` (Chuyển phím cho OS xử lý bình thường).

#### B. MappingService (Tầng Domain)
- **Vai trò:** Quản lý logic chuyển đổi từ "Phím Đầu vào" -> "Hành động Đầu ra".
- **Trạng thái:** biến boolean `IsShortcutModeEnabled`.
- **Logic:** Xử lý phím nóng toàn cục đặc biệt để bật tắt (ví dụ: `Caps Lock` được map thành Toggle).

#### C. ProfileService (Tầng Dữ liệu)
- **Vai trò:** Tải và lưu cấu hình mapping phím.
- **Định dạng File:** JSON.
- **Đường dẫn:** `%AppData%/Shortcut/profiles.json` hoặc tại thư mục local `./profiles.json`.

## 3. Mô hình Dữ liệu (Data Models)

### 3.1. KeyMap Item
```csharp
public class KeyMap
{
    public Key TriggerKey { get; set; } // ví dụ: Key.X
    public List<Key> TargetCombination { get; set; } // ví dụ: [Key.LeftCtrl, Key.X]
}
```

### 3.2. Profile
```csharp
public class Profile
{
    public string Name { get; set; } // Tên Profile
    public bool IsActive { get; set; } // Trạng thái kích hoạt
    public List<KeyMap> Mappings { get; set; } // Danh sách mapping
}
```

## 4. Đặc tả UI/UX
- **Chủ đề (Theme):** Material Design Dark Theme (Giao diện tối).
- **Các điều khiển chính (Controls):**
  - `ToggleSwitch` để Bật/Tắt Hook.
  - `ComboBox` để chọn Profile.
  - `DataGrid` hoặc `ItemsControl` (Dạng thẻ) để hiển thị danh sách Mapping.
- **System Tray:**
  - Sử dụng `Hardcodet.NotifyIcon.Wpf` hoặc triển khai chuẩn.
  - Nhấn đúp để Mở ứng dụng.

## 5. Các giai đoạn phát triển (Tập trung Phase 0)
1.  **Khung sườn (Skeleton):** Khởi tạo dự án + Cài đặt Material Design.
2.  **Lõi Hook:** Triển khai class `GlobalKeyboardHook` va xác minh việc chặn phím.
3.  **UI:** Binding chức năng bật/tắt Hook lên giao diện Toggle.
4.  **Cấu hình:** Lưu/Tải profiles định dạng JSON.

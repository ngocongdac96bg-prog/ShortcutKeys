# Tài liệu Yêu cầu Sản phẩm (PRD)
**Tên dự án:** Shortcut (KeyMapper Utility)
**Giai đoạn:** 0 (Khởi tạo)
**Phiên bản:** 1.0

## 1. Tổng quan Dự án
**Mục tiêu:** Giảm thiểu chấn thương RSI (Repetitive Strain Injury) và tăng năng suất bằng cách map (gán) các tổ hợp phím phức tạp (ví dụ: `Ctrl + C`, `Ctrl + Shift + T`) thành các phím đơn lẻ (ví dụ: `c`, `t`) khi kích hoạt chế độ "Shortcut".

## 2. Câu chuyện người dùng (User Stories)
- Là người dùng, tôi muốn bật/tắt "Chế độ Shortcut" nhanh chóng bằng một phím nóng toàn cục (ví dụ `Caps Lock` hoặc `F1`) để tôi có thể chuyển đỗi giữa chế độ gõ phím bình thường và chế độ lệnh ngay tức thì.
- Là người dùng, tôi muốn tự định nghĩa các mapping của riêng mình (ví dụ: nhấn `x` -> kích hoạt `Ctrl + X`) để phù hợp với quy trình làm việc của tôi.
- Là người dùng, tôi muốn lưu các bộ hồ sơ (profiles) khác nhau (ví dụ: "Coding", "Photoshop", "Excel") và chuyển đổi giữa chúng.
- Là người dùng, tôi muốn ứng dụng không làm phiền, thu nhỏ xuống Khay hệ thống (System Tray) khi không cần cấu hình.

## 3. Các tính năng Web/Desktop (Yêu cầu chức năng)

### 3.1. Cơ chế Mapping Macro (Macro Mapping Engine)
- **Đầu vào:** Phím đơn (A-Z, 0-9, Các phím chức năng).
- **Đầu ra:** Tổ hợp phím Modifier + Key.
- **Ràng buộc:** Các mapping chỉ được kích hoạt khi "Chế độ Shortcut" đang **BẬT (ON)**. Khi **TẮT (OFF)**, bàn phím hoạt động bình thường.

### 3.2. Quản lý Hồ sơ (Profiles)
- Thêm, Xóa, Sửa, Xem (CRUD) các hồ sơ.
- Lưu trữ dữ liệu xuống local (JSON/XML).
- Khả năng kích hoạt một hồ sơ tại một thời điểm.

### 3.3. Cơ chế Bật/Tắt (Toggle)
- **Global Hotkey:** Một phím nóng toàn hệ thống để chuyển đổi trạng thái mapping (Bật/Tắt).
- **Phản hồi trực quan:** Có dấu hiệu nhận biết tối thiểu khi trạng thái thay đổi (tùy chọn cho Phase 0, nhưng nên có).

### 3.4. Hoạt động nền (System Tray)
- Ứng dụng khởi động vào System Tray.
- Menu ngữ cảnh ở Tray: "Hiện", "Thoát", "Chuyển nhanh Profile".
- Khi Thu nhỏ/Đóng cửa sổ thì ứng dụng xuống Tray, không tắt tiến trình (kill process).

## 4. Yêu cầu Phi chức năng
- **Hiệu năng:** Độ trễ chặn phím thấp (< 10ms).
- **UI/UX:**
  - Giao diện hiện đại sử dụng **Material Design**.
  - Bắt buộc **Dark Mode** 100% (Giao diện tối).
- **Tương thích:** Windows 10/11.

## 5. Ngoài phạm vi (Phase 0)
- Đồng bộ đám mây (Cloud Sync).
- Macro chuột (Mouse Macros).
- Ghi Macro (Press-to-record là tính năng mong muốn nhưng nhập thủ công là ưu tiên hàng đầu).

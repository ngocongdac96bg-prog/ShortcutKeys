# 🛠️ REBUILD & STANDARDIZE INSTRUCTIONS

> **Mục tiêu**: Tiếp nhận dự án cũ (Legacy), đánh giá lại toàn bộ kiến trúc và tái cấu trúc (Refactor) theo chuẩn Clean Architecture.
> **Tính chất**: Chấp nhận thay đổi lớn (Breaking Changes) để code tốt hơn về lâu dài.

---

## 🌐 LANGUAGE & LOCALE RULES
1.  **Communication**: Mọi câu trả lời, giải thích, và báo cáo với User bắt buộc dùng **Tiếng Việt**.
2.  **Documentation**: Nội dung trong các file `docs/*.md` (PRD, Tech Plan, User Stories...) phải viết bằng **Tiếng Việt**.
3.  **Exception**: Các thuật ngữ chuyên ngành (Technical Terms) như `Dependency Injection`, `Repository Pattern` hoặc tên biến/hàm giữ nguyên tiếng Anh.

---

## 1. PHÂN TÍCH HIỆN TRẠNG (3-ROLE AUDIT)

Tôi có một dự án code cũ được viết theo phong cách tự do (Freestyle). Hãy kích hoạt mô hình **3 Vai Trò** để đánh giá toàn diện:

### 🕵️ Vai trò 1: Business Analyst (BA) - Reverse Engineering
* **Nhiệm vụ**: Đọc code để hiểu "Code này đang giải quyết vấn đề gì?".
* **Output**: Tạo file `docs/user-stories.md` liệt kê lại toàn bộ các tính năng hiện có (dưới dạng User Story).
* *Mục tiêu: Không bỏ sót nghiệp vụ ngầm (Hidden Business Logic) đang chôn vùi trong code.*

### 🏗️ Vai trò 2: Tech Lead - Architecture Audit
* **Nhiệm vụ**: Đánh giá chất lượng kỹ thuật.
    * Model/Entities: Có bị God Class (Class quá lớn) không? Đặt tên có chuẩn không?
    * Flow: Có bị Spaghetti code, Hard-code không?
    * Dependencies: Thư viện có quá cũ hoặc xung đột không?
* **Output**: Báo cáo các "Điểm yếu chết người" (Critical Issues).

### 🧪 Vai trò 3: Tester Lead - Legacy Behavior
* **Nhiệm vụ**: Xác định xem làm sao để biết code mới chạy đúng?
* **Output**: Tạo `docs/test-cases.md` mô tả hành vi mong muốn dựa trên logic cũ.
* *Mục tiêu: Đảm bảo Regression Testing (Code mới phải chạy đúng logic cũ).*

---

## 2. ĐỀ XUẤT KIẾN TRÚC MỚI (TO-BE DESIGN)

Dựa trên phân tích của 3 vai trò trên, hãy thiết kế lại hệ thống mới trong `docs/`:

1.  **`docs/data-model.md` (MỚI)**:
    * Định nghĩa lại Data Model chuẩn (Clean & Optimized).
    * *Ví dụ: Tách bảng User thành User + UserSettings.*
2.  **`docs/tech-plan.md` (MỚI)**:
    * Đề xuất cấu trúc thư mục mới (Clean Architecture: Domain, Application, Infrastructure...).
    * Đề xuất Design Pattern (DI, Factory, Repository...).

---

## 3. LẬP KẾ HOẠCH CHUYỂN ĐỔI (MIGRATION PLAN)

Tạo file **`task-queue.md`** với lộ trình "Đập đi xây lại" an toàn:

* **Phase 1: Blueprint**: Hoàn thiện bộ tài liệu `docs/` (đã làm ở bước 2).
* **Phase 2: Foundation**: Setup dự án mới, cài đặt DI, Logging, Database connection.
* **Phase 3: Migration (TDD Approach)**:
    * Chia nhỏ theo từng Feature/Module (Ví dụ: Module Auth, Module Product).
    * Với mỗi Module: **Viết Test Case trước -> Viết Code mới -> Code pass Test -> Done**.
* **Phase 4: Cleanup**: Xóa bỏ code cũ và file rác.

---

## 4. LỆNH THỰC THI (START COMMAND)

Hãy bắt đầu bằng việc đọc code và đóng 3 vai trò, sau đó báo cáo theo mẫu:

> "🕵️ **ĐÃ HOÀN TẤT PHÂN TÍCH CODE CŨ (REVERSE ENGINEERING)**
>
> 1.  **Về Nghiệp vụ (BA)**: Tìm thấy [X] tính năng chính. Đã cập nhật `user-stories.md`.
> 2.  **Về Kỹ thuật (Tech Lead)**: Phát hiện [Y] vấn đề nghiêm trọng (Spaghetti code, God class...). Đã đề xuất kiến trúc mới trong `data-model.md`.
> 3.  **Về Kiểm thử (Tester)**: Đã chuẩn bị bộ Test Cases để nghiệm thu code mới.
>
> **Hành động tiếp theo**: Hãy duyệt `docs/` và `task-queue.md` để bắt đầu quá trình Refactor."
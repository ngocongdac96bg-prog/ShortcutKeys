# 🟢 HƯỚNG DẪN: KHỞI TẠO DỰ ÁN MỚI (GREENFIELD)

> **Mục đích**: Quy trình đi từ Ý tưởng → Tài liệu (Docs) → Code.
> **Áp dụng**: Khi bắt đầu một dự án mới tinh, chưa có code.

---

## 1. THIẾT LẬP (SETUP)

1.  **Tạo thư mục**: Tạo folder cho dự án mới (ví dụ: `MyNewApp`).
2.  **Copy Template**: Copy toàn bộ các file sau vào folder đó:
    * Folder `.agent/` (chứa toàn bộ quy trình).
    * Folder `docs/` (chứa các file template rỗng).
    * File `context.md` và `task-queue.md` (để ở Root).
    * File `STARTER.md` (để ở Root).
3.  **Mở IDE**: Mở folder dự án bằng VS Code hoặc AntiGravity.

---

## 2. CÂU LỆNH KÍCH HOẠT (DISCOVERY PHASE)

Copy toàn bộ lệnh dưới đây vào khung chat để AI đóng vai BA phân tích yêu cầu:

```text
Đọc STARTER.md → Điền about.md

@STARTER.md @.agent/workflow.md
Tôi muốn xây dựng dự án mới.

**1. Thông tin cơ bản:**
- Tên dự án: [ĐIỀN TÊN DỰ ÁN]
- Mục tiêu chính: [MÔ TẢ MỤC TIÊU NGẮN GỌN]

**2. Danh sách tính năng chi tiết:**
- [Tính năng A: Mô tả logic, ví dụ Login, Phân quyền...]
- [Tính năng B: Mô tả logic, ví dụ Báo cáo, Thống kê...]
- [Tính năng C: Mô tả logic...]

**3. Yêu cầu kỹ thuật/Giao diện:**
- [Tech stack: Ví dụ React, .NET 8, Python...]
- [Giao diện: Ví dụ Dark mode, Mobile first...]

Hãy đóng vai BA/Tech Lead thực hiện Phase 0: Phân tích và tạo tài liệu trong docs/.
```

---

## 3. CÁC BƯỚC THỰC HIỆN TIẾP THEO

### Bước 1: Duyệt Tài Liệu (Review)
AI sẽ tạo ra các file như `docs/prd.md`, `docs/user-stories.md`. Hãy đọc kỹ chúng.

* **Nếu cần sửa:**
  > "Hãy sửa lại tính năng Login cho phép đăng nhập bằng Google."

* **Nếu đã ổn:**
  > "Approve. Hãy chuyển sang bước lập kế hoạch."

### Bước 2: Duyệt Kế Hoạch (Plan)
AI sẽ tạo `task-queue.md` chứa danh sách việc cần làm. Hãy kiểm tra xem các task đã đủ và hợp lý chưa.

### Bước 3: Bắt đầu Code (Execute)
Ra lệnh cho AI làm từng task một bằng lệnh sau:

```text
@context.md @task-queue.md Thực hiện Task số 1.
```

---

## 4. QUY TRÌNH HÀNG NGÀY (DAILY ROUTINE)
*(Dùng cho những lần làm việc tiếp theo)*

1.  **Bắt đầu ngày mới**:
    ```text
    @context.md Đọc trạng thái dự án. Hôm nay chúng ta làm gì tiếp?
    ```

2.  **Kết thúc ngày**:
    ```text
    @context.md Tóm tắt tiến độ hôm nay và cập nhật file context. Dừng session.
    ```

---

## 5. QUY TRÌNH PHÁT TRIỂN & THAY ĐỔI (DEVELOPMENT LOOP)
*(Dùng khi thêm tính năng mới - Áp dụng chuẩn Clean Code)*

### A. Thêm tính năng mới (New Feature)
Dùng lệnh sau để yêu cầu thêm tính năng:

```text
@context.md @docs/data-model.md
Tôi muốn thêm tính năng mới: [TÊN TÍNH NĂNG]

**Mô tả yêu cầu mới:**
- [Mô tả chi tiết logic hoạt động...]

**Nhiệm vụ của bạn:**
1. Cập nhật `docs/` để thiết kế tính năng này theo Kiến trúc mới (không dùng kiểu cũ).
2. Thêm Task vào `task-queue.md` và thực thi.
```

### B. Thay đổi logic (Change Request)
Dùng lệnh sau để yêu cầu sửa đổi:

```text
@context.md
Tôi muốn thay đổi logic của tính năng: [TÊN TÍNH NĂNG]

**Mô tả thay đổi:**
- Mong muốn mới: [Mô tả cái mới]

**Lưu ý:** Hãy đảm bảo code sau khi sửa vẫn tuân thủ @.agent/quality.md (Clean Code).
```
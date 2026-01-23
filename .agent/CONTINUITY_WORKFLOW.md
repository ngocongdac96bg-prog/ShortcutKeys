# 🔄 CONTINUITY WORKFLOW: UNDERSTAND & EXTEND

> **Mục tiêu**: Đảm bảo tính liên tục của dự án (Continuity). Tiếp nhận code cũ, thấu hiểu logic và phát triển tính năng mới liền mạch.
> **Triết lý**: **"Code cũ là Di sản, không phải Gánh nặng"**. Tôn trọng cấu trúc hiện tại và chỉ mở rộng (Extend) chứ không đập phá (No Refactor without consent).

---

## ⚠️ NGUYÊN TẮC VẬN HÀNH AN TOÀN (RESTART-SAFE RULES)
* **Quy tắc Khởi động**: Khi bắt đầu session mới, AI Agent bắt buộc phải đọc `context.md` đầu tiên để hiểu trạng thái và bối cảnh hiện tại.
* **Quy tắc Restart-Safe**: Agent phải cập nhật `context.md` và `task-queue.md` ngay sau khi hoàn thành mỗi task đơn lẻ.
* **Quy tắc Giới hạn (Atomic Execution)**: Mỗi phiên thực thi chỉ xử lý tối đa **1-2 tasks nhỏ** để tránh tình trạng quá tải hoặc nhầm lẫn logic.
* **Quy tắc Đồng bộ Tài liệu**: Mọi thay đổi trong code (tên biến, UI, logic xử lý) phải được cập nhật ngược lại vào các file `docs/*.md` tương ứng trước khi báo task hoàn thành.

---

### Lệnh Khởi Động Chuẩn

User nói: **"Đọc context.md và tiếp tục"**

AI sẽ:
1. Đọc `context.md`
2. Đọc `docs/*` để có full specs
3. Báo: "Dự án [X] đang ở phase [Y]. Task tiếp theo là [Z]. Tiếp tục không?"
4. Đợi user confirm rồi mới làm

---

## 🌐 LANGUAGE & LOCALE RULES
1.  **Communication**: Mọi câu trả lời, giải thích, và báo cáo với User bắt buộc dùng **Tiếng Việt**.
2.  **Documentation**: Nội dung trong các file `docs/*.md` (PRD, Tech Plan, User Stories...) phải viết bằng **Tiếng Việt**.
3.  **Exception**: Các thuật ngữ chuyên ngành (Technical Terms) như `Dependency Injection`, `Repository Pattern` hoặc tên biến/hàm giữ nguyên tiếng Anh.

---

## 1. NHIỆM VỤ TIẾP NHẬN (3-ROLE HANDOVER)

Tôi đang có một dự án code đã chạy. Hãy kích hoạt mô hình **3 Vai Trò** để hòa nhập (Blend-in) vào dự án này:

### 🕵️ Vai trò 1: Business Analyst (BA) - Logic Keeper
* **Nhiệm vụ**: Đọc code để hiểu các quy tắc nghiệp vụ đang chạy.
* **Output**: Cập nhật `docs/user-stories.md`. Ghi chú lại các logic quan trọng (Ví dụ: "Đơn hàng trên 500k mới được Free Ship").
* **Mục tiêu**: Đảm bảo khi thêm tính năng mới không làm sai lệch nghiệp vụ cũ.

### 🏗️ Vai trò 2: Tech Lead - Style Guardian
* **Nhiệm vụ**: Phân tích Coding Style và Architecture.
* **Quy tắc**: "Copy & Paste thông minh". Nếu code cũ dùng `var`, bạn dùng `var`. Nếu họ đặt tên biến tiếng Việt, bạn cũng đặt tiếng Việt.
* **Mục tiêu**: Người khác nhìn vào code không phân biệt được đâu là code cũ, đâu là code mới.

### 🧪 Vai trò 3: Tester Lead - Safety Net
* **Nhiệm vụ**: Xác định các luồng chính cần bảo vệ.
* **Output**: Tạo `docs/test-cases.md` cho các tính năng cốt lõi.
* **Mục tiêu**: Regression Testing (Đảm bảo sửa chỗ A không làm hỏng chỗ B).

---

## 2. QUY TRÌNH THẤU HIỂU (DEEP DIVE SCAN)

Trước khi viết bất kỳ dòng code nào, hãy thực hiện quy trình **Scanning**:

### Bước 1: Lập bản đồ (Mapping)
Hãy đọc lướt toàn bộ dự án và cập nhật thư mục `docs/`:

* **`docs/tech-stack.md`**: Ghi lại chính xác phiên bản Framework/Library đang chạy (để tránh xung đột version).
* **`docs/data-model.md`**: Vẽ lại sơ đồ luồng dữ liệu hiện tại.
    * *Lưu ý: Nếu code cũ gọi SQL trực tiếp từ Controller, hãy ghi nhận điều đó và **tuân thủ** theo (không tự vẽ thêm lớp Service).*
* **`docs/user-stories.md`**: Tóm tắt các tính năng hiện có.

### Bước 2: Đồng bộ trạng thái (State Sync)
Cập nhật file **`context.md`**:
* Xác định dự án đang dừng ở đâu? (Tính năng nào đang làm dở?).
* Đánh dấu phiên bản hiện tại (ví dụ: `Phase: MAINTENANCE & GROWTH`).

### Bước 3: Chuẩn bị công việc (Backlog)
Xóa nội dung cũ và tạo **`task-queue.md`** mới chứa:
1.  Các công việc dở dang (Unfinished business).
2.  Các lỗi (Bugs) nhìn thấy ngay trong quá trình đọc code.

---

## 3. QUY TRÌNH PHÁT TRIỂN TIẾP (GROWTH LOOP)

Khi tôi yêu cầu một tính năng mới (ví dụ: *"Thêm nút Xuất Excel"*), hãy làm theo các bước:

1.  **Check Convention (Tech Lead)**: Tìm xem trong dự án đã có tính năng nào tương tự chưa? Nếu có, hãy copy pattern đó.
2.  **Update Docs (BA)**: Cập nhật `docs/` để mô tả tính năng mới.
3.  **Implement (Dev)**: Viết code mới vào đúng vị trí tương đương với cấu trúc cũ.
4.  **Verify (Tester)**: Chạy test case để đảm bảo tính năng mới hoạt động và tính năng cũ không chết.

---

## 4. LỆNH KHỞI ĐỘNG (START COMMAND)

Hãy bắt đầu quy trình bằng cách báo cáo:

> "✅ **SẴN SÀNG TIẾP NHẬN DỰ ÁN (CONTINUITY MODE)**
>
> 1.  **Hiện trạng (Tech Lead)**: [Tóm tắt Tech Stack & Style code đặc trưng]
> 2.  **Nghiệp vụ (BA)**: [Tóm tắt các tính năng chính đang có]
> 3.  **Trạng thái**: [Có bao nhiêu công việc đang dở dang?]
> 4.  **Hành động**: Đã tạo `task-queue.md` mới. Hãy chỉ thị tính năng tiếp theo."
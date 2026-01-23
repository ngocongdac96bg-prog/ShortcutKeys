# 🟡 HƯỚNG DẪN: TIẾP NHẬN & PHÁT TRIỂN TIẾP (CONTINUITY)

> **Mục đích**: Thêm tính năng mới vào dự án cũ mà KHÔNG phá vỡ cấu trúc hiện tại.
> **Áp dụng**: Khi dự án đang chạy ổn định, cần bảo trì hoặc mở rộng nhẹ nhàng.

---

## 1. THIẾT LẬP (SETUP)

1.  **Mở dự án**: Mở thư mục dự án cũ trong IDE (VS Code / AntiGravity).
2.  **Copy Template**: Copy các file/folder hệ thống vào Root dự án:
    * Folder `.agent/` (chứa quy trình Continuity).
    * File `context.md` (để ghi nhớ trạng thái).
    * File `quality.md` (để tham chiếu tiêu chuẩn).
3.  **Reset Queue**: Tạo file `task-queue.md` trắng (Xóa toàn bộ nội dung cũ nếu có).

---

## 2. CÂU LỆNH KÍCH HOẠT (SCANNING PHASE)

Copy toàn bộ lệnh dưới đây vào khung chat để AI học code cũ và cam kết giữ nguyên phong cách:

```text
@.agent/CONTINUITY_WORKFLOW.md @.agent/workflow.md
Hãy thực hiện quy trình Tiếp nhận dự án (Handover).

1. Quét toàn bộ code hiện tại để hiểu kiến trúc và coding style.
2. Cập nhật `docs/` để mô tả đúng hiện trạng (Tech stack, Folder structure).
3. Đồng bộ trạng thái vào `context.md`.
4. Tạo `task-queue.md` mới nếu phát hiện công việc đang dở dang hoặc TODO cần làm.
```

---

## 3. CÁC BƯỚC THỰC HIỆN TIẾP THEO

### Bước 1: Duyệt Kết Quả (Review)
AI sẽ báo cáo lại về kiến trúc nó vừa học được. Hãy kiểm tra xem nó hiểu đúng chưa.

* **Nếu AI hiểu sai:**
  > "Kiến trúc này dùng Repository Pattern chứ không gọi SQL trực tiếp. Hãy sửa lại nhận định."

* **Nếu đã ổn:**
  > "Đã hiểu đúng. Sẵn sàng phát triển tính năng mới."

### Bước 2: Thêm Tính Năng (Feature Request)
Khi cần code tính năng mới, hãy dùng lệnh sau để đảm bảo AI tuân thủ style cũ:

```text
@context.md Tôi muốn thêm tính năng: [TÊN TÍNH NĂNG]

**Yêu cầu chi tiết:**
- [Mô tả logic 1...]
- [Mô tả logic 2...]

**Lưu ý:** Hãy tuân thủ cấu trúc code cũ, không refactor nếu không cần thiết.
```

### Bước 3: Code & Fix (Execute)
Ra lệnh cho AI thực hiện code theo kế hoạch vừa tạo:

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
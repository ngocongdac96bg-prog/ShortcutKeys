# 🔴 HƯỚNG DẪN: TIẾP NHẬN & XÂY DỰNG LẠI (REBUILD)

> **Mục đích**: Chuyển đổi code cũ lộn xộn sang kiến trúc mới (Clean Architecture).
> **Áp dụng**: Khi dự án cũ quá nát, nhiều lỗi, khó bảo trì và bạn muốn refactor toàn diện.

---

## 1. THIẾT LẬP (SETUP)

1.  **Mở dự án**: Mở thư mục dự án cũ trong IDE (VS Code / AntiGravity).
2.  **Copy Template**: Copy các file/folder hệ thống vào Root dự án:
    * Folder `.agent/` (chứa quy trình Master & Rebuild).
    * File `context.md` (để ghi nhớ trạng thái).
3.  **Reset Queue**: Tạo file `task-queue.md` trắng hoàn toàn (Xóa nội dung cũ).

---

## 2. CÂU LỆNH KÍCH HOẠT (AUDIT & PLAN PHASE)

Copy toàn bộ lệnh dưới đây vào khung chat để AI "bắt bệnh" dự án và lên đồ án quy hoạch lại:

```text
@.agent/MASTER_WORKFLOW.md @.agent/REBUILD_LEGACY.md
Hãy phân tích code cũ và thực hiện nhiệm vụ:

1. Audit: Chỉ ra các điểm yếu, code rác, anti-patterns hiện có.
2. Design: Đề xuất Kiến trúc mới chuẩn chỉnh (trong `docs/data-model.md`).
3. Plan: Lập lộ trình "Đập đi xây lại" chi tiết (trong `task-queue.md`).
```

---

## 3. CÁC BƯỚC THỰC HIỆN TIẾP THEO

### Bước 1: Duyệt Kiến Trúc Mới (Review)
AI sẽ đề xuất kiến trúc mới trong `docs/data-model.md`. Hãy đọc kỹ để đảm bảo nó đúng ý bạn.

* **Nếu cần chỉnh sửa:**
  > "Tôi muốn tách bảng User và UserProfile ra riêng. Hãy cập nhật lại docs."

* **Nếu đã ổn:**
  > "Approve kiến trúc mới. Hãy kiểm tra lộ trình chuyển đổi."

### Bước 2: Duyệt Lộ Trình (Plan)
Kiểm tra file `task-queue.md`. Lộ trình nên đi theo thứ tự: **Móng** (Models/Database) -> **Khung** (Services) -> **Mái** (UI/API).

### Bước 3: Thực Thi Chuyển Đổi (Execute)
Ra lệnh cho AI code lại từng phần theo chuẩn mới. Lưu ý lệnh này yêu cầu áp dụng chuẩn chất lượng cao (`quality.md`):

```text
@context.md @task-queue.md 
Thực hiện Task chuyển đổi số [X].

**Yêu cầu:** Viết lại code theo chuẩn chất lượng mới được quy định trong @.agent/quality.md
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
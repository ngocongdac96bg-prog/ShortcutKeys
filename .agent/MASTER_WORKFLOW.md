# 🗺️ MASTER WORKFLOW: FROM LEGACY TO GROWTH

> **Mục tiêu**: Quy trình chuẩn hóa để chuyển đổi Code cũ (Legacy) sang kiến trúc sạch (Clean Arch) thông qua mô hình 3 Vai Trò (BA + Tech Lead + Tester).

---

## ⚠️ NGUYÊN TẮC VẬN HÀNH AN TOÀN (RESTART-SAFE RULES)
* **Quy tắc Khởi động**: Khi bắt đầu session mới, AI Agent bắt buộc phải đọc `context.md` đầu tiên để hiểu trạng thái và bối cảnh hiện tại.
* **Quy tắc Restart-Safe**: Agent phải cập nhật `context.md` và `task-queue.md` ngay sau khi hoàn thành mỗi task đơn lẻ.
* **Quy tắc Giới hạn (Atomic Execution)**: Mỗi phiên thực thi chỉ xử lý tối đa **1-2 tasks nhỏ** để tránh tình trạng quá tải hoặc nhầm lẫn logic.
* **Quy tắc Đồng bộ Tài liệu**: Mọi thay đổi trong code (tên biến, UI, logic xử lý) phải được cập nhật ngược lại vào các file `docs/*.md` tương ứng trước khi báo task hoàn thành.

---

## 🌐 LANGUAGE & LOCALE RULES
1.  **Communication**: Mọi câu trả lời, giải thích, và báo cáo với User bắt buộc dùng **Tiếng Việt**.
2.  **Documentation**: Nội dung trong các file `docs/*.md` (PRD, Tech Plan, User Stories...) phải viết bằng **Tiếng Việt**.
3.  **Exception**: Các thuật ngữ chuyên ngành (Technical Terms) như `Dependency Injection`, `Repository Pattern` hoặc tên biến/hàm giữ nguyên tiếng Anh.

---

### Lệnh Khởi Động Chuẩn

User nói: **"Đọc context.md và tiếp tục"**

AI sẽ:
1. Đọc `context.md`
2. Đọc `docs/*` để có full specs
3. Báo: "Dự án [X] đang ở phase [Y]. Task tiếp theo là [Z]. Tiếp tục không?"
4. Đợi user confirm rồi mới làm

---

## 🔁 GIAI ĐOẠN 1: REBUILD & REFACTOR (Dọn dẹp & Tái cấu trúc)
*(Chỉ thực hiện khi tiếp nhận dự án cũ hoặc code đang quá lộn xộn)*

### Bước 1: Thiết lập môi trường
1. Đảm bảo cấu trúc thư mục đã chuẩn:
   - Các file quy trình (`workflow.md`, `REBUILD_LEGACY.md`...) nằm trong folder **`.agent/`**.
   - Các file trạng thái (`context.md`, `task-queue.md`) nằm ở **thư mục gốc (Root)**.
2. **XÓA BỎ** toàn bộ nội dung trong `task-queue.md` (nếu có) để bắt đầu sạch.

### Bước 2: Kích hoạt chế độ "Đội Ngũ Chuyên Gia" (3-Role Mode)
Gửi lệnh sau cho Agent để kích hoạt 3 vai trò cùng phân tích dự án:

> **Prompt:**
> "@.agent/REBUILD_LEGACY.md @.agent/workflow.md
> Hãy đóng 3 vai trò để thực hiện phân tích Code cũ (Reverse Engineering):
>
> 1. **Vai trò BA**: Đọc code để hiểu nghiệp vụ. Tạo/Cập nhật `docs/user-stories.md` và `docs/features.md` (Mô tả code cũ đang làm gì).
> 2. **Vai trò Tech Lead**: Audit code cũ tìm điểm yếu (Anti-patterns). Đề xuất kiến trúc mới trong `docs/data-model.md` và `docs/project-plan.md`.
> 3. **Vai trò Tester Lead**: Từ logic cũ, viết ra `docs/test-cases.md` để đảm bảo khi viết lại code mới sẽ không làm sai logic cũ.
>
> Sau khi tạo đủ Docs, hãy tạo `task-queue.md` với lộ trình Refactor chi tiết."

### Bước 3: Duyệt kế hoạch (Review & Approval)
Bạn cần kiểm tra kỹ các tài liệu đầu ra:
- [ ] **Nghiệp vụ (BA)**: `docs/user-stories.md` đã liệt kê đủ các tính năng hiện có của code cũ chưa?
- [ ] **Kiểm thử (Tester)**: `docs/test-cases.md` có đủ trường hợp kiểm tra không?
- [ ] **Kỹ thuật (Tech Lead)**: `docs/data-model.md` mới có tối ưu hơn cái cũ không?
- [ ] **Lộ trình**: `task-queue.md` có chia nhỏ từng bước không?

### Bước 4: Thực thi Tái cấu trúc (TDD Execution)
Lần lượt ra lệnh cho Agent thực hiện từng task. **Bắt buộc code mới phải Pass Test Cases.**

> **Prompt:**
> "@context.md @task-queue.md Thực hiện **Task [MÃ_TASK]**.
> Yêu cầu:
> 1. Viết code theo chuẩn Clean Code trong `.agent/quality.md`.
> 2. Đảm bảo code mới vượt qua được `docs/test-cases.md` tương ứng.
> 3. Tuyệt đối không copy-paste logic sai từ code cũ."

---

## 🏁 ĐIỂM CHUYỂN GIAO (MILESTONE: CLEAN BASELINE)

Khi toàn bộ `task-queue.md` của Giai đoạn 1 đã **[x] Done**:
1. Code của bạn lúc này đã sạch và có Test Case bảo vệ.
2. Bạn có thể bỏ qua file `.agent/REBUILD_LEGACY.md`.
3. Reset `task-queue.md` trắng.
4. Cập nhật `context.md`: Chuyển Phase sang **EXECUTING/GROWTH**.

---

## 🚀 GIAI ĐOẠN 2: NEW FEATURES (Phát triển tính năng mới)
*(Quy trình lặp lại hàng ngày trên nền tảng code đã sạch)*

### Bước 1: Khởi tạo phiên làm việc
Luôn bắt đầu bằng việc đồng bộ trạng thái:

> **Prompt:**
> "@context.md Kiểm tra trạng thái dự án. Hôm nay chúng ta sẽ làm tính năng mới."

### Bước 2: Yêu cầu tính năng (Requirements)
Khi muốn thêm chức năng mới, tiếp tục dùng mô hình 3 vai trò:

> **Prompt:**
> "Tôi muốn thêm tính năng **[TÊN_TÍNH_NĂNG]**.
> Hãy kích hoạt Phase 1 (Planning) với 3 vai trò:
> 1. **BA**: Cập nhật `docs/user-stories.md` và `docs/prd.md`.
> 2. **Tech Lead**: Cập nhật `docs/data-model.md` và `docs/api-specs.md`.
> 3. **Tester**: Thêm Test Case mới vào `docs/test-cases.md`.
> Cuối cùng: Thêm task vào `task-queue.md`."

### Bước 3: Code & Verify (Thực thi)
Chỉ code khi Docs và Test Cases đã rõ ràng.

> **Prompt:**
> "@context.md @task-queue.md Thực hiện **Task [MÃ_TASK]**.
> Hãy tuân thủ: Đọc Docs -> Viết Code -> Chạy Test Case -> Done."

### Bước 4: Đóng gói (Commit & Close)
Sau khi tính năng chạy ổn định:

> **Prompt:**
> "Tính năng đã hoạt động tốt và pass hết test cases.
> 1. Đánh dấu Task là Done.
> 2. Cập nhật `context.md`.
> 3. Kiểm tra xem có cần Refactor gì thêm không?"

---

## ⚡ CHEAT SHEET: CÁC CÂU LỆNH MẪU

| Tình huống | Câu lệnh mẫu (Prompts) |
| :--- | :--- |
| **Bắt đầu Rebuild** | `@.agent/REBUILD_LEGACY.md` Đóng vai BA, Tech Lead, Tester để phân tích code cũ và lập kế hoạch xây lại. |
| **Code Refactor** | `@task-queue.md` Làm Task số **[X]**. Viết code mới chuẩn Clean Arch và phải pass Test Case cũ. |
| **Thêm tính năng** | `@context.md` Thêm tính năng **[ABC]**. Hãy cập nhật Docs và Test Cases trước khi code. |
| **Fix lỗi** | `@docs/test-cases.md` Code đang lỗi `[ABC]`. Hãy viết test case tái hiện lỗi này, sau đó sửa code để pass test. |
| **Kết thúc ngày** | `@context.md` Tóm tắt tiến độ và cập nhật file context. |

---

## ⚠️ NGUYÊN TẮC VÀNG (3 ROLES PRINCIPLE)

1. **BA đi trước:** Không bao giờ code nếu chưa rõ User Story (nghiệp vụ).
2. **Tester đi kèm:** Không bao giờ code nếu chưa có Test Case (tiêu chuẩn nghiệm thu).
3. **Tech Lead chốt hạ:** Không merge code nếu kiến trúc không sạch (Clean Code).
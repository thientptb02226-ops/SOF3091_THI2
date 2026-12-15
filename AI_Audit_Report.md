# BÁO CÁO THẨM ĐỊNH AI (Câu 5) — ĐỀ 10: Kiểm thử Tài khoản Chậm (`performance_glitch_user`) & Tối ưu Chờ Tường minh

- **Nhóm:** Nhóm Đề 10 (Trần Phúc Thiên, Trần Phạm Hoàng Minh, Cho Hoàng Hiếu Trung, Nguyễn Châu Văn Phát)
- **Thành viên phụ trách chính (M4):** Nguyễn Châu Văn Phát (AI Audit, Git PR, CI/CD & Docs)
- **Nguyên tắc:** *AI soạn, người duyệt — mọi locator và assertion đều phải đối chiếu trên trang thật `https://www.saucedemo.com/`.*

---

## 1. Prompt đã sử dụng để sinh bộ Test Case

```text
Hãy đóng vai QA Automation Engineer (.NET 8 + NUnit + Selenium WebDriver 4).
Thiết kế bộ test case kiểm thử hiệu năng và cơ chế chờ tường minh (WebDriverWait) cho hệ thống https://www.saucedemo.com/ với hai tài khoản standard_user và performance_glitch_user.
Yêu cầu bao gồm các luồng: Đăng nhập, Sắp xếp sản phẩm (Sort), Thêm vào giỏ hàng (Add to Cart), và Thanh toán (Checkout), kèm ngưỡng thời gian phản hồi tối đa và không sử dụng Thread.Sleep.
```

## 2. Bảng chọn lọc Test Case (GIỮ / BỎ / SỬA)

| STT | Tên Test Case AI đề xuất | Quyết định (GIỮ / BỎ / SỬA) | Lý do thẩm định |
|-----|---------------------------|-----------------------------|----------------|
| 1   | Đăng nhập `performance_glitch_user` và chờ tiêu đề `Products` bằng `WebDriverWait` | **GIỮ** | Đúng trọng tâm đề tài, kiểm chứng trang tải chậm không cần `Thread.Sleep`. |
| 2   | So sánh thời gian checkout giữa `standard_user` và `performance_glitch_user` bằng `Stopwatch` | **GIỮ** | Đo đạc định lượng trực tiếp sự khác biệt hiệu năng giữa 2 tài khoản. |
| 3   | Đăng nhập với `slow_user` và chờ 10 giây bằng `Thread.Sleep(10000)` | **SỬA** | AI bịa tên tài khoản (`slow_user` không tồn tại trên SauceDemo, đúng là `performance_glitch_user`) và vi phạm quy định cấm `Thread.Sleep`. Đã sửa thành `performance_glitch_user` + `WebDriverWait`. |
| 4   | Kiểm tra tốc độ tải trang bằng cách assert thời gian phản hồi `< 1 giây` cho `performance_glitch_user` | **SỬA** | Thực tế trên `saucedemo.com`, `performance_glitch_user` có độ trễ cố ý khoảng 5 giây ở bước login/sort. Ngưỡng `< 1s` sẽ luôn gây FAIL giả (flaky). Đã điều chỉnh ngưỡng hợp lý (`15s`–`25s` tùy luồng) trong `TestData/performance_users.json`. |
| 5   | Kiểm thử thanh toán bằng cổng VNPay / Momo sau khi bấm Finish | **BỎ** | AI bịa tính năng không tồn tại trên `saucedemo.com` (trang demo kết thúc ngay ở màn hình `Thank you for your order!`). |
| 6   | Kiểm thử tải trang khi mất mạng hoàn toàn bằng cách tắt Wi-Fi máy thật | **BỎ** | Không phù hợp cho bộ test tự động CI/CD Headless và dễ làm treo pipeline. |

## 3. Biên bản Bắt lỗi AI (Đối chiếu `Tests/AI_Generated_Draft.cs`)

| STT | Loại lỗi | Đoạn code AI viết sai | Giải thích vì sao sai & Cách phát hiện trên trang thật | Cách nhóm đã sửa |
|-----|----------|-----------------------|--------------------------------------------------------|------------------|
| 1   | **Dữ liệu bịa (Hallucination)** | `driver.FindElement(By.Id("user-name")).SendKeys("slow_user");` | Trên `https://www.saucedemo.com/`, danh sách Accepted usernames không có `slow_user`; khi nhập thật sẽ báo lỗi *"Username and password do not match"*. Tài khoản đúng là `performance_glitch_user`. | Đổi sang `performance_glitch_user` và đọc cấu hình qua `BaseTest` / `TestData/performance_users.json`. |
| 2   | **Lạm dụng `Thread.Sleep`** | `Thread.Sleep(10000);` | Chờ cứng 10 giây làm chậm bộ test một cách lãng phí và vẫn có thể fail nếu mạng chậm hơn 10 giây; vi phạm trực tiếp yêu cầu đề bài. | Xóa hoàn toàn `Thread.Sleep`, thay bằng `WebDriverWait` (`WaitUrlContains` + `WaitVisible`) trong `BasePage` và `InventoryPage`. |
| 3   | **Trộn `ImplicitWait` cục bộ & Vi phạm POM** | `driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(15);` và gọi trực tiếp `By.Id(...)` trong file Test | Tài liệu Selenium cảnh báo không trộn `ImplicitWait` với `WebDriverWait` vì gây thời gian chờ khó đoán. Ngoài ra, file Test gọi trực tiếp `By.Id` vi phạm kiến trúc POM và thiếu `[Test]` / `BaseTest`. | Kế thừa `BaseTest`, bỏ `ImplicitWait`, chuyển toàn bộ locator `private` (`data-test`) vào `LoginPage` và `InventoryPage`, đọc `TimeoutSeconds` từ `appsettings.json`. |

## 4. Checklist thẩm định 6 điểm cho Code AI sinh ra
- [x] 1. Không còn `Thread.Sleep` trong toàn bộ dự án.
- [x] 2. Mọi locator đều đã kiểm chứng tồn tại trên DevTools của `saucedemo.com` (ưu tiên `data-test` / `id`).
- [x] 3. Đúng chuẩn Page Object Model (locator để `private` trong Page, Test không gọi trực tiếp `By.*`).
- [x] 4. Assertion kiểm tra đúng nghiệp vụ thực tế (không assert lỏng lẻo hoặc bịa nội dung).
- [x] 5. Không hardcode URL/credentials/dữ liệu test (đã tách ra `appsettings.json` và `TestData/*.json`).
- [x] 6. Chạy xanh ổn định 3 lần liên tiếp ở cả local và Chrome headless CI.

# SauceDemo.Exam.De10 — Đề 10: Performance Glitch & Explicit Wait

![Automated Tests CI](https://github.com/thientptb02226-ops/SOF3091_THI2/actions/workflows/tests.yml/badge.svg)

## 1. Giới thiệu
- **Môn học:** Kiểm thử nâng cao bằng AI (.NET) — FPT Polytechnic
- **Mã đề:** `DE-10`
- **Chủ đề:** Kiểm thử Tài khoản Chậm (`performance_glitch_user`) & Tối ưu Chờ Tường minh (`WebDriverWait`)
- **Hệ thống kiểm thử:** `https://www.saucedemo.com/`
- **Thành viên nhóm (4 người):**
  - **Trần Phúc Thiên** (Thành viên 1 — Architect / POM): Thiết kế `BasePage`, `LoginPage`, `InventoryPage`, `CartPage`, `CheckoutPage` với locator `private` chuẩn `data-test`.
  - **Trần Phạm Hoàng Minh** (Thành viên 2 — Automation & Explicit Wait): Tái cấu trúc `LegacyPerformanceWaitTests.cs`, xóa toàn bộ `Thread.Sleep`, đo thời gian thực thi bằng `Stopwatch`.
  - **Cho Hoàng Hiếu Trung** (Thành viên 3 — Data-Driven, Parallel & Report): Mở rộng `TestData/performance_users.json` (6 kịch bản), cấu hình `[TestCaseSource]`, `[Parallelizable(ParallelScope.Fixtures)]`, logging và chụp ảnh tự động khi test FAIL.
  - **Nguyễn Châu Văn Phát** (Thành viên 4 — AI Audit, Git PR, CI/CD & Docs): Thẩm định `Tests/AI_Generated_Draft.cs`, hoàn thiện `AI_Audit_Report.md`, `.github/workflows/tests.yml` và `README.md`.

## 2. Công nghệ sử dụng
- .NET 8 / C#
- NUnit 4 + NUnit3TestAdapter
- Selenium WebDriver 4 + `WebDriverWait` (không dùng `Thread.Sleep`)
- `Microsoft.Extensions.Configuration` (`appsettings.json`)
- GitHub Actions CI (Chrome Headless + Upload Artifact `.trx`)

## 3. Cấu trúc thư mục
```text
SauceDemo.Exam.De10/
├── .github/workflows/tests.yml      # Pipeline CI chạy Chrome Headless & upload .trx
├── Config/TestSettings.cs           # Đọc cấu hình từ appsettings.json + env HEADLESS
├── Pages/
│   ├── BasePage.cs                  # Chờ tường minh (WaitVisible, WaitClickable, WaitUrlContains...)
│   ├── LoginPage.cs
│   ├── InventoryPage.cs
│   ├── CartPage.cs
│   └── CheckoutPage.cs
├── TestData/performance_users.json  # 6 kịch bản Data-Driven (Login, Sort, AddToCart, Checkout)
├── Tests/
│   ├── BaseTest.cs                  # Setup ChromeDriver, Logging & Screenshot khi FAIL
│   ├── LegacyPerformanceWaitTests.cs
│   ├── DataDrivenPerformanceTests.cs
│   └── AI_Generated_Draft.cs        # Đã thẩm định & sửa lỗi từ bản nháp AI
├── screenshots/                     # Ảnh minh họa kết quả & ảnh lỗi tự động
├── AI_Audit_Report.md               # Báo cáo thẩm định AI & bắt lỗi AI
├── appsettings.json
└── README.md
```

## 4. Cách chạy kiểm thử

Khôi phục gói, build và chạy toàn bộ test (xuất báo cáo `.trx`):
```bash
dotnet restore
dotnet build
dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

Chạy ở chế độ **Headless** giống GitHub Actions CI:

- **Windows PowerShell:**
```powershell
$env:HEADLESS="true"; dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

- **Linux / macOS / Git Bash:**
```bash
HEADLESS=true dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

## 5. Kết quả & Ảnh minh họa
- Toàn bộ 9 test case (6 kịch bản Data-Driven + 2 kịch bản Legacy refactored + 1 kịch bản AI Fixed) chạy **XANH 3 lần liên tiếp** với `WebDriverWait`, không còn bất kỳ `Thread.Sleep` nào trong toàn bộ dự án.
- Báo cáo `.trx` được xuất tại `TestResults/test-results.trx`.
- Ảnh chụp màn hình lỗi (nếu có) tự động lưu tại thư mục `screenshots/`.

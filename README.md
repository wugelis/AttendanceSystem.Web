# 出缺勤管理系統 (Attendance System)

以 **ASP.NET Core 10 MVC (C#)** 打造的企業出缺勤管理系統，提供員工打卡、請假、加班申請與主管線上簽核，並由管理者集中管理使用者帳號與權限。前端採 **Vue 3** 元件掛載於 Razor Pages 頁面中（非 SPA），資料庫使用 **SQL Server LocalDB (MSLocalDB v12)**。

## 系統目標

公司原本的出缺勤流程仰賴人工或紙本作業，效率低且缺乏稽核軌跡。本系統旨在：

- 讓員工可自助完成上下班打卡、請假與加班申請
- 讓主管透過線上簽核流程審核假單與加班單，並可指定代理人於無法簽核時代為處理
- 讓管理者集中管理使用者帳號、角色與權限
- 建立完整的申請、簽核、紀錄稽核軌跡

## 功能說明

系統涵蓋 5 個核心能力（capability）：

| Capability | 說明 |
| --- | --- |
| **使用者管理**（user-management） | 管理者新增／修改／刪除使用者帳號；新帳號建立時自動寄送 Email 通知初始密碼 |
| **出勤打卡**（attendance-tracking） | 員工上/下班打卡、個人與管理者出勤紀錄查詢、遲到／缺卡等異常標記 |
| **請假管理**（leave-management） | 請假申請（年假、補休），假別餘額檢核與扣減、假單撤回、已核准假單銷假 |
| **加班管理**（overtime-management） | 加班申請、加班單撤回、核准後依比例換算補休時數並寫入假別餘額 |
| **簽核流程**（approval-workflow） | 假單／加班單需經直屬主管簽核（核准／駁回）；支援代理人機制，代理人可代為簽核並保留原簽核人與實際簽核人紀錄 |

角色權限分為 **管理者（Admin）** 與 **一般使用者（Employee）** 兩種，管理者專屬功能（如使用者管理）會限制一般使用者存取。

## 設計架構

詳細設計決策請參考 [`openspec/changes/attendance-management-system/design.md`](openspec/changes/attendance-management-system/design.md)，摘要如下：

### 技術棧

- **後端**：ASP.NET Core 10 MVC（C#），同時提供 Razor Pages（頁面渲染）與 `[ApiController]` RESTful API（`/api/v1/**`，JSON）
- **前端**：Vue 3 元件掛載於 Razor Pages 頁面的特定 DOM 節點內，透過 Vite 打包為獨立 JS bundle，輸出至 `wwwroot/js/dist` 由頁面 `<script>` 引入；**不使用 Vue Router**，頁面導覽仍由 ASP.NET Core MVC 路由處理
- **資料庫**：SQL Server LocalDB（MSLocalDB v12），透過 EF Core 存取與 Migration 管理 Schema
- **身分驗證**：ASP.NET Core Identity + Cookie-based Authentication（同站涵蓋 Razor Pages 與 API 請求，非 JWT），API 的非 GET 請求另以 Antiforgery Token（`X-CSRF-TOKEN` Header）驗證
- **Email 通知**：MailKit 搭配 SMTP 寄送新使用者密碼通知信，失敗會記錄於 `EmailNotificationLogs` 並可由管理者手動重寄

### 前後端整合方式

每個功能頁面（打卡、請假申請、簽核清單等）為一個 Razor Page/View，由 MVC 產生初始 HTML；頁面內的互動邏輯（打卡按鈕、表單、簽核清單表格）則由 Vue 3 元件負責，透過 `fetch`/`axios` 呼叫同站 RESTful API 取得與送出資料。

### 資料庫 Schema（節錄）

| 資料表 | 說明 |
| --- | --- |
| `Users`（ASP.NET Identity） | 使用者帳號、角色、直屬主管、啟用狀態 |
| `AttendanceRecords` | 每日打卡紀錄與異常狀態 |
| `LeaveBalances` | 假別餘額（含到期日） |
| `LeaveRequests` | 請假單 |
| `OvertimeRequests` | 加班單（含換算補休時數） |
| `ApprovalSteps` | 簽核紀錄，供假單／加班單共用之簽核流程 |
| `DelegateAssignments` | 代理人設定與生效期間 |
| `EmailNotificationLogs` | Email 寄送紀錄與失敗重試 |

### 專案結構

```
src/AttendanceSystem.Web/
├── Controllers/          MVC 頁面 Controller
│   └── Api/               RESTful API Controller（/api/v1/**）
├── Models/
│   ├── Domain/             EF Core 實體
│   └── Dto/                API 請求/回應 DTO
├── Services/              業務邏輯（打卡、請假、加班、簽核、代理人、Email、密碼產生…）
├── Data/                  DbContext 與種子資料（DbInitializer）
├── Migrations/            EF Core Migration
├── Views/                 Razor Pages 視圖
├── Areas/Identity/        ASP.NET Core Identity 頁面（登入/註冊）
├── Middleware/            API 統一錯誤格式處理
└── ClientApp/             Vue 3 前端原始碼（Vite 建置，輸出至 wwwroot/js/dist）
```

## 環境需求

- .NET 10 SDK
- Node.js（用於建置 `ClientApp` 內的 Vue 前端，Vite 6）
- SQL Server LocalDB（MSLocalDB v12）

## 執行方式

### 1. 建置前端（Vue）

```bash
cd src/AttendanceSystem.Web/ClientApp
npm install
npm run build       # 或 npm run watch 持續監看變更
```

建置產物會輸出至 `src/AttendanceSystem.Web/wwwroot/js/dist`，由 Razor Pages 引用。

### 2. 啟動後端

回到專案根目錄後執行：

```bash
dotnet run --project src/AttendanceSystem.Web/AttendanceSystem.Web.csproj
```

或使用 `dotnet watch` 開發模式（VS Code 已內建對應 task，見 `.vscode/tasks.json` 的 `watch`）：

```bash
dotnet watch run --project src/AttendanceSystem.Web/AttendanceSystem.Web.csproj
```

啟動時會自動：
- 套用 EF Core Migration 至 LocalDB（連線字串見 `appsettings.json` 的 `ConnectionStrings:DefaultConnection`）
- 建立 `Admin` / `Employee` 角色
- 建立種子管理者帳號：`admin@attendance.local` / `Admin@12345`（僅供本機開發測試，正式環境請務必更換）

### 3. SMTP 設定

Email 通知功能需搭配可用的 SMTP 伺服器，設定於 `appsettings.json` 的 `Smtp` 區塊（Host、Port、帳密等）；本機開發若無 SMTP 伺服器，寄送會失敗但不影響使用者建立流程，失敗紀錄可於 `EmailNotificationLogs` 查詢並手動重寄。

## 已知限制

- 目前僅支援單一直屬主管簽核，尚未實作多關簽核（Schema 已預留 `StepOrder` 供未來擴充）
- 尚未支援行動裝置原生 App、GPS／生物辨識打卡
- 尚未實作與外部人資系統（HR ERP）的自動同步介接
- 年假天數計算規則、加班換算補休比例等公司政策細節仍待人資單位確認（詳見 design.md 的 Open Questions）
- 後端單元測試／整合測試、申請單簽核歷程檢視前端畫面等項目仍在進行中，完整進度請見 [`openspec/changes/attendance-management-system/tasks.md`](openspec/changes/attendance-management-system/tasks.md)

## 相關文件

- [Proposal](openspec/changes/attendance-management-system/proposal.md)：需求背景與變更範圍
- [Design](openspec/changes/attendance-management-system/design.md)：架構設計決策
- [Specs](openspec/changes/attendance-management-system/specs)：各 capability 詳細規格
- [Tasks](openspec/changes/attendance-management-system/tasks.md)：實作任務進度

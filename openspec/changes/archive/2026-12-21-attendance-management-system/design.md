## Context

出缺勤管理系統為全新建置的系統，需支援員工打卡、請假/加班申請與主管簽核，並提供管理者使用者管理功能。指定技術棧為：

- 前端：Vue（非 SPA，Vue 元件掛載於 Razor Pages 頁面內，透過 RESTful API 與後端交換資料）
- 後端：ASP.NET Core 10 MVC，C#
- 資料庫：MSLocalDB v12（SQL Server LocalDB）
- 前後端整合方式：Razor Pages 負責頁面渲染與初始資料注入，Vue 元件負責頁面內互動與非同步資料更新，兩者透過同站 RESTful API（`/api/**`）溝通
- 執行直接使用 dotnet run 來啟動，frontend 與 Backend 在 local 本機系統中開發與測試

目前無既有系統或資料，屬於 greenfield 專案，涉及 5 個 capability：`user-management`、`attendance-tracking`、`leave-management`、`overtime-management`、`approval-workflow`。

## Goals / Non-Goals

**Goals:**
- 建立可運作的出缺勤管理系統骨架：使用者管理、打卡、請假、加班、簽核（含代理人）
- Razor Pages + Vue 元件整合的頁面渲染架構，非 SPA、不使用前端路由框架（如 Vue Router）接管整站導覽
- 定義資料庫 Schema 與 RESTful API 合約，支援上述 5 個 capability
- 提供基本的角色權限控管（管理者 / 一般使用者）與 Email 通知機制

**Non-Goals:**
- 不實作行動裝置原生 App、GPS 定位打卡、生物辨識打卡等進階打卡方式
- 不實作多國語系（i18n）與多幣別/多國假別法規差異
- 不實作與外部人資系統（HR ERP）的自動同步介接（僅預留擴充空間）
- 不在本次變更中設計完整的組織架構/部門樹狀管理介面（僅假設每位使用者有一個直屬主管欄位）

## Decisions

### 1. Razor Pages + Vue 元件整合（非 SPA）
- 每個功能頁面（打卡、請假申請、簽核清單等）為一個 Razor Page（`.cshtml`），由 ASP.NET Core MVC 產生初始 HTML 與版面。
- 頁面內互動區塊（如打卡按鈕、假單表單、簽核清單表格）以 Vue 3 元件掛載於頁面中的特定 DOM 節點（`<div id="app-xxx">`），透過 Vite 或 esbuild 打包為獨立的 JS bundle，由 Razor Page 以 `<script>` 引入。
- 不使用 Vue Router；頁面之間的導覽仍由 ASP.NET Core MVC 的路由與 `<a>` 連結處理，Vue 僅負責單一頁面內的狀態與互動。
- 理由：符合使用者要求「不做 SPA 架構」，同時保留 Vue 元件化開發打卡/表單互動邏輯的優勢；相較純 Razor + jQuery，可讀性與可維護性較佳。

### 2. RESTful API 設計
- 後端提供 `/api/v1/**` RESTful API（如 `/api/v1/attendance/clock-in`、`/api/v1/leave-requests`、`/api/v1/approvals/{id}/approve`），由 ASP.NET Core MVC 的 API Controller（`[ApiController]`）實作，回傳 JSON。
- Razor Pages 僅負責初始頁面渲染與少量伺服器端資料注入（如目前登入使用者資訊），其餘動態資料（假單列表、簽核清單、打卡狀態）皆由 Vue 元件透過 `fetch`/`axios` 呼叫 REST API 取得。
- API 與 Razor Pages 共用同一個 ASP.NET Core 10 MVC 專案與同一組驗證機制（Cookie-based Authentication），避免另外導入 Token-based Auth 的複雜度。

### 3. 身分驗證與授權
- 採用 ASP.NET Core Cookie Authentication（非 JWT），因系統為同站的 Razor Pages + API 架構，Cookie 驗證可同時涵蓋頁面與 API 請求，降低前端 Token 管理複雜度。
- 使用 ASP.NET Core Identity 或自訂使用者/角色資料表管理帳號與角色（管理者、一般使用者），角色驗證以 `[Authorize(Roles = "Admin")]` 標註於管理者專屬的 API/頁面。
- 密碼儲存採雜湊（如 ASP.NET Core Identity 預設的 PBKDF2），初始密碼僅在建立當下產生明文並寄送 Email，資料庫不保留明文密碼。

### 4. 資料庫 Schema（MSLocalDB v12）
主要資料表（簡化版，實際型別於實作階段依 EF Core Migration 產出）：
- `Users`（使用者：Id, Name, Email, PasswordHash, Role, ManagerId, IsActive）
- `AttendanceRecords`（出勤紀錄：Id, UserId, WorkDate, ClockInTime, ClockOutTime, Status）
- `LeaveBalances`（假別餘額：Id, UserId, LeaveType, Balance, ExpireDate）
- `LeaveRequests`（請假單：Id, UserId, LeaveType, StartTime, EndTime, Reason, Status）
- `OvertimeRequests`（加班單：Id, UserId, StartTime, EndTime, Reason, Status, ConvertedLeaveHours）
- `ApprovalSteps`（簽核紀錄：Id, RequestType, RequestId, ApproverId, ActualApproverId(代理人), StepOrder, Action, ActionTime, Comment）
- `DelegateAssignments`（代理人設定：Id, DelegatorId, DelegateId, StartDate, EndDate）
- `EmailNotificationLogs`（Email 寄送紀錄：Id, UserId, Type, Status, SentAt, ErrorMessage）

`LeaveRequests` 與 `OvertimeRequests` 皆透過共用的 `ApprovalSteps` 表串接至 `approval-workflow` capability，`RequestType` 欄位區分請假 / 加班 / 銷假等申請種類，以利簽核流程重用。

### 5. Email 通知機制
- 使用 ASP.NET Core 內建 `IHostedService`/背景佇列或第三方套件（如 MailKit）搭配 SMTP 服務寄送新使用者密碼通知信。
- 寄送失敗不阻斷使用者建立流程，改以非同步重試並記錄於 `EmailNotificationLogs`，管理者可於使用者管理頁面手動觸發重新寄送。

### 6. 簽核流程與代理人機制
- 簽核流程以單一 `ApprovalSteps` 表驅動，每筆申請單依 `StepOrder` 建立一筆或多筆待簽核紀錄；核准後依序推進至下一關，全部核准後申請單狀態改為「已核准」。
- 代理人查詢邏輯：簽核清單 API 查詢時，除查詢「指派給我」的待簽核項目外，另查詢「我是目前有效代理人」對應的原簽核人清單，合併顯示；簽核動作時記錄 `ApproverId`（原簽核人）與 `ActualApproverId`（實際操作者）。

## Risks / Trade-offs

- [風險] Cookie-based Authentication 在未來若需支援行動 App 或第三方系統整合，將需額外導入 Token-based 驗證 → 緩解：API 層與驗證邏輯分離設計，未來可平行加入 JWT 驗證 Scheme 而不需重寫業務邏輯。
- [風險] 補休時數與加班換算比例、年假天數計算規則涉及公司實際政策，本次設計採可設定參數處理，若規則複雜（如年資分級）可能需額外擴充 → 緩解：`LeaveBalances`／換算比例設計為可設定資料，後續可迭代擴充規則引擎。
- [風險] Vue 元件與 Razor Pages 混合架構下，若頁面增多，個別打包/引入 Vue bundle 可能造成建置與資源管理複雜度上升 → 緩解：建立共用的前端建置腳本與元件目錄慣例，及早訂定命名與掛載規範。
- [風險] MSLocalDB v12 僅適用於本機開發/測試環境，非正式環境高可用資料庫 → 緩解：Schema 設計與 EF Core Migration 保持與正式 SQL Server 相容，正式環境部署時可直接切換連線字串。

## Migration Plan

本次為全新系統，無既有資料需遷移。部署步驟：
1. 建立 ASP.NET Core 10 MVC 專案與 EF Core Migration，於 MSLocalDB v12 建立資料庫 Schema
2. 建立初始管理者帳號（種子資料），供第一次登入建立其餘使用者
3. 部署 SMTP/Email 設定，驗證新使用者通知信可正常寄送
4. 逐一驗證 5 個 capability 對應之 API 與頁面

### 7. 年假發放政策
- 採固定天數政策：每位員工每年發放固定天數（透過 `AnnualLeaveDaysPerYear` 設定，預設 14 天），不依到職年資級距計算。
- 發放時機：新使用者建立時立即發放當年度餘額；另由背景服務（`AnnualLeaveGrantBackgroundService`）每日掃描所有在職員工，補發尚未取得當年度餘額的帳號，並於跨年度時自動發放新年度餘額。
- 年假餘額（含其扣減紀錄）之有效期限對齊至當年度 12/31，次年度為獨立重新發放，未使用時數不結轉。
- 理由：此為全新系統上線初期的簡化規則，待人資單位確認實際年資分級規則後可再擴充；若日後调整為年資分級，僅需調整發放邏輯本身，不影響已定義的 API 與資料結構。

## Open Questions

- 加班時數換算補休之比例（例如 1:1 或依平日/假日不同比例）尚待確認
- 簽核層級是否僅單一直屬主管，或需支援多關簽核（如需再上一級主管）待確認

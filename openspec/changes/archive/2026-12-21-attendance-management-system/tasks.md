## 1. 專案初始化與基礎架構

- [x] 1.1 建立 ASP.NET Core 10 MVC 專案（C#），設定 Razor Pages 與 API Controller 共存架構
- [x] 1.2 建立 Vue 3 前端專案子目錄與建置工具（Vite/esbuild），設定輸出至 wwwroot 供 Razor Pages 引用
- [x] 1.3 設定連線至 MSLocalDB v12 的連線字串與 EF Core DbContext
- [x] 1.4 設定 ASP.NET Core Cookie Authentication 與角色授權（Admin / User）
- [x] 1.5 建立共用回應格式與錯誤處理中介軟體（API 統一錯誤格式）

## 2. 資料庫 Schema 與 Migration

- [x] 2.1 建立 `Users` 資料表與 EF Core 實體（含 Role、ManagerId、IsActive 欄位）
- [x] 2.2 建立 `AttendanceRecords` 資料表與實體
- [x] 2.3 建立 `LeaveBalances`、`LeaveRequests` 資料表與實體
- [x] 2.4 建立 `OvertimeRequests` 資料表與實體
- [x] 2.5 建立 `ApprovalSteps`、`DelegateAssignments` 資料表與實體
- [x] 2.6 建立 `EmailNotificationLogs` 資料表與實體
- [x] 2.7 建立初始 EF Core Migration 並套用至 MSLocalDB v12
- [x] 2.8 建立種子資料（初始管理者帳號）

## 3. 使用者管理（user-management）

- [x] 3.1 實作管理者新增使用者 API（`POST /api/v1/users`），含 Email 重複檢核
- [x] 3.2 實作初始密碼產生與雜湊儲存邏輯
- [x] 3.3 實作新使用者 Email 通知寄送（含失敗記錄至 `EmailNotificationLogs` 與手動重新寄送 API）
- [x] 3.4 實作管理者修改使用者資料/角色/啟用狀態 API（`PUT /api/v1/users/{id}`）
- [x] 3.5 實作管理者刪除使用者 API（`DELETE /api/v1/users/{id}`），含待簽核單據檢查提示
- [x] 3.6 實作使用者清單查詢 API 與 Razor Page（管理者專用頁面）
- [x] 3.7 開發使用者管理頁面 Vue 元件（清單、新增/編輯表單、刪除確認）
- [x] 3.8 套用角色權限限制，確保一般使用者無法存取使用者管理 API/頁面

## 4. 出勤打卡（attendance-tracking）

- [x] 4.1 實作上班打卡 API（`POST /api/v1/attendance/clock-in`），含重複打卡檢核
- [x] 4.2 實作下班打卡 API（`POST /api/v1/attendance/clock-out`），含未上班打卡檢核與時數計算
- [x] 4.3 實作個人出勤紀錄查詢 API 與管理者全體出勤查詢 API
- [x] 4.4 實作出勤異常標記邏輯（遲到、缺卡）
- [x] 4.5 開發打卡頁面 Vue 元件（打卡按鈕、當日狀態顯示）
- [x] 4.6 開發出勤紀錄查詢頁面 Vue 元件（個人版與管理者版）

## 5. 請假管理（leave-management）

- [x] 5.1 實作請假申請 API（`POST /api/v1/leave-requests`），含假別/時段重疊檢核
- [x] 5.2 實作年假餘額檢核與扣減邏輯
- [x] 5.3 實作補休餘額檢核、扣減與有效期限失效邏輯
- [x] 5.4 實作假單撤回 API（待簽核狀態）
- [x] 5.5 實作已核准假單銷假申請 API 與餘額回復邏輯
- [x] 5.6 實作個人假單查詢 API 與管理者假單查詢 API
- [x] 5.7 開發請假申請表單 Vue 元件（含假別選擇、餘額顯示）
- [x] 5.8 開發請假紀錄查詢頁面 Vue 元件
- [x] 5.9 實作年假初始餘額發放邏輯（新進人員建立時即發放當年度固定天數，並由背景服務每日掃描補發/跨年度續發），修正原本年假餘額永遠為 0 導致請假必然失敗的缺口

## 6. 加班管理（overtime-management）

- [x] 6.1 實作加班申請 API（`POST /api/v1/overtime-requests`），含時段合理性與班表衝突檢核
- [x] 6.2 實作加班單撤回 API（待簽核狀態）
- [x] 6.3 實作加班核准後補休時數換算與寫入 `LeaveBalances` 邏輯
- [x] 6.4 實作個人加班紀錄查詢 API 與管理者加班查詢 API
- [x] 6.5 開發加班申請表單 Vue 元件
- [x] 6.6 開發加班紀錄查詢頁面 Vue 元件（顯示已轉換補休時數）

## 7. 簽核流程與代理人（approval-workflow）

- [x] 7.1 實作申請提交時自動建立 `ApprovalSteps` 並指派直屬主管的邏輯
- [x] 7.2 實作簽核核准 API（`POST /api/v1/approvals/.../approve`）（目前為單一直屬主管簽核；多關簽核為 design.md 待確認事項，Schema 已預留 StepOrder 供未來擴充）
- [x] 7.3 實作簽核駁回 API（`POST /api/v1/approvals/.../reject`），含駁回原因記錄
- [x] 7.4 實作代理人設定 API（新增/查詢/取消代理人與生效期間），含期間重疊檢核
- [x] 7.5 實作待簽核清單查詢邏輯，合併「指派給我」與「代理他人」之項目
- [x] 7.6 實作代理簽核時同時記錄原簽核人與實際簽核人的邏輯
- [x] 7.7 實作簽核歷程查詢 API（顯示提交、核准、駁回、代理簽核、撤回等動作）
- [x] 7.8 開發簽核清單頁面 Vue 元件（含代理標示）
- [x] 7.9 開發代理人設定頁面 Vue 元件
- [x] 7.10 開發申請單簽核歷程檢視 Vue 元件（新增共用 `ApprovalHistoryModal.vue`，於請假/加班紀錄頁面提供「簽核歷程」按鈕串接既有歷史查詢 API）

## 8. 整合與驗證

- [ ] 8.1 撰寫後端單元測試（使用者管理、出勤、請假、加班、簽核核心邏輯）— 延後至下一個 change 處理
- [ ] 8.2 撰寫關鍵 API 的整合測試（含權限驗證）— 延後至下一個 change 處理
- [x] 8.3 手動驗證 API 與資料流程是否正常運作（打卡、請假、加班、簽核、代理全流程，透過實際 HTTP 請求驗證，涵蓋 Vue 元件呼叫的相同端點）
- [ ] 8.4 驗證 Email 通知寄送與失敗重試流程（需搭配可用的 SMTP 伺服器進行完整驗證）
- [ ] 8.5 驗證代理人機制於代理期間「外」的簽核權限切換（期間內已驗證，期間外邊界情況尚待測試）
- [ ] 8.6 檢查所有 5 個 capability 之 spec 情境（scenario）逐一對應驗證

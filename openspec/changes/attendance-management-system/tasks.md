## 1. 專案初始化與基礎架構

- [ ] 1.1 建立 ASP.NET Core 10 MVC 專案（C#），設定 Razor Pages 與 API Controller 共存架構
- [ ] 1.2 建立 Vue 3 前端專案子目錄與建置工具（Vite/esbuild），設定輸出至 wwwroot 供 Razor Pages 引用
- [ ] 1.3 設定連線至 MSLocalDB v12 的連線字串與 EF Core DbContext
- [ ] 1.4 設定 ASP.NET Core Cookie Authentication 與角色授權（Admin / User）
- [ ] 1.5 建立共用回應格式與錯誤處理中介軟體（API 統一錯誤格式）

## 2. 資料庫 Schema 與 Migration

- [ ] 2.1 建立 `Users` 資料表與 EF Core 實體（含 Role、ManagerId、IsActive 欄位）
- [ ] 2.2 建立 `AttendanceRecords` 資料表與實體
- [ ] 2.3 建立 `LeaveBalances`、`LeaveRequests` 資料表與實體
- [ ] 2.4 建立 `OvertimeRequests` 資料表與實體
- [ ] 2.5 建立 `ApprovalSteps`、`DelegateAssignments` 資料表與實體
- [ ] 2.6 建立 `EmailNotificationLogs` 資料表與實體
- [ ] 2.7 建立初始 EF Core Migration 並套用至 MSLocalDB v12
- [ ] 2.8 建立種子資料（初始管理者帳號）

## 3. 使用者管理（user-management）

- [ ] 3.1 實作管理者新增使用者 API（`POST /api/v1/users`），含 Email 重複檢核
- [ ] 3.2 實作初始密碼產生與雜湊儲存邏輯
- [ ] 3.3 實作新使用者 Email 通知寄送（含失敗記錄至 `EmailNotificationLogs` 與手動重新寄送 API）
- [ ] 3.4 實作管理者修改使用者資料/角色/啟用狀態 API（`PUT /api/v1/users/{id}`）
- [ ] 3.5 實作管理者刪除使用者 API（`DELETE /api/v1/users/{id}`），含待簽核單據檢查提示
- [ ] 3.6 實作使用者清單查詢 API 與 Razor Page（管理者專用頁面）
- [ ] 3.7 開發使用者管理頁面 Vue 元件（清單、新增/編輯表單、刪除確認）
- [ ] 3.8 套用角色權限限制，確保一般使用者無法存取使用者管理 API/頁面

## 4. 出勤打卡（attendance-tracking）

- [ ] 4.1 實作上班打卡 API（`POST /api/v1/attendance/clock-in`），含重複打卡檢核
- [ ] 4.2 實作下班打卡 API（`POST /api/v1/attendance/clock-out`），含未上班打卡檢核與時數計算
- [ ] 4.3 實作個人出勤紀錄查詢 API 與管理者全體出勤查詢 API
- [ ] 4.4 實作出勤異常標記邏輯（遲到、缺卡）
- [ ] 4.5 開發打卡頁面 Vue 元件（打卡按鈕、當日狀態顯示）
- [ ] 4.6 開發出勤紀錄查詢頁面 Vue 元件（個人版與管理者版）

## 5. 請假管理（leave-management）

- [ ] 5.1 實作請假申請 API（`POST /api/v1/leave-requests`），含假別/時段重疊檢核
- [ ] 5.2 實作年假餘額檢核與扣減邏輯
- [ ] 5.3 實作補休餘額檢核、扣減與有效期限失效邏輯
- [ ] 5.4 實作假單撤回 API（待簽核狀態）
- [ ] 5.5 實作已核准假單銷假申請 API 與餘額回復邏輯
- [ ] 5.6 實作個人假單查詢 API 與管理者假單查詢 API
- [ ] 5.7 開發請假申請表單 Vue 元件（含假別選擇、餘額顯示）
- [ ] 5.8 開發請假紀錄查詢頁面 Vue 元件

## 6. 加班管理（overtime-management）

- [ ] 6.1 實作加班申請 API（`POST /api/v1/overtime-requests`），含時段合理性與班表衝突檢核
- [ ] 6.2 實作加班單撤回 API（待簽核狀態）
- [ ] 6.3 實作加班核准後補休時數換算與寫入 `LeaveBalances` 邏輯
- [ ] 6.4 實作個人加班紀錄查詢 API 與管理者加班查詢 API
- [ ] 6.5 開發加班申請表單 Vue 元件
- [ ] 6.6 開發加班紀錄查詢頁面 Vue 元件（顯示已轉換補休時數）

## 7. 簽核流程與代理人（approval-workflow）

- [ ] 7.1 實作申請提交時自動建立 `ApprovalSteps` 並指派直屬主管的邏輯
- [ ] 7.2 實作簽核核准 API（`POST /api/v1/approvals/{id}/approve`），含多關簽核推進邏輯
- [ ] 7.3 實作簽核駁回 API（`POST /api/v1/approvals/{id}/reject`），含駁回原因記錄
- [ ] 7.4 實作代理人設定 API（新增/查詢/取消代理人與生效期間），含期間重疊檢核
- [ ] 7.5 實作待簽核清單查詢邏輯，合併「指派給我」與「代理他人」之項目
- [ ] 7.6 實作代理簽核時同時記錄原簽核人與實際簽核人的邏輯
- [ ] 7.7 實作簽核歷程查詢 API（顯示提交、核准、駁回、代理簽核、撤回等動作）
- [ ] 7.8 開發簽核清單頁面 Vue 元件（含代理標示）
- [ ] 7.9 開發代理人設定頁面 Vue 元件
- [ ] 7.10 開發申請單簽核歷程檢視 Vue 元件

## 8. 整合與驗證

- [ ] 8.1 撰寫後端單元測試（使用者管理、出勤、請假、加班、簽核核心邏輯）
- [ ] 8.2 撰寫關鍵 API 的整合測試（含權限驗證）
- [ ] 8.3 手動驗證前端 Vue 元件與 Razor Pages 整合是否正常運作（打卡、請假、加班、簽核全流程）
- [ ] 8.4 驗證 Email 通知寄送與失敗重試流程
- [ ] 8.5 驗證代理人機制於代理期間內外的簽核權限切換
- [ ] 8.6 檢查所有 5 個 capability 之 spec 情境（scenario）皆有對應功能可驗證

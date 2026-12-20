# User Management Specification

## Purpose

TBD - 定義使用者角色權限控管，以及管理者對使用者帳號的新增、修改、刪除與通知能力。

## Requirements

### Requirement: Role-Based Access Control
系統 SHALL 將使用者分為「管理者」與「一般使用者」兩種角色，並依角色限制可存取的功能。

#### Scenario: 一般使用者無法存取使用者管理功能
- **WHEN** 一般使用者嘗試存取新增、修改或刪除使用者的功能
- **THEN** 系統拒絕該請求並回傳權限不足的錯誤

#### Scenario: 管理者可存取使用者管理功能
- **WHEN** 管理者登入後進入使用者管理頁面
- **THEN** 系統顯示使用者清單與新增、修改、刪除操作選項

### Requirement: Admin Creates User Account
管理者 SHALL 能夠新增一般使用者或管理者帳號，並填寫必要欄位（姓名、Email、部門、角色等）。

#### Scenario: 管理者成功新增使用者
- **WHEN** 管理者填寫完整的使用者資料並送出新增請求
- **THEN** 系統建立新的使用者帳號，狀態為「啟用」，並觸發密碼通知 Email 寄送

#### Scenario: 新增使用者時 Email 重複
- **WHEN** 管理者以已存在的 Email 建立新使用者
- **THEN** 系統拒絕建立並提示 Email 已被使用

### Requirement: New User Email Notification with Password
新使用者帳號建立完成後，系統 SHALL 自動產生一組初始密碼並以 Email 寄送給該使用者，供其登入使用。

#### Scenario: 新使用者收到登入密碼通知
- **WHEN** 管理者成功新增一名使用者
- **THEN** 系統產生一組隨機初始密碼，將該密碼以雜湊方式儲存，並寄送包含登入帳號與初始密碼的 Email 給該使用者

#### Scenario: Email 寄送失敗
- **WHEN** 使用者帳號已建立，但 Email 寄送服務發生錯誤
- **THEN** 系統仍保留該使用者帳號，並記錄 Email 寄送失敗的紀錄供管理者查詢與重新寄送

### Requirement: Admin Modifies User Account
管理者 SHALL 能夠修改既有使用者的基本資料、角色與帳號啟用狀態。

#### Scenario: 管理者修改使用者角色
- **WHEN** 管理者將一般使用者的角色調整為管理者並送出
- **THEN** 系統更新該使用者角色，且使用者於下次操作時套用新權限

#### Scenario: 管理者停用使用者帳號
- **WHEN** 管理者將使用者帳號狀態設為「停用」
- **THEN** 系統禁止該使用者登入系統，但保留其歷史出缺勤與假單資料

### Requirement: Admin Deletes User Account
管理者 SHALL 能夠刪除使用者帳號。

#### Scenario: 管理者刪除使用者
- **WHEN** 管理者對指定使用者執行刪除操作並確認
- **THEN** 系統將該使用者帳號標記為已刪除，使其無法登入，並保留其歷史紀錄以供稽核

#### Scenario: 刪除仍有待簽核假單的使用者
- **WHEN** 管理者嘗試刪除一名仍有「待簽核」假單或加班單的使用者
- **THEN** 系統提示該使用者尚有未結案的申請，並要求管理者確認是否仍要繼續刪除

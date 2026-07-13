## Why

公司目前缺乏統一的出缺勤管理機制，員工上下班打卡、請假、加班申請多仰賴人工或紙本流程，效率低且缺乏稽核軌跡。需要建置一套整合式的出缺勤管理系統，讓員工可自助打卡、申請假別與加班，並由主管透過線上簽核流程審核，同時讓管理者能集中管理使用者帳號與權限。

## What Changes

- 新增員工打卡上下班功能（記錄上班/下班時間）
- 新增管理者角色，可新增、修改、刪除一般使用者帳號
- 新增使用者建立時，系統自動寄送 Email 通知並提供登入密碼
- 新增請假申請功能，支援年假、補休假別，並記錄假別餘額
- 新增加班申請功能
- 新增簽核流程，假單與加班申請需經主管簽核才能生效
- 新增代理人（簽核代理）機制，簽核人可指定代理人於其無法簽核時代為處理
- 前端採 Vue 元件整合於 ASP.NET Core 10 MVC 的 Razor Pages 視圖中（非 SPA），與後端透過 RESTful API 交換資料
- 後端採 ASP.NET Core 10 MVC（C#），資料庫使用 MSLocalDB v12

## Capabilities

### New Capabilities
- `user-management`：管理者對使用者帳號的新增、修改、刪除，以及新使用者建立時的 Email 密碼通知
- `attendance-tracking`：員工上下班打卡與出勤紀錄
- `leave-management`：請假申請（含年假、補休假別與餘額管理）
- `overtime-management`：加班申請
- `approval-workflow`：假單與加班申請的簽核流程，含代理人機制

### Modified Capabilities
（無，本次為全新系統，尚無既有 spec）

## Impact

- 新增前端 Vue 元件（整合於 Razor Pages 視圖，非 SPA 架構）
- 新增後端 ASP.NET Core 10 MVC 專案（C#），提供 RESTful API 供 Vue 元件呼叫
- 新增資料庫 Schema（MSLocalDB v12）：使用者、出勤紀錄、假別餘額、請假單、加班單、簽核紀錄、代理人設定等資料表
- 需整合 Email 發送服務（新使用者密碼通知）
- 需設計權限機制（管理者 / 一般使用者角色）

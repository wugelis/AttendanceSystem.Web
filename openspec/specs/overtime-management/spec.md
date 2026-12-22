# Overtime Management Specification

## Purpose

TBD - 定義加班申請、時段驗證、核准後補休轉換，以及加班單撤回與查詢能力。

## Requirements

### Requirement: Submit Overtime Request
員工 SHALL 能夠提出加班申請，並指定加班日期、起訖時間與加班事由。

#### Scenario: 員工成功提交加班申請
- **WHEN** 員工填寫加班日期、起訖時間與事由後送出加班申請
- **THEN** 系統建立一筆狀態為「待簽核」的加班單，並依核決層級啟動簽核流程

#### Scenario: 加班時段與出勤紀錄衝突
- **WHEN** 員工提交的加班時段與其正常班表時段重疊
- **THEN** 系統拒絕本次提交並提示時段與正常班表重疊

### Requirement: Overtime Request Validation
系統 SHALL 驗證加班申請的時段合理性（結束時間需晚於起始時間，且不可跨越尚未發生的未來日期以外的限制）。

#### Scenario: 結束時間早於起始時間
- **WHEN** 員工提交的加班結束時間早於或等於起始時間
- **THEN** 系統拒絕本次提交並提示時間區間不合理

### Requirement: Approved Overtime Grants Compensatory Leave
加班申請經簽核核准後，系統 SHALL 依公司設定之換算比例，將對應時數計入該員工的補休餘額。

#### Scenario: 加班單核准後產生補休時數
- **WHEN** 一筆加班申請完成簽核並狀態變更為「已核准」
- **THEN** 系統依換算比例計算補休時數，並將其加入該員工的補休餘額，供後續請假申請使用

### Requirement: Cancel Overtime Request
員工 SHALL 能夠在加班單尚未完成簽核前撤回申請。

#### Scenario: 撤回待簽核加班單
- **WHEN** 員工對狀態為「待簽核」的加班單執行撤回
- **THEN** 系統將該加班單狀態改為「已撤回」，並終止簽核流程

### Requirement: View Overtime Request Status and History
員工 SHALL 能查詢自己歷史與目前所有加班單狀態；管理者 SHALL 能查詢所有員工的加班單。

#### Scenario: 員工查詢個人加班紀錄
- **WHEN** 員工進入加班紀錄頁面
- **THEN** 系統顯示該員工所有加班單的日期、時段、狀態、簽核進度與已轉換之補休時數

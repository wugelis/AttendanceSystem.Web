# Attendance Tracking Specification

## Purpose

TBD - 定義員工上下班打卡、出勤紀錄查詢與異常出勤標記等核心出缺勤追蹤能力。

## Requirements

### Requirement: Employee Clock In
已登入的員工 SHALL 能夠透過系統執行上班打卡，系統記錄打卡時間與員工身分。

#### Scenario: 員工成功上班打卡
- **WHEN** 員工於當日尚未上班打卡的情況下點擊「上班打卡」
- **THEN** 系統以伺服器時間記錄該員工的上班打卡時間，並顯示打卡成功訊息

#### Scenario: 重複上班打卡
- **WHEN** 員工於當日已完成上班打卡，再次點擊「上班打卡」
- **THEN** 系統拒絕本次打卡並提示「今日已完成上班打卡」

### Requirement: Employee Clock Out
已登入的員工 SHALL 能夠透過系統執行下班打卡，系統記錄打卡時間。

#### Scenario: 員工成功下班打卡
- **WHEN** 員工當日已完成上班打卡，且尚未下班打卡，點擊「下班打卡」
- **THEN** 系統以伺服器時間記錄該員工的下班打卡時間，並計算當日出勤時數

#### Scenario: 未上班打卡即嘗試下班打卡
- **WHEN** 員工當日尚未上班打卡，卻點擊「下班打卡」
- **THEN** 系統拒絕本次打卡並提示「尚未完成上班打卡」

### Requirement: View Attendance History
員工 SHALL 能夠查詢自己的歷史出勤紀錄；管理者 SHALL 能夠查詢所有員工的出勤紀錄。

#### Scenario: 員工查詢個人出勤紀錄
- **WHEN** 員工於出勤紀錄頁面選擇查詢區間並送出查詢
- **THEN** 系統顯示該員工於該區間內每日的上下班打卡時間與出勤時數

#### Scenario: 管理者查詢全體出勤紀錄
- **WHEN** 管理者於出勤紀錄頁面選擇部門或員工並查詢
- **THEN** 系統顯示符合條件之所有員工的出勤紀錄

### Requirement: Attendance Anomaly Flagging
系統 SHALL 標記異常出勤紀錄（如遲到、早退、缺卡）供管理者檢視。

#### Scenario: 遲到紀錄標記
- **WHEN** 員工上班打卡時間晚於公司設定之上班時間
- **THEN** 系統將該筆紀錄標記為「遲到」

#### Scenario: 缺卡紀錄標記
- **WHEN** 員工於當日結束後仍缺少上班或下班打卡紀錄
- **THEN** 系統將該日紀錄標記為「缺卡」，供管理者於出勤紀錄頁面檢視

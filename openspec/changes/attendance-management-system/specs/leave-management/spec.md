## ADDED Requirements

### Requirement: Submit Leave Request
員工 SHALL 能夠提出請假申請，並指定假別（年假、補休或其他假別）、起訖時間與請假事由。

#### Scenario: 員工成功提交請假申請
- **WHEN** 員工填寫假別、起訖時間與事由後送出請假申請
- **THEN** 系統建立一筆狀態為「待簽核」的請假單，並依核決層級啟動簽核流程

#### Scenario: 請假時段與已核准假單重疊
- **WHEN** 員工提交的請假時段與其既有「待簽核」或「已核准」的假單時段重疊
- **THEN** 系統拒絕本次提交並提示時段重疊

### Requirement: Annual Leave Balance Management
系統 SHALL 為每位員工維護年假餘額，並於年假申請時檢核餘額是否足夠。

#### Scenario: 年假餘額足夠
- **WHEN** 員工提交的年假申請時數小於或等於其目前年假餘額
- **THEN** 系統允許提交，並於簽核通過後從年假餘額扣除對應時數

#### Scenario: 年假餘額不足
- **WHEN** 員工提交的年假申請時數超過其目前年假餘額
- **THEN** 系統拒絕本次提交並提示餘額不足

### Requirement: Compensatory Leave Balance Management
系統 SHALL 為每位員工維護補休餘額，補休時數來源為經核准之加班紀錄，並於補休申請時檢核餘額是否足夠。

#### Scenario: 補休餘額足夠
- **WHEN** 員工提交的補休申請時數小於或等於其目前補休餘額
- **THEN** 系統允許提交，並於簽核通過後從補休餘額扣除對應時數

#### Scenario: 補休餘額不足
- **WHEN** 員工提交的補休申請時數超過其目前補休餘額
- **THEN** 系統拒絕本次提交並提示餘額不足

#### Scenario: 補休有效期限屆滿
- **WHEN** 補休時數超過公司設定之有效期限仍未使用
- **THEN** 系統將該筆補休時數標記為失效，並從可用餘額中移除

### Requirement: Cancel or Withdraw Leave Request
員工 SHALL 能夠在假單尚未完成簽核前撤回申請；已核准之假單需依規則申請銷假。

#### Scenario: 撤回待簽核假單
- **WHEN** 員工對狀態為「待簽核」的假單執行撤回
- **THEN** 系統將該假單狀態改為「已撤回」，並終止簽核流程

#### Scenario: 銷假已核准之假單
- **WHEN** 員工對狀態為「已核准」的假單提出銷假申請
- **THEN** 系統建立銷假申請並重新啟動簽核流程，簽核通過後回復對應假別餘額

### Requirement: View Leave Request Status and History
員工 SHALL 能查詢自己歷史與目前所有假單狀態；管理者 SHALL 能查詢所有員工的假單。

#### Scenario: 員工查詢個人假單紀錄
- **WHEN** 員工進入請假紀錄頁面
- **THEN** 系統顯示該員工所有假單的假別、時段、狀態與簽核進度

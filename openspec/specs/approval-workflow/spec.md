# Approval Workflow Specification

## Purpose

TBD - 定義請假單與加班單的簽核流程，包含簽核路由、核准／駁回、代理簽核與簽核歷程稽核。

## Requirements

### Requirement: Route Request to Approver
系統 SHALL 在假單或加班單提交後，依申請人所屬部門的核決層級，將申請自動送交其直屬主管進行簽核。

#### Scenario: 假單送交直屬主管簽核
- **WHEN** 員工提交一筆請假申請
- **THEN** 系統將該申請狀態設為「待簽核」，並指派給該員工的直屬主管作為第一關簽核人

#### Scenario: 找不到可指派的簽核人
- **WHEN** 申請人所屬部門未設定直屬主管
- **THEN** 系統拒絕提交該申請，並提示需先設定簽核主管

### Requirement: Approver Approves Request
簽核人 SHALL 能夠核准指派給自己的申請單，核准後系統依流程設定進入下一關簽核或完成簽核。

#### Scenario: 單關簽核核准後完成
- **WHEN** 簽核人核准一筆僅需單一關卡簽核的申請
- **THEN** 系統將該申請狀態變更為「已核准」，並通知申請人

#### Scenario: 多關簽核尚有下一關
- **WHEN** 簽核人核准一筆需要多關簽核的申請，且尚有下一關簽核人
- **THEN** 系統將該申請轉交下一關簽核人，狀態維持為「待簽核」

### Requirement: Approver Rejects Request
簽核人 SHALL 能夠駁回指派給自己的申請單，並填寫駁回原因。

#### Scenario: 簽核人駁回申請
- **WHEN** 簽核人對申請單填寫駁回原因並執行駁回
- **THEN** 系統將該申請狀態變更為「已駁回」，記錄駁回原因，並通知申請人；若涉及假別或補休餘額扣減則不予異動

### Requirement: Delegate Assignment
使用者 SHALL 能夠指定一名代理人，並設定代理生效的起訖區間，以便在自己無法簽核時由代理人代為處理。

#### Scenario: 設定代理人與代理期間
- **WHEN** 簽核人設定一名代理人及代理生效的起訖日期並儲存
- **THEN** 系統建立代理人設定，於指定期間內生效

#### Scenario: 代理期間重疊
- **WHEN** 簽核人嘗試設定與既有代理紀錄時間重疊的新代理人
- **THEN** 系統拒絕本次設定並提示代理期間重疊

### Requirement: Delegate Approves on Behalf of Approver
於代理生效期間內，代理人 SHALL 能夠代為簽核原簽核人被指派的申請單，系統 SHALL 記錄實際代為簽核者。

#### Scenario: 代理人代為核准申請
- **WHEN** 原簽核人設定的代理期間內，代理人對待簽核申請執行核准
- **THEN** 系統依核准邏輯處理該申請，並於簽核紀錄中同時記錄原簽核人與實際代理簽核人

#### Scenario: 代理期間結束後恢復原簽核人
- **WHEN** 代理生效期間已結束
- **THEN** 系統將待簽核申請的簽核權限交還原簽核人，代理人不再能對該類申請執行簽核

### Requirement: Approval Audit Trail
系統 SHALL 記錄每筆申請單於簽核流程中的所有動作（提交、核准、駁回、代理簽核、撤回），包含操作人與時間戳記。

#### Scenario: 查詢簽核歷程
- **WHEN** 使用者查看一筆申請單的簽核歷程
- **THEN** 系統依時間順序顯示該申請單所有簽核相關動作、操作人與時間

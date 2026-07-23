請設計一個出缺勤管理系統，員工可以透過此系統打卡上下班
權限分成管理者與一般使用者，管理者可以修改、新增/刪除使用者
新增使用者時，會發送 Email 給予登入密碼
員工可透過系統請假、申請加班，申請假單需要簽核流程，並且有年假、補休申請，代理人制度

(1) 前端使用 Vue，後端使用 ASP.NET Core 10 MVC 並使用 C# 程式語言撰寫，資料庫用 MSLocalDB v12
(2) 希望個專案單純使用 dotnet run 來啟動且 frontend 與 Backend 均在 local 本機系統中開發與測試
(3) Vue 與 ASP.NET Core 10 MVC 之間使用 RESTful API 進行資料交換，但是不做 SPA 架構，請將 Vue 檢視頁面與 Backend 的 MVC 視圖整合在一起，並且使用 Razor Pages 進行頁面渲染。
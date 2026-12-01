# 權證發行風險監控與避險試算系統

**Warrant Risk Monitor**

以 Vue 3、ASP.NET Core Web API、Entity Framework Core 及 SQL Server 開發的全端系統，提供權證資料查詢、風險試算、避險數量計算及歷史紀錄管理。

本專案為凱基證券考題延伸實作，透過前後端分離架構，整合資料庫設計、RESTful API、商業邏輯及自動化測試。

---

## 一、專案簡介

本系統模擬權證發行風險監控及避險試算流程，使用者可以查詢權證資料、輸入標的股價進行試算，並將結果儲存至資料庫，以便查詢歷史紀錄。

系統包含以下功能：

- 權證資料查詢、關鍵字搜尋及分頁
- CALL / PUT 權證類型判斷
- 理論價格及 Delta 計算
- 避險數量計算
- 試算結果儲存
- 最近 10 筆歷史紀錄查詢

本專案採用簡化的計算模型，主要展示全端系統開發能力，不代表實際金融市場的權證定價或避險模型。



## 二、系統功能

### 1. 權證清單管理

- 顯示權證基本資料
- 依權證代碼搜尋
- 支援分頁查詢
- 顯示履約價格、轉換比例、權證類型及持有數量
- 建立 800 筆測試資料，包含 CALL 與 PUT 權證

### 2. 權證風險試算

- 輸入權證代碼及標的股價
- 判斷 CALL / PUT 類型
- 判斷價內、價外狀態
- 計算權證理論價格
- 計算 Delta
- 計算避險數量
- 處理輸入驗證及查無權證資料等情況

### 3. 試算紀錄管理

- 將試算結果儲存至 SQL Server
- 依權證代碼查詢歷史紀錄
- 顯示最近 10 筆試算結果
- 依建立時間及紀錄編號排序



## 三、系統操作流程

```text
查詢權證清單
      |
      v
選擇權證或輸入權證代碼
      |
      v
輸入標的股價
      |
      v
呼叫 ASP.NET Core API
      |
      v
執行權證風險試算
      |
      v
顯示試算結果
      |
      v
儲存試算紀錄
      |
      v
查詢歷史紀錄
```



## 四、使用技術

| 類別 | 使用技術 |
|---|---|
| 前端框架 | Vue 3 |
| 前端語言 | JavaScript |
| 前端建置工具 | Vite |
| HTTP 請求 | Axios |
| 後端框架 | ASP.NET Core Web API |
| 後端語言 | C# |
| ORM | Entity Framework Core |
| 資料庫 | Microsoft SQL Server |
| 測試 | xUnit、Unit Tests、Integration Tests |



## 五、系統架構

本專案採用前後端分離架構，透過 Axios 呼叫 RESTful API，由後端負責商業邏輯及資料存取。

```text
┌────────────────────────────┐
│       Vue 3 + Vite         │
│                            │
│  Dashboard / Components    │
│  權證清單 / 避險試算        │
│  歷史紀錄                  │
└─────────────┬──────────────┘
              │
              │ Axios
              v
┌────────────────────────────┐
│    ASP.NET Core Web API    │
│                            │
│       Controllers          │
│       DTOs                 │
│       Services             │
│       Models               │
└─────────────┬──────────────┘
              │
              v
┌────────────────────────────┐
│   Entity Framework Core    │
│                            │
│       WarrantDbContext     │
└─────────────┬──────────────┘
              │
              v
┌────────────────────────────┐
│      SQL Server            │
│                            │
│      Warrant_Master        │
│      Warrant_Trial_Log     │
└────────────────────────────┘
```



## 六、資料庫設計

資料庫名稱：`WarrantRiskMonitor`

主要資料表：

### 1. Warrant_Master

儲存權證基本資料。

| 欄位 | 說明 |
|---|---|
| Warrant_ID | 權證代碼（Primary Key） |
| Strike_Price | 履約價格 |
| Conversion_Ratio | 轉換比例 |
| Warrant_Type | 權證類型（CALL / PUT） |
| Position_Qty | 持有數量 |

### 2. Warrant_Trial_Log

儲存權證試算結果。

| 欄位 | 說明 |
|---|---|
| Log_ID | 紀錄編號（Primary Key） |
| Warrant_ID | 權證代碼（Foreign Key） |
| Market_Price | 標的股價 |
| Theory_Price | 理論價格 |
| Hedge_Qty | 避險數量 |
| Created_Time | 建立時間 |

### 資料庫完整性與效能設計

- 使用 Primary Key 確保資料唯一性。
- 使用 Foreign Key 建立權證與試算紀錄的關聯。
- 使用 CHECK Constraints 限制不合理的資料值。
- 使用 DECIMAL 控制價格及數量的精度。
- 使用 Index 改善歷史紀錄查詢效率。
- 使用 SQL Server 預設時間記錄試算建立時間。



## 七、API 設計

| HTTP Method | API 路由 | 功能 |
|---|---|---|
| GET | `/api/Warrant` | 查詢權證清單 |
| POST | `/api/Warrant/calculate` | 執行權證試算 |
| POST | `/api/Warrant/save-trial` | 儲存試算紀錄 |
| GET | `/api/Warrant/{id}/history` | 查詢歷史紀錄 |

### API 設計重點

- 使用 DTO 管理 API 請求與回應資料。
- 使用 Model Validation 驗證輸入資料。
- 使用 HTTP Status Code 表示處理結果。
- 使用後端 Service 集中管理試算邏輯。
- 查詢歷史紀錄時限制回傳最近 10 筆資料。
- 避免完全依賴前端計算結果，儲存時由後端重新計算。



## 八、權證計算模型

本專案採用簡化計算方式。

### 1. CALL 理論價格

```text
max(0, (標的股價 - 履約價格) × 轉換比例)
```

### 2. PUT 理論價格

```text
max(0, (履約價格 - 標的股價) × 轉換比例)
```

### 3. Delta 判斷

| 權證類型 | 股價與履約價格關係 | Delta |
|---|---|---|
| CALL | 股價高於履約價格 | 0.8 |
| CALL | 股價等於履約價格 | 0.5 |
| CALL | 股價低於履約價格 | 0.2 |
| PUT | 股價低於履約價格 | 0.8 |
| PUT | 股價等於履約價格 | 0.5 |
| PUT | 股價高於履約價格 | 0.2 |

### 4. 避險數量

```text
持有數量 × 轉換比例 × Delta
```

以上為本專案使用的簡化示範模型，實際權證定價及避險策略仍須考量市場波動率、時間價值及其他風險因素。



## 九、測試項目

### 後端單元測試

- CALL / PUT Delta 計算
- 理論價格計算
- 避險數量計算
- 無效權證類型
- 無效標的股價
- 無效履約價格
- 無效轉換比例
- 無效持有數量
- Null 參數驗證

### API 整合測試

- 權證清單查詢
- 關鍵字搜尋及分頁
- 權證試算
- 查無權證處理
- 輸入資料驗證
- 儲存試算紀錄
- 歷史紀錄查詢
- 最近 10 筆紀錄排序
- 全域例外處理

### 測試結果

- 後端單元測試：通過
- API 整合測試：通過
- 前端正式版建置：成功



## 十、專案目錄

```text
WarrantRiskMonitor/
│
├── backend/
│   ├── WarrantRiskMonitor.API/
│   │   ├── Controllers/
│   │   ├── Data/
│   │   ├── DTOs/
│   │   ├── Models/
│   │   ├── Services/
│   │   └── Program.cs
│   │
│   └── WarrantRiskMonitor.API.IntegrationTests/
│
├── database/
│
├── frontend/
│   └── warrant-risk-monitor-ui/
│       ├── public/
│       ├── src/
│       │   ├── api/
│       │   ├── assets/
│       │   ├── components/
│       │   ├── views/
│       │   ├── App.vue
│       │   └── main.js
│       ├── package.json
│       └── vite.config.js
│
├── .gitignore
└── README.md
```



## 十一、執行環境

- .NET 10
- Node.js / npm
- Microsoft SQL Server
- Visual Studio 或 Visual Studio Code

### 1. 資料庫設定

請先在 SQL Server 建立 `WarrantRiskMonitor` 資料庫，並依照 `database` 資料夾中的 SQL 腳本建立資料表及測試資料。

依照本機環境調整後端資料庫連線字串。

### 2. 啟動後端

進入 ASP.NET Core API 專案目錄：

```bash
dotnet restore
dotnet run
```

### 3. 啟動前端

進入前端專案目錄：

```bash
npm install
npm run dev
```

### 4. 正式版建置

```bash
npm run build
```

正式版建置產物會輸出至 `dist` 資料夾。



## 十二、專案成果

透過本專案實作完整的前後端分離系統，整合：

- Vue 3 前端元件及狀態管理
- C# ASP.NET Core Web API 開發
- Entity Framework Core 資料存取
- SQL Server 資料表及關聯設計
- RESTful API 設計與資料驗證
- 商業邏輯及試算服務
- 單元測試與整合測試

藉由實際開發流程，累積全端系統設計、程式實作、資料庫操作及問題排除經驗。
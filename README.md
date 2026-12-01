# 權證發行風險監控與避險試算系統
Warrant Risk Monitor

## 專案簡介

本專案為全端開發作品，主要用於模擬權證資料管理、風險試算及避險數量計算。

透過 Vue 3 建立前端操作介面，搭配 ASP.NET Core Web API 與 SQL Server，實作權證資料查詢、分頁、試算、紀錄儲存及歷史紀錄查詢。

本系統使用簡化的權證計算模型，作為全端系統開發與資料處理的展示，不代表實際金融市場定價模型。

## 系統功能

### 1. 權證清單管理
- 查詢權證資料
- 依權證代碼搜尋
- 分頁顯示
- 顯示權證類型、履約價格、轉換比例及持有數量
- 建立 800 筆測試權證資料

### 2. 權證避險試算
- 輸入權證代碼及標的股價
- 判斷 CALL / PUT 類型
- 判斷價內、價外狀態
- 計算理論價格
- 計算 Delta
- 計算避險數量

### 3. 試算紀錄管理
- 儲存試算結果至資料庫
- 查詢指定權證的歷史試算紀錄
- 顯示最近 10 筆紀錄
- 依建立時間排序

## 使用技術

| 類別 | 技術 |
|---|---|
| 前端框架 | Vue 3 |
| 前端語言 | JavaScript |
| 前端建置工具 | Vite |
| HTTP 請求 | Axios |
| 後端框架 | ASP.NET Core Web API |
| 後端語言 | C# |
| ORM | Entity Framework Core |
| 資料庫 | Microsoft SQL Server |
| API 測試 | Unit Tests、Integration Tests |

## 系統架構

```text
Vue 3 + Vite
      |
      | Axios
      v
ASP.NET Core Web API
      |
      v
Entity Framework Core
      |
      v
SQL Server
```

## 資料庫設計

主要資料表：

### Warrant_Master
儲存權證基本資料。

- Warrant_ID：權證代碼
- Strike_Price：履約價格
- Conversion_Ratio：轉換比例
- Warrant_Type：權證類型
- Position_Qty：持有數量

### Warrant_Trial_Log
儲存歷史試算紀錄。

- Log_ID：紀錄編號
- Warrant_ID：權證代碼
- Market_Price：標的股價
- Theory_Price：理論價格
- Hedge_Qty：避險數量
- Created_Time：建立時間

資料庫使用主鍵、外鍵、CHECK Constraints 及索引維護資料完整性與查詢效率。

## API 功能

| HTTP Method | API | 功能 |
|---|---|---|
| GET | `/api/Warrant` | 查詢權證清單 |
| POST | `/api/Warrant/calculate` | 權證試算 |
| POST | `/api/Warrant/save-trial` | 儲存試算紀錄 |
| GET | `/api/Warrant/{id}/history` | 查詢歷史紀錄 |

## 計算模型

本專案採用簡化計算方式：

**CALL 理論價格**

```text
max(0, (標的股價 - 履約價格) × 轉換比例)
```

**PUT 理論價格**

```text
max(0, (履約價格 - 標的股價) × 轉換比例)
```

**避險數量**

```text
持有數量 × 轉換比例 × Delta
```

Delta 依照權證類型及標的股價與履約價格的關係進行簡化判斷。

## 專案測試

- 後端單元測試
- API 整合測試
- API 查詢及分頁測試
- 試算及資料驗證測試
- 歷史紀錄查詢測試
- 前端正式版建置測試

目前單元測試及整合測試均已通過，前端正式版建置成功。

## 執行環境

- .NET 10
- Node.js / npm
- SQL Server
- Visual Studio 或 Visual Studio Code

### 前端啟動

進入前端專案目錄：

```bash
npm install
npm run dev
```

正式版建置：

```bash
npm run build
```

### 後端啟動

使用 Visual Studio 啟動 ASP.NET Core Web API，或進入後端專案目錄執行：

```bash
dotnet run
```

請依照本機 SQL Server 環境調整資料庫連線字串，並先建立必要資料表及測試資料。

## 專案目的

透過本專案整合前端介面開發、後端 API 設計、資料庫建模、資料存取、商業邏輯及測試流程，累積全端系統開發經
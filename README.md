# GitHub Copilot SDK 測試專案

這是一個使用 GitHub Copilot SDK 的 .NET 應用程式，展示如何透過 SDK 與 Copilot 進行互動，並監控工具執行過程。

## 專案說明

本專案使用 GitHub Copilot SDK 來建立一個自動化助手，可以根據使用者的指示來執行開發任務。程式會顯示 Copilot 的回應訊息以及工具執行的詳細資訊。

## 功能特色

- ✅ 與 GitHub Copilot 建立會話並進行互動
- 🛠️ 監控工具執行狀態（工具名稱、參數）
- 🔄 顯示工具執行進度
- 📝 即時串流顯示 AI 回應內容
- 🌏 支援繁體中文輸出

## 技術規格

- **.NET 10.0**
- **GitHub Copilot SDK**
- **模型**: Claude Sonnet 4.5

## 前置需求

在執行本專案前，您需要：

1. **安裝 GitHub Copilot CLI**
   ```bash
   # 使用 npm 安裝
   npm install -g @githubnext/github-copilot-cli
   ```
> ⚠️ **注意**: 您必須擁有有效的 GitHub Copilot 訂閱才能使用此功能。

## 使用方法

### 執行程式

```bash
dotnet run
```

### 建置專案

```bash
dotnet build
```

## 程式碼說明

### 主要功能

1. **建立 Copilot 客戶端**: 初始化並啟動 Copilot 客戶端
2. **建立會話**: 設定模型、串流模式和系統訊息
3. **事件監聽**: 監聽以下事件：
   - `AssistantMessageDeltaEvent`: 接收 AI 回應的增量內容
   - `ToolExecutionStartEvent`: 工具開始執行時觸發
   - `ToolExecutionProgressEvent`: 工具執行進度更新
   - `SessionIdleEvent`: 任務完成時觸發

### 當前任務範例

程式預設會執行以下任務：
```
使用 .net core 以 WebApp 建立一個 BMI 計算程式，
同時必須有 MSTEST 單元測試。
建立在 D:\BMIApp 資料夾下。
```

## 自訂任務

若要修改任務內容，請編輯 [Program.cs](Program.cs) 中的 `prompt` 變數：

```csharp
var prompt = "你的任務描述";
```

## 系統提示詞

系統提示詞定義了 Copilot 的行為模式，目前設定為：
- 專業的開發助手
- 根據用戶指示建立或修改程式碼
- 使用繁體中文輸出
- 完成後輸出特定標記

## 授權

此為測試專案，僅供學習和測試使用。

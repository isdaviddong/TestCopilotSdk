using GitHub.Copilot.SDK;

System.Console.OutputEncoding = System.Text.Encoding.UTF8;

var prompt = "使用 .net core 以 WebApp 建立一個 BMI 計算程式，同時必須有 MSTEST 單元測試。建立在 D:\\BMIApp 資料夾下。";

// 建立 Copilot 客戶端
await using var client = new CopilotClient();
await client.StartAsync();

// 建立會話
await using var session = await client.CreateSessionAsync(new SessionConfig
{
    Model = "Claude Sonnet 4.5",
    Streaming = true,
    SystemMessage = new SystemMessageConfig
    {
        Mode = SystemMessageMode.Append,
        Content = BuildSystemPrompt()
    }
});

// 建立完成信號
var completionSource = new TaskCompletionSource();

// 監聽事件
session.On(evt =>
{
    switch (evt)
    {
        case AssistantMessageDeltaEvent delta:
            Console.Write(delta.Data.DeltaContent);
            break;

        case ToolExecutionStartEvent toolStart:
            Console.WriteLine($"\n🛠️ {toolStart.Data.ToolName}");
            Console.WriteLine($"🔧 {toolStart.Data.Arguments}");
            break;

        case ToolExecutionProgressEvent progressEvent:
            Console.WriteLine($"\n🔄 {progressEvent.Data.ProgressMessage}");
            break;
        case SessionIdleEvent:
            Console.WriteLine("\n\n✅ 任務完成！");
            completionSource.TrySetResult(); // 標記完成
            break;
    }
});

// 發送提示詞
await session.SendAsync(new MessageOptions { Prompt = prompt });

// 等待任務完成
await completionSource.Task;

static string BuildSystemPrompt()
{
    return """
    你是一個專業的開發助手。
    請根據用戶的指示，建立或修改程式碼。
    完成後，請輸出：<promise>任務完成！🥇</promise>
    輸出一律使用繁體中文。
    """;
}
# VeryFS.Clients.CSharp

VeryFS 的 C# SDK，用于访问 VeryFS Core HTTP API。

## 定位

该 SDK 面向应用后端、自动化服务和需要把 VeryFS 工作区交给 AI Agent 的
.NET 程序。

## AI 原生能力

- 以统一 API 浏览挂载后的文件树。
- 支持读取文件、查询目录和访问 Core 暴露的 VFS 能力。
- 后续将补齐 manifest、recent、workspace export 和签名请求封装。

## 构建

```powershell
dotnet build src\VeryFS.Client\VeryFS.Client.csproj
```

## 许可证

MIT License。

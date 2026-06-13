<div  align=center>
    <img src="https://raw.githubusercontent.com/HIT-ReFreSH/VeryFS.Clients.CSharp/main/images/logo.svg" width = 30% height = 30%  />
</div>

# VeryFS.Clients.CSharp

![GitHub](https://img.shields.io/github/license/HIT-ReFreSH/VeryFS.Clients.CSharp?style=flat-square)
![GitHub last commit](https://img.shields.io/github/last-commit/HIT-ReFreSH/VeryFS.Clients.CSharp?style=flat-square)
![GitHub repo size](https://img.shields.io/github/repo-size/HIT-ReFreSH/VeryFS.Clients.CSharp?style=flat-square)
![GitHub code size](https://img.shields.io/github/languages/code-size/HIT-ReFreSH/VeryFS.Clients.CSharp?style=flat-square)

[Project Hub](https://github.com/HIT-ReFreSH/VeryFS) | [Call for Contributions](https://github.com/HIT-ReFreSH/VeryFS/blob/main/CALL_FOR_CONTRIBUTIONS.md)

VeryFS 的 C# SDK，用于访问 VeryFS HTTP API。

## 定位

该 SDK 面向应用后端、自动化服务和需要把 VeryFS 工作区交给 AI Agent 的
.NET 程序。

## AI 原生能力

- 以统一 API 浏览挂载后的文件树。
- 支持读取文件、查询目录和访问 Server 暴露的 VFS 能力。
- 后续将补齐 manifest、recent、workspace export 和签名请求封装。

## 构建

```powershell
dotnet build src\VeryFS.Client\VeryFS.Client.csproj
```

## 许可证

MIT License。

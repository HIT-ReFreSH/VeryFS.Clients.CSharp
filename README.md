<div  align=center>
    <img src="https://raw.githubusercontent.com/HIT-ReFreSH/VeryFS.Clients.CSharp/main/images/logo.svg" width = 30% height = 30%  />
</div>

# VeryFS.Clients.CSharp

![GitHub](https://img.shields.io/github/license/HIT-ReFreSH/VeryFS.Clients.CSharp?style=flat-square)
![GitHub last commit](https://img.shields.io/github/last-commit/HIT-ReFreSH/VeryFS.Clients.CSharp?style=flat-square)
![GitHub repo size](https://img.shields.io/github/repo-size/HIT-ReFreSH/VeryFS.Clients.CSharp?style=flat-square)
![GitHub code size](https://img.shields.io/github/languages/code-size/HIT-ReFreSH/VeryFS.Clients.CSharp?style=flat-square)

[Project Hub](https://github.com/HIT-ReFreSH/VeryFS) | [Call for Contributions](https://github.com/HIT-ReFreSH/VeryFS/blob/main/CALL_FOR_CONTRIBUTIONS.md)

C# SDK for the VeryFS HTTP API.

VeryFS is an AI-native virtual filesystem. This client is intended for .NET
applications that need to browse mounted resources, export stable workspaces,
and broker access for AI agents through the VeryFS HTTP API.

## Status

Early MVP. The client targets the current VeryFS Server API and is expected to
evolve with the public API contract.

## Build

```powershell
dotnet build src\VeryFS.Client\VeryFS.Client.csproj
```

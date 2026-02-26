# AGENTS.md

## 项目概述

`zn` 是一组认知 AI 系统原型，使用 C# / .NET 构建。每个功能分支包含独立的控制台应用程序，模拟类人认知处理（感知、记忆、推理、决策、情感、学习），不依赖外部 LLM 或云 AI 服务。

各分支及其 .NET 目标框架：

| 分支 | 项目 | 目标框架 |
|------|------|----------|
| `cursor/ai-4d8f` | Zn.AiSystem | net8.0 |
| `cursor/ai-01c8` | HumanCognitionAI | net9.0 |
| `cursor/ai-729d` | AiSystem | net10.0 |
| `cursor/ai-b573` | ChildDevelopmentAI | net8.0 |

## Cursor Cloud specific instructions

### .NET SDK 安装

.NET SDK 通过 `dotnet-install.sh` 脚本安装到 `/usr/share/dotnet`。已安装 8.0、9.0、10.0 三个版本。`dotnet` 命令已通过 `/usr/local/bin/dotnet` 软链接全局可用，同时 `DOTNET_ROOT` 和 `PATH` 已在 `~/.bashrc` 中配置。

### 构建与运行

所有项目均为控制台应用程序，无 Web 服务、数据库或外部依赖（`ai-b573` 分支除外，它依赖 `Newtonsoft.Json`）。

```bash
# 切换到目标分支后
dotnet restore
dotnet build
dotnet run
```

### 已知问题

- 分支 `cursor/ai-729d`（AiSystem, net10.0）存在预置的编译错误（CS0051: 类型可访问性不一致），这是代码问题而非环境问题。
- 所有应用为交互式控制台程序，从 stdin 读取输入。自动化测试时需通过管道提供输入（如 `echo "input" | dotnet run`）。

### 无需的基础设施

无数据库、Docker、外部 API、消息队列或 CI/CD 流水线。所有持久化使用本地 JSON 文件。

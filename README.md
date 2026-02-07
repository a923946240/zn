# 类人认知系统 (Human-like Cognitive System)

基于认知科学理论构建的类人认知 AI 系统，整合七大认知维度，模拟人类认知处理的完整流水线。

## 系统架构

```
                         ┌─────────────────────┐
                         │    CognitiveAgent    │
                         │   (认知代理-核心整合) │
                         └──────────┬──────────┘
                                    │
        ┌───────┬───────┬───────┬───┴───┬───────┬───────┬───────┐
        ▼       ▼       ▼       ▼       ▼       ▼       ▼       ▼
    ┌───────┐┌──────┐┌──────┐┌──────┐┌──────┐┌──────┐┌──────┐┌──────┐
    │ 感知  ││ 记忆 ││ 认知 ││ 认知 ││ 情感 ││ 元认 ││ 社会 ││ 发展 │
    │ 系统  ││ 系统 ││ 处理 ││ 维度 ││ 系统 ││ 知   ││ 认知 ││ 系统 │
    │       ││      ││ 核心 ││      ││      ││      ││      ││      │
    └───────┘└──────┘└──────┘└──────┘└──────┘└──────┘└──────┘└──────┘
```

### 处理流水线

```
输入 → 感知 → 记忆编码 → 认知处理 → 认知维度 → 情感反应 → 元认知监控 → 社会评估 → 决策输出
```

## 七大维度

### 1. 基础维度

| 模块 | 核心机制 |
|------|----------|
| **记忆系统** | 工作记忆 (7±2容量限制)、长期记忆 (情景/语义/程序性)、海马体模型、Hebbian学习、艾宾浩斯遗忘曲线、知识图谱索引 |
| **决策系统** | 价值评估、类比推理、因果推理、归纳与演绎、多目标校衡、前景理论风险计算 |
| **认知处理核心** | 注意力管理、抽象推理、模式识别、认知负荷管理 |

### 2. 感知维度

- **神经可塑性**: Hebbian学习 + 敏感期窗口 + 突触修剪
- **预测性感知**: 自上而下预测 + 预测误差最小化
- **注意力资源**: 有限资源分配 + 疲劳与恢复周期
- **多模态融合**: 跨模态对齐 + 一致性检测

### 3. 认知维度

- **大五人格模型**: 开放性/尽责性/外向性/宜人性/神经质 + 特质动态演化
- **马斯洛需求层次**: 生理/安全/归属/尊重/自我实现
- **认知偏差**: 确认偏误、可得性偏误、锚定效应、乐观偏误
- **情境-特质互动**: 环境因素调节人格表达

### 4. 情感维度

- **情绪模型**: 效价-唤醒度二维模型 + 8种基本情绪
- **动机系统**: 目标管理 + 紧迫度/重要性排序
- **情绪调节**: 认知重评/表达抑制/注意力转移/接受
- **情绪感染**: 社会情绪传播 + 文化情绪规范

### 5. 元认知维度

- **元认知监控**: 过程-结果监控 + 信心校准
- **自我模型**: 自我概念/效能/认同 + 价值观系统
- **意识模拟**: 全局工作空间理论 + 意识层级
- **执行控制**: 策略选择 + 抑制控制 + 错误检测

### 6. 社会维度

- **心理理论 (ToM)**: 推断他人信念与意图
- **BDI推理**: 信念-愿望-意图模型
- **道德判断**: 基于道德基础理论 (关怀/公平/忠诚/权威/圣洁)
- **共情能力**: 认知共情 + 情感共情 + 准确性评估
- **社会学习**: 观察模仿 + 互动信任更新

### 7. 发展维度

- **皮亚杰发展阶段**: 感知运动期 → 前运算期 → 具体运算期 → 形式运算期
- **概念学习**: 层次构建 + 实例归纳 + 概念区分
- **文化内化**: 文化规范习得 + 社会规范应用
- **模式发现**: 经验中的规律提取
- **奖励学习**: TD学习风格的预测误差学习

## 项目结构

```
HumanCognitionAI/
├── HumanCognitionAI.sln                    # 解决方案
├── src/
│   ├── HumanCognitionAI.Core/              # 核心库
│   │   ├── Common/
│   │   │   └── CognitiveEvent.cs           # 公共类型/接口/枚举
│   │   ├── Foundation/
│   │   │   ├── Memory/MemorySystem.cs      # 记忆系统
│   │   │   ├── Decision/DecisionSystem.cs  # 决策系统
│   │   │   └── Processing/CognitiveProcessor.cs # 认知处理核心
│   │   ├── Perception/PerceptionSystem.cs  # 感知系统
│   │   ├── Cognition/CognitionSystem.cs    # 认知维度
│   │   ├── Emotion/EmotionSystem.cs        # 情感系统
│   │   ├── MetaCognition/MetaCognitionSystem.cs # 元认知系统
│   │   ├── Social/SocialCognitionSystem.cs # 社会认知系统
│   │   ├── Development/DevelopmentSystem.cs # 发展系统
│   │   └── CognitiveAgent.cs              # 认知代理(主整合器)
│   └── HumanCognitionAI.Demo/             # 演示程序
│       └── Program.cs                      # 演示入口
└── README.md
```

## 快速开始

### 环境要求

- .NET 9.0 SDK

### 运行演示

```bash
dotnet run --project src/HumanCognitionAI.Demo
```

### 基本使用

```csharp
using HumanCognitionAI.Core;

// 创建认知代理
var agent = new CognitiveAgent();

// 设置人格 (大五人格: 开放性, 尽责性, 外向性, 宜人性, 神经质)
agent.SetPersonality(0.8, 0.7, 0.6, 0.7, 0.2);

// 注入知识
agent.InjectKnowledge("机器学习是AI的子领域", ["AI", "ML"], 0.8);

// 注入文化规范
agent.InjectCulture("礼貌", "交流时保持礼貌和尊重");

// 处理输入
var response = await agent.ProcessAsync("我想学习人工智能");
Console.WriteLine(response.ToFormattedString());

// 带情感的输入
var emotionalResponse = await agent.ProcessWithEmotionAsync(
    "完成了一个挑战!", emotionalValence: 0.8, arousal: 0.6);

// 社交情境输入
var socialResponse = await agent.ProcessSocialAsync(
    "朋友需要帮助", agentId: "朋友小王", trustLevel: 0.8);

// 查看系统状态
var state = agent.GetSystemState();

// 记忆检索
var memories = agent.Memory.Retrieve("AI");

// 因果推理
agent.Decision.LearnCausalRelation("学习", "能力提升");
var effects = agent.Decision.CausalReasoning("学习");
```

## 理论基础

| 理论 | 应用模块 |
|------|----------|
| 工作记忆模型 (Baddeley) | 记忆系统 |
| Hebbian学习 | 记忆系统、感知系统 |
| 艾宾浩斯遗忘曲线 | 记忆系统 |
| 前景理论 (Kahneman & Tversky) | 决策系统 |
| 全局工作空间理论 (Baars) | 元认知系统 |
| 大五人格模型 (Costa & McCrae) | 认知维度 |
| 马斯洛需求层次 | 认知维度 |
| 皮亚杰认知发展阶段 | 发展系统 |
| 道德基础理论 (Haidt) | 社会认知 |
| 心理理论 (Theory of Mind) | 社会认知 |
| BDI模型 (Bratman) | 社会认知 |
| 效价-唤醒度模型 (Russell) | 情感系统 |
| 躯体标记假说 (Damasio) | 决策系统 |

## 许可证

MIT License

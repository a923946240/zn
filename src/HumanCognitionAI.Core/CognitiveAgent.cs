namespace HumanCognitionAI.Core;

using HumanCognitionAI.Core.Common;
using HumanCognitionAI.Core.Foundation.Memory;
using HumanCognitionAI.Core.Foundation.Decision;
using HumanCognitionAI.Core.Foundation.Processing;
using HumanCognitionAI.Core.Perception;
using HumanCognitionAI.Core.Cognition;
using HumanCognitionAI.Core.Emotion;
using HumanCognitionAI.Core.MetaCognition;
using HumanCognitionAI.Core.Social;
using HumanCognitionAI.Core.Development;

/// <summary>
/// 认知代理 - 类人认知系统的核心整合器
/// 
/// 整合七大维度:
/// 1. 基础维度: 记忆系统 + 决策系统 + 认知处理核心
/// 2. 感知维度: 神经可塑性 + 预测性感知 + 注意力管理
/// 3. 认知维度: 需求层次 + 大五人格 + 认知偏差
/// 4. 情感维度: 情绪系统 + 动机驱动 + 情绪调节
/// 5. 元认知维度: 元认知监控 + 自我模型 + 意识模拟
/// 6. 社会维度: 社会认知 + 道德判断 + 共情能力
/// 7. 发展维度: 发展阶段 + 概念学习 + 文化内化
/// 
/// 处理流水线:
/// 感知 -> 记忆编码 -> 认知处理 -> 情感反应 -> 元认知监控 -> 社会评估 -> 决策输出
/// </summary>
public class CognitiveAgent
{
    // ============= 七大子系统 =============
    public MemorySystem Memory { get; } = new();
    public DecisionSystem Decision { get; } = new();
    public CognitiveProcessor Processor { get; } = new();
    public PerceptionSystem Perception { get; } = new();
    public CognitionSystem Cognition { get; } = new();
    public EmotionSystem Emotion { get; } = new();
    public MetaCognitionSystem MetaCognition { get; } = new();
    public SocialCognitionSystem Social { get; } = new();
    public DevelopmentSystem Development { get; } = new();

    // ============= 全局上下文 =============
    public CognitiveContext Context { get; } = new();

    // 处理循环计数
    private int _cycleCount;

    // 所有模块列表 (按处理顺序)
    private readonly List<ICognitiveModule> _pipeline;

    public CognitiveAgent()
    {
        _pipeline =
        [
            Perception,
            Memory,
            Processor,
            Cognition,
            Emotion,
            MetaCognition,
            Social,
            Development,
            Decision
        ];
    }

    #region 核心处理流水线

    /// <summary>
    /// 处理输入 - 完整认知处理流水线
    /// 
    /// 流程: 感知 -> 记忆 -> 认知处理 -> 认知维度 -> 情感 -> 元认知 -> 社会 -> 发展 -> 决策
    /// </summary>
    public async Task<CognitiveResponse> ProcessAsync(string input, Dictionary<string, object>? metadata = null)
    {
        _cycleCount++;
        Context.ProcessingLog.Clear();
        Context.Log("Agent", $"=== 认知循环 #{_cycleCount} 开始 ===");
        Context.Log("Agent", $"输入: {input}");

        // 构建初始事件
        var currentEvent = new CognitiveEvent
        {
            EventType = "input",
            Source = "外部",
            Priority = 0.5,
            Data = new()
            {
                ["content"] = input,
                ["metadata"] = metadata ?? new Dictionary<string, object>()
            }
        };

        var moduleOutputs = new Dictionary<string, CognitiveEvent>();

        // 依次通过处理流水线
        foreach (var module in _pipeline)
        {
            try
            {
                var result = await module.ProcessAsync(currentEvent);
                if (result != null)
                {
                    moduleOutputs[module.Name] = result;
                    Context.Log(module.Name, result.ToString());

                    // 传递情感信息: 构建新事件传递给下一模块
                    var nextData = new Dictionary<string, object>(result.Data)
                    {
                        ["content"] = input // 保持原始输入
                    };
                    currentEvent = new CognitiveEvent
                    {
                        EventType = result.EventType,
                        Source = result.Source,
                        Priority = result.Priority,
                        EmotionalValence = result.EmotionalValence,
                        ArousalLevel = result.ArousalLevel,
                        Data = nextData
                    };
                }
            }
            catch (Exception ex)
            {
                Context.Log(module.Name, $"处理异常: {ex.Message}");
            }
        }

        // 更新全局上下文
        UpdateContext(moduleOutputs);

        // 构建响应
        var response = BuildResponse(input, moduleOutputs);

        Context.Log("Agent", $"=== 认知循环 #{_cycleCount} 完成 ===");

        return response;
    }

    /// <summary>处理带情感标记的输入</summary>
    public async Task<CognitiveResponse> ProcessWithEmotionAsync(
        string input, double emotionalValence = 0, double arousal = 0.3)
    {
        return await ProcessAsync(input, new Dictionary<string, object>
        {
            ["emotional_valence"] = emotionalValence,
            ["arousal"] = arousal
        });
    }

    /// <summary>处理社交输入</summary>
    public async Task<CognitiveResponse> ProcessSocialAsync(
        string input, string agentId, double trustLevel = 0.5)
    {
        Social.UpdateTrust(agentId, trustLevel - 0.5); // 相对于默认值调整
        return await ProcessAsync(input, new Dictionary<string, object>
        {
            ["agent"] = agentId,
            ["social_context"] = true
        });
    }

    #endregion

    #region 上下文与响应构建

    /// <summary>更新全局认知上下文</summary>
    private void UpdateContext(Dictionary<string, CognitiveEvent> outputs)
    {
        // 从感知模块更新注意力
        if (outputs.TryGetValue("感知系统", out var perception))
        {
            Context.AttentionFocus = perception.Data.GetValueOrDefault("content", "")?.ToString() ?? "";
        }

        // 从情感模块更新情绪
        if (outputs.TryGetValue("情感系统", out var emotion))
        {
            Context.CurrentEmotion = new EmotionState
            {
                Valence = emotion.EmotionalValence,
                Arousal = emotion.ArousalLevel,
                Intensity = Convert.ToDouble(emotion.Data.GetValueOrDefault("intensity", 0.0)),
                DominantEmotion = Enum.TryParse<EmotionType>(
                    emotion.Data.GetValueOrDefault("dominant_emotion", "")?.ToString(),
                    out var et) ? et : EmotionType.Neutral
            };
        }

        // 从认知维度更新动机
        if (outputs.TryGetValue("认知维度", out var cognition))
        {
            Context.MotivationLevel = Convert.ToDouble(cognition.Data.GetValueOrDefault("motivation", 0.5));
        }

        // 从元认知更新置信度
        if (outputs.TryGetValue("元认知系统", out var meta))
        {
            Context.Confidence = Convert.ToDouble(meta.Data.GetValueOrDefault("calibrated_confidence", 0.5));
            Context.CognitiveLoad = Convert.ToDouble(
                outputs.GetValueOrDefault("认知处理核心")?.Data.GetValueOrDefault("cognitive_load", 0.0) ?? 0.0);
        }

        // 从发展模块更新阶段
        if (outputs.TryGetValue("发展系统", out var dev))
        {
            if (Enum.TryParse<DevelopmentStage>(
                dev.Data.GetValueOrDefault("stage", "")?.ToString(),
                out var stage))
            {
                Context.Stage = stage;
            }
        }
    }

    /// <summary>构建认知响应</summary>
    private CognitiveResponse BuildResponse(string input, Dictionary<string, CognitiveEvent> outputs)
    {
        // 从决策模块获取决策结果
        var decisionText = outputs.TryGetValue("决策系统", out var dec)
            ? dec.Data.GetValueOrDefault("decision", "")?.ToString() ?? ""
            : "未产生明确决策";

        // 元认知反思
        var reflection = MetaCognition.SelfReflect();

        // 综合所有模块输出生成响应描述
        var responseText = GenerateNarrative(input, outputs);

        return new CognitiveResponse
        {
            Input = input,
            Decision = decisionText,
            Emotion = Context.CurrentEmotion,
            Confidence = Context.Confidence,
            MotivationLevel = Context.MotivationLevel,
            DevelopmentStage = Context.Stage,
            Reflection = reflection,
            Narrative = responseText,
            ProcessingLog = [.. Context.ProcessingLog],
            ModuleStates = _pipeline.ToDictionary(m => m.Name, m => m.GetState()),
            CycleNumber = _cycleCount
        };
    }

    /// <summary>生成认知叙事 - 以自然语言描述认知过程</summary>
    private string GenerateNarrative(string input, Dictionary<string, CognitiveEvent> outputs)
    {
        var parts = new List<string>
        {
            $"[认知叙事] 接收到输入: \"{input}\""
        };

        // 感知层
        if (outputs.TryGetValue("感知系统", out var p))
        {
            var surprising = p.Data.GetValueOrDefault("is_surprising", false);
            parts.Add(Convert.ToBoolean(surprising)
                ? "  感知: 检测到意外信息,提高警觉"
                : "  感知: 信息符合预期,正常处理");
        }

        // 记忆层
        if (outputs.TryGetValue("记忆系统", out var m))
        {
            var wmCount = m.Data.GetValueOrDefault("working_memory_count", 0);
            parts.Add($"  记忆: 工作记忆中有 {wmCount} 项活跃内容");
        }

        // 情感层
        parts.Add($"  情感: {Context.CurrentEmotion}");

        // 认知层
        parts.Add($"  认知: 动机水平={Context.MotivationLevel:F2}, 置信度={Context.Confidence:F2}");

        // 社会层
        if (outputs.TryGetValue("社会认知系统", out var s))
        {
            var judgment = s.Data.GetValueOrDefault("moral_judgment", "")?.ToString() ?? "";
            if (!string.IsNullOrEmpty(judgment))
                parts.Add($"  社会: {judgment}");
        }

        // 决策层
        if (outputs.TryGetValue("决策系统", out var d))
        {
            parts.Add($"  决策: {d.Data.GetValueOrDefault("decision", "")}");
        }

        // 发展层
        parts.Add($"  发展: 当前阶段={Context.Stage}");

        return string.Join("\n", parts);
    }

    #endregion

    #region 系统管理

    /// <summary>获取所有模块的综合状态</summary>
    public Dictionary<string, Dictionary<string, object>> GetSystemState()
    {
        return _pipeline.ToDictionary(m => m.Name, m => m.GetState());
    }

    /// <summary>重置所有模块</summary>
    public void Reset()
    {
        foreach (var module in _pipeline)
            module.Reset();
        _cycleCount = 0;
    }

    /// <summary>获取处理循环计数</summary>
    public int GetCycleCount() => _cycleCount;

    /// <summary>向系统注入知识</summary>
    public void InjectKnowledge(string content, IEnumerable<string> tags, double importance = 0.5)
    {
        Memory.Encode(content, MemoryType.Semantic, tags, importance);
        foreach (var tag in tags)
        {
            Decision.LearnCausalRelation(tag, content);
        }
    }

    /// <summary>向系统注入文化知识</summary>
    public void InjectCulture(string norm, string description)
    {
        Development.LearnCulture(norm, description);
    }

    /// <summary>设置人格特质</summary>
    public void SetPersonality(double openness, double conscientiousness,
        double extraversion, double agreeableness, double neuroticism)
    {
        Cognition.SetPersonality(openness, conscientiousness, extraversion, agreeableness, neuroticism);
    }

    #endregion
}

/// <summary>
/// 认知响应 - 认知处理的完整输出
/// </summary>
public class CognitiveResponse
{
    /// <summary>原始输入</summary>
    public string Input { get; init; } = string.Empty;

    /// <summary>决策结果</summary>
    public string Decision { get; init; } = string.Empty;

    /// <summary>当前情绪状态</summary>
    public EmotionState Emotion { get; init; } = new();

    /// <summary>置信度</summary>
    public double Confidence { get; init; }

    /// <summary>动机水平</summary>
    public double MotivationLevel { get; init; }

    /// <summary>发展阶段</summary>
    public DevelopmentStage DevelopmentStage { get; init; }

    /// <summary>元认知反思</summary>
    public string Reflection { get; init; } = string.Empty;

    /// <summary>认知叙事</summary>
    public string Narrative { get; init; } = string.Empty;

    /// <summary>处理日志</summary>
    public List<string> ProcessingLog { get; init; } = [];

    /// <summary>各模块状态</summary>
    public Dictionary<string, Dictionary<string, object>> ModuleStates { get; init; } = [];

    /// <summary>循环编号</summary>
    public int CycleNumber { get; init; }

    /// <summary>格式化输出</summary>
    public string ToFormattedString()
    {
        return $"""
            ╔══════════════════════════════════════════════════════╗
            ║           类人认知系统 - 处理报告 #{CycleNumber,-5}              ║
            ╠══════════════════════════════════════════════════════╣
            ║ 输入: {Truncate(Input, 46),-46} ║
            ╠══════════════════════════════════════════════════════╣
            ║ 决策: {Truncate(Decision, 46),-46} ║
            ║ 情绪: {Truncate(Emotion.ToString(), 46),-46} ║
            ║ 置信: {Confidence,-46:F3} ║
            ║ 动机: {MotivationLevel,-46:F3} ║
            ║ 阶段: {DevelopmentStage,-46} ║
            ╠══════════════════════════════════════════════════════╣
            ║ 认知叙事:                                           ║
            {FormatNarrative()}╠══════════════════════════════════════════════════════╣
            ║ 元认知反思:                                         ║
            {FormatReflection()}╚══════════════════════════════════════════════════════╝
            """;
    }

    private string FormatNarrative()
    {
        var lines = Narrative.Split('\n');
        return string.Join("", lines.Select(l => $"║ {Truncate(l, 52),-52} ║\n"));
    }

    private string FormatReflection()
    {
        var lines = Reflection.Split('\n');
        return string.Join("", lines.Select(l => $"║ {Truncate(l, 52),-52} ║\n"));
    }

    private static string Truncate(string s, int maxLength)
    {
        if (string.IsNullOrEmpty(s)) return "";
        return s.Length <= maxLength ? s : s[..(maxLength - 3)] + "...";
    }
}

namespace HumanCognitionAI.Core.MetaCognition;

using HumanCognitionAI.Core.Common;

/// <summary>
/// 意识层级
/// </summary>
public enum ConsciousnessLevel
{
    Unconscious,        // 无意识 (自动化处理)
    Preconscious,       // 前意识 (可激活)
    Conscious,          // 意识 (当前觉知)
    SelfReflective      // 自我反思 (元认知)
}

/// <summary>
/// 自我模型
/// </summary>
public class SelfModel
{
    /// <summary>自我概念</summary>
    public Dictionary<string, double> SelfConcepts { get; } = new()
    {
        ["能力评估"] = 0.5,
        ["自我效能"] = 0.5,
        ["身份认同"] = 0.5,
        ["自尊"] = 0.5
    };

    /// <summary>偏好与价值观</summary>
    public Dictionary<string, double> Values { get; } = new()
    {
        ["真实性"] = 0.7,
        ["公正性"] = 0.6,
        ["效率"] = 0.5,
        ["创造性"] = 0.5
    };

    /// <summary>自我叙事 (身份故事)</summary>
    public List<string> SelfNarrative { get; } = [];

    /// <summary>更新自我概念</summary>
    public void UpdateSelfConcept(string aspect, double feedback)
    {
        if (SelfConcepts.ContainsKey(aspect))
        {
            // 缓慢整合反馈
            SelfConcepts[aspect] = SelfConcepts[aspect] * 0.8 + feedback * 0.2;
        }
    }
}

/// <summary>
/// 元认知维度系统 - 实现元认知监控、自我模型、意识模拟
/// 
/// 核心机制:
/// - 元认知监控: 对自身认知过程的监控与评估
/// - 自我模型: 自我概念、自我效能、身份认同
/// - 意识模拟: 全局工作空间理论 + 意识层级
/// - 执行控制: 抑制控制、策略选择、认知灵活性
/// - 信心校准: 对自身判断的置信度评估
/// - 错误检测: 监控认知过程中的错误
/// - 知晓感判断: 判断自己是否"知道"某事
/// - 能力评估: 评估自身能力边界
/// - 意识报告机制: 对内部状态的可报告性
/// </summary>
public class MetaCognitionSystem : ICognitiveModule
{
    public string Name => "元认知系统";

    // 自我模型
    private readonly SelfModel _selfModel = new();

    // 当前意识层级
    private ConsciousnessLevel _consciousnessLevel = ConsciousnessLevel.Conscious;

    // 元认知监控: 过程-结果对
    private readonly List<(string Process, double ExpectedOutcome, double ActualOutcome)> _monitoringLog = [];

    // 错误检测记录
    private readonly List<(string Error, DateTime DetectedAt, string Correction)> _errorLog = [];

    // 认知策略库
    private readonly Dictionary<string, double> _strategies = new()
    {
        ["分析推理"] = 0.5,
        ["直觉判断"] = 0.5,
        ["类比思维"] = 0.5,
        ["系统思维"] = 0.5,
        ["创造思维"] = 0.5
    };

    // 全局工作空间 (意识内容)
    private readonly Queue<string> _globalWorkspace = new();
    private const int WorkspaceCapacity = 5;

    #region 元认知监控

    /// <summary>监控认知过程 - 记录预期与实际结果</summary>
    public void Monitor(string process, double expectedOutcome, double actualOutcome)
    {
        _monitoringLog.Add((process, expectedOutcome, actualOutcome));

        // 如果偏差过大,触发错误检测
        var error = Math.Abs(expectedOutcome - actualOutcome);
        if (error > 0.3)
        {
            DetectError($"过程'{process}'预期偏差过大: 预期={expectedOutcome:F2}, 实际={actualOutcome:F2}");
        }

        // 更新策略效能
        UpdateStrategyEfficiency(process, 1.0 - error);
    }

    /// <summary>信心校准 - 评估判断的置信度</summary>
    public double CalibrateConfidence(double rawConfidence)
    {
        if (_monitoringLog.Count < 3) return rawConfidence;

        // 基于历史校准: 如果过去经常过于自信,降低置信度
        var recentLogs = _monitoringLog.TakeLast(10);
        var avgOverconfidence = recentLogs.Average(l => l.ExpectedOutcome - l.ActualOutcome);

        var calibrated = rawConfidence - avgOverconfidence * 0.5;
        return Math.Clamp(calibrated, 0, 1);
    }

    /// <summary>知晓感判断 (Feeling of Knowing)</summary>
    public (bool Knows, double Confidence) JudgeKnowing(string topic)
    {
        // 基于自我模型的能力评估
        var selfEfficacy = _selfModel.SelfConcepts["自我效能"];
        var abilityEstimate = _selfModel.SelfConcepts["能力评估"];

        var confidence = (selfEfficacy + abilityEstimate) / 2;

        // 校准
        confidence = CalibrateConfidence(confidence);

        return (confidence > 0.4, confidence);
    }

    #endregion

    #region 错误检测与修正

    /// <summary>检测错误</summary>
    public void DetectError(string errorDescription)
    {
        var correction = GenerateCorrection(errorDescription);
        _errorLog.Add((errorDescription, DateTime.UtcNow, correction));

        // 错误影响自我效能
        _selfModel.UpdateSelfConcept("自我效能", -0.1);
    }

    /// <summary>生成纠正建议</summary>
    private string GenerateCorrection(string error)
    {
        if (error.Contains("偏差"))
            return "建议: 采用更保守的估计策略";
        if (error.Contains("超载"))
            return "建议: 减少同时处理的任务数量";
        return "建议: 重新评估当前方法";
    }

    #endregion

    #region 执行控制

    /// <summary>选择最优认知策略</summary>
    public string SelectStrategy(string taskType)
    {
        var bestStrategy = _strategies.OrderByDescending(s => s.Value).First();

        // 任务类型影响策略选择
        var strategy = taskType.ToLowerInvariant() switch
        {
            var t when t.Contains("分析") => "分析推理",
            var t when t.Contains("创造") || t.Contains("创新") => "创造思维",
            var t when t.Contains("类比") || t.Contains("相似") => "类比思维",
            var t when t.Contains("系统") || t.Contains("复杂") => "系统思维",
            _ => bestStrategy.Key
        };

        return strategy;
    }

    /// <summary>更新策略效率</summary>
    private void UpdateStrategyEfficiency(string process, double efficiency)
    {
        foreach (var key in _strategies.Keys.ToList())
        {
            if (process.Contains(key, StringComparison.OrdinalIgnoreCase))
            {
                _strategies[key] = _strategies[key] * 0.8 + efficiency * 0.2;
            }
        }
    }

    /// <summary>抑制控制 - 抑制不适当的反应</summary>
    public bool InhibitResponse(string response, string context)
    {
        // 基于自我模型的价值观判断是否需要抑制
        var truthValue = _selfModel.Values.GetValueOrDefault("真实性", 0.5);
        var fairnessValue = _selfModel.Values.GetValueOrDefault("公正性", 0.5);

        // 简化的抑制判断
        var shouldInhibit = response.Contains("攻击") || response.Contains("欺骗");
        return shouldInhibit && (truthValue + fairnessValue) / 2 > 0.5;
    }

    #endregion

    #region 意识模拟 (全局工作空间理论)

    /// <summary>将内容广播到全局工作空间</summary>
    public void BroadcastToConsciousness(string content)
    {
        if (_globalWorkspace.Count >= WorkspaceCapacity)
            _globalWorkspace.Dequeue();

        _globalWorkspace.Enqueue(content);
        _consciousnessLevel = ConsciousnessLevel.Conscious;
    }

    /// <summary>获取当前意识内容</summary>
    public List<string> GetConsciousContent() => [.. _globalWorkspace];

    /// <summary>自我反思 - 进入元认知层级</summary>
    public string SelfReflect()
    {
        _consciousnessLevel = ConsciousnessLevel.SelfReflective;

        var consciousContent = string.Join(", ", _globalWorkspace);
        var recentErrors = _errorLog.TakeLast(3).Select(e => e.Error);
        var topStrategy = _strategies.OrderByDescending(s => s.Value).First();

        var reflection = $"自我反思报告:\n" +
            $"  意识内容: [{consciousContent}]\n" +
            $"  自我效能: {_selfModel.SelfConcepts["自我效能"]:F2}\n" +
            $"  最佳策略: {topStrategy.Key} (效率={topStrategy.Value:F2})\n" +
            $"  近期错误: {string.Join("; ", recentErrors)}\n" +
            $"  监控记录: {_monitoringLog.Count}条";

        // 自我反思提升自我觉知
        _selfModel.SelfNarrative.Add($"[{DateTime.UtcNow:HH:mm:ss}] {reflection}");

        return reflection;
    }

    #endregion

    #region ICognitiveModule

    public async Task<CognitiveEvent?> ProcessAsync(CognitiveEvent input)
    {
        await Task.CompletedTask;

        var content = input.Data.TryGetValue("content", out var c) ? c?.ToString() ?? "" : "";

        // 广播到意识
        BroadcastToConsciousness(content);

        // 元认知监控
        Monitor("input_processing", input.Priority, input.Priority * 0.9 + 0.1);

        // 选择策略
        var strategy = SelectStrategy(content);

        // 信心校准
        var confidence = CalibrateConfidence(input.Priority);

        // 知晓感判断
        var (knows, knowConfidence) = JudgeKnowing(content);

        return new CognitiveEvent
        {
            EventType = "metacognition_processed",
            Source = Name,
            Priority = confidence,
            Data = new()
            {
                ["content"] = content,
                ["consciousness_level"] = _consciousnessLevel.ToString(),
                ["selected_strategy"] = strategy,
                ["calibrated_confidence"] = confidence,
                ["knows_topic"] = knows,
                ["know_confidence"] = knowConfidence,
                ["self_efficacy"] = _selfModel.SelfConcepts["自我效能"],
                ["workspace_items"] = _globalWorkspace.Count,
                ["error_count"] = _errorLog.Count
            }
        };
    }

    public Dictionary<string, object> GetState()
    {
        var state = new Dictionary<string, object>
        {
            ["consciousness_level"] = _consciousnessLevel.ToString(),
            ["workspace_items"] = _globalWorkspace.Count,
            ["monitoring_records"] = _monitoringLog.Count,
            ["error_count"] = _errorLog.Count
        };

        foreach (var (concept, value) in _selfModel.SelfConcepts)
            state[$"self_{concept}"] = value;

        foreach (var (strategy, efficiency) in _strategies)
            state[$"strategy_{strategy}"] = efficiency;

        return state;
    }

    public void Reset()
    {
        _consciousnessLevel = ConsciousnessLevel.Conscious;
        _globalWorkspace.Clear();
        _monitoringLog.Clear();
        _errorLog.Clear();
    }

    #endregion

    /// <summary>获取自我模型</summary>
    public SelfModel GetSelfModel() => _selfModel;
}

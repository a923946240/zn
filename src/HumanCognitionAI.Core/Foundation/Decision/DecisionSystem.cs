namespace HumanCognitionAI.Core.Foundation.Decision;

using HumanCognitionAI.Core.Common;

/// <summary>
/// 决策选项
/// </summary>
public class DecisionOption
{
    /// <summary>选项描述</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>预期价值 (-1 到 1)</summary>
    public double ExpectedValue { get; set; }

    /// <summary>风险系数 (0-1)</summary>
    public double Risk { get; set; }

    /// <summary>情感权重</summary>
    public double EmotionalWeight { get; set; }

    /// <summary>社会影响因子</summary>
    public double SocialImpact { get; set; }

    /// <summary>最终得分</summary>
    public double FinalScore { get; set; }
}

/// <summary>
/// 决策系统 - 实现价值评估、推理引擎、多目标校衡、风险计算
/// 
/// 核心机制:
/// - 价值评估: 综合期望值与情感加权
/// - 类比推理: 基于过去类似情境的决策
/// - 因果推理: 分析因果链进行推断
/// - 多目标校衡: 帕累托最优决策
/// - 风险计算: 基于前景理论的风险评估
/// - 归纳与演绎: 双向推理能力
/// </summary>
public class DecisionSystem : ICognitiveModule
{
    public string Name => "决策系统";

    // 风险偏好系数 (0=风险规避, 0.5=中性, 1=风险追求)
    private double _riskPreference = 0.3;

    // 情感对决策的影响权重
    private double _emotionWeight = 0.3;

    // 决策历史
    private readonly List<(string Decision, double Outcome)> _decisionHistory = [];

    // 因果知识库
    private readonly Dictionary<string, List<string>> _causalKnowledge = [];

    #region 价值评估

    /// <summary>评估单个选项的综合价值</summary>
    public double EvaluateValue(DecisionOption option, EmotionState emotion)
    {
        // 基础期望值
        var baseValue = option.ExpectedValue;

        // 情感调节 (躯体标记假说)
        var emotionalAdjustment = option.EmotionalWeight * emotion.Valence * _emotionWeight;

        // 风险调节 (前景理论: 损失厌恶)
        var riskAdjustment = option.Risk > 0.5
            ? -option.Risk * (1.0 - _riskPreference) * 2.25  // 损失权重约为收益的2.25倍
            : option.Risk * _riskPreference;

        // 社会影响
        var socialAdjustment = option.SocialImpact * 0.2;

        option.FinalScore = baseValue + emotionalAdjustment + riskAdjustment + socialAdjustment;
        return option.FinalScore;
    }

    /// <summary>多目标决策 - 从多个选项中选择最优</summary>
    public DecisionOption Decide(List<DecisionOption> options, EmotionState emotion)
    {
        foreach (var option in options)
        {
            EvaluateValue(option, emotion);
        }

        // 选择得分最高的选项
        var best = options.OrderByDescending(o => o.FinalScore).First();

        _decisionHistory.Add((best.Description, best.FinalScore));
        return best;
    }

    #endregion

    #region 推理引擎

    /// <summary>类比推理 - 基于历史相似决策</summary>
    public double AnalogicalReasoning(string situation)
    {
        var similar = _decisionHistory
            .Where(d => d.Decision.Contains(situation, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (similar.Count == 0) return 0.5; // 无先例,中性评估

        return similar.Average(d => d.Outcome);
    }

    /// <summary>因果推理 - 分析因果链</summary>
    public List<string> CausalReasoning(string cause)
    {
        var effects = new List<string>();
        var visited = new HashSet<string>();
        var queue = new Queue<string>();
        queue.Enqueue(cause);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!visited.Add(current)) continue;

            if (_causalKnowledge.TryGetValue(current, out var directEffects))
            {
                effects.AddRange(directEffects);
                foreach (var effect in directEffects)
                    queue.Enqueue(effect);
            }
        }

        return effects;
    }

    /// <summary>添加因果知识</summary>
    public void LearnCausalRelation(string cause, string effect)
    {
        if (!_causalKnowledge.TryGetValue(cause, out var effects))
        {
            effects = [];
            _causalKnowledge[cause] = effects;
        }
        if (!effects.Contains(effect))
            effects.Add(effect);
    }

    /// <summary>归纳推理 - 从多个实例归纳规律</summary>
    public string InductiveReasoning(List<string> observations)
    {
        if (observations.Count == 0) return "无足够观察数据";

        // 简化的归纳: 找出共同模式
        var words = observations
            .SelectMany(o => o.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .GroupBy(w => w.ToLowerInvariant())
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Select(g => g.Key);

        return $"归纳规律: 关键因素包含 [{string.Join(", ", words)}]";
    }

    /// <summary>演绎推理 - 从规则推导结论</summary>
    public string DeductiveReasoning(string rule, string premise)
    {
        // 如果规则模式匹配,应用推导
        if (rule.Contains("如果") && rule.Contains("那么"))
        {
            var parts = rule.Split("那么");
            var condition = parts[0].Replace("如果", "").Trim();

            if (premise.Contains(condition, StringComparison.OrdinalIgnoreCase))
            {
                return $"推导结论: {parts[1].Trim()}";
            }
        }

        return "前提不满足规则条件,无法推导";
    }

    #endregion

    #region ICognitiveModule

    public async Task<CognitiveEvent?> ProcessAsync(CognitiveEvent input)
    {
        await Task.CompletedTask;

        var content = input.Data.TryGetValue("content", out var c) ? c?.ToString() ?? "" : "";
        var emotion = new EmotionState
        {
            Valence = input.EmotionalValence,
            Arousal = input.ArousalLevel
        };

        // 构建默认决策选项
        var options = new List<DecisionOption>
        {
            new() { Description = $"接受: {content}", ExpectedValue = 0.6, Risk = 0.3, EmotionalWeight = 0.5 },
            new() { Description = $"拒绝: {content}", ExpectedValue = 0.3, Risk = 0.2, EmotionalWeight = -0.3 },
            new() { Description = $"延迟: {content}", ExpectedValue = 0.4, Risk = 0.1, EmotionalWeight = 0.0 }
        };

        var decision = Decide(options, emotion);

        return new CognitiveEvent
        {
            EventType = "decision_made",
            Source = Name,
            Priority = 0.8,
            Data = new()
            {
                ["decision"] = decision.Description,
                ["score"] = decision.FinalScore,
                ["risk"] = decision.Risk,
                ["causal_effects"] = CausalReasoning(content)
            }
        };
    }

    public Dictionary<string, object> GetState() => new()
    {
        ["risk_preference"] = _riskPreference,
        ["emotion_weight"] = _emotionWeight,
        ["decision_history_count"] = _decisionHistory.Count,
        ["causal_rules_count"] = _causalKnowledge.Count
    };

    public void Reset()
    {
        _decisionHistory.Clear();
        _causalKnowledge.Clear();
        _riskPreference = 0.3;
    }

    #endregion

    /// <summary>调整风险偏好</summary>
    public void SetRiskPreference(double preference) => _riskPreference = Math.Clamp(preference, 0, 1);

    /// <summary>调整情感权重</summary>
    public void SetEmotionWeight(double weight) => _emotionWeight = Math.Clamp(weight, 0, 1);
}

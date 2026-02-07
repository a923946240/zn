namespace HumanCognitionAI.Core.Cognition;

using HumanCognitionAI.Core.Common;

/// <summary>
/// 需求层次 (马斯洛需求层次理论)
/// </summary>
public enum NeedLevel
{
    Physiological,   // 生理需求
    Safety,          // 安全需求
    Belonging,       // 归属与爱的需求
    Esteem,          // 尊重需求
    SelfActualization // 自我实现需求
}

/// <summary>
/// 大五人格特质
/// </summary>
public class BigFivePersonality
{
    /// <summary>开放性 (0-1)</summary>
    public double Openness { get; set; } = 0.5;

    /// <summary>尽责性 (0-1)</summary>
    public double Conscientiousness { get; set; } = 0.5;

    /// <summary>外向性 (0-1)</summary>
    public double Extraversion { get; set; } = 0.5;

    /// <summary>宜人性 (0-1)</summary>
    public double Agreeableness { get; set; } = 0.5;

    /// <summary>神经质 (0-1)</summary>
    public double Neuroticism { get; set; } = 0.3;

    /// <summary>特质稳定性与变化: 基础特质缓慢变化</summary>
    public void Evolve(string experience, double intensity)
    {
        var change = intensity * 0.01; // 微小变化
        switch (experience.ToLowerInvariant())
        {
            case "新体验" or "exploration":
                Openness = Math.Clamp(Openness + change, 0, 1);
                break;
            case "成就" or "achievement":
                Conscientiousness = Math.Clamp(Conscientiousness + change, 0, 1);
                break;
            case "社交" or "social":
                Extraversion = Math.Clamp(Extraversion + change, 0, 1);
                break;
            case "合作" or "cooperation":
                Agreeableness = Math.Clamp(Agreeableness + change, 0, 1);
                break;
            case "压力" or "stress":
                Neuroticism = Math.Clamp(Neuroticism + change, 0, 1);
                break;
        }
    }

    public override string ToString() =>
        $"O={Openness:F2} C={Conscientiousness:F2} E={Extraversion:F2} A={Agreeableness:F2} N={Neuroticism:F2}";
}

/// <summary>
/// 认知维度系统 - 实现预处理理论、需求层次、大五人格模型
/// 
/// 核心机制:
/// - 预处理理论: 预测误差最小化
/// - 马斯洛需求层次: 动机驱动的行为选择
/// - 大五人格模型: 个性特质影响认知偏好
/// - 特质稳定性与变化: 人格随经验缓慢演化
/// - 代价成本模拟: 认知资源的经济学
/// - 情境-特质互动: 人格与环境的交互作用
/// </summary>
public class CognitionSystem : ICognitiveModule
{
    public string Name => "认知维度";

    // 人格模型
    private readonly BigFivePersonality _personality = new();

    // 需求状态 (各层次满足度 0-1)
    private readonly Dictionary<NeedLevel, double> _needSatisfaction = new()
    {
        [NeedLevel.Physiological] = 0.8,
        [NeedLevel.Safety] = 0.7,
        [NeedLevel.Belonging] = 0.5,
        [NeedLevel.Esteem] = 0.4,
        [NeedLevel.SelfActualization] = 0.3
    };

    // 认知偏见库
    private readonly Dictionary<string, double> _biases = new()
    {
        ["确认偏误"] = 0.3,      // 倾向于确认已有信念
        ["可得性偏误"] = 0.2,    // 受近期/显著事件影响
        ["锚定效应"] = 0.25,     // 受初始信息影响
        ["乐观偏误"] = 0.15      // 高估积极结果概率
    };

    // 认知资源消耗记录
    private double _totalCognitiveSpent;

    #region 需求层次

    /// <summary>获取当前最迫切的需求</summary>
    public NeedLevel GetDominantNeed()
    {
        // 从底层开始,找到第一个未满足的需求
        foreach (var level in Enum.GetValues<NeedLevel>())
        {
            if (_needSatisfaction[level] < 0.5)
                return level;
        }
        return NeedLevel.SelfActualization;
    }

    /// <summary>满足需求</summary>
    public void SatisfyNeed(NeedLevel level, double amount)
    {
        _needSatisfaction[level] = Math.Clamp(_needSatisfaction[level] + amount, 0, 1);
    }

    /// <summary>需求自然衰减</summary>
    public void DecayNeeds()
    {
        foreach (var level in Enum.GetValues<NeedLevel>())
        {
            _needSatisfaction[level] = Math.Max(0, _needSatisfaction[level] - 0.01);
        }
    }

    /// <summary>获取动机强度 (基于未满足需求)</summary>
    public double GetMotivation()
    {
        var dominantNeed = GetDominantNeed();
        var deficit = 1.0 - _needSatisfaction[dominantNeed];
        return deficit * (1.0 + _personality.Conscientiousness * 0.5);
    }

    #endregion

    #region 认知偏差与人格影响

    /// <summary>应用认知偏差到决策评估</summary>
    public double ApplyBiases(double rawEstimate, string context)
    {
        var adjusted = rawEstimate;

        // 确认偏误: 偏向已有估计
        adjusted += _biases["确认偏误"] * (adjusted - 0.5) * 0.1;

        // 乐观偏误: 受外向性和神经质影响
        var optimismBias = _biases["乐观偏误"] * (1 - _personality.Neuroticism);
        adjusted += optimismBias * 0.1;

        return Math.Clamp(adjusted, 0, 1);
    }

    /// <summary>人格对信息处理的影响</summary>
    public Dictionary<string, double> GetPersonalityInfluence()
    {
        return new()
        {
            ["探索倾向"] = _personality.Openness,
            ["系统性"] = _personality.Conscientiousness,
            ["社交倾向"] = _personality.Extraversion,
            ["合作倾向"] = _personality.Agreeableness,
            ["焦虑水平"] = _personality.Neuroticism,
            ["风险偏好"] = _personality.Openness * (1 - _personality.Neuroticism),
            ["创造力"] = _personality.Openness * 0.7 + (1 - _personality.Conscientiousness) * 0.3
        };
    }

    /// <summary>情境-特质互动: 环境因素调节人格表达</summary>
    public double SituationalModulation(string situation, string trait)
    {
        var baseTrait = trait.ToLowerInvariant() switch
        {
            "开放性" => _personality.Openness,
            "尽责性" => _personality.Conscientiousness,
            "外向性" => _personality.Extraversion,
            "宜人性" => _personality.Agreeableness,
            "神经质" => _personality.Neuroticism,
            _ => 0.5
        };

        // 强情境压力下人格表达受限
        var situationalPressure = situation.Contains("压力") || situation.Contains("紧急")
            ? 0.7
            : 1.0;

        return baseTrait * situationalPressure;
    }

    #endregion

    #region ICognitiveModule

    public async Task<CognitiveEvent?> ProcessAsync(CognitiveEvent input)
    {
        await Task.CompletedTask;

        var content = input.Data.TryGetValue("content", out var c) ? c?.ToString() ?? "" : "";

        // 计算认知成本
        var cogCost = 0.1 + input.Priority * 0.2;
        _totalCognitiveSpent += cogCost;

        // 需求衰减
        DecayNeeds();

        // 获取当前动机
        var motivation = GetMotivation();
        var dominantNeed = GetDominantNeed();

        // 人格影响
        var influence = GetPersonalityInfluence();

        // 认知偏差调节
        var rawConfidence = input.Priority;
        var adjustedConfidence = ApplyBiases(rawConfidence, content);

        // 人格演化
        _personality.Evolve(content, input.ArousalLevel);

        return new CognitiveEvent
        {
            EventType = "cognition_processed",
            Source = Name,
            Priority = motivation,
            EmotionalValence = input.EmotionalValence * (1 - _personality.Neuroticism * 0.3),
            Data = new()
            {
                ["content"] = content,
                ["dominant_need"] = dominantNeed.ToString(),
                ["motivation"] = motivation,
                ["personality"] = _personality.ToString(),
                ["adjusted_confidence"] = adjustedConfidence,
                ["exploration_tendency"] = influence["探索倾向"],
                ["creativity"] = influence["创造力"],
                ["cognitive_cost"] = cogCost
            }
        };
    }

    public Dictionary<string, object> GetState()
    {
        var state = new Dictionary<string, object>
        {
            ["personality"] = _personality.ToString(),
            ["dominant_need"] = GetDominantNeed().ToString(),
            ["motivation"] = GetMotivation(),
            ["total_cognitive_spent"] = _totalCognitiveSpent
        };

        foreach (var (level, satisfaction) in _needSatisfaction)
            state[$"need_{level}"] = satisfaction;

        return state;
    }

    public void Reset()
    {
        _totalCognitiveSpent = 0;
        foreach (var level in Enum.GetValues<NeedLevel>())
            _needSatisfaction[level] = 0.5;
    }

    #endregion

    /// <summary>获取人格模型</summary>
    public BigFivePersonality GetPersonality() => _personality;

    /// <summary>设置人格特质</summary>
    public void SetPersonality(double o, double c, double e, double a, double n)
    {
        _personality.Openness = Math.Clamp(o, 0, 1);
        _personality.Conscientiousness = Math.Clamp(c, 0, 1);
        _personality.Extraversion = Math.Clamp(e, 0, 1);
        _personality.Agreeableness = Math.Clamp(a, 0, 1);
        _personality.Neuroticism = Math.Clamp(n, 0, 1);
    }
}

namespace HumanCognitionAI.Core.Social;

using HumanCognitionAI.Core.Common;

/// <summary>
/// 社会角色
/// </summary>
public class SocialAgent
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public string Name { get; init; } = string.Empty;
    public double TrustLevel { get; set; } = 0.5;
    public EmotionState PerceivedEmotion { get; set; } = new();
    public Dictionary<string, object> Beliefs { get; init; } = [];
    public List<string> InteractionHistory { get; init; } = [];
}

/// <summary>
/// 道德基础类型 (基于道德基础理论)
/// </summary>
public enum MoralFoundation
{
    CareHarm,           // 关怀/伤害
    FairnessCheat,      // 公平/欺骗
    LoyaltyBetrayal,    // 忠诚/背叛
    AuthoritySubversion,// 权威/颠覆
    SanctityDegradation // 圣洁/堕落
}

/// <summary>
/// 社会维度系统 - 实现社会认知、道德判断、共情能力
/// 
/// 核心机制:
/// - 社会认知: 理解他人信念与意图
/// - 心理理论: 推断他人心理状态
/// - 道德判断: 基于道德基础理论
/// - 共情能力: 认知共情 + 情感共情
/// - 信念-愿望-意图推理: BDI模型
/// - 文化工具使用: 社会规范的学习与应用
/// - 观察模仿: 社会学习
/// - 指导学习: 通过他人反馈学习
/// - 共情准确性: 对他人情绪的准确感知
/// - 错误信念理解: 理解他人可能持有错误信念
/// </summary>
public class SocialCognitionSystem : ICognitiveModule
{
    public string Name => "社会认知系统";

    // 已知社会角色
    private readonly Dictionary<string, SocialAgent> _knownAgents = [];

    // 道德权重 (各道德基础的重要性)
    private readonly Dictionary<MoralFoundation, double> _moralWeights = new()
    {
        [MoralFoundation.CareHarm] = 0.8,
        [MoralFoundation.FairnessCheat] = 0.7,
        [MoralFoundation.LoyaltyBetrayal] = 0.5,
        [MoralFoundation.AuthoritySubversion] = 0.4,
        [MoralFoundation.SanctityDegradation] = 0.3
    };

    // 社会规范库
    private readonly Dictionary<string, string> _socialNorms = new()
    {
        ["礼貌"] = "对他人保持尊重和友好",
        ["互惠"] = "回报他人的善意",
        ["诚实"] = "不故意欺骗他人",
        ["公正"] = "平等对待每个人"
    };

    // 共情基线
    private double _empathyLevel = 0.6;

    // 模仿学习记录
    private readonly List<(string Behavior, string Source, double Effectiveness)> _imitationLog = [];

    #region 心理理论 (Theory of Mind)

    /// <summary>推断他人信念 (信念-愿望-意图推理)</summary>
    public Dictionary<string, object> InferBeliefs(string agentId, string observedBehavior)
    {
        var agent = GetOrCreateAgent(agentId);

        // 基于行为推断信念
        var inferred = new Dictionary<string, object>
        {
            ["推断动机"] = $"基于行为'{observedBehavior}'推断动机",
            ["可能信念"] = $"该行为暗示agent相信'{observedBehavior}'是正确的",
            ["置信度"] = agent.TrustLevel * 0.8
        };

        agent.Beliefs["last_inferred"] = inferred;
        return inferred;
    }

    /// <summary>错误信念理解 - 理解他人可能持有与事实不符的信念</summary>
    public string UnderstandFalseBelief(string agentId, string agentBelief, string actualFact)
    {
        var agent = GetOrCreateAgent(agentId);

        if (agentBelief != actualFact)
        {
            return $"理解: {agent.Name}相信'{agentBelief}', 但实际上'{actualFact}'. " +
                   $"这是一个错误信念, {agent.Name}可能基于此做出不准确的决策.";
        }

        return $"{agent.Name}的信念与事实一致";
    }

    /// <summary>信念-愿望-意图(BDI)推理</summary>
    public (string Belief, string Desire, string Intention) BDIReasoning(
        string agentId, string context)
    {
        var agent = GetOrCreateAgent(agentId);

        var belief = $"{agent.Name}相信: {context}";
        var desire = agent.TrustLevel > 0.5
            ? $"{agent.Name}希望: 积极参与"
            : $"{agent.Name}希望: 谨慎评估";
        var intention = $"{agent.Name}计划: 基于信念和愿望采取行动";

        return (belief, desire, intention);
    }

    #endregion

    #region 共情系统

    /// <summary>认知共情 - 理解他人的心理状态</summary>
    public string CognitiveEmpathy(string agentId, string situation)
    {
        var agent = GetOrCreateAgent(agentId);
        return $"认知共情: 理解{agent.Name}在'{situation}'中可能感到{agent.PerceivedEmotion.DominantEmotion}";
    }

    /// <summary>情感共情 - 感受他人的情绪</summary>
    public EmotionState AffectiveEmpathy(string agentId)
    {
        var agent = GetOrCreateAgent(agentId);
        var shared = new EmotionState
        {
            Valence = agent.PerceivedEmotion.Valence * _empathyLevel,
            Arousal = agent.PerceivedEmotion.Arousal * _empathyLevel * 0.7,
            DominantEmotion = agent.PerceivedEmotion.DominantEmotion,
            Intensity = agent.PerceivedEmotion.Intensity * _empathyLevel
        };
        return shared;
    }

    /// <summary>共情准确性评估</summary>
    public double EvaluateEmpathyAccuracy(string agentId, EmotionState actualEmotion)
    {
        var agent = GetOrCreateAgent(agentId);
        var perceived = agent.PerceivedEmotion;

        var valenceDiff = Math.Abs(perceived.Valence - actualEmotion.Valence);
        var arousalDiff = Math.Abs(perceived.Arousal - actualEmotion.Arousal);

        return 1.0 - (valenceDiff + arousalDiff) / 2;
    }

    /// <summary>更新对他人情绪的感知</summary>
    public void UpdatePerceivedEmotion(string agentId, EmotionState emotion)
    {
        var agent = GetOrCreateAgent(agentId);
        agent.PerceivedEmotion = emotion;
    }

    #endregion

    #region 道德判断

    /// <summary>道德评估 - 基于道德基础理论</summary>
    public (double MoralScore, string Judgment) MoralEvaluation(string action, Dictionary<MoralFoundation, double>? impacts = null)
    {
        impacts ??= new()
        {
            [MoralFoundation.CareHarm] = 0,
            [MoralFoundation.FairnessCheat] = 0
        };

        double totalScore = 0;
        double totalWeight = 0;

        foreach (var (foundation, weight) in _moralWeights)
        {
            if (impacts.TryGetValue(foundation, out var impact))
            {
                totalScore += impact * weight;
                totalWeight += weight;
            }
        }

        var score = totalWeight > 0 ? totalScore / totalWeight : 0;
        var judgment = score switch
        {
            > 0.5 => $"道德评估: '{action}' - 道德上可接受 (评分={score:F2})",
            > 0 => $"道德评估: '{action}' - 道德中性偏积极 (评分={score:F2})",
            > -0.5 => $"道德评估: '{action}' - 道德中性偏消极 (评分={score:F2})",
            _ => $"道德评估: '{action}' - 道德上不可接受 (评分={score:F2})"
        };

        return (score, judgment);
    }

    /// <summary>情境道德判断 - 考虑具体情境的道德评估</summary>
    public string SituationalMoralJudgment(string action, string context)
    {
        var baseEval = MoralEvaluation(action);

        // 情境调节
        var contextModifier = context.Contains("紧急") || context.Contains("救助")
            ? " (情境因素: 紧急情况可能使某些通常不道德的行为变得可接受)"
            : "";

        return baseEval.Judgment + contextModifier;
    }

    #endregion

    #region 社会学习

    /// <summary>观察模仿 - 通过观察他人行为学习</summary>
    public string ObservationalLearning(string agentId, string behavior, double effectiveness)
    {
        var agent = GetOrCreateAgent(agentId);
        _imitationLog.Add((behavior, agentId, effectiveness));

        agent.InteractionHistory.Add($"观察到: {behavior}");

        return effectiveness > 0.5
            ? $"学习到新行为: '{behavior}' (来自{agent.Name}, 有效性={effectiveness:F2})"
            : $"观察到行为: '{behavior}', 但有效性较低,未采纳";
    }

    /// <summary>互动更新信任</summary>
    public void UpdateTrust(string agentId, double trustChange)
    {
        var agent = GetOrCreateAgent(agentId);
        agent.TrustLevel = Math.Clamp(agent.TrustLevel + trustChange, 0, 1);
    }

    #endregion

    #region 辅助方法

    private SocialAgent GetOrCreateAgent(string agentId)
    {
        if (!_knownAgents.TryGetValue(agentId, out var agent))
        {
            agent = new SocialAgent { Name = agentId };
            _knownAgents[agentId] = agent;
        }
        return agent;
    }

    #endregion

    #region ICognitiveModule

    public async Task<CognitiveEvent?> ProcessAsync(CognitiveEvent input)
    {
        await Task.CompletedTask;

        var content = input.Data.TryGetValue("content", out var c) ? c?.ToString() ?? "" : "";
        var agentId = input.Data.TryGetValue("agent", out var a) ? a?.ToString() ?? "unknown" : "unknown";

        // 推断信念
        var beliefs = InferBeliefs(agentId, content);

        // 道德评估
        var (moralScore, moralJudgment) = MoralEvaluation(content);

        // 共情
        var empathicResponse = CognitiveEmpathy(agentId, content);

        return new CognitiveEvent
        {
            EventType = "social_processed",
            Source = Name,
            Priority = 0.6,
            EmotionalValence = moralScore * 0.5 + input.EmotionalValence * 0.5,
            Data = new()
            {
                ["content"] = content,
                ["agent"] = agentId,
                ["inferred_beliefs"] = beliefs,
                ["moral_judgment"] = moralJudgment,
                ["moral_score"] = moralScore,
                ["empathic_response"] = empathicResponse,
                ["known_agents"] = _knownAgents.Count,
                ["social_norms_applied"] = _socialNorms.Count
            }
        };
    }

    public Dictionary<string, object> GetState() => new()
    {
        ["known_agents"] = _knownAgents.Count,
        ["empathy_level"] = _empathyLevel,
        ["imitation_count"] = _imitationLog.Count,
        ["social_norms"] = _socialNorms.Count
    };

    public void Reset()
    {
        _knownAgents.Clear();
        _imitationLog.Clear();
    }

    #endregion

    /// <summary>设置共情水平</summary>
    public void SetEmpathyLevel(double level) => _empathyLevel = Math.Clamp(level, 0, 1);
}

namespace HumanCognitionAI.Core.Emotion;

using HumanCognitionAI.Core.Common;

/// <summary>
/// 情绪事件记录
/// </summary>
public class EmotionalEpisode
{
    public EmotionType Emotion { get; init; }
    public double Intensity { get; init; }
    public string Trigger { get; init; } = string.Empty;
    public DateTime OccurredAt { get; init; } = DateTime.UtcNow;
    public TimeSpan Duration { get; set; }
}

/// <summary>
/// 动机项
/// </summary>
public class Motive
{
    public string Goal { get; init; } = string.Empty;
    public double Urgency { get; set; }
    public double Importance { get; set; }
    public EmotionType AssociatedEmotion { get; set; }
    public bool IsSatisfied { get; set; }
}

/// <summary>
/// 情感维度系统 - 实现情绪系统、动机驱动、情感互动
/// 
/// 核心机制:
/// - 情绪系统: 效价-唤醒度二维模型 + 情绪强度与持续时间
/// - 动机驱动: 好奇/回避/成就 + 自我实现需求
/// - 情绪感染: 社会情绪传播
/// - 情绪调节: 认知重评与抑制
/// - 情境-认知互动: 情绪影响认知过程
/// - 文化传递: 情绪表达的文化规范
/// - 二阶心理理论: 理解他人对自己情绪的理解
/// </summary>
public class EmotionSystem : ICognitiveModule
{
    public string Name => "情感系统";

    // 当前情绪状态
    private EmotionState _currentState = new();

    // 情绪基线 (性格决定)
    private double _baselineValence;
    private double _baselineArousal = 0.3;

    // 情绪惯性 (情绪变化的阻力)
    private const double EmotionInertia = 0.7;

    // 情绪衰减率
    private const double EmotionDecayRate = 0.05;

    // 情绪历史
    private readonly List<EmotionalEpisode> _emotionHistory = [];

    // 动机列表
    private readonly List<Motive> _motives = [];

    // 情绪调节策略效果
    private readonly Dictionary<string, double> _regulationStrategies = new()
    {
        ["认知重评"] = 0.6,    // 重新解释触发事件
        ["表达抑制"] = 0.3,    // 抑制外在表达
        ["注意力转移"] = 0.5,   // 将注意力转移到其他事物
        ["接受"] = 0.4         // 接受当前情绪
    };

    // 文化情绪规范
    private readonly Dictionary<string, double> _culturalNorms = new()
    {
        ["情绪表达强度"] = 0.6,  // 文化允许的情绪表达强度
        ["积极偏好"] = 0.7,     // 文化对积极情绪的偏好
        ["集体主义"] = 0.5      // 集体vs个体情绪导向
    };

    #region 情绪生成与更新

    /// <summary>生成情绪反应</summary>
    public EmotionState GenerateEmotion(string trigger, double valence, double arousal)
    {
        // 情绪惯性: 新情绪与当前情绪混合
        var newValence = _currentState.Valence * EmotionInertia + valence * (1 - EmotionInertia);
        var newArousal = _currentState.Arousal * EmotionInertia + arousal * (1 - EmotionInertia);

        // 确定主导情绪类型
        var emotionType = ClassifyEmotion(newValence, newArousal);

        // 计算强度
        var intensity = Math.Sqrt(newValence * newValence + newArousal * newArousal) / Math.Sqrt(2);

        _currentState = new EmotionState
        {
            Valence = Math.Clamp(newValence, -1, 1),
            Arousal = Math.Clamp(newArousal, 0, 1),
            DominantEmotion = emotionType,
            Intensity = Math.Clamp(intensity, 0, 1)
        };

        // 记录情绪事件
        _emotionHistory.Add(new EmotionalEpisode
        {
            Emotion = emotionType,
            Intensity = intensity,
            Trigger = trigger
        });

        return _currentState;
    }

    /// <summary>情绪分类 (基于效价-唤醒度模型)</summary>
    private static EmotionType ClassifyEmotion(double valence, double arousal)
    {
        // 优先匹配极端值
        if (valence < -0.5 && arousal > 0.6) return EmotionType.Fear;
        if (valence < -0.6) return EmotionType.Disgust;
        if (arousal > 0.8) return EmotionType.Surprise;

        // 基于效价-唤醒度象限
        if (valence > 0.3 && arousal > 0.5) return EmotionType.Joy;
        if (valence > 0.3) return EmotionType.Trust;
        if (valence < -0.3 && arousal > 0.5) return EmotionType.Anger;
        if (valence < -0.3) return EmotionType.Sadness;
        if (valence > 0.1) return EmotionType.Anticipation;

        return EmotionType.Neutral;
    }

    /// <summary>情绪自然衰减 (回归基线)</summary>
    public void DecayEmotion()
    {
        _currentState.Valence += (_baselineValence - _currentState.Valence) * EmotionDecayRate;
        _currentState.Arousal += (_baselineArousal - _currentState.Arousal) * EmotionDecayRate;
        _currentState.Intensity *= (1 - EmotionDecayRate);

        if (_currentState.Intensity < 0.05)
            _currentState.DominantEmotion = EmotionType.Neutral;
    }

    #endregion

    #region 情绪调节

    /// <summary>应用情绪调节策略</summary>
    public EmotionState Regulate(string strategy)
    {
        if (!_regulationStrategies.TryGetValue(strategy, out var effectiveness))
            effectiveness = 0.3;

        // 调节降低情绪强度,推向中性
        _currentState.Intensity *= (1 - effectiveness);
        _currentState.Valence *= (1 - effectiveness * 0.5);
        _currentState.Arousal *= (1 - effectiveness * 0.3);

        return _currentState;
    }

    /// <summary>情绪感染 - 受他人情绪影响</summary>
    public EmotionState EmotionalContagion(EmotionState otherEmotion, double empathyLevel = 0.5)
    {
        var contagionStrength = empathyLevel * _culturalNorms["集体主义"];

        var newValence = _currentState.Valence + (otherEmotion.Valence - _currentState.Valence) * contagionStrength;
        var newArousal = _currentState.Arousal + (otherEmotion.Arousal - _currentState.Arousal) * contagionStrength * 0.5;

        return GenerateEmotion("情绪感染", newValence, newArousal);
    }

    #endregion

    #region 动机系统

    /// <summary>添加动机</summary>
    public void AddMotive(string goal, double urgency, double importance)
    {
        _motives.Add(new Motive
        {
            Goal = goal,
            Urgency = urgency,
            Importance = importance,
            AssociatedEmotion = urgency > 0.7 ? EmotionType.Anticipation : EmotionType.Trust
        });
    }

    /// <summary>获取当前最强动机</summary>
    public Motive? GetDominantMotive()
    {
        return _motives
            .Where(m => !m.IsSatisfied)
            .OrderByDescending(m => m.Urgency * m.Importance)
            .FirstOrDefault();
    }

    /// <summary>满足动机</summary>
    public void SatisfyMotive(string goal)
    {
        var motive = _motives.FirstOrDefault(m => m.Goal == goal);
        if (motive != null)
        {
            motive.IsSatisfied = true;
            // 满足动机产生积极情绪
            GenerateEmotion($"达成目标: {goal}", 0.6, 0.5);
        }
    }

    #endregion

    #region ICognitiveModule

    public async Task<CognitiveEvent?> ProcessAsync(CognitiveEvent input)
    {
        await Task.CompletedTask;

        var content = input.Data.TryGetValue("content", out var c) ? c?.ToString() ?? "" : "";

        // 基于输入生成情绪反应
        var emotion = GenerateEmotion(content, input.EmotionalValence, input.ArousalLevel);

        // 情绪自然衰减
        DecayEmotion();

        // 获取当前动机
        var dominantMotive = GetDominantMotive();

        return new CognitiveEvent
        {
            EventType = "emotion_processed",
            Source = Name,
            Priority = emotion.Intensity,
            EmotionalValence = emotion.Valence,
            ArousalLevel = emotion.Arousal,
            Data = new()
            {
                ["content"] = content,
                ["emotion"] = emotion.ToString(),
                ["dominant_emotion"] = emotion.DominantEmotion.ToString(),
                ["intensity"] = emotion.Intensity,
                ["dominant_motive"] = dominantMotive?.Goal ?? "无",
                ["emotion_history_count"] = _emotionHistory.Count
            }
        };
    }

    public Dictionary<string, object> GetState() => new()
    {
        ["current_emotion"] = _currentState.ToString(),
        ["valence"] = _currentState.Valence,
        ["arousal"] = _currentState.Arousal,
        ["intensity"] = _currentState.Intensity,
        ["emotion_history_count"] = _emotionHistory.Count,
        ["active_motives"] = _motives.Count(m => !m.IsSatisfied),
        ["dominant_motive"] = GetDominantMotive()?.Goal ?? "无"
    };

    public void Reset()
    {
        _currentState = new EmotionState();
        _emotionHistory.Clear();
        _motives.Clear();
    }

    #endregion

    /// <summary>获取当前情绪</summary>
    public EmotionState GetCurrentEmotion() => _currentState;

    /// <summary>设置情绪基线</summary>
    public void SetBaseline(double valence, double arousal)
    {
        _baselineValence = Math.Clamp(valence, -1, 1);
        _baselineArousal = Math.Clamp(arousal, 0, 1);
    }

    /// <summary>获取情绪历史</summary>
    public List<EmotionalEpisode> GetEmotionHistory() => [.. _emotionHistory];
}

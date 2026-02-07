namespace HumanCognitionAI.Core.Common;

/// <summary>
/// 认知事件 - 系统内部通信的基本单元
/// </summary>
public class CognitiveEvent
{
    /// <summary>唯一标识</summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>事件类型</summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>来源模块</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>事件数据</summary>
    public Dictionary<string, object> Data { get; init; } = [];

    /// <summary>时间戳</summary>
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    /// <summary>优先级 (0-1)</summary>
    public double Priority { get; init; }

    /// <summary>情感效价 (-1 到 1)</summary>
    public double EmotionalValence { get; set; }

    /// <summary>唤醒度 (0-1)</summary>
    public double ArousalLevel { get; set; }

    public override string ToString() => $"[{EventType}] 来源={Source} 优先级={Priority:F2} 时间={Timestamp:HH:mm:ss.fff}";
}

/// <summary>
/// 认知模块接口 - 所有维度模块的基础契约
/// </summary>
public interface ICognitiveModule
{
    /// <summary>模块名称</summary>
    string Name { get; }

    /// <summary>处理认知事件</summary>
    Task<CognitiveEvent?> ProcessAsync(CognitiveEvent input);

    /// <summary>获取模块当前状态摘要</summary>
    Dictionary<string, object> GetState();

    /// <summary>重置模块到初始状态</summary>
    void Reset();
}

/// <summary>
/// 认知上下文 - 在模块间共享的全局状态
/// </summary>
public class CognitiveContext
{
    /// <summary>当前注意力焦点</summary>
    public string AttentionFocus { get; set; } = string.Empty;

    /// <summary>当前情绪状态</summary>
    public EmotionState CurrentEmotion { get; set; } = new();

    /// <summary>当前动机</summary>
    public double MotivationLevel { get; set; } = 0.5;

    /// <summary>发展阶段</summary>
    public DevelopmentStage Stage { get; set; } = DevelopmentStage.FormalOperational;

    /// <summary>认知负荷 (0-1)</summary>
    public double CognitiveLoad { get; set; }

    /// <summary>置信度 (0-1)</summary>
    public double Confidence { get; set; } = 0.5;

    /// <summary>社会情境</summary>
    public string SocialContext { get; set; } = string.Empty;

    /// <summary>处理步骤日志</summary>
    public List<string> ProcessingLog { get; } = [];

    public void Log(string module, string message)
    {
        ProcessingLog.Add($"[{DateTime.UtcNow:HH:mm:ss.fff}] [{module}] {message}");
    }
}

/// <summary>情绪状态</summary>
public class EmotionState
{
    /// <summary>效价 (-1=消极, 0=中性, 1=积极)</summary>
    public double Valence { get; set; }

    /// <summary>唤醒度 (0=平静, 1=兴奋)</summary>
    public double Arousal { get; set; }

    /// <summary>主导情绪</summary>
    public EmotionType DominantEmotion { get; set; } = EmotionType.Neutral;

    /// <summary>情绪强度 (0-1)</summary>
    public double Intensity { get; set; }

    /// <summary>情绪持续时间(秒)</summary>
    public double Duration { get; set; }

    public override string ToString() => $"{DominantEmotion} (效价={Valence:F2}, 唤醒={Arousal:F2}, 强度={Intensity:F2})";
}

/// <summary>情绪类型</summary>
public enum EmotionType
{
    Neutral,    // 中性
    Joy,        // 喜悦
    Sadness,    // 悲伤
    Anger,      // 愤怒
    Fear,       // 恐惧
    Surprise,   // 惊讶
    Disgust,    // 厌恶
    Trust,      // 信任
    Anticipation // 期待
}

/// <summary>发展阶段 (基于皮亚杰认知发展理论)</summary>
public enum DevelopmentStage
{
    Sensorimotor,       // 感知运动期 (0-2岁)
    Preoperational,     // 前运算期 (2-7岁)
    ConcreteOperational,// 具体运算期 (7-11岁)
    FormalOperational   // 形式运算期 (11岁+)
}

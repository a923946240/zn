namespace ChildDevelopmentAI.Models;

/// <summary>
/// 综合评估结果
/// </summary>
public class AssessmentResult
{
    /// <summary>
    /// 儿童信息
    /// </summary>
    public ChildProfile Child { get; set; } = new();

    /// <summary>
    /// 评估时间
    /// </summary>
    public DateTime AssessmentDate { get; set; }

    /// <summary>
    /// 身体发育评估
    /// </summary>
    public PhysicalDevelopmentScore PhysicalDevelopment { get; set; } = new();

    /// <summary>
    /// 认知健康评估
    /// </summary>
    public CognitiveHealthScore CognitiveHealth { get; set; } = new();

    /// <summary>
    /// 社会学习评估
    /// </summary>
    public SocialLearningScore SocialLearning { get; set; } = new();

    /// <summary>
    /// 情绪健康评估
    /// </summary>
    public EmotionalHealthScore EmotionalHealth { get; set; } = new();

    /// <summary>
    /// 综合评分（0-100）
    /// </summary>
    public double OverallScore { get; set; }

    /// <summary>
    /// 发展等级
    /// </summary>
    public DevelopmentLevel DevelopmentLevel { get; set; }

    /// <summary>
    /// 建议和干预措施
    /// </summary>
    public List<string> Recommendations { get; set; } = new();

    /// <summary>
    /// 预警标记
    /// </summary>
    public List<string> Alerts { get; set; } = new();
}

/// <summary>
/// 发展等级
/// </summary>
public enum DevelopmentLevel
{
    Excellent,     // 优秀
    Good,          // 良好
    Average,       // 一般
    NeedsAttention,// 需要关注
    AtRisk         // 风险
}

/// <summary>
/// 身体发育评分
/// </summary>
public class PhysicalDevelopmentScore
{
    /// <summary>
    /// 体格评估（0-100）
    /// </summary>
    public double PhysicalAssessment { get; set; }

    /// <summary>
    /// 认知灵活性（0-100）
    /// </summary>
    public double CognitivePlasticity { get; set; }

    /// <summary>
    /// 大动作技能（0-100）
    /// </summary>
    public double GrossMotorSkills { get; set; }

    /// <summary>
    /// 精细动作（0-100）
    /// </summary>
    public double FineMotorSkills { get; set; }

    /// <summary>
    /// 综合分数（0-100）
    /// </summary>
    public double TotalScore { get; set; }
}

/// <summary>
/// 认知健康评分
/// </summary>
public class CognitiveHealthScore
{
    /// <summary>
    /// 元认知监控（0-100）
    /// </summary>
    public double MetacognitiveMonitoring { get; set; }

    /// <summary>
    /// 抽象推理（0-100）
    /// </summary>
    public double AbstractReasoning { get; set; }

    /// <summary>
    /// 工作记忆（0-100）
    /// </summary>
    public double WorkingMemory { get; set; }

    /// <summary>
    /// 因果推理（0-100）
    /// </summary>
    public double CausalReasoning { get; set; }

    /// <summary>
    /// 知识迁移（0-100）
    /// </summary>
    public double KnowledgeTransfer { get; set; }

    /// <summary>
    /// 综合分数（0-100）
    /// </summary>
    public double TotalScore { get; set; }
}

/// <summary>
/// 社会学习评分
/// </summary>
public class SocialLearningScore
{
    /// <summary>
    /// 社会认知（0-100）
    /// </summary>
    public double SocialCognition { get; set; }

    /// <summary>
    /// 情绪判断（0-100）
    /// </summary>
    public double EmotionalJudgment { get; set; }

    /// <summary>
    /// 伦理学习（0-100）
    /// </summary>
    public double EthicsLearning { get; set; }

    /// <summary>
    /// 合作能力（0-100）
    /// </summary>
    public double CooperativeAbility { get; set; }

    /// <summary>
    /// 文化适应（0-100）
    /// </summary>
    public double CulturalAdaptation { get; set; }

    /// <summary>
    /// 综合分数（0-100）
    /// </summary>
    public double TotalScore { get; set; }
}

/// <summary>
/// 情绪健康评分
/// </summary>
public class EmotionalHealthScore
{
    /// <summary>
    /// 情绪识别（0-100）
    /// </summary>
    public double EmotionRecognition { get; set; }

    /// <summary>
    /// 情绪调节（0-100）
    /// </summary>
    public double EmotionRegulation { get; set; }

    /// <summary>
    /// 情绪表达（0-100）
    /// </summary>
    public double EmotionExpression { get; set; }

    /// <summary>
    /// 心理韧性（0-100）
    /// </summary>
    public double PsychologicalResilience { get; set; }

    /// <summary>
    /// 压力应对（0-100）
    /// </summary>
    public double StressCoping { get; set; }

    /// <summary>
    /// 综合分数（0-100）
    /// </summary>
    public double TotalScore { get; set; }
}

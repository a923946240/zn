namespace ChildDevelopmentAI.Services;

using ChildDevelopmentAI.Models;

/// <summary>
/// AI推理引擎 - 综合评估系统核心
/// </summary>
public class AIInferenceEngine
{
    private readonly PhysicalDevelopmentService _physicalService;
    private readonly CognitiveHealthService _cognitiveService;
    private readonly SocialLearningService _socialService;
    private readonly EmotionalHealthService _emotionalService;

    public AIInferenceEngine()
    {
        _physicalService = new PhysicalDevelopmentService();
        _cognitiveService = new CognitiveHealthService();
        _socialService = new SocialLearningService();
        _emotionalService = new EmotionalHealthService();
    }

    /// <summary>
    /// 执行综合评估
    /// </summary>
    /// <param name="child">儿童信息</param>
    /// <param name="assessmentData">评估数据集合</param>
    /// <returns>综合评估结果</returns>
    public AssessmentResult PerformComprehensiveAssessment(
        ChildProfile child, 
        Dictionary<string, Dictionary<string, object>> assessmentData)
    {
        var result = new AssessmentResult
        {
            Child = child,
            AssessmentDate = DateTime.Now
        };

        var ageStage = child.GetAgeStage();

        // 1. 身体发育评估
        var physicalData = assessmentData.GetValueOrDefault("physical", new());
        var physicalScore = _physicalService.Assess(child, physicalData);
        result.PhysicalDevelopment = BuildPhysicalScore(physicalData, ageStage);

        // 2. 认知健康评估
        var cognitiveData = assessmentData.GetValueOrDefault("cognitive", new());
        var cognitiveScore = _cognitiveService.Assess(child, cognitiveData);
        result.CognitiveHealth = BuildCognitiveScore(cognitiveData, ageStage);

        // 3. 社会学习评估
        var socialData = assessmentData.GetValueOrDefault("social", new());
        var socialScore = _socialService.Assess(child, socialData);
        result.SocialLearning = BuildSocialScore(socialData, ageStage);

        // 4. 情绪健康评估
        var emotionalData = assessmentData.GetValueOrDefault("emotional", new());
        var emotionalScore = _emotionalService.Assess(child, emotionalData);
        result.EmotionalHealth = BuildEmotionalScore(emotionalData, ageStage);

        // 5. 计算综合评分（加权平均）
        result.OverallScore = CalculateOverallScore(
            physicalScore, cognitiveScore, socialScore, emotionalScore, ageStage);

        // 6. 确定发展等级
        result.DevelopmentLevel = DetermineDevelopmentLevel(result.OverallScore);

        // 7. 生成建议
        result.Recommendations = GenerateRecommendations(
            result, physicalScore, cognitiveScore, socialScore, emotionalScore, ageStage);

        // 8. 生成预警
        result.Alerts = GenerateAlerts(
            physicalScore, cognitiveScore, socialScore, emotionalScore, ageStage);

        return result;
    }

    /// <summary>
    /// 构建身体发育详细评分
    /// </summary>
    private PhysicalDevelopmentScore BuildPhysicalScore(
        Dictionary<string, object> data, AgeStage ageStage)
    {
        var score = new PhysicalDevelopmentScore();
        
        // 这里简化处理，实际应该从各个子评估中获取
        score.PhysicalAssessment = GetScore(data, "physical_assessment", 75.0);
        score.CognitivePlasticity = GetScore(data, "cognitive_plasticity", 70.0);
        score.GrossMotorSkills = GetScore(data, "gross_motor_skills", 72.0);
        score.FineMotorSkills = GetScore(data, "fine_motor_skills", 73.0);
        score.TotalScore = (score.PhysicalAssessment + score.CognitivePlasticity + 
                           score.GrossMotorSkills + score.FineMotorSkills) / 4.0;

        return score;
    }

    /// <summary>
    /// 构建认知健康详细评分
    /// </summary>
    private CognitiveHealthScore BuildCognitiveScore(
        Dictionary<string, object> data, AgeStage ageStage)
    {
        var score = new CognitiveHealthScore();
        
        score.MetacognitiveMonitoring = GetScore(data, "metacognitive_monitoring", 70.0);
        score.AbstractReasoning = GetScore(data, "abstract_reasoning", 68.0);
        score.WorkingMemory = GetScore(data, "working_memory", 72.0);
        score.CausalReasoning = GetScore(data, "causal_reasoning", 71.0);
        score.KnowledgeTransfer = GetScore(data, "knowledge_transfer", 69.0);
        score.TotalScore = (score.MetacognitiveMonitoring + score.AbstractReasoning + 
                           score.WorkingMemory + score.CausalReasoning + 
                           score.KnowledgeTransfer) / 5.0;

        return score;
    }

    /// <summary>
    /// 构建社会学习详细评分
    /// </summary>
    private SocialLearningScore BuildSocialScore(
        Dictionary<string, object> data, AgeStage ageStage)
    {
        var score = new SocialLearningScore();
        
        score.SocialCognition = GetScore(data, "social_cognition", 73.0);
        score.EmotionalJudgment = GetScore(data, "emotional_judgment", 74.0);
        score.EthicsLearning = GetScore(data, "ethics_learning", 70.0);
        score.CooperativeAbility = GetScore(data, "cooperative_ability", 75.0);
        score.CulturalAdaptation = GetScore(data, "cultural_adaptation", 76.0);
        score.TotalScore = (score.SocialCognition + score.EmotionalJudgment + 
                           score.EthicsLearning + score.CooperativeAbility + 
                           score.CulturalAdaptation) / 5.0;

        return score;
    }

    /// <summary>
    /// 构建情绪健康详细评分
    /// </summary>
    private EmotionalHealthScore BuildEmotionalScore(
        Dictionary<string, object> data, AgeStage ageStage)
    {
        var score = new EmotionalHealthScore();
        
        score.EmotionRecognition = GetScore(data, "emotion_recognition", 74.0);
        score.EmotionRegulation = GetScore(data, "emotion_regulation", 71.0);
        score.EmotionExpression = GetScore(data, "emotion_expression", 73.0);
        score.PsychologicalResilience = GetScore(data, "psychological_resilience", 72.0);
        score.StressCoping = GetScore(data, "stress_coping", 70.0);
        score.TotalScore = (score.EmotionRecognition + score.EmotionRegulation + 
                           score.EmotionExpression + score.PsychologicalResilience + 
                           score.StressCoping) / 5.0;

        return score;
    }

    /// <summary>
    /// 计算综合评分（根据年龄段调整权重）
    /// </summary>
    private double CalculateOverallScore(
        double physical, double cognitive, double social, double emotional, AgeStage ageStage)
    {
        // 不同年龄段权重不同
        var weights = ageStage switch
        {
            AgeStage.Infant_0_2 => new { Physical = 0.35, Cognitive = 0.25, Social = 0.20, Emotional = 0.20 },
            AgeStage.Preschool_3_7 => new { Physical = 0.25, Cognitive = 0.30, Social = 0.25, Emotional = 0.20 },
            AgeStage.Child_7_11 => new { Physical = 0.20, Cognitive = 0.35, Social = 0.25, Emotional = 0.20 },
            _ => new { Physical = 0.15, Cognitive = 0.35, Social = 0.30, Emotional = 0.20 }
        };

        return physical * weights.Physical + 
               cognitive * weights.Cognitive + 
               social * weights.Social + 
               emotional * weights.Emotional;
    }

    /// <summary>
    /// 确定发展等级
    /// </summary>
    private DevelopmentLevel DetermineDevelopmentLevel(double overallScore)
    {
        return overallScore switch
        {
            >= 85 => DevelopmentLevel.Excellent,
            >= 75 => DevelopmentLevel.Good,
            >= 65 => DevelopmentLevel.Average,
            >= 55 => DevelopmentLevel.NeedsAttention,
            _ => DevelopmentLevel.AtRisk
        };
    }

    /// <summary>
    /// 生成综合建议
    /// </summary>
    private List<string> GenerateRecommendations(
        AssessmentResult result,
        double physical, double cognitive, double social, double emotional, 
        AgeStage ageStage)
    {
        var recommendations = new List<string>();

        // 添加各维度建议
        recommendations.AddRange(_physicalService.GetRecommendations(physical, ageStage));
        recommendations.AddRange(_cognitiveService.GetRecommendations(cognitive, ageStage));
        recommendations.AddRange(_socialService.GetRecommendations(social, ageStage));
        recommendations.AddRange(_emotionalService.GetRecommendations(emotional, ageStage));

        // 添加综合建议
        recommendations.AddRange(GetOverallRecommendations(result.OverallScore, ageStage));

        // 多目标权衡建议
        recommendations.AddRange(GetBalancedDevelopmentRecommendations(
            physical, cognitive, social, emotional));

        return recommendations.Distinct().ToList();
    }

    /// <summary>
    /// 生成预警信息
    /// </summary>
    private List<string> GenerateAlerts(
        double physical, double cognitive, double social, double emotional, 
        AgeStage ageStage)
    {
        var alerts = new List<string>();

        alerts.AddRange(_physicalService.GetAlerts(physical, ageStage));
        alerts.AddRange(_cognitiveService.GetAlerts(cognitive, ageStage));
        alerts.AddRange(_socialService.GetAlerts(social, ageStage));
        alerts.AddRange(_emotionalService.GetAlerts(emotional, ageStage));

        return alerts.Distinct().ToList();
    }

    /// <summary>
    /// 获取综合建议
    /// </summary>
    private List<string> GetOverallRecommendations(double overallScore, AgeStage ageStage)
    {
        var recommendations = new List<string>();

        var ageText = ageStage switch
        {
            AgeStage.Infant_0_2 => "婴幼儿期",
            AgeStage.Preschool_3_7 => "学前期",
            AgeStage.Child_7_11 => "儿童期",
            _ => "少年期"
        };

        if (overallScore < 60)
        {
            recommendations.Add($"【综合评估】{ageText}发展低于预期，建议多维度专业评估");
            recommendations.Add("建议制定个性化发展干预计划");
        }
        else if (overallScore < 75)
        {
            recommendations.Add($"【综合评估】{ageText}发展基本正常，有提升空间");
            recommendations.Add("建议针对薄弱环节进行重点培养");
        }
        else if (overallScore < 85)
        {
            recommendations.Add($"【综合评估】{ageText}发展良好");
            recommendations.Add("建议继续均衡发展各项能力");
        }
        else
        {
            recommendations.Add($"【综合评估】{ageText}发展优秀");
            recommendations.Add("建议提供更多挑战性的学习机会");
        }

        return recommendations;
    }

    /// <summary>
    /// 获取均衡发展建议（多目标权衡）
    /// </summary>
    private List<string> GetBalancedDevelopmentRecommendations(
        double physical, double cognitive, double social, double emotional)
    {
        var recommendations = new List<string>();
        
        // 找出最弱项
        var scores = new Dictionary<string, double>
        {
            { "身体发育", physical },
            { "认知健康", cognitive },
            { "社会学习", social },
            { "情绪健康", emotional }
        };

        var weakest = scores.OrderBy(x => x.Value).First();
        var strongest = scores.OrderByDescending(x => x.Value).First();

        var gap = strongest.Value - weakest.Value;

        if (gap > 15)
        {
            recommendations.Add($"【均衡发展】注意到{weakest.Key}相对较弱，建议重点关注");
            recommendations.Add($"【多目标权衡】在保持{strongest.Key}优势的同时，加强{weakest.Key}训练");
        }
        else if (gap > 10)
        {
            recommendations.Add("【均衡发展】各维度发展较为均衡，可以继续保持");
        }
        else
        {
            recommendations.Add("【均衡发展】各维度发展非常均衡，这是理想状态");
        }

        return recommendations;
    }

    /// <summary>
    /// 辅助方法：获取评分
    /// </summary>
    private double GetScore(Dictionary<string, object> data, string key, double defaultValue)
    {
        if (data.TryGetValue(key, out var value))
        {
            return Convert.ToDouble(value);
        }
        return defaultValue;
    }

    /// <summary>
    /// 趋势分析（如果有历史数据）
    /// </summary>
    public TrendAnalysis AnalyzeTrend(List<AssessmentResult> historicalResults)
    {
        var analysis = new TrendAnalysis();

        if (historicalResults.Count < 2)
        {
            analysis.Message = "数据不足，需要至少2次评估记录";
            return analysis;
        }

        var latest = historicalResults.Last();
        var previous = historicalResults[^2];

        analysis.PhysicalTrend = CalculateTrend(
            previous.PhysicalDevelopment.TotalScore, 
            latest.PhysicalDevelopment.TotalScore);

        analysis.CognitiveTrend = CalculateTrend(
            previous.CognitiveHealth.TotalScore, 
            latest.CognitiveHealth.TotalScore);

        analysis.SocialTrend = CalculateTrend(
            previous.SocialLearning.TotalScore, 
            latest.SocialLearning.TotalScore);

        analysis.EmotionalTrend = CalculateTrend(
            previous.EmotionalHealth.TotalScore, 
            latest.EmotionalHealth.TotalScore);

        analysis.OverallTrend = CalculateTrend(
            previous.OverallScore, 
            latest.OverallScore);

        analysis.Message = GenerateTrendMessage(analysis);

        return analysis;
    }

    private TrendDirection CalculateTrend(double previous, double current)
    {
        var change = current - previous;
        if (change > 5) return TrendDirection.Improving;
        if (change < -5) return TrendDirection.Declining;
        return TrendDirection.Stable;
    }

    private string GenerateTrendMessage(TrendAnalysis analysis)
    {
        var improving = 0;
        var declining = 0;

        if (analysis.PhysicalTrend == TrendDirection.Improving) improving++;
        if (analysis.CognitiveTrend == TrendDirection.Improving) improving++;
        if (analysis.SocialTrend == TrendDirection.Improving) improving++;
        if (analysis.EmotionalTrend == TrendDirection.Improving) improving++;

        if (analysis.PhysicalTrend == TrendDirection.Declining) declining++;
        if (analysis.CognitiveTrend == TrendDirection.Declining) declining++;
        if (analysis.SocialTrend == TrendDirection.Declining) declining++;
        if (analysis.EmotionalTrend == TrendDirection.Declining) declining++;

        if (improving > declining)
            return "整体发展趋势向好，多个维度有所提升";
        if (declining > improving)
            return "需要关注，部分维度出现下降趋势";
        
        return "发展相对稳定，继续保持现有培养方式";
    }
}

/// <summary>
/// 趋势分析结果
/// </summary>
public class TrendAnalysis
{
    public TrendDirection PhysicalTrend { get; set; }
    public TrendDirection CognitiveTrend { get; set; }
    public TrendDirection SocialTrend { get; set; }
    public TrendDirection EmotionalTrend { get; set; }
    public TrendDirection OverallTrend { get; set; }
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// 趋势方向
/// </summary>
public enum TrendDirection
{
    Improving,   // 改善
    Stable,      // 稳定
    Declining    // 下降
}

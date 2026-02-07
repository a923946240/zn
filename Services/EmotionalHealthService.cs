namespace ChildDevelopmentAI.Services;

using ChildDevelopmentAI.Models;

/// <summary>
/// 情绪健康评估服务
/// </summary>
public class EmotionalHealthService : IAssessmentService
{
    /// <summary>
    /// 评估情绪健康
    /// </summary>
    public double Assess(ChildProfile child, Dictionary<string, object> data)
    {
        var ageStage = child.GetAgeStage();
        var score = new EmotionalHealthScore();

        // 情绪识别：识别自己的情绪
        score.EmotionRecognition = AssessEmotionRecognition(data, ageStage);

        // 情绪调节：管理和控制情绪
        score.EmotionRegulation = AssessEmotionRegulation(data, ageStage);

        // 情绪表达：恰当表达情绪
        score.EmotionExpression = AssessEmotionExpression(data, ageStage);

        // 心理韧性：面对挫折的恢复力
        score.PsychologicalResilience = AssessPsychologicalResilience(data, ageStage);

        // 压力应对：处理压力的能力
        score.StressCoping = AssessStressCoping(data, ageStage);

        // 计算总分
        score.TotalScore = (score.EmotionRecognition + score.EmotionRegulation + 
                           score.EmotionExpression + score.PsychologicalResilience + 
                           score.StressCoping) / 5.0;

        return score.TotalScore;
    }

    /// <summary>
    /// 评估情绪识别能力
    /// </summary>
    private double AssessEmotionRecognition(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 70.0;

        if (data.TryGetValue("self_emotion_awareness", out var awareness))
        {
            score += Convert.ToDouble(awareness) * 15;
        }

        if (data.TryGetValue("emotion_vocabulary", out var vocabulary))
        {
            score += Convert.ToDouble(vocabulary) * 12;
        }

        score = AdjustForAge(score, ageStage, 0.7, 0.85, 0.93, 1.0);
        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估情绪调节能力
    /// </summary>
    private double AssessEmotionRegulation(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 65.0;

        if (data.TryGetValue("emotional_control", out var control))
        {
            score += Convert.ToDouble(control) * 18;
        }

        if (data.TryGetValue("self_soothing", out var soothing))
        {
            score += Convert.ToDouble(soothing) * 15;
        }

        // 情绪调节能力随年龄显著提升
        score = AdjustForAge(score, ageStage, 0.6, 0.75, 0.88, 1.0);
        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估情绪表达能力
    /// </summary>
    private double AssessEmotionExpression(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 70.0;

        if (data.TryGetValue("appropriate_expression", out var expression))
        {
            score += Convert.ToDouble(expression) * 15;
        }

        if (data.TryGetValue("communication_clarity", out var clarity))
        {
            score += Convert.ToDouble(clarity) * 12;
        }

        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估心理韧性
    /// </summary>
    private double AssessPsychologicalResilience(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 65.0;

        if (data.TryGetValue("resilience_level", out var resilience))
        {
            score += Convert.ToDouble(resilience) * 20;
        }

        if (data.TryGetValue("recovery_speed", out var recovery))
        {
            score += Convert.ToDouble(recovery) * 15;
        }

        score = AdjustForAge(score, ageStage, 0.65, 0.8, 0.9, 1.0);
        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估压力应对能力
    /// </summary>
    private double AssessStressCoping(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 68.0;

        if (data.TryGetValue("coping_strategies", out var strategies))
        {
            var strategyList = strategies as List<string> ?? new();
            score += strategyList.Count * 4; // 每个应对策略加分
        }

        if (data.TryGetValue("stress_tolerance", out var tolerance))
        {
            score += Convert.ToDouble(tolerance) * 15;
        }

        score = AdjustForAge(score, ageStage, 0.7, 0.82, 0.92, 1.0);
        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 获取建议
    /// </summary>
    public List<string> GetRecommendations(double score, AgeStage ageStage)
    {
        var recommendations = new List<string>();

        if (score < 60)
        {
            recommendations.Add("建议寻求专业心理咨询");
            recommendations.Add("创建安全、支持性的家庭环境");
            recommendations.Add("教授基础情绪管理技巧");
            recommendations.Add("关注可能的心理健康问题");
        }
        else if (score < 75)
        {
            recommendations.Add("增加情绪教育，帮助认识和命名情绪");
            recommendations.Add("教授放松技巧，如深呼吸、冥想");
            recommendations.Add("鼓励健康的情绪表达方式");
            recommendations.Add("培养积极的应对策略");
        }
        else if (score < 85)
        {
            recommendations.Add("情绪健康状况良好");
            recommendations.Add("继续培养情绪智力");
            recommendations.Add("可以学习更高级的情绪管理技巧");
        }
        else
        {
            recommendations.Add("情绪健康状况优秀");
            recommendations.Add("可以帮助其他儿童处理情绪");
            recommendations.Add("培养情绪领导力");
        }

        return recommendations;
    }

    /// <summary>
    /// 获取预警
    /// </summary>
    public List<string> GetAlerts(double score, AgeStage ageStage)
    {
        var alerts = new List<string>();

        if (score < 50)
        {
            alerts.Add("【紧急】情绪健康问题严重，需要立即专业干预");
            alerts.Add("【关注】可能存在抑郁、焦虑等心理问题");
        }
        else if (score < 60)
        {
            alerts.Add("【警告】情绪调节能力不足，需要关注");
        }

        return alerts;
    }

    #region 辅助方法

    private double AdjustForAge(double score, AgeStage ageStage, 
        double factor0_2, double factor3_7, double factor7_11, double factor11Plus)
    {
        var factor = ageStage switch
        {
            AgeStage.Infant_0_2 => factor0_2,
            AgeStage.Preschool_3_7 => factor3_7,
            AgeStage.Child_7_11 => factor7_11,
            _ => factor11Plus
        };

        return score * factor;
    }

    #endregion
}

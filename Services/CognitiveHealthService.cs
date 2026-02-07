namespace ChildDevelopmentAI.Services;

using ChildDevelopmentAI.Models;

/// <summary>
/// 认知健康评估服务
/// </summary>
public class CognitiveHealthService : IAssessmentService
{
    /// <summary>
    /// 评估认知健康
    /// </summary>
    public double Assess(ChildProfile child, Dictionary<string, object> data)
    {
        var ageStage = child.GetAgeStage();
        var score = new CognitiveHealthScore();

        // 元认知监控：自我认知、计划能力
        score.MetacognitiveMonitoring = AssessMetacognition(data, ageStage);

        // 抽象推理：逻辑思维、概念理解
        score.AbstractReasoning = AssessAbstractReasoning(data, ageStage);

        // 工作记忆：短期记忆、信息保持
        score.WorkingMemory = AssessWorkingMemory(data, ageStage);

        // 因果推理：原因分析、结果预测
        score.CausalReasoning = AssessCausalReasoning(data, ageStage);

        // 知识迁移：学习应用、举一反三
        score.KnowledgeTransfer = AssessKnowledgeTransfer(data, ageStage);

        // 计算总分
        score.TotalScore = (score.MetacognitiveMonitoring + score.AbstractReasoning + 
                           score.WorkingMemory + score.CausalReasoning + 
                           score.KnowledgeTransfer) / 5.0;

        return score.TotalScore;
    }

    /// <summary>
    /// 评估元认知能力
    /// </summary>
    private double AssessMetacognition(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 65.0;

        if (data.TryGetValue("self_awareness", out var awareness))
        {
            score += Convert.ToDouble(awareness) * 15;
        }

        if (data.TryGetValue("planning_ability", out var planning))
        {
            score += Convert.ToDouble(planning) * 15;
        }

        // 年龄调整
        score = AdjustForAge(score, ageStage, 0.7, 0.85, 0.95, 1.0);
        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估抽象推理能力
    /// </summary>
    private double AssessAbstractReasoning(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 60.0;

        if (data.TryGetValue("logical_thinking", out var logical))
        {
            score += Convert.ToDouble(logical) * 20;
        }

        if (data.TryGetValue("pattern_recognition", out var pattern))
        {
            score += Convert.ToDouble(pattern) * 15;
        }

        score = AdjustForAge(score, ageStage, 0.6, 0.8, 0.9, 1.0);
        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估工作记忆
    /// </summary>
    private double AssessWorkingMemory(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 70.0;

        if (data.TryGetValue("memory_span", out var span))
        {
            var memorySpan = Convert.ToInt32(span);
            score = memorySpan * 12.5; // 8个单位为满分
        }

        if (data.TryGetValue("information_retention", out var retention))
        {
            score = (score + Convert.ToDouble(retention) * 100) / 2.0;
        }

        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估因果推理能力
    /// </summary>
    private double AssessCausalReasoning(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 65.0;

        if (data.TryGetValue("cause_effect_understanding", out var understanding))
        {
            score += Convert.ToDouble(understanding) * 20;
        }

        if (data.TryGetValue("prediction_accuracy", out var prediction))
        {
            score += Convert.ToDouble(prediction) * 15;
        }

        score = AdjustForAge(score, ageStage, 0.65, 0.8, 0.92, 1.0);
        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估知识迁移能力
    /// </summary>
    private double AssessKnowledgeTransfer(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 60.0;

        if (data.TryGetValue("application_ability", out var application))
        {
            score += Convert.ToDouble(application) * 20;
        }

        if (data.TryGetValue("generalization", out var generalization))
        {
            score += Convert.ToDouble(generalization) * 15;
        }

        score = AdjustForAge(score, ageStage, 0.6, 0.75, 0.88, 1.0);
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
            recommendations.Add("建议进行专业认知能力评估");
            recommendations.Add("考虑认知训练课程，提升思维能力");
            recommendations.Add("增加亲子互动，促进认知发展");
        }
        else if (score < 75)
        {
            recommendations.Add("提供更多解决问题的机会");
            recommendations.Add("鼓励探索性学习和自主思考");
            recommendations.Add("适当增加益智游戏和逻辑训练");
        }
        else if (score < 85)
        {
            recommendations.Add("认知发展良好，继续培养");
            recommendations.Add("可以尝试更复杂的思维挑战");
            recommendations.Add("培养创造性思维和批判性思考");
        }
        else
        {
            recommendations.Add("认知能力优秀，值得鼓励");
            recommendations.Add("可以接触更高阶的学习内容");
            recommendations.Add("培养专注力和深度思考能力");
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
            alerts.Add("【重要】认知发展显著落后，建议专业干预");
        }
        else if (score < 60)
        {
            alerts.Add("【警告】认知能力低于同龄水平，需要关注");
        }

        return alerts;
    }

    #region 辅助方法

    /// <summary>
    /// 根据年龄调整分数
    /// </summary>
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

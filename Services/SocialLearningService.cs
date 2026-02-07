namespace ChildDevelopmentAI.Services;

using ChildDevelopmentAI.Models;

/// <summary>
/// 社会学习评估服务
/// </summary>
public class SocialLearningService : IAssessmentService
{
    /// <summary>
    /// 评估社会学习能力
    /// </summary>
    public double Assess(ChildProfile child, Dictionary<string, object> data)
    {
        var ageStage = child.GetAgeStage();
        var score = new SocialLearningScore();

        // 社会认知：理解他人意图、社会规则
        score.SocialCognition = AssessSocialCognition(data, ageStage);

        // 情绪判断：识别他人情绪、共情能力
        score.EmotionalJudgment = AssessEmotionalJudgment(data, ageStage);

        // 伦理学习：道德判断、是非观念
        score.EthicsLearning = AssessEthicsLearning(data, ageStage);

        // 合作能力：团队协作、分享意识
        score.CooperativeAbility = AssessCooperativeAbility(data, ageStage);

        // 文化适应：多元文化理解、适应能力
        score.CulturalAdaptation = AssessCulturalAdaptation(data, ageStage);

        // 计算总分
        score.TotalScore = (score.SocialCognition + score.EmotionalJudgment + 
                           score.EthicsLearning + score.CooperativeAbility + 
                           score.CulturalAdaptation) / 5.0;

        return score.TotalScore;
    }

    /// <summary>
    /// 评估社会认知能力
    /// </summary>
    private double AssessSocialCognition(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 65.0;

        if (data.TryGetValue("perspective_taking", out var perspective))
        {
            score += Convert.ToDouble(perspective) * 18;
        }

        if (data.TryGetValue("social_rules_understanding", out var rules))
        {
            score += Convert.ToDouble(rules) * 15;
        }

        // 根据年龄调整期望值
        score = AdjustForAge(score, ageStage, 0.7, 0.85, 0.93, 1.0);
        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估情绪判断能力
    /// </summary>
    private double AssessEmotionalJudgment(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 70.0;

        if (data.TryGetValue("emotion_recognition_others", out var recognition))
        {
            score += Convert.ToDouble(recognition) * 15;
        }

        if (data.TryGetValue("empathy_level", out var empathy))
        {
            score += Convert.ToDouble(empathy) * 15;
        }

        score = AdjustForAge(score, ageStage, 0.65, 0.8, 0.9, 1.0);
        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估伦理学习能力
    /// </summary>
    private double AssessEthicsLearning(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 60.0;

        if (data.TryGetValue("moral_judgment", out var moral))
        {
            score += Convert.ToDouble(moral) * 20;
        }

        if (data.TryGetValue("fairness_understanding", out var fairness))
        {
            score += Convert.ToDouble(fairness) * 18;
        }

        // 伦理判断随年龄发展显著
        score = AdjustForAge(score, ageStage, 0.6, 0.75, 0.9, 1.0);
        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估合作能力
    /// </summary>
    private double AssessCooperativeAbility(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 70.0;

        if (data.TryGetValue("teamwork_skill", out var teamwork))
        {
            score += Convert.ToDouble(teamwork) * 15;
        }

        if (data.TryGetValue("sharing_willingness", out var sharing))
        {
            score += Convert.ToDouble(sharing) * 12;
        }

        if (data.TryGetValue("conflict_resolution", out var resolution))
        {
            score += Convert.ToDouble(resolution) * 8;
        }

        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估文化适应能力
    /// </summary>
    private double AssessCulturalAdaptation(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 75.0;

        if (data.TryGetValue("cultural_awareness", out var awareness))
        {
            score += Convert.ToDouble(awareness) * 12;
        }

        if (data.TryGetValue("adaptation_flexibility", out var flexibility))
        {
            score += Convert.ToDouble(flexibility) * 10;
        }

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
            recommendations.Add("建议增加社交互动机会");
            recommendations.Add("参加小组活动，培养合作意识");
            recommendations.Add("家长示范社交技能，引导模仿学习");
            recommendations.Add("必要时寻求儿童心理咨询帮助");
        }
        else if (score < 75)
        {
            recommendations.Add("鼓励参与团队游戏和活动");
            recommendations.Add("培养同理心，理解他人感受");
            recommendations.Add("通过角色扮演练习社交场景");
        }
        else if (score < 85)
        {
            recommendations.Add("社交能力发展良好");
            recommendations.Add("可以尝试更复杂的社交情境");
            recommendations.Add("培养领导力和组织能力");
        }
        else
        {
            recommendations.Add("社交学习能力优秀");
            recommendations.Add("可以承担小组长等角色");
            recommendations.Add("继续发展跨文化交流能力");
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
            alerts.Add("【重要】社交能力明显不足，建议专业评估");
            alerts.Add("【关注】可能存在社交障碍，需要干预");
        }
        else if (score < 60)
        {
            alerts.Add("【警告】社交技能低于同龄水平");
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

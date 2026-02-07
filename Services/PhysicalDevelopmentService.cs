namespace ChildDevelopmentAI.Services;

using ChildDevelopmentAI.Models;

/// <summary>
/// 身体发育评估服务
/// </summary>
public class PhysicalDevelopmentService : IAssessmentService
{
    /// <summary>
    /// 评估身体发育
    /// </summary>
    public double Assess(ChildProfile child, Dictionary<string, object> data)
    {
        var ageStage = child.GetAgeStage();
        var score = new PhysicalDevelopmentScore();

        // 体格评估：身高、体重、头围等
        score.PhysicalAssessment = AssessPhysicalMetrics(data, ageStage);

        // 认知灵活性
        score.CognitivePlasticity = AssessCognitivePlasticity(data, ageStage);

        // 大动作技能：爬行、走路、跑跳等
        score.GrossMotorSkills = AssessGrossMotorSkills(data, ageStage);

        // 精细动作：抓握、书写、绘画等
        score.FineMotorSkills = AssessFineMotorSkills(data, ageStage);

        // 计算总分
        score.TotalScore = (score.PhysicalAssessment + score.CognitivePlasticity + 
                           score.GrossMotorSkills + score.FineMotorSkills) / 4.0;

        return score.TotalScore;
    }

    /// <summary>
    /// 评估体格指标
    /// </summary>
    private double AssessPhysicalMetrics(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 75.0; // 基础分

        if (data.TryGetValue("height", out var height))
        {
            score += EvaluateMetric(Convert.ToDouble(height), GetHeightStandard(ageStage));
        }

        if (data.TryGetValue("weight", out var weight))
        {
            score += EvaluateMetric(Convert.ToDouble(weight), GetWeightStandard(ageStage));
        }

        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估认知灵活性
    /// </summary>
    private double AssessCognitivePlasticity(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 70.0;

        if (data.TryGetValue("learning_speed", out var learningSpeed))
        {
            score += Convert.ToDouble(learningSpeed) * 10;
        }

        if (data.TryGetValue("adaptation_ability", out var adaptation))
        {
            score += Convert.ToDouble(adaptation) * 8;
        }

        return Math.Min(score, 100.0);
    }

    /// <summary>
    /// 评估大动作技能
    /// </summary>
    private double AssessGrossMotorSkills(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 70.0;

        var milestones = GetGrossMotorMilestones(ageStage);
        if (data.TryGetValue("gross_motor_achievements", out var achievements))
        {
            var achievementList = achievements as List<string> ?? new();
            var completionRate = achievementList.Count / (double)milestones.Count;
            score = completionRate * 100;
        }

        return score;
    }

    /// <summary>
    /// 评估精细动作技能
    /// </summary>
    private double AssessFineMotorSkills(Dictionary<string, object> data, AgeStage ageStage)
    {
        double score = 70.0;

        if (data.TryGetValue("hand_eye_coordination", out var coordination))
        {
            score = Convert.ToDouble(coordination) * 100;
        }

        if (data.TryGetValue("fine_motor_control", out var control))
        {
            score = (score + Convert.ToDouble(control) * 100) / 2.0;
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
            recommendations.Add("建议进行专业医学检查，评估发育状况");
            recommendations.Add("制定个性化的康复训练计划");
        }
        else if (score < 75)
        {
            recommendations.Add("增加户外活动时间，促进大动作发展");
            recommendations.Add("提供适龄的精细动作训练玩具");
        }
        else if (score < 85)
        {
            recommendations.Add("保持现有的运动习惯");
            recommendations.Add("可以尝试更多样化的体育活动");
        }
        else
        {
            recommendations.Add("发育状况良好，继续保持");
            recommendations.Add("可以尝试更具挑战性的运动项目");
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
            alerts.Add("【重要】身体发育明显落后，需要立即就医");
        }
        else if (score < 60)
        {
            alerts.Add("【警告】身体发育低于正常水平，建议专业评估");
        }

        return alerts;
    }

    #region 辅助方法

    private double EvaluateMetric(double actual, double standard)
    {
        var difference = Math.Abs(actual - standard) / standard;
        if (difference < 0.1) return 10.0;
        if (difference < 0.2) return 7.0;
        if (difference < 0.3) return 4.0;
        return 0.0;
    }

    private double GetHeightStandard(AgeStage ageStage)
    {
        return ageStage switch
        {
            AgeStage.Infant_0_2 => 85.0,      // 0-2岁平均身高
            AgeStage.Preschool_3_7 => 110.0,  // 3-7岁平均身高
            AgeStage.Child_7_11 => 135.0,     // 7-11岁平均身高
            _ => 150.0                         // 11岁+平均身高
        };
    }

    private double GetWeightStandard(AgeStage ageStage)
    {
        return ageStage switch
        {
            AgeStage.Infant_0_2 => 12.0,      // 0-2岁平均体重
            AgeStage.Preschool_3_7 => 19.0,   // 3-7岁平均体重
            AgeStage.Child_7_11 => 30.0,      // 7-11岁平均体重
            _ => 42.0                          // 11岁+平均体重
        };
    }

    private List<string> GetGrossMotorMilestones(AgeStage ageStage)
    {
        return ageStage switch
        {
            AgeStage.Infant_0_2 => new() { "翻身", "坐立", "爬行", "站立", "行走" },
            AgeStage.Preschool_3_7 => new() { "跑步", "跳跃", "单脚站立", "骑车", "攀爬" },
            AgeStage.Child_7_11 => new() { "协调跑步", "球类运动", "游泳", "跳绳", "体操动作" },
            _ => new() { "竞技运动", "复杂协调", "耐力运动", "力量训练", "团队配合" }
        };
    }

    #endregion
}

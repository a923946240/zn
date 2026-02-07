using ChildDevelopmentAI.Models;
using ChildDevelopmentAI.Services;
using Newtonsoft.Json;

namespace ChildDevelopmentAI;

/// <summary>
/// 婴幼儿发展AI评估系统 - 主程序
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("  婴幼儿发展AI评估系统");
        Console.WriteLine("  Infant & Child Development AI System");
        Console.WriteLine("========================================\n");

        // 创建AI推理引擎
        var engine = new AIInferenceEngine();

        // 运行示例评估
        RunSampleAssessments(engine);

        // 如果是交互式控制台，等待用户输入
        if (!Console.IsInputRedirected)
        {
            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("\n程序执行完成。");
        }
    }

    /// <summary>
    /// 运行示例评估
    /// </summary>
    static void RunSampleAssessments(AIInferenceEngine engine)
    {
        // 示例1：2岁婴幼儿
        Console.WriteLine("\n【示例1】2岁婴幼儿发展评估");
        Console.WriteLine("----------------------------------------");
        var infant = CreateInfantProfile();
        var infantData = CreateInfantAssessmentData();
        var infantResult = engine.PerformComprehensiveAssessment(infant, infantData);
        DisplayAssessmentResult(infantResult);

        // 示例2：5岁学前儿童
        Console.WriteLine("\n【示例2】5岁学前儿童发展评估");
        Console.WriteLine("----------------------------------------");
        var preschool = CreatePreschoolProfile();
        var preschoolData = CreatePreschoolAssessmentData();
        var preschoolResult = engine.PerformComprehensiveAssessment(preschool, preschoolData);
        DisplayAssessmentResult(preschoolResult);

        // 示例3：9岁儿童
        Console.WriteLine("\n【示例3】9岁儿童发展评估");
        Console.WriteLine("----------------------------------------");
        var child = CreateChildProfile();
        var childData = CreateChildAssessmentData();
        var childResult = engine.PerformComprehensiveAssessment(child, childData);
        DisplayAssessmentResult(childResult);

        // 示例4：趋势分析
        Console.WriteLine("\n【示例4】发展趋势分析");
        Console.WriteLine("----------------------------------------");
        var trendResults = new List<AssessmentResult> { preschoolResult, childResult };
        var trend = engine.AnalyzeTrend(trendResults);
        DisplayTrendAnalysis(trend);
    }

    #region 创建测试数据

    static ChildProfile CreateInfantProfile()
    {
        return new ChildProfile
        {
            ChildId = "CHILD001",
            Name = "小明",
            AgeInMonths = 24, // 2岁
            Gender = Gender.Male,
            CreatedAt = DateTime.Now
        };
    }

    static ChildProfile CreatePreschoolProfile()
    {
        return new ChildProfile
        {
            ChildId = "CHILD002",
            Name = "小红",
            AgeInMonths = 60, // 5岁
            Gender = Gender.Female,
            CreatedAt = DateTime.Now
        };
    }

    static ChildProfile CreateChildProfile()
    {
        return new ChildProfile
        {
            ChildId = "CHILD003",
            Name = "小华",
            AgeInMonths = 108, // 9岁
            Gender = Gender.Male,
            CreatedAt = DateTime.Now
        };
    }

    static Dictionary<string, Dictionary<string, object>> CreateInfantAssessmentData()
    {
        return new Dictionary<string, Dictionary<string, object>>
        {
            ["physical"] = new Dictionary<string, object>
            {
                ["height"] = 87.0,
                ["weight"] = 12.5,
                ["learning_speed"] = 0.7,
                ["adaptation_ability"] = 0.75,
                ["hand_eye_coordination"] = 0.72,
                ["fine_motor_control"] = 0.68,
                ["gross_motor_achievements"] = new List<string> { "翻身", "坐立", "爬行", "站立", "行走" }
            },
            ["cognitive"] = new Dictionary<string, object>
            {
                ["self_awareness"] = 0.65,
                ["planning_ability"] = 0.55,
                ["logical_thinking"] = 0.60,
                ["pattern_recognition"] = 0.68,
                ["memory_span"] = 3,
                ["information_retention"] = 0.70,
                ["cause_effect_understanding"] = 0.65,
                ["prediction_accuracy"] = 0.58,
                ["application_ability"] = 0.60,
                ["generalization"] = 0.62
            },
            ["social"] = new Dictionary<string, object>
            {
                ["perspective_taking"] = 0.50,
                ["social_rules_understanding"] = 0.55,
                ["emotion_recognition_others"] = 0.65,
                ["empathy_level"] = 0.60,
                ["moral_judgment"] = 0.45,
                ["fairness_understanding"] = 0.48,
                ["teamwork_skill"] = 0.55,
                ["sharing_willingness"] = 0.58,
                ["conflict_resolution"] = 0.50,
                ["cultural_awareness"] = 0.60,
                ["adaptation_flexibility"] = 0.65
            },
            ["emotional"] = new Dictionary<string, object>
            {
                ["self_emotion_awareness"] = 0.70,
                ["emotion_vocabulary"] = 0.60,
                ["emotional_control"] = 0.55,
                ["self_soothing"] = 0.58,
                ["appropriate_expression"] = 0.65,
                ["communication_clarity"] = 0.62,
                ["resilience_level"] = 0.68,
                ["recovery_speed"] = 0.65,
                ["coping_strategies"] = new List<string> { "寻求安慰", "玩玩具" },
                ["stress_tolerance"] = 0.60
            }
        };
    }

    static Dictionary<string, Dictionary<string, object>> CreatePreschoolAssessmentData()
    {
        return new Dictionary<string, Dictionary<string, object>>
        {
            ["physical"] = new Dictionary<string, object>
            {
                ["height"] = 112.0,
                ["weight"] = 19.5,
                ["learning_speed"] = 0.80,
                ["adaptation_ability"] = 0.82,
                ["hand_eye_coordination"] = 0.78,
                ["fine_motor_control"] = 0.76,
                ["gross_motor_achievements"] = new List<string> { "跑步", "跳跃", "单脚站立", "骑车" }
            },
            ["cognitive"] = new Dictionary<string, object>
            {
                ["self_awareness"] = 0.75,
                ["planning_ability"] = 0.70,
                ["logical_thinking"] = 0.72,
                ["pattern_recognition"] = 0.78,
                ["memory_span"] = 5,
                ["information_retention"] = 0.76,
                ["cause_effect_understanding"] = 0.74,
                ["prediction_accuracy"] = 0.71,
                ["application_ability"] = 0.73,
                ["generalization"] = 0.75
            },
            ["social"] = new Dictionary<string, object>
            {
                ["perspective_taking"] = 0.70,
                ["social_rules_understanding"] = 0.75,
                ["emotion_recognition_others"] = 0.78,
                ["empathy_level"] = 0.76,
                ["moral_judgment"] = 0.68,
                ["fairness_understanding"] = 0.72,
                ["teamwork_skill"] = 0.74,
                ["sharing_willingness"] = 0.77,
                ["conflict_resolution"] = 0.70,
                ["cultural_awareness"] = 0.73,
                ["adaptation_flexibility"] = 0.75
            },
            ["emotional"] = new Dictionary<string, object>
            {
                ["self_emotion_awareness"] = 0.80,
                ["emotion_vocabulary"] = 0.75,
                ["emotional_control"] = 0.72,
                ["self_soothing"] = 0.74,
                ["appropriate_expression"] = 0.78,
                ["communication_clarity"] = 0.76,
                ["resilience_level"] = 0.77,
                ["recovery_speed"] = 0.75,
                ["coping_strategies"] = new List<string> { "深呼吸", "寻求帮助", "玩游戏", "画画" },
                ["stress_tolerance"] = 0.73
            }
        };
    }

    static Dictionary<string, Dictionary<string, object>> CreateChildAssessmentData()
    {
        return new Dictionary<string, Dictionary<string, object>>
        {
            ["physical"] = new Dictionary<string, object>
            {
                ["height"] = 136.0,
                ["weight"] = 30.5,
                ["learning_speed"] = 0.85,
                ["adaptation_ability"] = 0.87,
                ["hand_eye_coordination"] = 0.84,
                ["fine_motor_control"] = 0.83,
                ["gross_motor_achievements"] = new List<string> { "协调跑步", "球类运动", "游泳", "跳绳", "体操动作" }
            },
            ["cognitive"] = new Dictionary<string, object>
            {
                ["self_awareness"] = 0.85,
                ["planning_ability"] = 0.82,
                ["logical_thinking"] = 0.86,
                ["pattern_recognition"] = 0.88,
                ["memory_span"] = 7,
                ["information_retention"] = 0.84,
                ["cause_effect_understanding"] = 0.85,
                ["prediction_accuracy"] = 0.83,
                ["application_ability"] = 0.84,
                ["generalization"] = 0.86
            },
            ["social"] = new Dictionary<string, object>
            {
                ["perspective_taking"] = 0.82,
                ["social_rules_understanding"] = 0.85,
                ["emotion_recognition_others"] = 0.86,
                ["empathy_level"] = 0.84,
                ["moral_judgment"] = 0.80,
                ["fairness_understanding"] = 0.83,
                ["teamwork_skill"] = 0.85,
                ["sharing_willingness"] = 0.84,
                ["conflict_resolution"] = 0.81,
                ["cultural_awareness"] = 0.82,
                ["adaptation_flexibility"] = 0.84
            },
            ["emotional"] = new Dictionary<string, object>
            {
                ["self_emotion_awareness"] = 0.87,
                ["emotion_vocabulary"] = 0.85,
                ["emotional_control"] = 0.83,
                ["self_soothing"] = 0.84,
                ["appropriate_expression"] = 0.86,
                ["communication_clarity"] = 0.85,
                ["resilience_level"] = 0.85,
                ["recovery_speed"] = 0.84,
                ["coping_strategies"] = new List<string> { "运动", "写日记", "找朋友倾诉", "听音乐", "阅读" },
                ["stress_tolerance"] = 0.83
            }
        };
    }

    #endregion

    #region 显示结果

    /// <summary>
    /// 显示评估结果
    /// </summary>
    static void DisplayAssessmentResult(AssessmentResult result)
    {
        Console.WriteLine($"\n儿童信息：");
        Console.WriteLine($"  姓名：{result.Child.Name}");
        Console.WriteLine($"  年龄：{result.Child.AgeInMonths}个月 ({result.Child.AgeInMonths / 12}岁)");
        Console.WriteLine($"  性别：{GetGenderText(result.Child.Gender)}");
        Console.WriteLine($"  年龄段：{GetAgeStageText(result.Child.GetAgeStage())}");

        Console.WriteLine($"\n评估得分：");
        Console.WriteLine($"  身体发育：{result.PhysicalDevelopment.TotalScore:F2}分");
        Console.WriteLine($"    - 体格评估：{result.PhysicalDevelopment.PhysicalAssessment:F2}");
        Console.WriteLine($"    - 认知灵活性：{result.PhysicalDevelopment.CognitivePlasticity:F2}");
        Console.WriteLine($"    - 大动作技能：{result.PhysicalDevelopment.GrossMotorSkills:F2}");
        Console.WriteLine($"    - 精细动作：{result.PhysicalDevelopment.FineMotorSkills:F2}");

        Console.WriteLine($"\n  认知健康：{result.CognitiveHealth.TotalScore:F2}分");
        Console.WriteLine($"    - 元认知监控：{result.CognitiveHealth.MetacognitiveMonitoring:F2}");
        Console.WriteLine($"    - 抽象推理：{result.CognitiveHealth.AbstractReasoning:F2}");
        Console.WriteLine($"    - 工作记忆：{result.CognitiveHealth.WorkingMemory:F2}");
        Console.WriteLine($"    - 因果推理：{result.CognitiveHealth.CausalReasoning:F2}");
        Console.WriteLine($"    - 知识迁移：{result.CognitiveHealth.KnowledgeTransfer:F2}");

        Console.WriteLine($"\n  社会学习：{result.SocialLearning.TotalScore:F2}分");
        Console.WriteLine($"    - 社会认知：{result.SocialLearning.SocialCognition:F2}");
        Console.WriteLine($"    - 情绪判断：{result.SocialLearning.EmotionalJudgment:F2}");
        Console.WriteLine($"    - 伦理学习：{result.SocialLearning.EthicsLearning:F2}");
        Console.WriteLine($"    - 合作能力：{result.SocialLearning.CooperativeAbility:F2}");
        Console.WriteLine($"    - 文化适应：{result.SocialLearning.CulturalAdaptation:F2}");

        Console.WriteLine($"\n  情绪健康：{result.EmotionalHealth.TotalScore:F2}分");
        Console.WriteLine($"    - 情绪识别：{result.EmotionalHealth.EmotionRecognition:F2}");
        Console.WriteLine($"    - 情绪调节：{result.EmotionalHealth.EmotionRegulation:F2}");
        Console.WriteLine($"    - 情绪表达：{result.EmotionalHealth.EmotionExpression:F2}");
        Console.WriteLine($"    - 心理韧性：{result.EmotionalHealth.PsychologicalResilience:F2}");
        Console.WriteLine($"    - 压力应对：{result.EmotionalHealth.StressCoping:F2}");

        Console.WriteLine($"\n综合评估：");
        Console.WriteLine($"  总分：{result.OverallScore:F2}分");
        Console.WriteLine($"  发展等级：{GetDevelopmentLevelText(result.DevelopmentLevel)}");

        if (result.Alerts.Any())
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n⚠️  预警信息：");
            foreach (var alert in result.Alerts)
            {
                Console.WriteLine($"  {alert}");
            }
            Console.ResetColor();
        }

        if (result.Recommendations.Any())
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n💡 发展建议（显示前8条）：");
            foreach (var rec in result.Recommendations.Take(8))
            {
                Console.WriteLine($"  • {rec}");
            }
            Console.ResetColor();
        }

        // 保存为JSON
        SaveResultAsJson(result);
    }

    /// <summary>
    /// 显示趋势分析
    /// </summary>
    static void DisplayTrendAnalysis(TrendAnalysis trend)
    {
        Console.WriteLine($"\n发展趋势分析：");
        Console.WriteLine($"  身体发育：{GetTrendText(trend.PhysicalTrend)}");
        Console.WriteLine($"  认知健康：{GetTrendText(trend.CognitiveTrend)}");
        Console.WriteLine($"  社会学习：{GetTrendText(trend.SocialTrend)}");
        Console.WriteLine($"  情绪健康：{GetTrendText(trend.EmotionalTrend)}");
        Console.WriteLine($"  综合趋势：{GetTrendText(trend.OverallTrend)}");
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n  分析结论：{trend.Message}");
        Console.ResetColor();
    }

    /// <summary>
    /// 保存结果为JSON文件
    /// </summary>
    static void SaveResultAsJson(AssessmentResult result)
    {
        try
        {
            var json = JsonConvert.SerializeObject(result, Formatting.Indented);
            var fileName = $"assessment_{result.Child.ChildId}_{DateTime.Now:yyyyMMddHHmmss}.json";
            File.WriteAllText(fileName, json);
            Console.WriteLine($"\n✓ 评估结果已保存至：{fileName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✗ 保存失败：{ex.Message}");
        }
    }

    #endregion

    #region 辅助方法

    static string GetGenderText(Gender gender)
    {
        return gender switch
        {
            Gender.Male => "男",
            Gender.Female => "女",
            _ => "其他"
        };
    }

    static string GetAgeStageText(AgeStage stage)
    {
        return stage switch
        {
            AgeStage.Infant_0_2 => "婴幼儿期（0-2岁）",
            AgeStage.Preschool_3_7 => "学前期（3-7岁）",
            AgeStage.Child_7_11 => "儿童期（7-11岁）",
            _ => "少年期（11岁+）"
        };
    }

    static string GetDevelopmentLevelText(DevelopmentLevel level)
    {
        return level switch
        {
            DevelopmentLevel.Excellent => "优秀 ⭐⭐⭐⭐⭐",
            DevelopmentLevel.Good => "良好 ⭐⭐⭐⭐",
            DevelopmentLevel.Average => "一般 ⭐⭐⭐",
            DevelopmentLevel.NeedsAttention => "需要关注 ⭐⭐",
            _ => "风险 ⚠️"
        };
    }

    static string GetTrendText(TrendDirection direction)
    {
        return direction switch
        {
            TrendDirection.Improving => "↗️ 改善",
            TrendDirection.Stable => "→ 稳定",
            _ => "↘️ 下降"
        };
    }

    #endregion
}

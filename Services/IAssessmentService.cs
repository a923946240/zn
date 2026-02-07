namespace ChildDevelopmentAI.Services;

using ChildDevelopmentAI.Models;

/// <summary>
/// 评估服务接口
/// </summary>
public interface IAssessmentService
{
    /// <summary>
    /// 执行评估
    /// </summary>
    /// <param name="child">儿童信息</param>
    /// <param name="data">评估数据</param>
    /// <returns>评估分数</returns>
    double Assess(ChildProfile child, Dictionary<string, object> data);

    /// <summary>
    /// 获取建议
    /// </summary>
    /// <param name="score">评估分数</param>
    /// <param name="ageStage">年龄段</param>
    /// <returns>建议列表</returns>
    List<string> GetRecommendations(double score, AgeStage ageStage);

    /// <summary>
    /// 获取预警
    /// </summary>
    /// <param name="score">评估分数</param>
    /// <param name="ageStage">年龄段</param>
    /// <returns>预警列表</returns>
    List<string> GetAlerts(double score, AgeStage ageStage);
}

namespace ChildDevelopmentAI.Models;

/// <summary>
/// 儿童基本信息档案
/// </summary>
public class ChildProfile
{
    /// <summary>
    /// 儿童ID
    /// </summary>
    public string ChildId { get; set; } = string.Empty;

    /// <summary>
    /// 姓名
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 年龄（月）
    /// </summary>
    public int AgeInMonths { get; set; }

    /// <summary>
    /// 性别
    /// </summary>
    public Gender Gender { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 获取年龄段
    /// </summary>
    public AgeStage GetAgeStage()
    {
        return AgeInMonths switch
        {
            <= 24 => AgeStage.Infant_0_2,      // 0-2岁
            <= 84 => AgeStage.Preschool_3_7,   // 3-7岁
            <= 132 => AgeStage.Child_7_11,     // 7-11岁
            _ => AgeStage.Preteen_11Plus       // 11岁+
        };
    }
}

/// <summary>
/// 性别枚举
/// </summary>
public enum Gender
{
    Male,      // 男
    Female,    // 女
    Other      // 其他
}

/// <summary>
/// 年龄段枚举
/// </summary>
public enum AgeStage
{
    Infant_0_2,        // 婴幼儿期（0-2岁）
    Preschool_3_7,     // 学前期（3-7岁）
    Child_7_11,        // 儿童期（7-11岁）
    Preteen_11Plus     // 少年期（11岁+）
}

namespace HumanCognitionAI.Core.Foundation.Processing;

using HumanCognitionAI.Core.Common;

/// <summary>
/// 认知处理核心 - 归纳与演绎、多目标校衡、抽象推理
/// 
/// 负责协调基础认知操作:
/// - 抽象推理: 从具体到抽象的概念提取
/// - 模式识别: 识别输入中的模式与结构
/// - 注意力分配: 基于优先级的资源调度
/// - 认知负荷管理: 防止过载
/// </summary>
public class CognitiveProcessor : ICognitiveModule
{
    public string Name => "认知处理核心";

    // 处理容量上限
    private const double MaxCognitiveLoad = 1.0;

    // 当前认知负荷
    private double _currentLoad;

    // 注意力聚焦栈
    private readonly Stack<string> _attentionStack = new();

    // 抽象概念缓存
    private readonly Dictionary<string, List<string>> _abstractConcepts = [];

    // 模式库
    private readonly List<(string Pattern, string Meaning)> _patterns = [];

    #region 注意力管理

    /// <summary>注意力聚焦 - 将注意力转移到目标上</summary>
    public bool Focus(string target, double requiredLoad = 0.2)
    {
        if (_currentLoad + requiredLoad > MaxCognitiveLoad)
            return false; // 认知超载,无法聚焦

        _attentionStack.Push(target);
        _currentLoad += requiredLoad;
        return true;
    }

    /// <summary>释放当前注意力焦点</summary>
    public string? Unfocus()
    {
        if (_attentionStack.Count == 0) return null;

        var released = _attentionStack.Pop();
        _currentLoad = Math.Max(0, _currentLoad - 0.2);
        return released;
    }

    /// <summary>获取当前注意力焦点</summary>
    public string? GetCurrentFocus() => _attentionStack.Count > 0 ? _attentionStack.Peek() : null;

    #endregion

    #region 抽象推理

    /// <summary>抽象化 - 从具体实例提取抽象概念</summary>
    public string Abstract(List<string> instances)
    {
        if (instances.Count == 0) return "空";

        // 提取共同词汇作为抽象概念
        var wordSets = instances
            .Select(i => new HashSet<string>(i.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(w => w.ToLowerInvariant())))
            .ToList();

        if (wordSets.Count == 0) return instances[0];

        var common = wordSets[0];
        foreach (var set in wordSets.Skip(1))
            common.IntersectWith(set);

        var concept = common.Count > 0
            ? string.Join(" ", common)
            : $"类别({instances.Count}个实例)";

        // 缓存抽象结果
        _abstractConcepts[concept] = [.. instances];

        return concept;
    }

    /// <summary>具体化 - 从抽象概念获取具体实例</summary>
    public List<string> Concretize(string concept)
    {
        return _abstractConcepts.TryGetValue(concept, out var instances)
            ? instances
            : [];
    }

    #endregion

    #region 模式识别

    /// <summary>学习模式</summary>
    public void LearnPattern(string pattern, string meaning)
    {
        _patterns.Add((pattern, meaning));
    }

    /// <summary>识别输入中的模式</summary>
    public List<string> RecognizePatterns(string input)
    {
        return _patterns
            .Where(p => input.Contains(p.Pattern, StringComparison.OrdinalIgnoreCase))
            .Select(p => $"{p.Pattern} -> {p.Meaning}")
            .ToList();
    }

    #endregion

    #region ICognitiveModule

    public async Task<CognitiveEvent?> ProcessAsync(CognitiveEvent input)
    {
        await Task.CompletedTask;

        var content = input.Data.TryGetValue("content", out var c) ? c?.ToString() ?? "" : "";

        // 尝试聚焦
        var focused = Focus(content, input.Priority * 0.5);
        if (!focused)
        {
            return new CognitiveEvent
            {
                EventType = "cognitive_overload",
                Source = Name,
                Priority = 1.0,
                Data = new()
                {
                    ["message"] = "认知超载,无法处理新输入",
                    ["current_load"] = _currentLoad
                }
            };
        }

        // 模式识别
        var patterns = RecognizePatterns(content);

        return new CognitiveEvent
        {
            EventType = "processed",
            Source = Name,
            Priority = input.Priority,
            Data = new()
            {
                ["content"] = content,
                ["focus"] = GetCurrentFocus() ?? "",
                ["patterns_found"] = patterns,
                ["cognitive_load"] = _currentLoad
            }
        };
    }

    public Dictionary<string, object> GetState() => new()
    {
        ["cognitive_load"] = _currentLoad,
        ["max_load"] = MaxCognitiveLoad,
        ["attention_depth"] = _attentionStack.Count,
        ["current_focus"] = GetCurrentFocus() ?? "无",
        ["known_patterns"] = _patterns.Count,
        ["abstract_concepts"] = _abstractConcepts.Count
    };

    public void Reset()
    {
        _currentLoad = 0;
        _attentionStack.Clear();
        _abstractConcepts.Clear();
        _patterns.Clear();
    }

    #endregion
}

namespace HumanCognitionAI.Core.Development;

using HumanCognitionAI.Core.Common;

/// <summary>
/// 概念节点 - 概念层次构建的基本单元
/// </summary>
public class ConceptNode
{
    public string Name { get; init; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int AbstractionLevel { get; set; } // 0=最具体, 越大越抽象
    public HashSet<string> Children { get; init; } = [];
    public HashSet<string> Parents { get; init; } = [];
    public Dictionary<string, double> Features { get; init; } = [];
    public int ExperienceCount { get; set; }
    public DateTime LearnedAt { get; init; } = DateTime.UtcNow;
}

/// <summary>
/// 发展维度系统 - 实现发展阶段、概念学习、文化内化
/// 
/// 核心机制:
/// - 发展阶段: 皮亚杰认知发展 (感知运动/前运算/具体运算/形式运算)
/// - 概念学习: 概念层次构建 + 从实例归纳 + 概念区分机制
/// - 文化内化: 文化规范习得 + 社会规范学习
/// - 感知与概念系统: 感知驱动概念形成
/// - 视觉流处理: 多模态融合的发展
/// - 预测性感知: 基于发展阶段的预测能力
/// - 语言文化: 语言习得与文化传承
/// - 发展与学习: 奖励预测 + 学习机制
/// - 模式发现: 从经验中发现规律
/// </summary>
public class DevelopmentSystem : ICognitiveModule
{
    public string Name => "发展系统";

    // 当前发展阶段
    private DevelopmentStage _currentStage = DevelopmentStage.FormalOperational;

    // 发展经验值 (决定阶段转换)
    private double _experience;

    // 概念网络
    private readonly Dictionary<string, ConceptNode> _conceptNetwork = [];

    // 文化知识库
    private readonly Dictionary<string, string> _culturalKnowledge = [];

    // 语言能力
    private double _languageAbility = 0.8;

    // 学习率 (随发展阶段变化)
    private double _learningRate = 0.1;

    // 奖励预测记录
    private readonly List<(string Action, double PredictedReward, double ActualReward)> _rewardHistory = [];

    // 发现的模式
    private readonly List<(string Pattern, int Frequency, double Confidence)> _discoveredPatterns = [];

    #region 发展阶段

    /// <summary>获取当前发展阶段的认知能力描述</summary>
    public Dictionary<string, double> GetStageCapabilities()
    {
        return _currentStage switch
        {
            DevelopmentStage.Sensorimotor => new()
            {
                ["抽象思维"] = 0.0,
                ["符号操作"] = 0.1,
                ["因果理解"] = 0.2,
                ["守恒概念"] = 0.0,
                ["假设推理"] = 0.0,
                ["感知-运动协调"] = 0.8
            },
            DevelopmentStage.Preoperational => new()
            {
                ["抽象思维"] = 0.2,
                ["符号操作"] = 0.5,
                ["因果理解"] = 0.4,
                ["守恒概念"] = 0.2,
                ["假设推理"] = 0.1,
                ["感知-运动协调"] = 1.0
            },
            DevelopmentStage.ConcreteOperational => new()
            {
                ["抽象思维"] = 0.5,
                ["符号操作"] = 0.8,
                ["因果理解"] = 0.7,
                ["守恒概念"] = 0.8,
                ["假设推理"] = 0.4,
                ["感知-运动协调"] = 1.0
            },
            DevelopmentStage.FormalOperational => new()
            {
                ["抽象思维"] = 0.9,
                ["符号操作"] = 1.0,
                ["因果理解"] = 0.9,
                ["守恒概念"] = 1.0,
                ["假设推理"] = 0.9,
                ["感知-运动协调"] = 1.0
            },
            _ => new() { ["默认"] = 0.5 }
        };
    }

    /// <summary>积累经验,可能触发阶段跃迁</summary>
    public (bool Advanced, DevelopmentStage NewStage) GainExperience(double amount)
    {
        _experience += amount;
        var advanced = false;

        // 阶段跃迁阈值
        var threshold = _currentStage switch
        {
            DevelopmentStage.Sensorimotor => 10.0,
            DevelopmentStage.Preoperational => 25.0,
            DevelopmentStage.ConcreteOperational => 50.0,
            _ => double.MaxValue // 最高阶段
        };

        if (_experience >= threshold && _currentStage != DevelopmentStage.FormalOperational)
        {
            _currentStage = (DevelopmentStage)((int)_currentStage + 1);
            _experience = 0;
            _learningRate *= 0.9; // 随年龄学习率缓慢下降(但知识增加)
            advanced = true;
        }

        return (advanced, _currentStage);
    }

    #endregion

    #region 概念学习

    /// <summary>学习新概念</summary>
    public ConceptNode LearnConcept(string name, string category, int abstractionLevel,
        IEnumerable<string>? parents = null, Dictionary<string, double>? features = null)
    {
        if (_conceptNetwork.TryGetValue(name, out var existing))
        {
            existing.ExperienceCount++;
            return existing;
        }

        var node = new ConceptNode
        {
            Name = name,
            Category = category,
            AbstractionLevel = abstractionLevel
        };

        if (features != null)
        {
            foreach (var (k, v) in features)
                node.Features[k] = v;
        }

        if (parents != null)
        {
            foreach (var parent in parents)
            {
                node.Parents.Add(parent);
                if (_conceptNetwork.TryGetValue(parent, out var parentNode))
                {
                    parentNode.Children.Add(name);
                }
            }
        }

        _conceptNetwork[name] = node;

        // 积累经验
        GainExperience(_learningRate);

        return node;
    }

    /// <summary>从实例归纳概念 - 自下而上的概念形成</summary>
    public ConceptNode InduceConcept(List<string> instances, string conceptName)
    {
        // 找出所有实例的共同特征
        var commonFeatures = new Dictionary<string, double>();

        foreach (var instance in instances)
        {
            if (_conceptNetwork.TryGetValue(instance, out var node))
            {
                foreach (var (feature, value) in node.Features)
                {
                    if (!commonFeatures.ContainsKey(feature))
                        commonFeatures[feature] = 0;
                    commonFeatures[feature] += value;
                }
            }
        }

        // 归一化
        foreach (var key in commonFeatures.Keys.ToList())
        {
            commonFeatures[key] /= instances.Count;
        }

        return LearnConcept(conceptName, "归纳概念",
            abstractionLevel: 2,
            parents: null,
            features: commonFeatures);
    }

    /// <summary>概念区分 - 找出两个概念的差异</summary>
    public Dictionary<string, (double A, double B)> DistinguishConcepts(string conceptA, string conceptB)
    {
        var differences = new Dictionary<string, (double A, double B)>();

        var a = _conceptNetwork.GetValueOrDefault(conceptA);
        var b = _conceptNetwork.GetValueOrDefault(conceptB);

        if (a == null || b == null) return differences;

        var allFeatures = a.Features.Keys.Union(b.Features.Keys);
        foreach (var feature in allFeatures)
        {
            var valA = a.Features.GetValueOrDefault(feature, 0);
            var valB = b.Features.GetValueOrDefault(feature, 0);

            if (Math.Abs(valA - valB) > 0.1)
            {
                differences[feature] = (valA, valB);
            }
        }

        return differences;
    }

    /// <summary>概念层次遍历 - 从具体到抽象</summary>
    public List<string> TraverseConceptHierarchy(string startConcept, bool upward = true)
    {
        var path = new List<string>();
        var visited = new HashSet<string>();
        var queue = new Queue<string>();
        queue.Enqueue(startConcept);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!visited.Add(current)) continue;

            path.Add(current);

            if (_conceptNetwork.TryGetValue(current, out var node))
            {
                var next = upward ? node.Parents : node.Children;
                foreach (var n in next)
                    queue.Enqueue(n);
            }
        }

        return path;
    }

    #endregion

    #region 文化内化与语言

    /// <summary>学习文化知识</summary>
    public void LearnCulture(string norm, string description)
    {
        _culturalKnowledge[norm] = description;
        GainExperience(_learningRate * 0.5);
    }

    /// <summary>应用文化规范</summary>
    public string ApplyCulturalNorm(string situation)
    {
        foreach (var (norm, description) in _culturalKnowledge)
        {
            if (situation.Contains(norm, StringComparison.OrdinalIgnoreCase))
            {
                return $"应用文化规范 '{norm}': {description}";
            }
        }
        return "无适用的文化规范";
    }

    /// <summary>语言能力发展</summary>
    public void DevelopLanguage(double practice)
    {
        _languageAbility = Math.Min(1.0, _languageAbility + practice * _learningRate);
    }

    #endregion

    #region 模式发现与奖励学习

    /// <summary>奖励预测学习</summary>
    public double LearnFromReward(string action, double predictedReward, double actualReward)
    {
        var predictionError = actualReward - predictedReward;
        _rewardHistory.Add((action, predictedReward, actualReward));

        // 更新学习 (TD学习风格)
        GainExperience(Math.Abs(predictionError) * _learningRate);

        return predictionError;
    }

    /// <summary>发现模式 - 从经验中找规律</summary>
    public List<(string Pattern, int Frequency, double Confidence)> DiscoverPatterns(
        List<string> observations)
    {
        // 简化的模式发现: n-gram
        var patterns = new Dictionary<string, int>();

        for (int i = 0; i < observations.Count - 1; i++)
        {
            var bigram = $"{observations[i]} -> {observations[i + 1]}";
            patterns[bigram] = patterns.GetValueOrDefault(bigram, 0) + 1;
        }

        var discovered = patterns
            .Where(p => p.Value >= 2) // 至少出现2次
            .Select(p => (p.Key, p.Value, (double)p.Value / observations.Count))
            .OrderByDescending(p => p.Item3)
            .ToList();

        _discoveredPatterns.AddRange(discovered);
        return discovered;
    }

    #endregion

    #region ICognitiveModule

    public async Task<CognitiveEvent?> ProcessAsync(CognitiveEvent input)
    {
        await Task.CompletedTask;

        var content = input.Data.TryGetValue("content", out var c) ? c?.ToString() ?? "" : "";

        // 积累经验
        var (advanced, stage) = GainExperience(_learningRate);

        // 获取阶段能力
        var capabilities = GetStageCapabilities();

        // 尝试概念学习
        LearnConcept(content, "经验", 0);

        // 应用文化规范
        var culturalResponse = ApplyCulturalNorm(content);

        return new CognitiveEvent
        {
            EventType = "development_processed",
            Source = Name,
            Priority = advanced ? 1.0 : 0.4,
            Data = new()
            {
                ["content"] = content,
                ["stage"] = stage.ToString(),
                ["stage_advanced"] = advanced,
                ["experience"] = _experience,
                ["concept_count"] = _conceptNetwork.Count,
                ["cultural_knowledge"] = _culturalKnowledge.Count,
                ["language_ability"] = _languageAbility,
                ["learning_rate"] = _learningRate,
                ["cultural_response"] = culturalResponse,
                ["abstract_thinking"] = capabilities.GetValueOrDefault("抽象思维", 0)
            }
        };
    }

    public Dictionary<string, object> GetState()
    {
        var state = new Dictionary<string, object>
        {
            ["stage"] = _currentStage.ToString(),
            ["experience"] = _experience,
            ["concept_count"] = _conceptNetwork.Count,
            ["cultural_knowledge"] = _culturalKnowledge.Count,
            ["language_ability"] = _languageAbility,
            ["learning_rate"] = _learningRate,
            ["discovered_patterns"] = _discoveredPatterns.Count
        };

        var caps = GetStageCapabilities();
        foreach (var (key, value) in caps)
            state[$"cap_{key}"] = value;

        return state;
    }

    public void Reset()
    {
        _currentStage = DevelopmentStage.FormalOperational;
        _experience = 0;
        _conceptNetwork.Clear();
        _culturalKnowledge.Clear();
        _languageAbility = 0.8;
        _learningRate = 0.1;
        _rewardHistory.Clear();
        _discoveredPatterns.Clear();
    }

    #endregion

    /// <summary>获取当前发展阶段</summary>
    public DevelopmentStage GetCurrentStage() => _currentStage;

    /// <summary>设置发展阶段 (测试/调试用)</summary>
    public void SetStage(DevelopmentStage stage) => _currentStage = stage;

    /// <summary>获取概念网络大小</summary>
    public int GetConceptCount() => _conceptNetwork.Count;
}

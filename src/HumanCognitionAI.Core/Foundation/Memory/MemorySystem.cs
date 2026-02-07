namespace HumanCognitionAI.Core.Foundation.Memory;

using HumanCognitionAI.Core.Common;

/// <summary>
/// 记忆项 - 记忆系统的基本存储单元
/// </summary>
public class MemoryItem
{
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>记忆内容</summary>
    public string Content { get; init; } = string.Empty;

    /// <summary>记忆类型</summary>
    public MemoryType Type { get; init; }

    /// <summary>关联标签</summary>
    public HashSet<string> Tags { get; init; } = [];

    /// <summary>编码时间</summary>
    public DateTime EncodedAt { get; init; } = DateTime.UtcNow;

    /// <summary>最后访问时间</summary>
    public DateTime LastAccessedAt { get; set; } = DateTime.UtcNow;

    /// <summary>访问次数 (Hebbian学习强化)</summary>
    public int AccessCount { get; set; } = 1;

    /// <summary>记忆强度 (0-1)</summary>
    public double Strength { get; set; } = 1.0;

    /// <summary>情感标记</summary>
    public double EmotionalTag { get; set; }

    /// <summary>关联记忆ID</summary>
    public HashSet<Guid> Associations { get; init; } = [];

    /// <summary>知识图谱连接</summary>
    public Dictionary<string, string> SemanticLinks { get; init; } = [];
}

/// <summary>记忆类型</summary>
public enum MemoryType
{
    Working,    // 工作记忆 (临时信息保持)
    Episodic,   // 情景记忆 (长期记忆-事件)
    Semantic,   // 语义记忆 (长期记忆-知识)
    Procedural, // 程序性记忆 (技能库)
    Sensory     // 感觉记忆 (极短期)
}

/// <summary>
/// 记忆系统 - 实现工作记忆、长期记忆、海马体模型和Hebbian学习
/// 
/// 核心机制:
/// - 工作记忆: 容量有限(7±2), 临时信息保持, 注意力门控
/// - 长期记忆: 情景记忆 + 语义记忆 + 程序性记忆
/// - 海马体模型: 记忆巩固与检索
/// - Hebbian学习: 重复激活增强连接
/// - 记忆遗忘: 基于艾宾浩斯遗忘曲线
/// </summary>
public class MemorySystem : ICognitiveModule
{
    public string Name => "记忆系统";

    // 工作记忆容量限制 (Miller's Law: 7±2)
    private const int WorkingMemoryCapacity = 7;

    // 记忆遗忘衰减率
    private const double DecayRate = 0.1;

    // 工作记忆缓冲区
    private readonly LinkedList<MemoryItem> _workingMemory = new();

    // 长期记忆存储
    private readonly Dictionary<Guid, MemoryItem> _longTermMemory = [];

    // 知识图谱索引 (标签 -> 记忆ID集合)
    private readonly Dictionary<string, HashSet<Guid>> _tagIndex = [];

    private readonly Random _random = new();

    #region 记忆编码

    /// <summary>编码新记忆到工作记忆</summary>
    public MemoryItem Encode(string content, MemoryType type, IEnumerable<string>? tags = null, double emotionalTag = 0.0)
    {
        var item = new MemoryItem
        {
            Content = content,
            Type = type,
            EmotionalTag = emotionalTag
        };

        if (tags is not null)
        {
            foreach (var tag in tags)
                item.Tags.Add(tag);
        }

        if (type == MemoryType.Working)
        {
            EncodeToWorkingMemory(item);
        }
        else
        {
            ConsolidateToLongTerm(item);
        }

        return item;
    }

    /// <summary>编码到工作记忆 (注意力门控)</summary>
    private void EncodeToWorkingMemory(MemoryItem item)
    {
        // 容量限制: 超出则移除最旧的
        while (_workingMemory.Count >= WorkingMemoryCapacity)
        {
            var oldest = _workingMemory.First!.Value;
            _workingMemory.RemoveFirst();

            // 高情感标记的记忆自动巩固到长期记忆
            if (Math.Abs(oldest.EmotionalTag) > 0.5 || oldest.AccessCount > 3)
            {
                var consolidated = new MemoryItem
                {
                    Content = oldest.Content,
                    Type = MemoryType.Episodic,
                    EmotionalTag = oldest.EmotionalTag,
                    AccessCount = oldest.AccessCount,
                    Strength = oldest.Strength
                };
                foreach (var tag in oldest.Tags) consolidated.Tags.Add(tag);
                ConsolidateToLongTerm(consolidated);
            }
        }

        _workingMemory.AddLast(item);
    }

    /// <summary>巩固到长期记忆 (海马体模型)</summary>
    private void ConsolidateToLongTerm(MemoryItem item)
    {
        _longTermMemory[item.Id] = item;

        // 建立标签索引 (知识图谱)
        foreach (var tag in item.Tags)
        {
            if (!_tagIndex.TryGetValue(tag, out var ids))
            {
                ids = [];
                _tagIndex[tag] = ids;
            }
            ids.Add(item.Id);
        }

        // 自动建立关联 (共享标签的记忆建立Hebbian连接)
        foreach (var tag in item.Tags)
        {
            if (_tagIndex.TryGetValue(tag, out var relatedIds))
            {
                foreach (var relatedId in relatedIds)
                {
                    if (relatedId != item.Id)
                    {
                        item.Associations.Add(relatedId);
                        if (_longTermMemory.TryGetValue(relatedId, out var related))
                        {
                            related.Associations.Add(item.Id);
                        }
                    }
                }
            }
        }
    }

    #endregion

    #region 记忆检索

    /// <summary>按标签检索记忆 (扩散激活)</summary>
    public List<MemoryItem> Retrieve(string tag, int maxResults = 5)
    {
        var results = new List<MemoryItem>();

        // 先搜索工作记忆
        foreach (var item in _workingMemory)
        {
            if (item.Tags.Contains(tag) || item.Content.Contains(tag, StringComparison.OrdinalIgnoreCase))
            {
                item.AccessCount++;
                item.LastAccessedAt = DateTime.UtcNow;
                results.Add(item);
            }
        }

        // 搜索长期记忆
        if (_tagIndex.TryGetValue(tag, out var ids))
        {
            foreach (var id in ids)
            {
                if (_longTermMemory.TryGetValue(id, out var item))
                {
                    ApplyForgettingCurve(item);
                    if (item.Strength > 0.1) // 遗忘阈值
                    {
                        item.AccessCount++; // Hebbian强化
                        item.LastAccessedAt = DateTime.UtcNow;
                        item.Strength = Math.Min(1.0, item.Strength + 0.05);
                        results.Add(item);
                    }
                }
            }
        }

        // 扩散激活: 通过关联检索相关记忆
        var associated = new List<MemoryItem>();
        foreach (var result in results)
        {
            foreach (var assocId in result.Associations.Take(3))
            {
                if (_longTermMemory.TryGetValue(assocId, out var assocItem) && !results.Contains(assocItem))
                {
                    associated.Add(assocItem);
                }
            }
        }
        results.AddRange(associated);

        return results
            .OrderByDescending(m => m.Strength * (1 + m.EmotionalTag))
            .Take(maxResults)
            .ToList();
    }

    /// <summary>检索工作记忆内容</summary>
    public List<MemoryItem> GetWorkingMemory() => [.. _workingMemory];

    /// <summary>检索全部长期记忆</summary>
    public List<MemoryItem> GetLongTermMemories() => [.. _longTermMemory.Values];

    #endregion

    #region 遗忘与维护

    /// <summary>应用艾宾浩斯遗忘曲线</summary>
    private void ApplyForgettingCurve(MemoryItem item)
    {
        var elapsed = (DateTime.UtcNow - item.LastAccessedAt).TotalHours;
        // S(t) = S0 * e^(-λt/r), r = 复习次数
        var retention = item.Strength * Math.Exp(-DecayRate * elapsed / Math.Max(1, item.AccessCount));
        item.Strength = Math.Max(0, retention);
    }

    /// <summary>记忆维护 - 清理过弱的记忆</summary>
    public void Maintain()
    {
        var toRemove = new List<Guid>();
        foreach (var (id, item) in _longTermMemory)
        {
            ApplyForgettingCurve(item);
            if (item.Strength < 0.05)
                toRemove.Add(id);
        }

        foreach (var id in toRemove)
            _longTermMemory.Remove(id);
    }

    #endregion

    #region ICognitiveModule

    public async Task<CognitiveEvent?> ProcessAsync(CognitiveEvent input)
    {
        await Task.CompletedTask;

        var content = input.Data.TryGetValue("content", out var c) ? c?.ToString() ?? "" : input.EventType;
        var tags = input.Data.TryGetValue("tags", out var t) && t is IEnumerable<string> tagList
            ? tagList
            : [input.EventType];

        return input.EventType switch
        {
            "encode" or "input" => ProcessEncode(content, tags, input),
            "retrieve" or "query" => ProcessRetrieve(content, input),
            _ => ProcessEncode(content, tags, input)
        };
    }

    private CognitiveEvent ProcessEncode(string content, IEnumerable<string> tags, CognitiveEvent input)
    {
        var item = Encode(content, MemoryType.Working, tags, input.EmotionalValence);
        return new CognitiveEvent
        {
            EventType = "memory_encoded",
            Source = Name,
            Priority = 0.5,
            Data = new()
            {
                ["memory_id"] = item.Id,
                ["content"] = item.Content,
                ["working_memory_count"] = _workingMemory.Count
            }
        };
    }

    private CognitiveEvent ProcessRetrieve(string content, CognitiveEvent input)
    {
        var results = Retrieve(content);
        return new CognitiveEvent
        {
            EventType = "memory_retrieved",
            Source = Name,
            Priority = 0.6,
            Data = new()
            {
                ["query"] = content,
                ["results"] = results.Select(r => r.Content).ToList(),
                ["result_count"] = results.Count
            }
        };
    }

    public Dictionary<string, object> GetState() => new()
    {
        ["working_memory_count"] = _workingMemory.Count,
        ["working_memory_capacity"] = WorkingMemoryCapacity,
        ["long_term_count"] = _longTermMemory.Count,
        ["tag_count"] = _tagIndex.Count
    };

    public void Reset()
    {
        _workingMemory.Clear();
        _longTermMemory.Clear();
        _tagIndex.Clear();
    }

    #endregion
}

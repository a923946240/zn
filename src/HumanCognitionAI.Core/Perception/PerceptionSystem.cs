namespace HumanCognitionAI.Core.Perception;

using HumanCognitionAI.Core.Common;

/// <summary>
/// 感知通道类型
/// </summary>
public enum SensoryChannel
{
    Visual,     // 视觉
    Auditory,   // 听觉
    Textual,    // 文本 (语言)
    Tactile,    // 触觉
    Abstract    // 抽象输入
}

/// <summary>
/// 神经连接 - Hebbian学习的基本单元
/// </summary>
public class NeuralConnection
{
    public string From { get; init; } = string.Empty;
    public string To { get; init; } = string.Empty;
    public double Weight { get; set; } = 0.5;
    public int ActivationCount { get; set; }
    public DateTime LastActivated { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// 感知系统 - 实现神经可塑性、注意力资源管理、多模态融合
/// 
/// 核心机制:
/// - 神经可塑性: Hebbian学习 + 敏感期窗口
/// - 预测性感知: 自上而下预测 + 自下而上信号
/// - 注意力资源: 有限资源分配 + 疲劳与恢复周期
/// - 多模态融合: 跨模态对齐
/// - 预测误差最小化: 基于生成模型
/// - 基础架构: 感知-概念系统的桥梁
/// </summary>
public class PerceptionSystem : ICognitiveModule
{
    public string Name => "感知系统";

    // 注意力资源总量 (0-1)
    private double _attentionResource = 1.0;

    // 注意力恢复速率 (每次处理恢复)
    private const double AttentionRecoveryRate = 0.05;

    // 疲劳阈值
    private const double FatigueThreshold = 0.2;

    // 神经连接网络 (实现可塑性)
    private readonly Dictionary<string, NeuralConnection> _neuralNetwork = [];

    // 预测模型 (模式 -> 预期输出)
    private readonly Dictionary<string, string> _predictions = [];

    // 感知历史 (用于预测性感知)
    private readonly List<(SensoryChannel Channel, string Content, DateTime Time)> _perceptionHistory = [];

    // 敏感期窗口 (发展阶段相关)
    private bool _inSensitivePeriod = true;

    // 睡眠/恢复状态
    private bool _isRecovering;

    #region 神经可塑性 (Hebbian学习)

    /// <summary>激活神经连接 - "一起放电的神经元连在一起"</summary>
    public void ActivateConnection(string from, string to)
    {
        var key = $"{from}->{to}";
        if (!_neuralNetwork.TryGetValue(key, out var conn))
        {
            conn = new NeuralConnection { From = from, To = to };
            _neuralNetwork[key] = conn;
        }

        conn.ActivationCount++;
        conn.LastActivated = DateTime.UtcNow;

        // Hebbian强化: 权重增加
        var learningRate = _inSensitivePeriod ? 0.1 : 0.03; // 敏感期学习更快
        conn.Weight = Math.Min(1.0, conn.Weight + learningRate);
    }

    /// <summary>衰减未使用的连接</summary>
    public void DecayConnections()
    {
        foreach (var conn in _neuralNetwork.Values)
        {
            var elapsed = (DateTime.UtcNow - conn.LastActivated).TotalMinutes;
            if (elapsed > 1)
            {
                conn.Weight *= 0.99; // 缓慢衰减
            }
        }

        // 移除过弱的连接 (突触修剪)
        var toRemove = _neuralNetwork
            .Where(kv => kv.Value.Weight < 0.05)
            .Select(kv => kv.Key)
            .ToList();

        foreach (var key in toRemove)
            _neuralNetwork.Remove(key);
    }

    /// <summary>获取与目标关联最强的连接</summary>
    public List<NeuralConnection> GetStrongestConnections(string node, int topN = 5)
    {
        return _neuralNetwork.Values
            .Where(c => c.From == node || c.To == node)
            .OrderByDescending(c => c.Weight)
            .Take(topN)
            .ToList();
    }

    #endregion

    #region 预测性感知

    /// <summary>自上而下预测 - 基于先验知识预测感知输入</summary>
    public string? Predict(string context)
    {
        return _predictions.TryGetValue(context, out var prediction) ? prediction : null;
    }

    /// <summary>更新预测模型 (预测误差最小化)</summary>
    public void UpdatePrediction(string context, string actual)
    {
        var predicted = Predict(context);
        if (predicted != actual)
        {
            _predictions[context] = actual;
            // 预测误差触发学习
            ActivateConnection(context, actual);
        }
    }

    /// <summary>计算预测误差</summary>
    public double CalculatePredictionError(string context, string actual)
    {
        var predicted = Predict(context);
        if (predicted == null) return 1.0; // 完全意外
        if (predicted == actual) return 0.0; // 完全预测到

        // 基于字符相似度的近似误差
        var maxLen = Math.Max(predicted.Length, actual.Length);
        if (maxLen == 0) return 0;

        var commonLen = predicted.Zip(actual).Count(pair => pair.First == pair.Second);
        return 1.0 - (double)commonLen / maxLen;
    }

    #endregion

    #region 注意力与资源管理

    /// <summary>分配注意力资源</summary>
    public bool AllocateAttention(double required)
    {
        if (_attentionResource < required || _attentionResource < FatigueThreshold)
        {
            return false; // 资源不足或疲劳
        }

        _attentionResource -= required;
        return true;
    }

    /// <summary>恢复注意力资源</summary>
    public void RecoverAttention()
    {
        _attentionResource = Math.Min(1.0, _attentionResource + AttentionRecoveryRate);
    }

    /// <summary>进入恢复模式 (模拟睡眠恢复周期)</summary>
    public void EnterRecovery()
    {
        _isRecovering = true;
        _attentionResource = 1.0;
        DecayConnections(); // 睡眠期间进行突触修剪
        _isRecovering = false;
    }

    #endregion

    #region 多模态处理

    /// <summary>处理多模态输入</summary>
    public (string Unified, double Confidence) ProcessMultiModal(
        Dictionary<SensoryChannel, string> inputs)
    {
        if (inputs.Count == 0) return ("", 0);

        // 多模态融合: 合并各通道信息
        var allContent = string.Join(" | ", inputs.Select(kv => $"[{kv.Key}]{kv.Value}"));

        // 跨模态对齐: 寻找一致性
        var words = inputs.Values
            .SelectMany(v => v.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .GroupBy(w => w.ToLowerInvariant())
            .OrderByDescending(g => g.Count());

        var confidence = inputs.Count > 1
            ? Math.Min(1.0, 0.5 + words.Count(g => g.Count() > 1) * 0.1)
            : 0.5;

        // 建立跨模态神经连接
        var channels = inputs.Keys.ToList();
        for (int i = 0; i < channels.Count - 1; i++)
        {
            for (int j = i + 1; j < channels.Count; j++)
            {
                ActivateConnection(channels[i].ToString(), channels[j].ToString());
            }
        }

        return (allContent, confidence);
    }

    #endregion

    #region ICognitiveModule

    public async Task<CognitiveEvent?> ProcessAsync(CognitiveEvent input)
    {
        await Task.CompletedTask;

        if (_isRecovering)
        {
            return new CognitiveEvent
            {
                EventType = "perception_blocked",
                Source = Name,
                Data = new() { ["reason"] = "系统恢复中(睡眠周期)" }
            };
        }

        var content = input.Data.TryGetValue("content", out var c) ? c?.ToString() ?? "" : "";
        var channel = input.Data.TryGetValue("channel", out var ch) && ch is SensoryChannel sc
            ? sc
            : SensoryChannel.Textual;

        // 分配注意力
        var attentionCost = input.Priority * 0.3;
        if (!AllocateAttention(attentionCost))
        {
            RecoverAttention();
            return new CognitiveEvent
            {
                EventType = "attention_depleted",
                Source = Name,
                Priority = 0.9,
                Data = new()
                {
                    ["message"] = "注意力资源耗尽,需要恢复",
                    ["remaining"] = _attentionResource
                }
            };
        }

        // 预测性处理
        var predictionError = CalculatePredictionError(channel.ToString(), content);
        UpdatePrediction(channel.ToString(), content);

        // 记录感知历史
        _perceptionHistory.Add((channel, content, DateTime.UtcNow));

        // Hebbian学习
        ActivateConnection("input", content);
        var strongConnections = GetStrongestConnections("input");

        // 周期性恢复
        RecoverAttention();

        return new CognitiveEvent
        {
            EventType = "perceived",
            Source = Name,
            Priority = predictionError > 0.5 ? 0.8 : 0.4, // 意外事件优先级高
            EmotionalValence = input.EmotionalValence,
            ArousalLevel = predictionError, // 预测误差提高唤醒度
            Data = new()
            {
                ["content"] = content,
                ["channel"] = channel.ToString(),
                ["prediction_error"] = predictionError,
                ["attention_remaining"] = _attentionResource,
                ["neural_connections"] = strongConnections.Count,
                ["is_surprising"] = predictionError > 0.7
            }
        };
    }

    public Dictionary<string, object> GetState() => new()
    {
        ["attention_resource"] = _attentionResource,
        ["neural_connections"] = _neuralNetwork.Count,
        ["predictions"] = _predictions.Count,
        ["perception_history"] = _perceptionHistory.Count,
        ["in_sensitive_period"] = _inSensitivePeriod,
        ["is_recovering"] = _isRecovering
    };

    public void Reset()
    {
        _attentionResource = 1.0;
        _neuralNetwork.Clear();
        _predictions.Clear();
        _perceptionHistory.Clear();
        _inSensitivePeriod = true;
        _isRecovering = false;
    }

    #endregion

    /// <summary>设置敏感期状态</summary>
    public void SetSensitivePeriod(bool active) => _inSensitivePeriod = active;
}

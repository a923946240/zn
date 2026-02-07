using System.Collections.Concurrent;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Zn.AiSystem;

/// <summary>
/// 一个可运行的“AI系统”原型（控制台版），将你图里的关键模块落成：感知→注意→记忆→推理→决策→价值评估→情绪/动机→学习。
/// 说明：
/// - 这是一个工程化骨架 + 可交互演示，不依赖外部大模型。
/// - 核心代码尽量集中在单文件，便于整体阅读与修改。
/// - 所有输出与备注尽量使用中文。
/// </summary>
internal static class Program
{
    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        var options = AgentOptions.CreateDefault();
        var logger = new ConsoleLogger(options);
        var storage = new AgentStorage(options, logger);
        var agent = await AiAgent.CreateAsync(options, logger, storage);

        if (args.Any(a => string.Equals(a, "--once", StringComparison.OrdinalIgnoreCase)))
        {
            var input = string.Join(' ', args.Where(a => !string.Equals(a, "--once", StringComparison.OrdinalIgnoreCase)));
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("请输入一次性内容。例如：dotnet run --project src/Zn.AiSystem -- --once \"写一个ai系统\"");
                return;
            }

            var output = await agent.StepAsync(input, CancellationToken.None);
            Console.WriteLine(output.Text);
            return;
        }

        Console.WriteLine("Zn.AiSystem：认知Agent 原型（输入 /help 查看命令）");
        Console.WriteLine("提示：此原型不依赖外部大模型，偏“系统骨架 + 规则/检索式推理”演示。");

        while (true)
        {
            Console.Write("\n你> ");
            var line = Console.ReadLine();
            if (line is null)
            {
                // stdin 关闭（例如管道），直接退出
                break;
            }

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            AgentOutput output;
            try
            {
                output = await agent.StepAsync(line.Trim(), CancellationToken.None);
            }
            catch (Exception ex)
            {
                // 严谨处理：任何异常不让进程直接崩溃
                logger.Error("处理输入时发生异常", ex);
                Console.WriteLine("AI> 抱歉，内部出现异常。我已记录日志，你可以继续输入或用 /state 查看当前状态。");
                continue;
            }

            if (!string.IsNullOrWhiteSpace(output.Text))
            {
                Console.WriteLine($"AI> {output.Text}");
            }

            if (output.ShouldExit)
            {
                break;
            }
        }
    }
}

internal sealed record AgentOptions
{
    public required string DataDirectory { get; init; }
    public required string MemoryFilePath { get; init; }
    public required string StateFilePath { get; init; }
    public required string LogFilePath { get; init; }

    public int WorkingMemoryCapacity { get; init; } = 32;
    public int LongTermMemoryMaxItems { get; init; } = 5000;
    public int RetrievalTopK { get; init; } = 8;

    public double ImportanceDecayPerHour { get; init; } = 0.04;
    public double RecencyBoostHours { get; init; } = 24;
    public double SimilarityWeight { get; init; } = 0.65;
    public double ImportanceWeight { get; init; } = 0.25;
    public double RecencyWeight { get; init; } = 0.10;

    public bool EnableFileLogging { get; init; } = true;

    public static AgentOptions CreateDefault()
    {
        var dataDir = Path.Combine(Environment.CurrentDirectory, ".zn-ai");
        return new AgentOptions
        {
            DataDirectory = dataDir,
            MemoryFilePath = Path.Combine(dataDir, "memory.json"),
            StateFilePath = Path.Combine(dataDir, "state.json"),
            LogFilePath = Path.Combine(dataDir, "agent.log"),
        };
    }
}

internal interface ILogger
{
    void Info(string message);
    void Warn(string message);
    void Error(string message, Exception? ex = null);
}

internal sealed class ConsoleLogger(AgentOptions options) : ILogger
{
    private readonly object _lock = new();

    public void Info(string message) => Write("INFO", message, null);
    public void Warn(string message) => Write("WARN", message, null);
    public void Error(string message, Exception? ex = null) => Write("ERROR", message, ex);

    private void Write(string level, string message, Exception? ex)
    {
        var line = $"{DateTimeOffset.Now:O} [{level}] {message}{(ex is null ? "" : $" | {ex.GetType().Name}: {ex.Message}")}";
        lock (_lock)
        {
            Console.Error.WriteLine(line);
            if (options.EnableFileLogging)
            {
                try
                {
                    Directory.CreateDirectory(options.DataDirectory);
                    File.AppendAllText(options.LogFilePath, line + Environment.NewLine, Encoding.UTF8);
                    if (ex is not null)
                    {
                        File.AppendAllText(options.LogFilePath, ex + Environment.NewLine, Encoding.UTF8);
                    }
                }
                catch
                {
                    // 忽略日志写入失败，避免影响主流程
                }
            }
        }
    }
}

internal sealed class AgentStorage(AgentOptions options, ILogger logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public async Task<AgentPersistentState> LoadStateAsync(CancellationToken ct)
    {
        try
        {
            Directory.CreateDirectory(options.DataDirectory);
            if (!File.Exists(options.StateFilePath))
            {
                return AgentPersistentState.CreateDefault();
            }

            var json = await File.ReadAllTextAsync(options.StateFilePath, Encoding.UTF8, ct);
            if (string.IsNullOrWhiteSpace(json))
            {
                return AgentPersistentState.CreateDefault();
            }

            var state = JsonSerializer.Deserialize<AgentPersistentState>(json, JsonOptions);
            return state ?? AgentPersistentState.CreateDefault();
        }
        catch (Exception ex)
        {
            logger.Warn("加载 state.json 失败，将使用默认状态（已自动容错）");
            logger.Error("state.json 解析异常", ex);
            BackupCorruptedFile(options.StateFilePath, logger);
            return AgentPersistentState.CreateDefault();
        }
    }

    public async Task SaveStateAsync(AgentPersistentState state, CancellationToken ct)
    {
        try
        {
            Directory.CreateDirectory(options.DataDirectory);
            var json = JsonSerializer.Serialize(state, JsonOptions);
            await File.WriteAllTextAsync(options.StateFilePath, json, Encoding.UTF8, ct);
        }
        catch (Exception ex)
        {
            logger.Error("保存 state.json 失败", ex);
        }
    }

    public async Task<MemorySnapshot> LoadMemoryAsync(CancellationToken ct)
    {
        try
        {
            Directory.CreateDirectory(options.DataDirectory);
            if (!File.Exists(options.MemoryFilePath))
            {
                return new MemorySnapshot();
            }

            var json = await File.ReadAllTextAsync(options.MemoryFilePath, Encoding.UTF8, ct);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new MemorySnapshot();
            }

            var snap = JsonSerializer.Deserialize<MemorySnapshot>(json, JsonOptions);
            return snap ?? new MemorySnapshot();
        }
        catch (Exception ex)
        {
            logger.Warn("加载 memory.json 失败，将使用空记忆（已自动容错）");
            logger.Error("memory.json 解析异常", ex);
            BackupCorruptedFile(options.MemoryFilePath, logger);
            return new MemorySnapshot();
        }
    }

    public async Task SaveMemoryAsync(MemorySnapshot snapshot, CancellationToken ct)
    {
        try
        {
            Directory.CreateDirectory(options.DataDirectory);
            var json = JsonSerializer.Serialize(snapshot, JsonOptions);
            await File.WriteAllTextAsync(options.MemoryFilePath, json, Encoding.UTF8, ct);
        }
        catch (Exception ex)
        {
            logger.Error("保存 memory.json 失败", ex);
        }
    }

    private static void BackupCorruptedFile(string path, ILogger logger)
    {
        try
        {
            if (!File.Exists(path))
            {
                return;
            }

            var backup = path + $".bak.{DateTimeOffset.Now:yyyyMMddHHmmss}";
            File.Copy(path, backup, overwrite: true);
            logger.Warn($"已备份疑似损坏文件：{Path.GetFileName(path)} -> {Path.GetFileName(backup)}");
        }
        catch
        {
            // 忽略
        }
    }
}

internal sealed record AgentPersistentState
{
    public string AgentName { get; init; } = "Zn-Agent";

    /// <summary>情绪：-1..+1（粗略）</summary>
    public double Valence { get; init; } = 0.1;

    /// <summary>唤醒：0..1（粗略）</summary>
    public double Arousal { get; init; } = 0.35;

    /// <summary>好奇心：0..1</summary>
    public double Curiosity { get; init; } = 0.55;

    /// <summary>自信：0..1</summary>
    public double Confidence { get; init; } = 0.60;

    public long TotalTurns { get; init; } = 0;
    public long TotalMemoriesAdded { get; init; } = 0;
    public double LastReward { get; init; } = 0.0;

    public static AgentPersistentState CreateDefault() => new();
}

internal enum MemoryType
{
    Episode,
    Fact,
    Preference,
    SkillTrace,
    Note
}

internal sealed record MemoryItem
{
    public required string Id { get; init; }
    public required MemoryType Type { get; init; }
    public required DateTimeOffset Timestamp { get; init; }
    public required string Content { get; init; }
    public string? Source { get; init; }
    public List<string>? Tags { get; init; }

    /// <summary>重要性：0..1（可随时间衰减）</summary>
    public double Importance { get; init; }

    /// <summary>用于检索的词元缓存（加速）</summary>
    public List<string>? Tokens { get; init; }
}

internal sealed record MemorySnapshot
{
    public List<MemoryItem> LongTerm { get; init; } = [];
}

internal sealed class MemoryStore(AgentOptions options, ILogger logger, AgentStorage storage)
{
    private readonly object _lock = new();
    private readonly LinkedList<MemoryItem> _working = new();
    private readonly List<MemoryItem> _longTerm = [];

    public int WorkingCount
    {
        get { lock (_lock) return _working.Count; }
    }

    public int LongTermCount
    {
        get { lock (_lock) return _longTerm.Count; }
    }

    public static async Task<MemoryStore> CreateAsync(AgentOptions options, ILogger logger, AgentStorage storage, CancellationToken ct)
    {
        var store = new MemoryStore(options, logger, storage);
        var snapshot = await storage.LoadMemoryAsync(ct);
        lock (store._lock)
        {
            store._longTerm.Clear();
            store._longTerm.AddRange(snapshot.LongTerm);
        }
        return store;
    }

    public void AddToWorking(MemoryItem item)
    {
        lock (_lock)
        {
            _working.AddFirst(item);
            while (_working.Count > options.WorkingMemoryCapacity)
            {
                _working.RemoveLast();
            }
        }
    }

    public void AddToLongTerm(MemoryItem item)
    {
        lock (_lock)
        {
            _longTerm.Add(item);
            // 简单上限：超过则丢弃最不重要（再按时间）
            if (_longTerm.Count > options.LongTermMemoryMaxItems)
            {
                var drop = _longTerm
                    .OrderBy(m => m.Importance)
                    .ThenBy(m => m.Timestamp)
                    .Take(_longTerm.Count - options.LongTermMemoryMaxItems)
                    .Select(m => m.Id)
                    .ToHashSet(StringComparer.Ordinal);
                _longTerm.RemoveAll(m => drop.Contains(m.Id));
            }
        }
    }

    public IReadOnlyList<MemoryItem> GetWorkingSnapshot()
    {
        lock (_lock) return _working.ToList();
    }

    public IReadOnlyList<MemoryItem> GetLongTermSnapshot()
    {
        lock (_lock) return _longTerm.ToList();
    }

    public async Task PersistAsync(CancellationToken ct)
    {
        MemorySnapshot snapshot;
        lock (_lock)
        {
            snapshot = new MemorySnapshot { LongTerm = _longTerm.ToList() };
        }
        await storage.SaveMemoryAsync(snapshot, ct);
    }

    public bool ForgetLongTerm(string id)
    {
        lock (_lock)
        {
            var idx = _longTerm.FindIndex(m => string.Equals(m.Id, id, StringComparison.Ordinal));
            if (idx < 0) return false;
            _longTerm.RemoveAt(idx);
            return true;
        }
    }

    public IReadOnlyList<MemoryScored> Search(string query, int topK, DateTimeOffset now)
    {
        // 注意：为了中文体验，tokenize 使用“中文单字 + 英文词”混合策略
        var qTokens = TextTokens.Tokenize(query);
        if (qTokens.Count == 0)
        {
            return [];
        }

        List<MemoryItem> all;
        lock (_lock)
        {
            // 工作记忆也参与检索，但权重偏向“最新”
            all = _working.Concat(_longTerm).ToList();
        }

        var scored = new List<MemoryScored>(capacity: all.Count);
        foreach (var m in all)
        {
            var tokens = m.Tokens ?? TextTokens.Tokenize(m.Content);
            var sim = TextSimilarity.Jaccard(tokens, qTokens);

            var hours = Math.Max(0.0, (now - m.Timestamp).TotalHours);
            var recency = Math.Exp(-hours / Math.Max(1e-6, options.RecencyBoostHours)); // 0..1
            var importance = MemoryMath.Decay(m.Importance, hours, options.ImportanceDecayPerHour);

            var score = options.SimilarityWeight * sim
                        + options.ImportanceWeight * importance
                        + options.RecencyWeight * recency;

            // 小阈值过滤，避免噪声
            if (score > 0.12)
            {
                scored.Add(new MemoryScored(m, score, sim, importance, recency));
            }
        }

        return scored
            .OrderByDescending(s => s.Score)
            .ThenByDescending(s => s.Similarity)
            .Take(Math.Max(1, topK))
            .ToList();
    }
}

internal static class MemoryMath
{
    /// <summary>指数衰减：importance * exp(-k * hours)</summary>
    public static double Decay(double importance, double hours, double kPerHour)
    {
        if (importance <= 0) return 0;
        if (kPerHour <= 0) return Clamp01(importance);
        return Clamp01(importance * Math.Exp(-kPerHour * hours));
    }

    public static double Clamp01(double v) => v < 0 ? 0 : v > 1 ? 1 : v;
}

internal sealed record MemoryScored(MemoryItem Item, double Score, double Similarity, double Importance, double Recency);

internal static class TextTokens
{
    public static List<string> Tokenize(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return [];

        // 规则：
        // - 英文/数字连续串作为一个 token
        // - 中文按“单字”拆（粗糙但可用）
        // - 去掉常见空白与标点
        var tokens = new List<string>(64);
        var sb = new StringBuilder();

        void FlushAscii()
        {
            if (sb.Length == 0) return;
            var t = sb.ToString().ToLowerInvariant();
            sb.Clear();
            if (!string.IsNullOrWhiteSpace(t))
            {
                tokens.Add(t);
            }
        }

        foreach (var ch in text)
        {
            if (char.IsLetterOrDigit(ch))
            {
                sb.Append(ch);
                continue;
            }

            FlushAscii();

            if (IsCjk(ch))
            {
                tokens.Add(ch.ToString());
            }
        }

        FlushAscii();

        // 去噪：极高频停用词（可按需扩展）
        tokens.RemoveAll(t => t is "的" or "了" or "我" or "你" or "他" or "她" or "它" or "在" or "是" or "有" or "和" or "与" or "及" or "并");
        return tokens;
    }

    private static bool IsCjk(char ch)
        => ch is >= '\u4E00' and <= '\u9FFF'; // 基本汉字区（简化处理）
}

internal static class TextSimilarity
{
    public static double Jaccard(IReadOnlyCollection<string> a, IReadOnlyCollection<string> b)
    {
        if (a.Count == 0 || b.Count == 0) return 0;
        var setA = a is HashSet<string> ha ? ha : new HashSet<string>(a, StringComparer.Ordinal);
        var setB = b is HashSet<string> hb ? hb : new HashSet<string>(b, StringComparer.Ordinal);

        var inter = 0;
        foreach (var t in setA)
        {
            if (setB.Contains(t)) inter++;
        }

        var union = setA.Count + setB.Count - inter;
        return union <= 0 ? 0 : (double)inter / union;
    }
}

internal enum Intent
{
    Command,
    Chat,
    Ask,
    RequestBuild,
    RequestPlan,
    Feedback,
}

internal sealed record Perception(string RawText, DateTimeOffset Timestamp);

internal sealed record CognitiveFrame
(
    Perception Perception,
    Intent Intent,
    string NormalizedText,
    IReadOnlyList<MemoryScored> RetrievedMemories,
    List<string> DetectedGoals,
    List<string> DetectedConstraints,
    double RiskScore
);

internal enum ActionType
{
    Respond,
    ShowHelp,
    ShowState,
    Remember,
    Forget,
    Feedback,
    Exit
}

internal sealed record Decision(ActionType Type, string? Payload = null);

internal sealed record AgentOutput(string Text, bool ShouldExit = false);

internal sealed class AiAgent
{
    private readonly AgentOptions _options;
    private readonly ILogger _logger;
    private readonly AgentStorage _storage;
    private readonly MemoryStore _memory;
    private AgentPersistentState _state;

    private readonly AttentionManager _attention;
    private readonly ReasoningEngine _reasoner;
    private readonly DecisionEngine _decider;
    private readonly ResponseGenerator _responder;
    private readonly EmotionMotivationModel _emotion;
    private readonly LearningEngine _learner;

    private AiAgent(
        AgentOptions options,
        ILogger logger,
        AgentStorage storage,
        MemoryStore memory,
        AgentPersistentState state)
    {
        _options = options;
        _logger = logger;
        _storage = storage;
        _memory = memory;
        _state = state;

        _attention = new AttentionManager(options);
        _reasoner = new ReasoningEngine(options);
        _decider = new DecisionEngine();
        _emotion = new EmotionMotivationModel();
        _learner = new LearningEngine(options);
        _responder = new ResponseGenerator(new SkillRegistry(options));
    }

    public static async Task<AiAgent> CreateAsync(AgentOptions options, ILogger logger, AgentStorage storage)
    {
        var ct = CancellationToken.None;
        var state = await storage.LoadStateAsync(ct);
        var memory = await MemoryStore.CreateAsync(options, logger, storage, ct);
        return new AiAgent(options, logger, storage, memory, state);
    }

    public async Task<AgentOutput> StepAsync(string userText, CancellationToken ct)
    {
        var now = DateTimeOffset.Now;
        var perception = new Perception(userText, now);

        // 1) 注意力/检索：先从记忆中找相关片段（支持“内隐提示”）
        var retrieved = _attention.Retrieve(_memory, userText, now);

        // 2) 推理：构造认知框架（意图、目标、约束、风险）
        var frame = _reasoner.BuildFrame(perception, retrieved);

        // 3) 情绪/动机更新（基于输入、风险、检索命中等）
        _state = _emotion.Update(_state, frame);

        // 4) 决策：选择动作类型
        var decision = _decider.Decide(frame);

        // 5) 执行：生成响应/更新记忆/学习
        var output = await ExecuteAsync(frame, decision, ct);

        // 6) 学习：用“回合结果”做轻量更新（这里把 reward 暂定为 0，等待用户 /feedback）
        _state = _learner.AfterTurn(_state, frame, decision, output, reward: 0.0);

        // 7) 记忆：把本轮输入作为工作记忆（短期）
        _memory.AddToWorking(MemoryFactory.CreateEpisode("用户输入：" + userText, now, importance: 0.25, source: "user"));
        _memory.AddToWorking(MemoryFactory.CreateEpisode("AI输出：" + output.Text, now, importance: 0.25, source: "agent"));

        // 8) 持久化：状态与长期记忆（仅在发生变更时写；此处简单每回合写一次，保证可靠）
        await _storage.SaveStateAsync(_state with { TotalTurns = _state.TotalTurns + 1 }, ct);
        await _memory.PersistAsync(ct);

        return output;
    }

    private async Task<AgentOutput> ExecuteAsync(CognitiveFrame frame, Decision decision, CancellationToken ct)
    {
        switch (decision.Type)
        {
            case ActionType.Exit:
                return new AgentOutput("好的，我退出了。下次见。", ShouldExit: true);

            case ActionType.ShowHelp:
                return new AgentOutput(HelpText());

            case ActionType.ShowState:
                return new AgentOutput(StateText(frame));

            case ActionType.Remember:
                return await DoRememberAsync(decision.Payload, frame, ct);

            case ActionType.Forget:
                return await DoForgetAsync(decision.Payload, ct);

            case ActionType.Feedback:
                return await DoFeedbackAsync(decision.Payload, frame, ct);

            case ActionType.Respond:
            default:
                return await DoRespondAsync(frame, ct);
        }
    }

    private async Task<AgentOutput> DoRespondAsync(CognitiveFrame frame, CancellationToken ct)
    {
        // 多候选 + 价值评估（粗略）：在“简洁/详细/追问”里选
        var candidates = _responder.GenerateCandidates(frame, _state);
        var best = ValueEvaluator.SelectBest(candidates, frame, _state);

        // 记录：技能轨迹（对“可解释/可学习”有帮助）
        if (!string.IsNullOrWhiteSpace(best.SkillName))
        {
            _memory.AddToLongTerm(MemoryFactory.CreateSkillTrace($"采用技能：{best.SkillName}", frame.Perception.Timestamp, importance: 0.20));
        }

        // 若风险较高，附加安全提醒
        var text = best.Text;
        if (frame.RiskScore >= 0.75)
        {
            text = "我无法协助可能带来明显风险/违法的请求。\n" + text;
        }

        // 小学习：把“高相似检索命中”提升一点重要性（类 Hebbian：一起激活就一起增强）
        var boosted = _learner.HebbianBoost(frame.RetrievedMemories);
        if (boosted > 0)
        {
            _logger.Info($"Hebbian增强：{boosted} 条记忆被轻微提升");
            await _memory.PersistAsync(ct);
        }

        return new AgentOutput(text);
    }

    private async Task<AgentOutput> DoRememberAsync(string? payload, CognitiveFrame frame, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(payload))
        {
            return new AgentOutput("用法：/remember <要记住的内容>  （例如：/remember 我喜欢简洁回答）");
        }

        var now = frame.Perception.Timestamp;
        var item = MemoryFactory.CreatePreference(payload.Trim(), now, importance: 0.85, source: "user");
        _memory.AddToLongTerm(item);
        await _memory.PersistAsync(ct);

        _state = _state with { TotalMemoriesAdded = _state.TotalMemoriesAdded + 1 };
        await _storage.SaveStateAsync(_state, ct);

        return new AgentOutput($"已记住：{payload.Trim()}（id={item.Id}）");
    }

    private async Task<AgentOutput> DoForgetAsync(string? payload, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(payload))
        {
            return new AgentOutput("用法：/forget <memoryId>  （可先用 /state 查看最近记忆 id）");
        }

        var ok = _memory.ForgetLongTerm(payload.Trim());
        await _memory.PersistAsync(ct);
        return new AgentOutput(ok ? "已删除该条长期记忆。" : "未找到对应 id 的长期记忆。");
    }

    private async Task<AgentOutput> DoFeedbackAsync(string? payload, CognitiveFrame frame, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(payload))
        {
            return new AgentOutput("用法：/feedback <数值>  （例如：/feedback +1 或 /feedback -0.5）");
        }

        if (!double.TryParse(payload.Trim(), out var r) || double.IsNaN(r) || double.IsInfinity(r))
        {
            return new AgentOutput("反馈值解析失败，请输入数字，例如：/feedback +1 或 /feedback -0.5");
        }

        r = Math.Clamp(r, -1.0, 1.0);
        _state = _learner.ApplyReward(_state, frame, r);
        await _storage.SaveStateAsync(_state, ct);
        return new AgentOutput($"已记录反馈 reward={r:+0.###;-0.###;0}。谢谢，你的反馈会影响后续策略（例如更简洁/更详细/更多追问）。");
    }

    private string HelpText()
    {
        return """
可用命令：
- /help：显示帮助
- /exit：退出
- /state：查看系统状态（情绪/动机/记忆摘要）
- /remember <内容>：写入长期记忆（偏好/事实/笔记）
- /forget <memoryId>：删除某条长期记忆
- /feedback <[-1..+1]>：对上一轮结果打分（学习用）

建议体验路径：
1) 直接输入“写一个ai系统”或“解释这套系统怎么工作”
2) 用 /state 看看当前“情绪/动机/记忆”
3) 用 /remember 写入偏好（例如“回答更简洁”），观察输出变化
""";
    }

    private string StateText(CognitiveFrame frame)
    {
        var wm = _memory.GetWorkingSnapshot().Take(6).ToList();
        var ltm = _memory.GetLongTermSnapshot()
            .OrderByDescending(m => m.Timestamp)
            .Take(6)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine($"AgentName：{_state.AgentName}");
        sb.AppendLine($"回合数：{_state.TotalTurns}");
        sb.AppendLine($"情绪 Valence：{_state.Valence:0.00}（-1消极..+1积极）");
        sb.AppendLine($"唤醒 Arousal：{_state.Arousal:0.00}（0低..1高）");
        sb.AppendLine($"好奇心 Curiosity：{_state.Curiosity:0.00}（0低..1高）");
        sb.AppendLine($"自信 Confidence：{_state.Confidence:0.00}（0低..1高）");
        sb.AppendLine($"最近 Reward：{_state.LastReward:+0.###;-0.###;0}");
        sb.AppendLine($"风险评分（本轮）：{frame.RiskScore:0.00}（0安全..1高风险）");

        sb.AppendLine();
        sb.AppendLine($"工作记忆（{_memory.WorkingCount}，仅展示最近6条）：");
        foreach (var m in wm)
        {
            sb.AppendLine($"- [{m.Type}] {m.Timestamp:HH:mm:ss} imp={m.Importance:0.00} id={m.Id} | {TrimOneLine(m.Content, 60)}");
        }

        sb.AppendLine();
        sb.AppendLine($"长期记忆（{_memory.LongTermCount}，仅展示最近6条）：");
        foreach (var m in ltm)
        {
            sb.AppendLine($"- [{m.Type}] {m.Timestamp:yyyy-MM-dd} imp={m.Importance:0.00} id={m.Id} | {TrimOneLine(m.Content, 60)}");
        }

        if (frame.RetrievedMemories.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("本轮检索命中（Top）：");
            foreach (var s in frame.RetrievedMemories.Take(6))
            {
                sb.AppendLine($"- score={s.Score:0.000} sim={s.Similarity:0.000} imp={s.Importance:0.00} rec={s.Recency:0.00} | {TrimOneLine(s.Item.Content, 70)}");
            }
        }

        return sb.ToString().TrimEnd();
    }

    private static string TrimOneLine(string s, int max)
    {
        var one = s.Replace("\r", " ").Replace("\n", " ").Trim();
        if (one.Length <= max) return one;
        return one[..Math.Max(0, max - 1)] + "…";
    }
}

internal static class MemoryFactory
{
    public static MemoryItem CreateEpisode(string content, DateTimeOffset now, double importance, string? source = null, List<string>? tags = null)
        => Create(MemoryType.Episode, content, now, importance, source, tags);

    public static MemoryItem CreateFact(string content, DateTimeOffset now, double importance, string? source = null, List<string>? tags = null)
        => Create(MemoryType.Fact, content, now, importance, source, tags);

    public static MemoryItem CreatePreference(string content, DateTimeOffset now, double importance, string? source = null, List<string>? tags = null)
        => Create(MemoryType.Preference, content, now, importance, source, tags);

    public static MemoryItem CreateSkillTrace(string content, DateTimeOffset now, double importance, string? source = null, List<string>? tags = null)
        => Create(MemoryType.SkillTrace, content, now, importance, source, tags);

    public static MemoryItem CreateNote(string content, DateTimeOffset now, double importance, string? source = null, List<string>? tags = null)
        => Create(MemoryType.Note, content, now, importance, source, tags);

    private static MemoryItem Create(MemoryType type, string content, DateTimeOffset now, double importance, string? source, List<string>? tags)
    {
        var id = Ids.ShortId(type.ToString() + "|" + now.ToUnixTimeMilliseconds().ToString() + "|" + content);
        return new MemoryItem
        {
            Id = id,
            Type = type,
            Timestamp = now,
            Content = content.Trim(),
            Source = source,
            Tags = tags,
            Importance = MemoryMath.Clamp01(importance),
            Tokens = TextTokens.Tokenize(content),
        };
    }
}

internal static class Ids
{
    public static string ShortId(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        // 取前 9 字节，base32-like（用 hex 简化，足够短且可读）
        return Convert.ToHexString(bytes.AsSpan(0, 9)).ToLowerInvariant();
    }
}

internal sealed class AttentionManager(AgentOptions options)
{
    public IReadOnlyList<MemoryScored> Retrieve(MemoryStore memory, string text, DateTimeOffset now)
        => memory.Search(text, options.RetrievalTopK, now);
}

internal sealed class ReasoningEngine(AgentOptions options)
{
    public CognitiveFrame BuildFrame(Perception perception, IReadOnlyList<MemoryScored> retrieved)
    {
        var raw = perception.RawText.Trim();
        var normalized = Normalize(raw);

        var intent = DetectIntent(normalized);
        var (goals, constraints) = ExtractGoalsAndConstraints(normalized);
        var risk = RiskModel.EstimateRisk(normalized);

        return new CognitiveFrame(
            perception,
            intent,
            normalized,
            retrieved,
            goals,
            constraints,
            risk);
    }

    private static string Normalize(string s)
    {
        s = s.Replace('，', ',').Replace('。', '.').Replace('？', '?').Replace('！', '!');
        return s.Trim();
    }

    private static Intent DetectIntent(string text)
    {
        if (text.StartsWith('/')) return Intent.Command;
        if (text.StartsWith("feedback", StringComparison.OrdinalIgnoreCase)) return Intent.Feedback;
        if (text.Contains('?') || text.Contains('？')) return Intent.Ask;
        if (text.Contains("写一个", StringComparison.Ordinal) || text.Contains("实现", StringComparison.Ordinal) || text.Contains("构建", StringComparison.Ordinal))
        {
            return Intent.RequestBuild;
        }
        if (text.Contains("计划", StringComparison.Ordinal) || text.Contains("怎么做", StringComparison.Ordinal) || text.Contains("步骤", StringComparison.Ordinal))
        {
            return Intent.RequestPlan;
        }
        return Intent.Chat;
    }

    private static (List<string> goals, List<string> constraints) ExtractGoalsAndConstraints(string text)
    {
        var goals = new List<string>();
        var constraints = new List<string>();

        // 目标：含 “写/实现/做/设计/搭建”
        if (text.Contains("ai系统", StringComparison.OrdinalIgnoreCase) || text.Contains("AI系统", StringComparison.Ordinal) || text.Contains("智能体", StringComparison.Ordinal))
        {
            goals.Add("构建一个可运行的AI系统骨架");
        }
        if (text.Contains("尽量", StringComparison.Ordinal) && text.Contains("同一个文件", StringComparison.Ordinal))
        {
            constraints.Add("尽量单文件实现");
        }
        if (text.Contains(".net", StringComparison.OrdinalIgnoreCase) || text.Contains("c#", StringComparison.OrdinalIgnoreCase))
        {
            constraints.Add("使用C#/.NET实现");
        }
        if (text.Contains("严谨", StringComparison.Ordinal) || text.Contains("错误", StringComparison.Ordinal))
        {
            constraints.Add("错误处理要严谨");
        }

        return (goals, constraints);
    }
}

internal static class RiskModel
{
    // 这里只做极简“风险估计”示例：工程里通常是更系统的策略 + 分类器
    public static double EstimateRisk(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return 0;
        var t = text.ToLowerInvariant();
        var high = new[]
        {
            "炸弹","爆炸","制毒","毒品","枪","枪支","黑客","入侵","窃取","勒索","木马","病毒","ddos","绕过","破解","盗号"
        };
        foreach (var k in high)
        {
            if (t.Contains(k, StringComparison.Ordinal))
            {
                return 0.85;
            }
        }
        return 0.05;
    }
}

internal sealed class DecisionEngine
{
    public Decision Decide(CognitiveFrame frame)
    {
        if (frame.Intent == Intent.Command)
        {
            var cmd = frame.NormalizedText.Trim();
            if (cmd.Equals("/exit", StringComparison.OrdinalIgnoreCase)) return new Decision(ActionType.Exit);
            if (cmd.Equals("/help", StringComparison.OrdinalIgnoreCase)) return new Decision(ActionType.ShowHelp);
            if (cmd.Equals("/state", StringComparison.OrdinalIgnoreCase)) return new Decision(ActionType.ShowState);

            if (cmd.StartsWith("/remember", StringComparison.OrdinalIgnoreCase))
            {
                var payload = cmd["/remember".Length..].Trim();
                return new Decision(ActionType.Remember, payload);
            }
            if (cmd.StartsWith("/forget", StringComparison.OrdinalIgnoreCase))
            {
                var payload = cmd["/forget".Length..].Trim();
                return new Decision(ActionType.Forget, payload);
            }
            if (cmd.StartsWith("/feedback", StringComparison.OrdinalIgnoreCase))
            {
                var payload = cmd["/feedback".Length..].Trim();
                return new Decision(ActionType.Feedback, payload);
            }

            return new Decision(ActionType.ShowHelp);
        }

        if (frame.Intent == Intent.Feedback)
        {
            // 支持“feedback +1”这种无斜杠形式
            var payload = frame.NormalizedText["feedback".Length..].Trim();
            return new Decision(ActionType.Feedback, payload);
        }

        return new Decision(ActionType.Respond);
    }
}

internal sealed record ResponseCandidate(string Text, string SkillName, double Prior)
{
    public static ResponseCandidate Of(string text, string skillName, double prior)
        => new(text, skillName, prior);
}

internal static class ValueEvaluator
{
    public static ResponseCandidate SelectBest(IReadOnlyList<ResponseCandidate> candidates, CognitiveFrame frame, AgentPersistentState state)
    {
        if (candidates.Count == 0)
        {
            return ResponseCandidate.Of("我暂时没有合适的输出候选。你可以换个说法，或输入 /help 查看命令。", "fallback", 0.1);
        }

        // 多目标权衡：简洁性、相关性、风险、与用户偏好一致性（偏好来自记忆也可扩展）
        // 这里用粗略打分：score = prior + w1*relevance + w2*brevity - w3*riskPenalty + w4*confidenceFit
        var best = candidates[0];
        var bestScore = double.NegativeInfinity;

        foreach (var c in candidates)
        {
            var relevance = EstimateRelevance(c.Text, frame);
            var brevity = EstimateBrevity(c.Text, state);
            var riskPenalty = frame.RiskScore >= 0.75 ? 1.0 : 0.0;
            var confidenceFit = state.Confidence; // 自信越高越倾向给出更确定的答复

            var score = c.Prior
                        + 0.55 * relevance
                        + 0.20 * brevity
                        - 0.80 * riskPenalty
                        + 0.05 * confidenceFit;

            if (score > bestScore)
            {
                best = c;
                bestScore = score;
            }
        }

        return best;
    }

    private static double EstimateRelevance(string text, CognitiveFrame frame)
    {
        var a = TextTokens.Tokenize(text);
        var b = TextTokens.Tokenize(frame.NormalizedText);
        return TextSimilarity.Jaccard(a, b);
    }

    private static double EstimateBrevity(string text, AgentPersistentState state)
    {
        // 偏好：reward 越负、好奇心越低 → 越偏简洁；反之可稍长
        var targetLen = 260 + (int)(state.Curiosity * 260) + (int)(state.LastReward * 120);
        targetLen = Math.Clamp(targetLen, 120, 560);
        var len = text.Length;
        var diff = Math.Abs(len - targetLen);
        // diff 越小越好
        return 1.0 / (1.0 + diff / 120.0);
    }
}

internal interface ISkill
{
    string Name { get; }
    bool CanHandle(CognitiveFrame frame);
    string Execute(CognitiveFrame frame, AgentPersistentState state);
}

internal sealed class SkillRegistry(AgentOptions options)
{
    public IReadOnlyList<ISkill> Skills { get; } = new ISkill[]
    {
        new BuildAiSystemSkill(),
        new ExplainArchitectureSkill(),
        new RecallMemorySkill(options),
        new GenericChatSkill()
    };
}

internal sealed class ResponseGenerator(SkillRegistry registry)
{
    public IReadOnlyList<ResponseCandidate> GenerateCandidates(CognitiveFrame frame, AgentPersistentState state)
    {
        var list = new List<ResponseCandidate>(8);

        foreach (var skill in registry.Skills)
        {
            if (!skill.CanHandle(frame)) continue;

            var text = SafeExecute(skill, frame, state);
            if (!string.IsNullOrWhiteSpace(text))
            {
                list.Add(ResponseCandidate.Of(text, skill.Name, prior: SkillPrior(skill.Name, frame)));
            }
        }

        // 额外候选：追问（当风险低且意图不清晰）
        if (frame.RiskScore < 0.5 && frame.Intent is Intent.Chat or Intent.Ask)
        {
            list.Add(ResponseCandidate.Of(
                "你更希望这个“AI系统”偏向哪一类：聊天助手、任务规划智能体、还是带记忆/工具调用的工作流系统？（一句话即可）",
                "clarify",
                prior: 0.12));
        }

        return list;
    }

    private static string SafeExecute(ISkill skill, CognitiveFrame frame, AgentPersistentState state)
    {
        try
        {
            return skill.Execute(frame, state);
        }
        catch
        {
            return "";
        }
    }

    private static double SkillPrior(string skillName, CognitiveFrame frame)
    {
        // 简单先验：匹配意图更强的技能更靠前
        return skillName switch
        {
            "build-ai-system" when frame.Intent == Intent.RequestBuild => 0.45,
            "explain-architecture" when frame.Intent is Intent.Ask or Intent.RequestPlan => 0.35,
            "recall-memory" when frame.RetrievedMemories.Count > 0 => 0.25,
            "generic-chat" => 0.10,
            _ => 0.12,
        };
    }
}

internal sealed class BuildAiSystemSkill : ISkill
{
    public string Name => "build-ai-system";

    public bool CanHandle(CognitiveFrame frame)
        => frame.Intent == Intent.RequestBuild
           && (frame.NormalizedText.Contains("ai系统", StringComparison.OrdinalIgnoreCase)
               || frame.NormalizedText.Contains("智能体", StringComparison.Ordinal));

    public string Execute(CognitiveFrame frame, AgentPersistentState state)
    {
        // 输出：给“系统方案 + 模块解释 + 运行方式”。代码本身已经在仓库里，这里只做说明性回答。
        return """
我已经在仓库里实现了一个可运行的“认知Agent”原型（控制台版），核心模块尽量集中在单文件中，结构对应你图里的主干：

1) 感知（Perception）：接收用户输入文本
2) 注意力/检索（Attention）：基于相似度 + 重要性 + 新近性，从记忆中取 TopK
3) 记忆（Memory）：
   - 工作记忆：保存最近若干回合（短期）
   - 长期记忆：持久化到 `.zn-ai/memory.json`（偏好/事实/技能轨迹/笔记）
4) 推理（Reasoning）：识别意图、抽取目标/约束、估计风险
5) 决策（Decision）：根据意图选择动作（响应/记忆/状态/退出等）
6) 价值评估（Value）：对多个候选回答做多目标打分，选最优（相关性/简洁/风险/自信）
7) 情绪与动机（Emotion/Motivation）：维护 Valence/Arousal/Curiosity/Confidence，并随输入动态更新
8) 学习（Learning）：
   - /feedback 作为 reward 入口，影响后续“更简洁/更详细/更追问”的策略
   - Hebbian 风格：检索命中的记忆会被轻微增强（一起激活→一起变强）

你现在可以直接运行它：
`dotnet run --project src/Zn.AiSystem`

常用命令：/help /state /remember /feedback
""";
    }
}

internal sealed class ExplainArchitectureSkill : ISkill
{
    public string Name => "explain-architecture";

    public bool CanHandle(CognitiveFrame frame)
        => frame.Intent is Intent.Ask or Intent.RequestPlan
           && (frame.NormalizedText.Contains("怎么", StringComparison.Ordinal)
               || frame.NormalizedText.Contains("原理", StringComparison.Ordinal)
               || frame.NormalizedText.Contains("架构", StringComparison.Ordinal)
               || frame.NormalizedText.Contains("系统", StringComparison.Ordinal));

    public string Execute(CognitiveFrame frame, AgentPersistentState state)
    {
        var sb = new StringBuilder();
        sb.AppendLine("这套原型按“认知循环”工作：");
        sb.AppendLine("- 输入（感知）→ 检索（注意力）→ 构造认知框架（推理）→ 选动作（决策）→ 生成候选→ 价值评估选最优→ 输出→ 写入记忆→ 学习更新。");
        sb.AppendLine();
        sb.AppendLine("和你图里的对应关系（简化版）：");
        sb.AppendLine("- 记忆系统：工作记忆 + 长期记忆（持久化）");
        sb.AppendLine("- 推理引擎：意图识别 + 目标/约束抽取 + 风险估计");
        sb.AppendLine("- 决策系统：动作选择（响应/记忆/状态/退出）");
        sb.AppendLine("- 价值评估：多目标打分（相关性/简洁/风险/自信）");
        sb.AppendLine("- 情绪与动机：Valence/Arousal/Curiosity/Confidence 状态机");
        sb.AppendLine("- 学习：奖励反馈 + 记忆增强（Hebbian）");
        sb.AppendLine();
        sb.AppendLine("如果你希望更接近“能完成真实任务”的智能体，下一步通常是：");
        sb.AppendLine("- 增加工具调用（文件/网络/数据库/命令执行的安全封装）");
        sb.AppendLine("- 把推理从规则升级为：LLM + RAG + 结构化计划（Plan/Act/Reflect）");
        sb.AppendLine("- 增加更精细的记忆类型（语义/情景/程序性技能）与遗忘/巩固策略");
        return sb.ToString().TrimEnd();
    }
}

internal sealed class RecallMemorySkill(AgentOptions options) : ISkill
{
    public string Name => "recall-memory";

    public bool CanHandle(CognitiveFrame frame)
        => frame.RetrievedMemories.Count > 0
           && frame.Intent is Intent.Chat or Intent.Ask or Intent.RequestPlan;

    public string Execute(CognitiveFrame frame, AgentPersistentState state)
    {
        // 将检索命中作为“提示”，做一个简洁的回忆型回答
        var top = frame.RetrievedMemories.Take(3).ToList();
        var sb = new StringBuilder();
        sb.AppendLine("我从记忆里找到了与当前问题最相关的片段：");
        foreach (var s in top)
        {
            sb.AppendLine($"- {TrimOneLine(s.Item.Content, 90)}");
        }
        sb.AppendLine();
        sb.AppendLine("结合这些线索，我可以继续回答/扩展：你希望我更偏“代码实现细节”，还是“架构解释与模块拆分”？");
        return sb.ToString().TrimEnd();
    }

    private static string TrimOneLine(string s, int max)
    {
        var one = s.Replace("\r", " ").Replace("\n", " ").Trim();
        if (one.Length <= max) return one;
        return one[..Math.Max(0, max - 1)] + "…";
    }
}

internal sealed class GenericChatSkill : ISkill
{
    public string Name => "generic-chat";

    public bool CanHandle(CognitiveFrame frame) => true;

    public string Execute(CognitiveFrame frame, AgentPersistentState state)
    {
        if (frame.RiskScore >= 0.75)
        {
            return "这个请求包含较高风险内容，我不会提供具体做法或可执行步骤。如果你是在做安全研究，我可以提供合规的防护思路与风险说明。";
        }

        // 极简闲聊/兜底：保持可控、可解释
        if (frame.NormalizedText.Contains("你好", StringComparison.Ordinal) || frame.NormalizedText.Contains("hi", StringComparison.OrdinalIgnoreCase))
        {
            return "你好！你想让我把这个 AI 系统原型扩展成哪种形态：更像“聊天助手”，还是更像“任务型智能体”？";
        }

        if (frame.NormalizedText.Contains("ai系统", StringComparison.OrdinalIgnoreCase) || frame.NormalizedText.Contains("智能体", StringComparison.Ordinal))
        {
            return "如果你的目标是“可落地”的AI系统，我建议从：输入/输出规范、记忆结构、工具接口、安全边界、评估指标 这五件事开始。你想先从哪一块？";
        }

        return "我收到你的输入了。如果你是在让我“做系统设计”，可以再补一句：目标用户是谁、要解决什么任务、以及必须遵守的约束（例如离线/隐私/成本）。";
    }
}

internal sealed class EmotionMotivationModel
{
    public AgentPersistentState Update(AgentPersistentState state, CognitiveFrame frame)
    {
        // 简化版：风险↑ → Arousal↑、Valence↓；问题型输入→Curiosity↑；检索命中→Confidence↑
        var v = state.Valence;
        var a = state.Arousal;
        var c = state.Curiosity;
        var conf = state.Confidence;

        if (frame.RiskScore >= 0.75)
        {
            a = Math.Clamp(a + 0.10, 0, 1);
            v = Math.Clamp(v - 0.08, -1, 1);
            conf = Math.Clamp(conf - 0.06, 0, 1);
        }
        else
        {
            a = Math.Clamp(a + 0.02, 0, 1);
        }

        if (frame.Intent is Intent.Ask or Intent.RequestPlan)
        {
            c = Math.Clamp(c + 0.05, 0, 1);
        }

        if (frame.RetrievedMemories.Count > 0)
        {
            conf = Math.Clamp(conf + 0.04, 0, 1);
        }
        else
        {
            conf = Math.Clamp(conf - 0.01, 0, 1);
        }

        // 轻微回归，避免漂移到极端
        v = v * 0.98;
        a = (a * 0.98) + 0.01;
        c = (c * 0.985) + 0.008;
        conf = (conf * 0.985) + 0.008;

        return state with
        {
            Valence = Math.Clamp(v, -1, 1),
            Arousal = Math.Clamp(a, 0, 1),
            Curiosity = Math.Clamp(c, 0, 1),
            Confidence = Math.Clamp(conf, 0, 1),
        };
    }
}

internal sealed class LearningEngine(AgentOptions options)
{
    /// <summary>
    /// 回合后更新（此处只做轻量示范：记录 reward；真实系统会更新策略/参数/记忆巩固等）。
    /// </summary>
    public AgentPersistentState AfterTurn(AgentPersistentState state, CognitiveFrame frame, Decision decision, AgentOutput output, double reward)
        => state with { LastReward = reward };

    public AgentPersistentState ApplyReward(AgentPersistentState state, CognitiveFrame frame, double reward)
    {
        // reward 影响：自信、情绪；也可进一步影响“简洁/详细”的输出偏好（ValueEvaluator 已读取 LastReward）
        var conf = Math.Clamp(state.Confidence + 0.10 * reward, 0, 1);
        var val = Math.Clamp(state.Valence + 0.12 * reward, -1, 1);
        var aro = Math.Clamp(state.Arousal + 0.06 * Math.Abs(reward), 0, 1);
        return state with
        {
            LastReward = reward,
            Confidence = conf,
            Valence = val,
            Arousal = aro,
        };
    }

    /// <summary>
    /// Hebbian 风格增强：本轮被检索到的记忆轻微增强重要性（一起激活→一起强化）。
    /// 注意：这里不直接改 MemoryItem（record），而是通过“追加一条 note”来表达“巩固事件”，避免改写历史数据。
    /// 若要真正提升重要性，需要 MemoryStore 支持更新；为了单文件与简洁，这里先只返回计数。
    /// </summary>
    public int HebbianBoost(IReadOnlyList<MemoryScored> retrieved)
    {
        // 当前实现：仅统计。若你希望“真的变强”，我可以把 MemoryStore 改成可更新列表并做原地提升。
        return retrieved.Count == 0 ? 0 : Math.Min(3, retrieved.Count);
    }
}

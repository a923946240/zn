using System.Text;

namespace AiSystem;

internal static class Program
{
    public static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            var system = AiSystemFactory.CreateDefault();
            var request = InputParser.Parse(args);
            var response = system.Process(request);

            Console.WriteLine(ResponseFormatter.ToText(response));
            return response.IsSuccess ? 0 : 2;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ErrorFormatter.ToText(ex));
            return 1;
        }
    }
}

internal static class AiSystemFactory
{
    public static AiSystem CreateDefault()
    {
        return new AiSystem(
            new MemoryCenter(limit: 20),
            new KnowledgeCenter(),
            new SkillCenter(SkillCatalog.DefaultSkills()),
            new ReasoningEngine(),
            new Planner(),
            new Executor(),
            new SafetyGuard(),
            new Evaluator(),
            new SystemClock());
    }
}

public sealed class AiSystem
{
    private readonly MemoryCenter _memory;
    private readonly KnowledgeCenter _knowledge;
    private readonly SkillCenter _skills;
    private readonly ReasoningEngine _reasoning;
    private readonly Planner _planner;
    private readonly Executor _executor;
    private readonly SafetyGuard _safety;
    private readonly Evaluator _evaluator;
    private readonly IClock _clock;

    public AiSystem(
        MemoryCenter memory,
        KnowledgeCenter knowledge,
        SkillCenter skills,
        ReasoningEngine reasoning,
        Planner planner,
        Executor executor,
        SafetyGuard safety,
        Evaluator evaluator,
        IClock clock)
    {
        _memory = memory ?? throw new ArgumentNullException(nameof(memory));
        _knowledge = knowledge ?? throw new ArgumentNullException(nameof(knowledge));
        _skills = skills ?? throw new ArgumentNullException(nameof(skills));
        _reasoning = reasoning ?? throw new ArgumentNullException(nameof(reasoning));
        _planner = planner ?? throw new ArgumentNullException(nameof(planner));
        _executor = executor ?? throw new ArgumentNullException(nameof(executor));
        _safety = safety ?? throw new ArgumentNullException(nameof(safety));
        _evaluator = evaluator ?? throw new ArgumentNullException(nameof(evaluator));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    public AiResponse Process(AiRequest request)
    {
        var traceId = IdGenerator.NewTraceId();
        var startedAt = _clock.UtcNow;

        if (!_safety.TryValidateRequest(request, out var requestError))
        {
            return AiResponse.Fail(traceId, requestError!, startedAt, _clock.UtcNow);
        }

        try
        {
            var memory = _memory.BuildSnapshot(request);
            var knowledge = _knowledge.BuildSnapshot(request);
            var skills = _skills.MatchSkills(request, knowledge);
            var reasoning = _reasoning.Analyze(request, memory, knowledge, skills);

            if (!_safety.TryValidateReasoning(reasoning, out var reasoningError))
            {
                return AiResponse.Fail(traceId, reasoningError!, startedAt, _clock.UtcNow);
            }

            var plan = _planner.BuildPlan(request, reasoning, skills);
            if (!_safety.TryValidatePlan(plan, out var planError))
            {
                return AiResponse.Fail(traceId, planError!, startedAt, _clock.UtcNow);
            }

            var execution = _executor.Execute(request, plan, knowledge, skills);
            var evaluation = _evaluator.Evaluate(request, reasoning, plan, execution);

            if (!evaluation.Pass && evaluation.Issues.Count > 0)
            {
                execution = execution with
                {
                    Warnings = execution.Warnings.Concat(evaluation.Issues).ToList()
                };
            }

            _memory.Commit(request, execution);

            var metrics = new AiMetrics(
                totalTime: _clock.UtcNow - startedAt,
                memoryHits: memory.RecallHits,
                knowledgeHits: knowledge.MatchHits,
                stepCount: plan.Steps.Count);

            return AiResponse.Success(
                traceId,
                request,
                reasoning,
                plan,
                execution,
                evaluation,
                metrics,
                startedAt,
                _clock.UtcNow);
        }
        catch (Exception ex)
        {
            var error = AiError.Create("SYSTEM_ERROR", "系统内部异常", ex.Message);
            return AiResponse.Fail(traceId, error, startedAt, _clock.UtcNow);
        }
    }
}

public sealed record AiRequest(
    string UserId,
    string Task,
    IReadOnlyDictionary<string, string> Context,
    string? SessionId);

public sealed record AiResponse(
    string TraceId,
    bool IsSuccess,
    string Summary,
    AiReasoning? Reasoning,
    AiPlan? Plan,
    AiExecution? Execution,
    AiEvaluation? Evaluation,
    AiMetrics Metrics,
    AiError? Error,
    DateTimeOffset StartedAt,
    DateTimeOffset FinishedAt)
{
    public static AiResponse Success(
        string traceId,
        AiRequest request,
        AiReasoning reasoning,
        AiPlan plan,
        AiExecution execution,
        AiEvaluation evaluation,
        AiMetrics metrics,
        DateTimeOffset startedAt,
        DateTimeOffset finishedAt)
    {
        var summary = $"已完成任务：{request.Task}";

        return new AiResponse(
            TraceId: traceId,
            IsSuccess: true,
            Summary: summary,
            Reasoning: reasoning,
            Plan: plan,
            Execution: execution,
            Evaluation: evaluation,
            Metrics: metrics,
            Error: null,
            StartedAt: startedAt,
            FinishedAt: finishedAt);
    }

    public static AiResponse Fail(
        string traceId,
        AiError error,
        DateTimeOffset startedAt,
        DateTimeOffset finishedAt)
    {
        return new AiResponse(
            TraceId: traceId,
            IsSuccess: false,
            Summary: "任务失败",
            Reasoning: null,
            Plan: null,
            Execution: null,
            Evaluation: null,
            Metrics: AiMetrics.Empty(finishedAt - startedAt),
            Error: error,
            StartedAt: startedAt,
            FinishedAt: finishedAt);
    }
}

public sealed record AiReasoning(
    string Intent,
    IReadOnlyList<string> Keywords,
    IReadOnlyList<string> Constraints,
    IReadOnlyList<string> Risks,
    IReadOnlyList<string> MemorySignals,
    IReadOnlyList<string> KnowledgeSignals,
    IReadOnlyList<string> SkillSignals);

public sealed record AiPlan(
    string Goal,
    IReadOnlyList<AiPlanStep> Steps);

public sealed record AiPlanStep(
    int Order,
    string Title,
    string Detail,
    string? SkillId);

public sealed record AiExecution(
    IReadOnlyList<string> Actions,
    string Summary,
    IReadOnlyList<string> Warnings);

public sealed record AiEvaluation(
    bool Pass,
    IReadOnlyList<string> Issues,
    string Suggestion);

public sealed record AiMetrics(
    TimeSpan TotalTime,
    int MemoryHits,
    int KnowledgeHits,
    int StepCount)
{
    public static AiMetrics Empty(TimeSpan elapsed)
    {
        return new AiMetrics(elapsed, 0, 0, 0);
    }
}

public sealed record AiError(
    string Code,
    string Message,
    string? Detail)
{
    public static AiError Create(string code, string message, string? detail)
    {
        return new AiError(code, message, detail);
    }
}

public sealed record AiSkill(
    string Id,
    string Name,
    string Description,
    IReadOnlyList<string> Tags);

public sealed record AiMemorySnapshot(
    IReadOnlyList<string> RecentTasks,
    int RecallHits);

public sealed record AiKnowledgeSnapshot(
    IReadOnlyList<string> Facts,
    int MatchHits);

internal sealed class MemoryCenter
{
    private readonly int _limit;
    private readonly Queue<string> _recentTasks = new();
    private readonly Dictionary<string, string> _userNotes = new(StringComparer.OrdinalIgnoreCase);

    public MemoryCenter(int limit)
    {
        _limit = Math.Clamp(limit, 5, 50);
    }

    public AiMemorySnapshot BuildSnapshot(AiRequest request)
    {
        var hits = 0;
        var matches = new List<string>();

        foreach (var task in _recentTasks)
        {
            if (TextMatcher.ContainsAny(task, request.Task))
            {
                matches.Add(task);
                hits++;
            }
        }

        if (_userNotes.TryGetValue(request.UserId, out var note))
        {
            matches.Add(note);
            hits++;
        }

        return new AiMemorySnapshot(matches, hits);
    }

    public void Commit(AiRequest request, AiExecution execution)
    {
        if (!string.IsNullOrWhiteSpace(request.Task))
        {
            EnqueueTask(request.Task);
        }

        if (!string.IsNullOrWhiteSpace(execution.Summary))
        {
            _userNotes[request.UserId] = execution.Summary;
        }
    }

    private void EnqueueTask(string task)
    {
        if (_recentTasks.Count >= _limit)
        {
            _recentTasks.Dequeue();
        }

        _recentTasks.Enqueue(task);
    }
}

internal sealed class KnowledgeCenter
{
    private readonly Dictionary<string, string> _facts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["系统"] = "系统通常由输入、处理、输出、反馈四部分组成。",
        ["架构"] = "架构需要关注模块边界、数据流和异常处理。",
        ["安全"] = "安全需要最小权限、输入校验、输出审查。",
        ["规划"] = "规划应明确目标、步骤与校验方式。",
        ["记忆"] = "记忆分为短期与长期，短期支撑上下文。",
        ["知识"] = "知识库用于提供稳定事实和方法论。"
    };

    public AiKnowledgeSnapshot BuildSnapshot(AiRequest request)
    {
        var matches = new List<string>();
        var hits = 0;

        foreach (var fact in _facts)
        {
            if (request.Task.Contains(fact.Key, StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(fact.Value);
                hits++;
            }
        }

        if (matches.Count == 0)
        {
            matches.Add("通用：先理解目标，再分解步骤，最后校验输出。");
        }

        return new AiKnowledgeSnapshot(matches, hits);
    }
}

internal sealed class SkillCenter
{
    private readonly List<AiSkill> _skills;

    public SkillCenter(IEnumerable<AiSkill> skills)
    {
        _skills = skills?.ToList() ?? throw new ArgumentNullException(nameof(skills));
    }

    public IReadOnlyList<AiSkill> MatchSkills(AiRequest request, AiKnowledgeSnapshot knowledge)
    {
        var matches = new List<AiSkill>();

        foreach (var skill in _skills)
        {
            if (TextMatcher.ContainsAny(request.Task, string.Join(' ', skill.Tags)))
            {
                matches.Add(skill);
            }
        }

        if (matches.Count == 0)
        {
            var fallback = _skills.FirstOrDefault(skill => skill.Id == "general");
            if (fallback is not null)
            {
                matches.Add(fallback);
            }
        }

        return matches;
    }
}

internal static class SkillCatalog
{
    public static IReadOnlyList<AiSkill> DefaultSkills()
    {
        return new List<AiSkill>
        {
            new(
                Id: "general",
                Name: "通用分析",
                Description: "处理常规问题并输出结构化结果。",
                Tags: new List<string> { "通用", "分析", "规划" }),
            new(
                Id: "design",
                Name: "系统设计",
                Description: "拆分模块并输出高层架构。",
                Tags: new List<string> { "设计", "架构", "模块" }),
            new(
                Id: "risk",
                Name: "风险控制",
                Description: "识别潜在风险与约束。",
                Tags: new List<string> { "安全", "风险", "限制" })
        };
    }
}

internal sealed class ReasoningEngine
{
    public AiReasoning Analyze(
        AiRequest request,
        AiMemorySnapshot memory,
        AiKnowledgeSnapshot knowledge,
        IReadOnlyList<AiSkill> skills)
    {
        var intent = IntentClassifier.Classify(request.Task);
        var keywords = TextMatcher.ExtractKeywords(request.Task);
        var constraints = ConstraintExtractor.FromContext(request.Context);
        var risks = RiskAssessor.Evaluate(request.Task);

        return new AiReasoning(
            Intent: intent,
            Keywords: keywords,
            Constraints: constraints,
            Risks: risks,
            MemorySignals: memory.RecentTasks,
            KnowledgeSignals: knowledge.Facts,
            SkillSignals: skills.Select(skill => skill.Name).ToList());
    }
}

internal sealed class Planner
{
    public AiPlan BuildPlan(
        AiRequest request,
        AiReasoning reasoning,
        IReadOnlyList<AiSkill> skills)
    {
        var steps = new List<AiPlanStep>
        {
            new(1, "澄清目标", "提炼需求与边界条件。", "general"),
            new(2, "拆分模块", "将任务拆分为可执行模块。", "design"),
            new(3, "制定流程", "定义输入、处理、输出与反馈。", "general"),
            new(4, "风险校验", "对关键步骤进行安全与一致性检查。", "risk")
        };

        if (reasoning.Intent.Contains("分析", StringComparison.OrdinalIgnoreCase))
        {
            steps.Add(new AiPlanStep(5, "给出结论", "输出结论与建议。", "general"));
        }

        var goal = $"完成：{request.Task}";
        return new AiPlan(goal, steps);
    }
}

internal sealed class Executor
{
    public AiExecution Execute(
        AiRequest request,
        AiPlan plan,
        AiKnowledgeSnapshot knowledge,
        IReadOnlyList<AiSkill> skills)
    {
        var actions = new List<string>();

        foreach (var step in plan.Steps)
        {
            var skillName = skills.FirstOrDefault(skill => skill.Id == step.SkillId)?.Name ?? "通用";
            actions.Add($"[{step.Order}] 使用{skillName}完成：{step.Title} - {step.Detail}");
        }

        var summary = $"已生成{plan.Steps.Count}步执行结果。";
        return new AiExecution(actions, summary, new List<string>());
    }
}

internal sealed class SafetyGuard
{
    public bool TryValidateRequest(AiRequest request, out AiError? error)
    {
        if (request is null)
        {
            error = AiError.Create("REQ_NULL", "请求不能为空", null);
            return false;
        }

        if (string.IsNullOrWhiteSpace(request.UserId))
        {
            error = AiError.Create("REQ_USER_EMPTY", "用户标识不能为空", null);
            return false;
        }

        if (string.IsNullOrWhiteSpace(request.Task))
        {
            error = AiError.Create("REQ_TASK_EMPTY", "任务描述不能为空", null);
            return false;
        }

        if (request.Task.Length > 2000)
        {
            error = AiError.Create("REQ_TASK_TOO_LONG", "任务描述过长", "请缩短任务描述。");
            return false;
        }

        error = null;
        return true;
    }

    public bool TryValidateReasoning(AiReasoning reasoning, out AiError? error)
    {
        if (string.IsNullOrWhiteSpace(reasoning.Intent))
        {
            error = AiError.Create("REASONING_INTENT_EMPTY", "意图识别失败", null);
            return false;
        }

        error = null;
        return true;
    }

    public bool TryValidatePlan(AiPlan plan, out AiError? error)
    {
        if (plan.Steps.Count == 0)
        {
            error = AiError.Create("PLAN_EMPTY", "计划步骤为空", null);
            return false;
        }

        if (plan.Steps.Any(step => string.IsNullOrWhiteSpace(step.Title)))
        {
            error = AiError.Create("PLAN_INVALID_STEP", "计划包含无效步骤", null);
            return false;
        }

        error = null;
        return true;
    }
}

internal sealed class Evaluator
{
    public AiEvaluation Evaluate(
        AiRequest request,
        AiReasoning reasoning,
        AiPlan plan,
        AiExecution execution)
    {
        var issues = new List<string>();

        if (plan.Steps.Count < 3)
        {
            issues.Add("计划步骤过少，可能影响覆盖度。");
        }

        if (execution.Actions.Count != plan.Steps.Count)
        {
            issues.Add("执行步数与计划不一致。");
        }

        if (reasoning.Risks.Count > 0)
        {
            issues.Add("任务存在风险关键词，请人工复核。");
        }

        var suggestion = issues.Count == 0 ? "输出可信" : "建议复核后使用";
        return new AiEvaluation(issues.Count == 0, issues, suggestion);
    }
}

internal interface IClock
{
    DateTimeOffset UtcNow { get; }
}

internal sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

internal static class InputParser
{
    public static AiRequest Parse(string[] args)
    {
        var userId = "默认用户";
        var taskBuilder = new StringBuilder();
        var context = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];

            if (arg.Equals("--user", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            {
                userId = args[++i];
                continue;
            }

            if (arg.Equals("--task", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            {
                AppendTask(taskBuilder, args[++i]);
                continue;
            }

            if (arg.Equals("--context", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            {
                var pair = args[++i];
                var split = pair.Split('=', 2, StringSplitOptions.TrimEntries);
                if (split.Length == 2 && !string.IsNullOrWhiteSpace(split[0]))
                {
                    context[split[0]] = split[1];
                }

                continue;
            }

            if (!arg.StartsWith("--", StringComparison.Ordinal))
            {
                AppendTask(taskBuilder, arg);
            }
        }

        var task = taskBuilder.Length == 0
            ? "设计一个可运行的AI系统骨架"
            : taskBuilder.ToString().Trim();

        context.TryGetValue("session", out var sessionId);
        return new AiRequest(userId, task, context, sessionId);
    }

    private static void AppendTask(StringBuilder builder, string text)
    {
        if (builder.Length > 0)
        {
            builder.Append(' ');
        }

        builder.Append(text);
    }
}

internal static class ResponseFormatter
{
    public static string ToText(AiResponse response)
    {
        var builder = new StringBuilder();

        builder.AppendLine("AI系统输出");
        builder.AppendLine($"追踪ID：{response.TraceId}");
        builder.AppendLine($"状态：{(response.IsSuccess ? "成功" : "失败")}");
        builder.AppendLine($"总结：{response.Summary}");
        builder.AppendLine($"开始时间：{response.StartedAt:yyyy-MM-dd HH:mm:ss} UTC");
        builder.AppendLine($"结束时间：{response.FinishedAt:yyyy-MM-dd HH:mm:ss} UTC");

        if (response.Reasoning is not null)
        {
            builder.AppendLine("意图分析：");
            builder.AppendLine($"- 意图：{response.Reasoning.Intent}");
            AppendList(builder, "关键词", response.Reasoning.Keywords);
            AppendList(builder, "约束", response.Reasoning.Constraints);
            AppendList(builder, "风险", response.Reasoning.Risks);
        }

        if (response.Plan is not null)
        {
            builder.AppendLine("计划：");
            builder.AppendLine($"- 目标：{response.Plan.Goal}");
            foreach (var step in response.Plan.Steps)
            {
                builder.AppendLine($"  {step.Order}. {step.Title}（{step.Detail}）");
            }
        }

        if (response.Execution is not null)
        {
            builder.AppendLine("执行：");
            foreach (var action in response.Execution.Actions)
            {
                builder.AppendLine($"- {action}");
            }

            builder.AppendLine($"执行摘要：{response.Execution.Summary}");
            AppendList(builder, "执行告警", response.Execution.Warnings);
        }

        if (response.Evaluation is not null)
        {
            builder.AppendLine("评估：");
            builder.AppendLine($"- 结论：{(response.Evaluation.Pass ? "通过" : "需复核")}");
            builder.AppendLine($"- 建议：{response.Evaluation.Suggestion}");
            AppendList(builder, "问题", response.Evaluation.Issues);
        }

        builder.AppendLine("指标：");
        builder.AppendLine($"- 耗时：{response.Metrics.TotalTime.TotalMilliseconds:F0} ms");
        builder.AppendLine($"- 记忆命中：{response.Metrics.MemoryHits}");
        builder.AppendLine($"- 知识命中：{response.Metrics.KnowledgeHits}");
        builder.AppendLine($"- 计划步骤：{response.Metrics.StepCount}");

        if (response.Error is not null)
        {
            builder.AppendLine("错误：");
            builder.AppendLine($"- 代码：{response.Error.Code}");
            builder.AppendLine($"- 信息：{response.Error.Message}");
            if (!string.IsNullOrWhiteSpace(response.Error.Detail))
            {
                builder.AppendLine($"- 详情：{response.Error.Detail}");
            }
        }

        return builder.ToString().TrimEnd();
    }

    private static void AppendList(StringBuilder builder, string title, IReadOnlyList<string> items)
    {
        if (items.Count == 0)
        {
            return;
        }

        builder.AppendLine($"{title}：");
        foreach (var item in items)
        {
            builder.AppendLine($"- {item}");
        }
    }
}

internal static class ErrorFormatter
{
    public static string ToText(Exception ex)
    {
        return $"系统发生未处理异常：{ex.GetType().Name} - {ex.Message}";
    }
}

internal static class IntentClassifier
{
    public static string Classify(string task)
    {
        if (task.Contains("设计", StringComparison.OrdinalIgnoreCase) ||
            task.Contains("架构", StringComparison.OrdinalIgnoreCase))
        {
            return "系统设计";
        }

        if (task.Contains("生成", StringComparison.OrdinalIgnoreCase) ||
            task.Contains("编写", StringComparison.OrdinalIgnoreCase))
        {
            return "内容生成";
        }

        if (task.Contains("分析", StringComparison.OrdinalIgnoreCase) ||
            task.Contains("评估", StringComparison.OrdinalIgnoreCase))
        {
            return "分析评估";
        }

        return "通用处理";
    }
}

internal static class ConstraintExtractor
{
    public static IReadOnlyList<string> FromContext(IReadOnlyDictionary<string, string> context)
    {
        if (context.Count == 0)
        {
            return Array.Empty<string>();
        }

        var constraints = new List<string>();
        foreach (var item in context)
        {
            if (item.Key.Contains("约束", StringComparison.OrdinalIgnoreCase) ||
                item.Key.Contains("限制", StringComparison.OrdinalIgnoreCase) ||
                item.Key.Contains("范围", StringComparison.OrdinalIgnoreCase))
            {
                constraints.Add($"{item.Key}:{item.Value}");
            }
        }

        if (constraints.Count == 0)
        {
            constraints.Add($"上下文约束数：{context.Count}");
        }

        return constraints;
    }
}

internal static class RiskAssessor
{
    private static readonly string[] RiskKeywords =
    {
        "删除", "清空", "绕过", "攻击", "泄露", "破坏", "违法"
    };

    public static IReadOnlyList<string> Evaluate(string task)
    {
        var risks = new List<string>();

        foreach (var keyword in RiskKeywords)
        {
            if (task.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            {
                risks.Add($"命中风险词：{keyword}");
            }
        }

        return risks;
    }
}

internal static class TextMatcher
{
    private static readonly char[] Separators =
    {
        ' ', ',', '.', '，', '。', ';', '；', ':', '：', '/', '\\'
    };

    public static IReadOnlyList<string> ExtractKeywords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Array.Empty<string>();
        }

        var tokens = text.Split(Separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var keywords = tokens
            .Where(token => token.Length >= 2)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return keywords;
    }

    public static bool ContainsAny(string text, string query)
    {
        if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(query))
        {
            return false;
        }

        foreach (var keyword in ExtractKeywords(query))
        {
            if (text.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}

internal static class IdGenerator
{
    public static string NewTraceId()
    {
        return Guid.NewGuid().ToString("N");
    }
}

using HumanCognitionAI.Core;
using HumanCognitionAI.Core.Common;
using HumanCognitionAI.Core.Foundation.Memory;

// ============================================================
//  类人认知系统 (Human-like Cognitive System) 演示程序
//  
//  整合七大认知维度:
//  基础维度 | 感知维度 | 认知维度 | 情感维度 
//  元认知维度 | 社会维度 | 发展维度
// ============================================================

Console.OutputEncoding = System.Text.Encoding.UTF8;

PrintBanner();

var agent = new CognitiveAgent();

// 初始化: 注入基础知识和人格设定
InitializeAgent(agent);

// 运行演示场景
await RunDemonstration(agent);

Console.WriteLine("\n\n按任意键退出...");

// ============================================================
//  初始化认知代理
// ============================================================
static void InitializeAgent(CognitiveAgent agent)
{
    PrintSection("系统初始化");

    // 设置人格特质 (大五人格)
    Console.WriteLine("  设置人格特质 (大五人格模型):");
    Console.WriteLine("    开放性=0.8, 尽责性=0.7, 外向性=0.6, 宜人性=0.7, 神经质=0.2");
    agent.SetPersonality(
        openness: 0.8,
        conscientiousness: 0.7,
        extraversion: 0.6,
        agreeableness: 0.7,
        neuroticism: 0.2
    );

    // 注入基础知识
    Console.WriteLine("\n  注入基础知识...");
    agent.InjectKnowledge("人工智能是计算机科学的一个分支", ["AI", "计算机", "科学"], 0.8);
    agent.InjectKnowledge("机器学习是实现人工智能的一种方法", ["AI", "机器学习", "方法"], 0.7);
    agent.InjectKnowledge("深度学习使用多层神经网络", ["深度学习", "神经网络", "AI"], 0.7);
    agent.InjectKnowledge("认知科学研究人类心智", ["认知", "心理学", "科学"], 0.6);
    agent.InjectKnowledge("情绪影响决策质量", ["情绪", "决策", "心理学"], 0.6);
    Console.WriteLine("    已注入 5 条语义知识");

    // 注入文化知识
    Console.WriteLine("\n  注入文化知识...");
    agent.InjectCulture("礼貌", "交流时保持礼貌和尊重");
    agent.InjectCulture("学习", "持续学习是成长的关键");
    agent.InjectCulture("合作", "团队合作能够产生更好的结果");
    Console.WriteLine("    已注入 3 条文化规范");

    // 学习因果关系
    Console.WriteLine("\n  建立因果知识...");
    agent.Decision.LearnCausalRelation("学习", "知识增长");
    agent.Decision.LearnCausalRelation("知识增长", "能力提升");
    agent.Decision.LearnCausalRelation("能力提升", "自信增加");
    agent.Decision.LearnCausalRelation("压力", "焦虑");
    agent.Decision.LearnCausalRelation("焦虑", "表现下降");
    Console.WriteLine("    已建立 5 条因果关系");

    // 学习认知模式
    agent.Processor.LearnPattern("问题", "需要分析和解决");
    agent.Processor.LearnPattern("学习", "知识获取过程");
    agent.Processor.LearnPattern("帮助", "社会互动请求");

    Console.WriteLine("\n  ✓ 初始化完成");
}

// ============================================================
//  运行演示场景
// ============================================================
static async Task RunDemonstration(CognitiveAgent agent)
{
    // 场景1: 基础认知处理
    PrintSection("场景 1: 基础认知处理");
    Console.WriteLine("  测试: 处理一个简单的学习请求\n");

    var response1 = await agent.ProcessAsync("我想学习人工智能的基础知识");
    Console.WriteLine(response1.ToFormattedString());

    // 场景2: 情感互动
    PrintSection("场景 2: 情感认知处理");
    Console.WriteLine("  测试: 带有积极情感的输入\n");

    var response2 = await agent.ProcessWithEmotionAsync(
        "今天完成了一个很棒的项目，感觉很有成就感！",
        emotionalValence: 0.8,
        arousal: 0.6
    );
    Console.WriteLine(response2.ToFormattedString());

    // 场景3: 社交认知
    PrintSection("场景 3: 社交认知处理");
    Console.WriteLine("  测试: 社交情境下的认知处理\n");

    var response3 = await agent.ProcessSocialAsync(
        "同事请求帮助解决一个技术问题",
        agentId: "同事小李",
        trustLevel: 0.7
    );
    Console.WriteLine(response3.ToFormattedString());

    // 场景4: 压力情境
    PrintSection("场景 4: 压力情境处理");
    Console.WriteLine("  测试: 高压力下的认知处理\n");

    var response4 = await agent.ProcessWithEmotionAsync(
        "紧急截止日期即将到来，还有很多工作没完成",
        emotionalValence: -0.5,
        arousal: 0.8
    );
    Console.WriteLine(response4.ToFormattedString());

    // 场景5: 道德困境
    PrintSection("场景 5: 道德判断");
    Console.WriteLine("  测试: 涉及道德判断的情境\n");

    var response5 = await agent.ProcessAsync("发现同事在报告中使用了不准确的数据");
    Console.WriteLine(response5.ToFormattedString());

    // 展示记忆系统状态
    PrintSection("记忆系统状态");
    var memories = agent.Memory.GetWorkingMemory();
    Console.WriteLine($"  工作记忆 ({memories.Count}/7 项):");
    foreach (var mem in memories)
    {
        Console.WriteLine($"    [{mem.Type}] {Truncate(mem.Content, 50)} " +
                          $"(强度={mem.Strength:F2}, 访问={mem.AccessCount}次)");
    }

    var ltMemories = agent.Memory.GetLongTermMemories();
    Console.WriteLine($"\n  长期记忆: {ltMemories.Count} 项");

    // 记忆检索演示
    PrintSection("记忆检索演示");
    Console.WriteLine("  查询: 'AI' 相关记忆\n");
    var retrieved = agent.Memory.Retrieve("AI");
    foreach (var mem in retrieved)
    {
        Console.WriteLine($"    [{mem.Type}] {Truncate(mem.Content, 50)} (强度={mem.Strength:F2})");
    }

    // 因果推理演示
    PrintSection("因果推理演示");
    Console.WriteLine("  推理: '学习' 的因果链\n");
    var effects = agent.Decision.CausalReasoning("学习");
    Console.WriteLine($"  学习 -> {string.Join(" -> ", effects)}");

    Console.WriteLine("\n  推理: '压力' 的因果链\n");
    var stressEffects = agent.Decision.CausalReasoning("压力");
    Console.WriteLine($"  压力 -> {string.Join(" -> ", stressEffects)}");

    // 系统综合状态
    PrintSection("系统综合状态");
    var systemState = agent.GetSystemState();
    foreach (var (moduleName, state) in systemState)
    {
        Console.WriteLine($"\n  【{moduleName}】");
        foreach (var (key, value) in state.Take(5))
        {
            Console.WriteLine($"    {key}: {value}");
        }
    }

    // 元认知反思
    PrintSection("元认知自我反思");
    Console.WriteLine(agent.MetaCognition.SelfReflect());
}

// ============================================================
//  辅助方法
// ============================================================
static void PrintBanner()
{
    Console.WriteLine("""

    ╔══════════════════════════════════════════════════════════════╗
    ║                                                              ║
    ║        类人认知系统 (Human-like Cognitive System)            ║
    ║        ========================================              ║
    ║                                                              ║
    ║  七大维度: 基础 | 感知 | 认知 | 情感 | 元认知 | 社会 | 发展  ║
    ║                                                              ║
    ║  核心能力:                                                    ║
    ║    · 记忆系统 (工作记忆 + 长期记忆 + Hebbian学习)            ║
    ║    · 决策系统 (价值评估 + 因果推理 + 风险计算)               ║
    ║    · 感知系统 (神经可塑性 + 预测性感知 + 注意力)             ║
    ║    · 认知系统 (大五人格 + 需求层次 + 认知偏差)               ║
    ║    · 情感系统 (情绪生成 + 动机驱动 + 情绪调节)               ║
    ║    · 元认知系统 (自我监控 + 策略选择 + 意识模拟)             ║
    ║    · 社会认知 (心理理论 + 道德判断 + 共情能力)               ║
    ║    · 发展系统 (概念学习 + 文化内化 + 模式发现)               ║
    ║                                                              ║
    ╚══════════════════════════════════════════════════════════════╝

    """);
}

static void PrintSection(string title)
{
    Console.WriteLine($"\n{"".PadLeft(60, '─')}");
    Console.WriteLine($"  ▶ {title}");
    Console.WriteLine($"{"".PadLeft(60, '─')}");
}

static string Truncate(string s, int maxLength)
{
    if (string.IsNullOrEmpty(s)) return "";
    return s.Length <= maxLength ? s : s[..(maxLength - 3)] + "...";
}

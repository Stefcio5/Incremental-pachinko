using System;
using System.Collections.Generic;
using System.Linq;
using Unity.GraphToolkit.Editor;
using UnityEditor;

[Serializable, Graph(Extension)]
public sealed class CounterSkillGraph : Graph
{
    public const string Extension = "counterskills";

    [MenuItem("Assets/Create/Pachinko/Counter Skill Tree")]
    private static void CreateAsset()
    {
        GraphDatabase.PromptInProjectBrowserToCreateNewAsset<CounterSkillGraph>("Counter Skill Tree");
    }

    public override bool IsConnectionAllowed(IPort output, IPort input)
    {
        if (output?.GetNode() is not CounterSkillNode parent ||
            input?.GetNode() is not CounterSkillNode child ||
            output.Name != CounterSkillNode.Unlocks || input.Name != CounterSkillNode.Requires)
            return false;

        // A new parent cannot already depend on its child.
        var pending = new Stack<CounterSkillNode>();
        var visited = new HashSet<CounterSkillNode>();
        pending.Push(parent);
        while (pending.Count > 0)
        {
            var node = pending.Pop();
            if (node == child) return false;
            if (!visited.Add(node)) continue;
            foreach (var prerequisite in node.Parents())
                pending.Push(prerequisite);
        }
        return true;
    }

    public override void OnGraphChanged(GraphLogger logger)
    {
        foreach (var node in GetNodes().OfType<CounterSkillNode>())
        {
            var error = node.ValidationError();
            if (error != null) logger.LogError(error, node);
        }
    }
}

[Serializable, Node("Pachinko", "", "Counter Skill")]
public sealed class CounterSkillNode : Node
{
    public const string Requires = "Requires all";
    public const string Unlocks = "Unlocks";
    public const string NameOption = "Skill name";
    public const string Description = "Description";
    public const string MaxRank = "Max rank";
    public const string FirstCost = "First rank cost";
    public const string CostStep = "Extra cost per rank";

    protected override void OnDefineOptions(IOptionDefinitionContext context)
    {
        context.AddOption<string>(NameOption).WithDefaultValue("New skill").Delayed().Build();
        context.AddOption<string>(Description).ShowInInspectorOnly().Build();
        context.AddOption<int>(MaxRank).WithDefaultValue(1).Build();
        context.AddOption<int>(FirstCost).WithDefaultValue(1).Build();
        context.AddOption<int>(CostStep).WithDefaultValue(0).Build();
    }

    protected override void OnDefinePorts(IPortDefinitionContext context)
    {
        context.AddInputPort(Requires).WithCapacity(PortCapacity.Multi).Build();
        context.AddOutputPort(Unlocks).WithCapacity(PortCapacity.Multi).Build();
    }

    public T Read<T>(string option)
    {
        GetNodeOptionByName(option).TryGetValue<T>(out var value);
        return value;
    }

    public IEnumerable<CounterSkillNode> Parents()
    {
        var ports = new List<IPort>();
        GetInputPortByName(Requires).GetConnectedPorts(ports);
        return ports.Select(port => port.GetNode()).OfType<CounterSkillNode>().Distinct();
    }

    public string ValidationError()
    {
        if (string.IsNullOrWhiteSpace(Read<string>(NameOption))) return "Enter a skill name.";
        if (Read<int>(MaxRank) < 1) return "Max rank must be at least one.";
        if (Read<int>(FirstCost) < 1) return "First rank must cost at least one SP.";
        if (Read<int>(CostStep) < 0) return "Extra cost per rank must be non-negative.";
        return null;
    }
}

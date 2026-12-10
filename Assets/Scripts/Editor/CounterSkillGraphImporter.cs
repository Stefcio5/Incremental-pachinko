using System.Linq;
using Unity.GraphToolkit.Editor;
using UnityEditor.AssetImporters;
using UnityEngine;

[ScriptedImporter(1, CounterSkillGraph.Extension)]
public sealed class CounterSkillGraphImporter : ScriptedImporter
{
    public override void OnImportAsset(AssetImportContext context)
    {
        var graph = GraphDatabase.LoadGraphForImporter<CounterSkillGraph>(context.assetPath);
        if (graph == null)
        {
            context.LogImportError("Could not read the skill tree.");
            return;
        }

        var nodes = graph.GetNodes().OfType<CounterSkillNode>().ToArray();
        foreach (var node in nodes)
        {
            var error = node.ValidationError();
            if (error == null) continue;
            context.LogImportError($"{node.Read<string>(CounterSkillNode.NameOption)}: {error}");
            return;
        }

        var definition = ScriptableObject.CreateInstance<CounterSkillTreeDefinition>();
        definition.skills = nodes.Select(node => new CounterSkillTreeDefinition.Skill
        {
            id = node.ID,
            displayName = node.Read<string>(CounterSkillNode.NameOption),
            description = node.Read<string>(CounterSkillNode.Description),
            position = node.Position,
            firstRankCost = node.Read<int>(CounterSkillNode.FirstCost),
            costIncreasePerRank = node.Read<int>(CounterSkillNode.CostStep),
            maxRank = node.Read<int>(CounterSkillNode.MaxRank),
            prerequisites = node.Parents().Select(parent => parent.ID).ToArray()
        }).ToArray();
        context.AddObjectToAsset("Definition", definition);
        context.SetMainObject(definition);
    }
}

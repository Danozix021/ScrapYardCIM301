using Scrapfall.Data;
using UnityEditor;
using UnityEngine;

namespace Scrapfall.EditorTools
{
    // Shows the total % and setup warnings at the top of DropTable assets.
    [CustomEditor(typeof(DropTable))]
    public class DropTableEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DropTable table = (DropTable)target;

            // Summary: total of all weights + the real % of each rarity.
            string summary = $"Total: {table.TotalWeight:0.##}%";
            foreach (RarityWeight row in table.RarityWeights)
            {
                if (row != null && row.rarity != null)
                {
                    summary += $"\n{row.rarity.DisplayName}: {table.GetChancePercent(row.rarity):0.##}% " +
                               $"({table.GetItemsOfRarity(row.rarity).Count} items)";
                }
            }
            EditorGUILayout.HelpBox(summary, MessageType.Info);

            // One warning box per problem, or a green light if everything is fine.
            var problems = table.GetValidationProblems();
            if (problems.Count == 0)
            {
                EditorGUILayout.HelpBox("Drop table looks good.", MessageType.None);
            }
            foreach (string problem in problems)
            {
                EditorGUILayout.HelpBox(problem, MessageType.Warning);
            }

            EditorGUILayout.Space();
            DrawDefaultInspector();
        }
    }
}

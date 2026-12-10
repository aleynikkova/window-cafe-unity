using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace WindowCafe.Editor
{
    [CustomEditor(typeof(OrderDefinition))]
    public sealed class OrderInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var order = (OrderDefinition)target;
            bool exists = EditorBuildSettings.scenes.Any(s => s.enabled && s.path == order.ScenePath);
            EditorGUILayout.HelpBox(exists ? "Станция включена в сборку." : "Укажите путь к включённой сцене сборки.",
                exists ? MessageType.Info : MessageType.Warning);
            using (new EditorGUI.DisabledScope(!exists || EditorApplication.isPlaying))
                if (GUILayout.Button("Открыть станцию") && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    EditorSceneManager.OpenScene(order.ScenePath);
        }
    }
}

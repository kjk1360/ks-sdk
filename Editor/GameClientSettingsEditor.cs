using UnityEditor;
using UnityEngine;

namespace Kylin.GameSDK.Editor
{
    [CustomEditor(typeof(GameClientSettings))]
    public class GameClientSettingsEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            var settings = (GameClientSettings)target;

            EditorGUILayout.LabelField("Supabase Game SDK Settings", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            DrawDefaultInspector();

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(
                $"Functions URL: {settings.GetFunctionsBaseUrl()}\n" +
                $"Auth URL: {settings.GetAuthUrl()}",
                MessageType.Info);

            if (string.IsNullOrEmpty(settings.supabaseUrl))
            {
                EditorGUILayout.HelpBox(
                    "Supabase URL is required. Set your project URL (e.g. https://xxxx.supabase.co)",
                    MessageType.Warning);
            }

            if (string.IsNullOrEmpty(settings.supabaseAnonKey))
            {
                EditorGUILayout.HelpBox(
                    "Supabase anon key is required. Find it in your Supabase project settings.",
                    MessageType.Warning);
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("Open Supabase Dashboard"))
            {
                if (!string.IsNullOrEmpty(settings.supabaseUrl))
                    Application.OpenURL(settings.supabaseUrl);
                else
                    Application.OpenURL("https://supabase.com/dashboard");
            }
        }
    }
}

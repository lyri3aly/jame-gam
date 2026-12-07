using UnityEditor;
using UnityEngine;

namespace Timbeaux.CozyKitchen.EditorTools
{
    public class CozyKitchenWelcome : EditorWindow
    {
        private Vector2 scroll;

        [MenuItem("Tools/Timbeaux/Cozy Kitchen/Welcome", false, 100)]
        public static void ShowWindow()
        {
            GetWindow<CozyKitchenWelcome>("Cozy Kitchen").minSize = new Vector2(360, 300);
        }

        [MenuItem("Tools/Timbeaux/Cozy Kitchen/Select Demo Scene", false, 101)]
        public static void SelectDemo() { Select("CozyCabinDemo t:Scene"); }

        [MenuItem("Tools/Timbeaux/Cozy Kitchen/Select Documentation", false, 102)]
        public static void SelectDocumentation() { Select("README t:TextAsset"); }

        [MenuItem("Tools/Timbeaux/Cozy Kitchen/Edit Sprites", false, 103)]
        public static void EditSprites()
        {
            if (!Select("DemoSceneSprites t:Texture2D")) return;
            if (!(Selection.activeObject is Texture2D texture) || texture.name != "DemoSceneSprites") return;
            EditorUtility.FocusProjectWindow();
            EditorGUIUtility.PingObject(texture);
            if (!EditorApplication.ExecuteMenuItem("Window/2D/Sprite Editor"))
                Debug.LogWarning("Cozy Kitchen: install or enable Unity's 2D Sprite package to use the Sprite Editor. The main spritesheet is selected in the Project window.");
        }

        private static bool Select(string filter)
        {
            var scripts = AssetDatabase.FindAssets("CozyKitchenWelcome t:MonoScript");
            if (scripts.Length != 1) return false;
            string path = AssetDatabase.GUIDToAssetPath(scripts[0]);
            string root = System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(path));
            var assets = AssetDatabase.FindAssets(filter, new[] { root });
            if (assets.Length != 1)
            {
                Debug.LogWarning("Cozy Kitchen: expected one matching bundled asset; found " + assets.Length + ". Locate it in the Project window.");
                return false;
            }
            Selection.activeObject = AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GUIDToAssetPath(assets[0]));
            EditorGUIUtility.PingObject(Selection.activeObject);
            return true;
        }

        private void OnGUI()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.LabelField("TIMBEAUX WORLDS", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Cozy Kitchen", EditorStyles.largeLabel);
            EditorGUI.DrawRect(GUILayoutUtility.GetRect(0, 2, GUILayout.ExpandWidth(true)), new Color(0.40f, 0.79f, 0.70f));
            GUILayout.Space(8);
            EditorGUILayout.LabelField("Build a warm kitchen with the pre-sliced sprites, or explore the assembled CozyCabinDemo scene. Art is the core of this pack; the two visual helpers are optional.", EditorStyles.wordWrappedLabel);
            if (GUILayout.Button(new GUIContent("Select Demo Scene", "Highlight the bundled scene without opening it or replacing your current scene. Double-click the selected asset when ready."))) SelectDemo();
            if (GUILayout.Button(new GUIContent("Select Documentation", "Highlight the setup, rendering, helper settings and troubleshooting guide in the Project window."))) SelectDocumentation();
            if (GUILayout.Button(new GUIContent("Edit Sprites", "Reveal the Sprites folder by selecting its main DemoSceneSprites texture in the Project window, then open or focus Unity's Sprite Editor. Slicing and import settings are not changed automatically."))) EditSprites();
            EditorGUILayout.HelpBox("The supplied lighting demo uses URP with a 2D Renderer. Importing this pack does not configure your project's render pipeline. See the guide before changing project settings.", MessageType.Info);
            EditorGUILayout.LabelField("Helpers: Add Component > Timbeaux > Cozy Kitchen. Hover each setting for its behavior and limitations. No companion toolkit is required.", EditorStyles.wordWrappedLabel);
            EditorGUILayout.EndScrollView();
        }
    }
}

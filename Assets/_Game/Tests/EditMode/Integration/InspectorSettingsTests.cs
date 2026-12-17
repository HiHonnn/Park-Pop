using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CarMatch.Tests.EditMode.Integration
{
    public class InspectorSettingsTests
    {
        const string Path = "Assets/_Game/Scenes/Gameplay.unity";

        static void CheckScripts(GameObject root)
        {
            foreach (var node in root.GetComponentsInChildren<Transform>(true))
                Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(node.gameObject),
                    Is.Zero, node.name);
        }

        static SerializedObject Settings(Scene scene, string root, string script)
        {
            var instance = scene.GetRootGameObjects().Single(x => x.name == root).GetComponent(script);
            Assert.That(instance, Is.Not.Null, script);
            var so = new SerializedObject(instance);
            var field = so.GetIterator();
            var dump = new StringBuilder("Inspector " + root + " / " + script);
            while (field.NextVisible(true))
            {
                dump.AppendLine().Append(field.propertyPath).Append("  ").Append(field.displayName);
                if (field.propertyType == SerializedPropertyType.ObjectReference)
                {
                    Assert.That(field.objectReferenceValue, Is.Not.Null, script + "." + field.propertyPath);
                    dump.Append(" = ").Append(field.objectReferenceValue.name);
                }
                else if (field.propertyType == SerializedPropertyType.Float) dump.Append(" = ").Append(field.floatValue);
                else if (field.propertyType == SerializedPropertyType.Integer) dump.Append(" = ").Append(field.intValue);
                else if (field.propertyType == SerializedPropertyType.Color) dump.Append(" = #").Append(ColorUtility.ToHtmlStringRGBA(field.colorValue));
            }
            Debug.Log(dump.ToString());
            return so;
        }

        [Test]
        public void Inspector_DefaultsAndReferencesSurviveRoundTripOnCopy()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Game" }))
                CheckScripts(AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid)));

            string copy = AssetDatabase.GenerateUniqueAssetPath("Assets/InspectorProbe.unity");
            Assert.That(AssetDatabase.CopyAsset(Path, copy), Is.True);
            Scene scene = default;
            try
            {
                scene = EditorSceneManager.OpenScene(copy, OpenSceneMode.Additive);
                foreach (var root in scene.GetRootGameObjects()) CheckScripts(root);
                using (var game = Settings(scene, "Board", "GameController"))
                using (var view = Settings(scene, "Board", "BoardView"))
                using (var hud = Settings(scene, "GameplayCanvas", "GameHud"))
                using (var fit = Settings(scene, "Main Camera", "BoardCameraFit"))
                {
                    var keys = new[] { "masterSfx", "uiClick", "carSelect", "carBlocked", "carPark",
                        "matchThree", "trafficWarning", "trafficPass", "levelWin", "levelLose",
                        "lobby", "gameplay", "traffic", "result", "fadeDuration" };
                    var levels = new[] { 1f, .65f, .50f, .65f, .35f, .90f, .80f, .70f, .90f, .85f,
                        .20f, .12f, .07f, .06f, .5f };
                    for (int i = 0; i < keys.Length; i++)
                        Assert.That(game.FindProperty("sfx.mix." + keys[i]).floatValue, Is.EqualTo(levels[i]), keys[i]);
                    Assert.That(AssetDatabase.GetAssetPath(game.FindProperty("sfx.bgm").objectReferenceValue),
                        Is.EqualTo("Assets/BGM/bgm_main.ogg"));
                    Assert.That(fit.FindProperty("distance").floatValue, Is.EqualTo(20f));
                    game.FindProperty("sfx.mix.lobby").floatValue = .24f;
                    game.FindProperty("moveSpeed").intValue = 6;
                    view.FindProperty("carEffects.idleAmplitude").floatValue = .01f;
                    hud.FindProperty("theme.cardGap").intValue = 20;
                    fit.FindProperty("extraPadding").floatValue = .5f;
                    foreach (var so in new[] { game, view, hud, fit }) so.ApplyModifiedPropertiesWithoutUndo();
                }
                EditorSceneManager.MarkSceneDirty(scene);
                Assert.That(EditorSceneManager.SaveScene(scene, copy), Is.True);
                Assert.That(EditorSceneManager.CloseScene(scene, true), Is.True);
                scene = EditorSceneManager.OpenScene(copy, OpenSceneMode.Additive);
                using var game2 = Settings(scene, "Board", "GameController");
                using var view2 = Settings(scene, "Board", "BoardView");
                using var hud2 = Settings(scene, "GameplayCanvas", "GameHud");
                using var fit2 = Settings(scene, "Main Camera", "BoardCameraFit");
                Assert.That(game2.FindProperty("sfx.mix.lobby").floatValue, Is.EqualTo(.24f));
                Assert.That(game2.FindProperty("moveSpeed").intValue, Is.EqualTo(6));
                Assert.That(view2.FindProperty("carEffects.idleAmplitude").floatValue, Is.EqualTo(.01f));
                Assert.That(hud2.FindProperty("theme.cardGap").intValue, Is.EqualTo(20));
                Assert.That(fit2.FindProperty("extraPadding").floatValue, Is.EqualTo(.5f));
            }
            finally
            {
                if (scene.IsValid() && scene.isLoaded) EditorSceneManager.CloseScene(scene, true);
                AssetDatabase.DeleteAsset(copy);
            }
        }
    }
}

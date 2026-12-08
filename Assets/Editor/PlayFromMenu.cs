using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public static class PlayFromMenu
{
    private const string MenuPath = "Tools/Play From Main Menu";
    private const string PrefKey = "PlayFromMenu.Enabled";
    private const string ScenePath = "Assets/Scenes/MainMenu.unity";

    static PlayFromMenu() { Apply(); }

    private static bool Enabled
    {
        get => EditorPrefs.GetBool(PrefKey, true);
        set => EditorPrefs.SetBool(PrefKey, value);
    }

    [MenuItem(MenuPath)]
    private static void Toggle() { Enabled = !Enabled; Apply(); }

    [MenuItem(MenuPath, true)]
    private static bool ToggleValidate() { Menu.SetChecked(MenuPath, Enabled); return true; }

    private static void Apply()
    {
        EditorSceneManager.playModeStartScene = Enabled
            ? AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath)
            : null;
    }
}
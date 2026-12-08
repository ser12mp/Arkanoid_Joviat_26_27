using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Crea l'escena del menú principal (Assets/Scenes/MainMenu.unity) i la posa la primera
/// a la llista d'escenes del build. S'executa sola si l'escena no existeix, i també es
/// pot llançar des del menú "Arkanoid > Crear escena MainMenu".
/// </summary>
[InitializeOnLoad]
public static class MainMenuSceneBuilder
{
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string GameScenePath = "Assets/Scenes/GameScene.unity";

    static MainMenuSceneBuilder()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!File.Exists(MenuScenePath)) Build();
            else EnsureBuildSettings();
        };
    }

    [MenuItem("Arkanoid/Crear escena MainMenu")]
    public static void Build()
    {
        Scene previousActive = SceneManager.GetActiveScene();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        SceneManager.SetActiveScene(scene);

        CreateCamera();
        CreateEventSystem();
        Canvas canvas = CreateCanvas();

        MainMenu menu = new GameObject("MainMenu").AddComponent<MainMenu>();

        CreateText(canvas.transform, "Title", "ARKANOID", 110, new Vector2(0, 260), new Color(0.3f, 0.85f, 1f));
        menu.bestScoreText = CreateText(canvas.transform, "BestScore_lbl", "Rècord: 0", 48, new Vector2(0, 120), new Color(1f, 0.85f, 0.2f));

        Button play = CreateButton(canvas.transform, "Button Play", "JUGAR", new Vector2(0, -20));
        UnityEventTools.AddPersistentListener(play.onClick, menu.Play);
        Button quit = CreateButton(canvas.transform, "Button Quit", "SORTIR", new Vector2(0, -130));
        UnityEventTools.AddPersistentListener(quit.onClick, menu.Quit);

        CreateText(canvas.transform, "Controls_lbl",
            "A / D o fletxes: moure la pala    ·    Espai: llançar la pilota",
            28, new Vector2(0, -300), new Color(0.8f, 0.8f, 0.8f));

        Directory.CreateDirectory(Path.GetDirectoryName(MenuScenePath));
        EditorSceneManager.SaveScene(scene, MenuScenePath);

        if (previousActive.IsValid()) SceneManager.SetActiveScene(previousActive);
        EditorSceneManager.CloseScene(scene, true);

        EnsureBuildSettings();
        Debug.Log("Arkanoid: escena MainMenu creada a " + MenuScenePath);
    }

    /// <summary>MainMenu primer (escena inicial) i GameScene segona.</summary>
    private static void EnsureBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(GameScenePath, true),
        };
        foreach (EditorBuildSettingsScene existing in EditorBuildSettings.scenes)
        {
            if (existing.path != MenuScenePath && existing.path != GameScenePath && File.Exists(existing.path))
                scenes.Add(existing);
        }

        EditorBuildSettingsScene[] current = EditorBuildSettings.scenes;
        bool same = current.Length == scenes.Count;
        for (int i = 0; same && i < current.Length; i++) same = current[i].path == scenes[i].path && current[i].enabled;
        if (!same) EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static void CreateCamera()
    {
        GameObject go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        go.transform.position = new Vector3(0, 0, -10);
        Camera camera = go.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.05f, 0.05f, 0.12f);
        go.AddComponent<AudioListener>();
    }

    private static void CreateEventSystem()
    {
        GameObject go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<InputSystemUIInputModule>();
    }

    private static Canvas CreateCanvas()
    {
        GameObject go = new GameObject("Canvas", typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private static TextMeshProUGUI CreateText(Transform parent, string name, string text, float size, Vector2 position, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(1200, size * 1.4f);
        rt.anchoredPosition = position;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (TMP_Settings.defaultFontAsset != null) tmp.font = TMP_Settings.defaultFontAsset;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 position)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(320, 80);
        rt.anchoredPosition = position;

        Image image = go.AddComponent<Image>();
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        image.type = Image.Type.Sliced;
        image.color = new Color(0.3f, 0.85f, 1f);
        Button button = go.AddComponent<Button>();

        TextMeshProUGUI text = CreateText(go.transform, "Text (TMP)", label, 40, Vector2.zero, new Color(0.05f, 0.05f, 0.12f));
        RectTransform textRt = text.rectTransform;
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = Vector2.zero;
        return button;
    }
}

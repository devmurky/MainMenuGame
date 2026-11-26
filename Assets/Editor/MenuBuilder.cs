using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class MenuBuilder
{
    static Font font;

    [MenuItem("Tools/Build Main Menu")]
    public static void Build()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        camGo.transform.position = new Vector3(0, 0, -10);

        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();

        // Canvas
        var canvasGo = new GameObject("Canvas", typeof(RectTransform));
        canvasGo.layer = 5;
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();
        var menu = canvasGo.AddComponent<MainMenu>();

        // Background: stretched to all corners
        var bg = NewUI("Background", canvasGo.transform);
        var bgImg = bg.gameObject.AddComponent<Image>();
        bgImg.color = new Color(0.10f, 0.12f, 0.25f);
        Stretch(bg);

        // Title: anchored top-center
        var title = NewUI("Title", canvasGo.transform);
        title.anchorMin = title.anchorMax = new Vector2(0.5f, 1f);
        title.pivot = new Vector2(0.5f, 1f);
        title.anchoredPosition = new Vector2(0, -120);
        title.sizeDelta = new Vector2(1400, 200);
        var t = title.gameObject.AddComponent<Text>();
        t.font = font;
        t.text = "MY GAME";
        t.fontSize = 140;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        title.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(6, -6);

        // Buttons container: anchored center
        var group = NewUI("Buttons", canvasGo.transform);
        group.anchorMin = group.anchorMax = new Vector2(0.5f, 0.5f);
        group.pivot = new Vector2(0.5f, 0.5f);
        group.anchoredPosition = new Vector2(0, -120);
        group.sizeDelta = new Vector2(500, 420);
        var vlg = group.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 30;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = vlg.childControlHeight = true;
        vlg.childForceExpandWidth = vlg.childForceExpandHeight = true;

        var play = MakeButton("PlayButton", "PLAY", group);
        var settings = MakeButton("SettingsButton", "SETTINGS", group);
        var quit = MakeButton("QuitButton", "QUIT", group);

        // Settings panel: anchored center, hidden by default
        var panel = NewUI("SettingsPanel", canvasGo.transform);
        panel.anchorMin = new Vector2(0.25f, 0.2f);
        panel.anchorMax = new Vector2(0.75f, 0.8f);
        panel.offsetMin = panel.offsetMax = Vector2.zero;
        panel.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.85f);
        var pt = NewUI("Text", panel);
        pt.anchorMin = new Vector2(0, 0.6f); pt.anchorMax = Vector2.one;
        pt.offsetMin = pt.offsetMax = Vector2.zero;
        var ptx = pt.gameObject.AddComponent<Text>();
        ptx.font = font; ptx.text = "SETTINGS"; ptx.fontSize = 80;
        ptx.alignment = TextAnchor.MiddleCenter; ptx.color = Color.white;
        var back = MakeButton("BackButton", "BACK", panel);
        back.GetComponent<RectTransform>().anchorMin = back.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f, 0.2f);
        back.GetComponent<RectTransform>().sizeDelta = new Vector2(400, 110);
        panel.gameObject.SetActive(false);
        menu.settingsPanel = panel.gameObject;

        UnityEventTools.AddPersistentListener(play.onClick, menu.Play);
        UnityEventTools.AddPersistentListener(settings.onClick, menu.ToggleSettings);
        UnityEventTools.AddPersistentListener(back.onClick, menu.ToggleSettings);
        UnityEventTools.AddPersistentListener(quit.onClick, menu.Quit);

        System.IO.Directory.CreateDirectory("Assets/Scenes");
        const string path = "Assets/Scenes/MainMenu.unity";
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Main Menu built: " + path);
    }

    static RectTransform NewUI(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
    }

    static Button MakeButton(string name, string label, Transform parent)
    {
        var r = NewUI(name, parent);
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        var img = r.gameObject.AddComponent<Image>();
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        img.color = new Color(0.95f, 0.65f, 0.15f);
        var b = r.gameObject.AddComponent<Button>();
        var tr = NewUI("Text", r);
        Stretch(tr);
        var tx = tr.gameObject.AddComponent<Text>();
        tx.font = font; tx.text = label; tx.fontSize = 56; tx.fontStyle = FontStyle.Bold;
        tx.alignment = TextAnchor.MiddleCenter; tx.color = new Color(0.1f, 0.1f, 0.15f);
        return b;
    }
}

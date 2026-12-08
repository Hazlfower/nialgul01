using System;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using Object = UnityEngine.Object;

// 상단 메뉴 [실습]에서 교안의 준비 과정과 7가지 클릭 방식 전환을 자동으로 해 주는 에디터 도구
public static class ClickPracticeSetup
{
    private const string Menu = "실습/";
    private const string ManagerName = "ClickManager";
    private const string CanvasName = "ClickButtonsCanvas";
    private const string SquareSpriteGuid = "311925a002f4447b3a28927169b83ea6"; // 2D 템플릿 기본 Square 스프라이트
    private static readonly string[] TargetNames = { "Book", "Key", "NPC" };

    private enum Method { MouseDown, OverlapPoint, Ray, PointerClick, UIButton, Rectangle, EventTrigger }

    // ───────────────────────── 1. 실습 오브젝트 만들기 ─────────────────────────

    [MenuItem(Menu + "1. Book · Key · NPC 만들기", priority = 0)]
    private static void CreateTargets()
    {
        Sprite sprite = FindSquareSprite();

        // 기존 일러스트와 겹치지 않도록 Y = -3 줄에 배치 (교안은 Y = 0)
        CreateTarget<ItemUnlock>("Book", new Vector3(-2f, -3f, 0f), new Color(0.95f, 0.75f, 0.3f), sprite, r => r.Unlock, true);
        CreateTarget<ItemPickup>("Key", new Vector3(0f, -3f, 0f), new Color(0.4f, 0.8f, 1f), sprite, r => r.Collect, true);
        CreateTarget<NpcDialogue>("NPC", new Vector3(2f, -3f, 0f), new Color(0.5f, 0.9f, 0.5f), sprite, r => r.Talk, false);

        MarkDirty();
        Debug.Log("[실습] Book · Key · NPC 준비 완료. 이제 [실습 → 2. 클릭 방식]에서 하나를 고르세요.");
    }

    private static GameObject CreateTarget<TRole>(string name, Vector3 position, Color color, Sprite sprite,
        Func<TRole, UnityAction> roleAction, bool oneTimeOnly) where TRole : Component
    {
        if (GameObject.Find(name) != null)
        {
            Debug.LogWarning($"[실습] '{name}' 오브젝트가 이미 있어서 건너뜁니다.");
            return null;
        }

        var go = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);
        go.transform.position = position;

        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = 10; // 배경 일러스트보다 앞에 보이게

        var box = go.AddComponent<BoxCollider2D>();
        box.size = sprite != null ? (Vector2)sprite.bounds.size : Vector2.one;
        box.isTrigger = false;

        var clickable = go.AddComponent<ClickableObject>();
        var role = go.AddComponent<TRole>();

        UnityEventTools.AddPersistentListener(clickable.OnInteract, roleAction(role));

        var so = new SerializedObject(clickable);
        so.FindProperty("oneTimeOnly").boolValue = oneTimeOnly;
        so.ApplyModifiedPropertiesWithoutUndo();
        return go;
    }

    private static Sprite FindSquareSprite()
    {
        var square = GameObject.Find("Square");
        if (square != null && square.TryGetComponent<SpriteRenderer>(out var sr) && sr.sprite != null)
            return sr.sprite;

        string path = AssetDatabase.GUIDToAssetPath(SquareSpriteGuid);
        if (!string.IsNullOrEmpty(path))
        {
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
                if (asset is Sprite s)
                    return s;
        }

        Debug.LogWarning("[실습] 기본 Square 스프라이트를 찾지 못했습니다. 각 오브젝트의 Sprite를 직접 지정하세요.");
        return null;
    }

    // ───────────────────────── 4. 포인트앤클릭 예시 ─────────────────────────

    [MenuItem(Menu + "4. 포인트앤클릭 예시 만들기", priority = 60)]
    private static void CreatePointAndClick()
    {
        var cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("[실습] MainCamera 태그가 붙은 카메라가 없습니다.");
            return;
        }

        Sprite sprite = FindSquareSprite();

        // 1) Book · Key · NPC (없으면 생성)
        if (GameObject.Find("Book") == null || GameObject.Find("Key") == null || GameObject.Find("NPC") == null)
            CreateTargets();

        var targets = GetTargets();
        if (targets == null) return;

        // ①~⑦ 클릭 감지는 모두 제거 (ClickManager가 처리하므로 중복 실행 방지)
        ClearAll(targets);

        SetDisplayName(targets[0], "책");
        SetDisplayName(targets[1], "열쇠");
        SetDisplayName(targets[2], "마을 주민");

        if (targets[2].TryGetComponent<NpcDialogue>(out var npc))
        {
            var so = new SerializedObject(npc);
            if (string.IsNullOrEmpty(so.FindProperty("requiredItemId").stringValue))
            {
                so.FindProperty("requiredItemId").stringValue = "key_001";
                so.FindProperty("dialogueWithItem").stringValue = "오, 열쇠를 찾았구나! 오른쪽 문을 열어 봐.";
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        // 2) 잠긴 문
        var door = CreateTarget<LockedDoor>("Door", new Vector3(4f, -2.5f, 0f), new Color(0.55f, 0.35f, 0.2f), sprite, r => r.Open, false);
        if (door != null)
        {
            door.transform.localScale = new Vector3(1f, 2f, 1f);
            SetDisplayName(door.GetComponent<ClickableObject>(), "잠긴 문");
        }

        // 3) 인벤토리
        var systems = GameObject.Find("GameSystems");
        if (systems == null)
        {
            systems = new GameObject("GameSystems", typeof(Inventory));
            Undo.RegisterCreatedObjectUndo(systems, "Create GameSystems");
        }
        else if (!systems.TryGetComponent<Inventory>(out _))
        {
            Undo.AddComponent<Inventory>(systems);
        }

        // 4) 클릭하면 바로 상호작용하는 ClickManager
        var manager = CreateManager();
        var interactor = Undo.AddComponent<ClickInteractor>(manager);
        var mso = new SerializedObject(interactor);
        mso.FindProperty("targetCamera").objectReferenceValue = cam;
        mso.ApplyModifiedPropertiesWithoutUndo();

        MarkDirty();

        // 5) 예전 버전의 Player / MessageUI 정리 (씬 저장 포함)
        RemoveOldPointClickParts();

        Debug.Log("[실습] 포인트앤클릭 준비 완료! 씬도 저장했습니다. Play 후 물건을 클릭하면 바로 이벤트가 실행됩니다.");
    }

    // 이전에 만든 Player(걸어가기)와 MessageUI(OnGUI 메시지)를 씬과 프로젝트에서 제거
    private static void RemoveOldPointClickParts()
    {
        var player = GameObject.Find("Player");
        if (player != null)
            Undo.DestroyObjectImmediate(player);

        var systems = GameObject.Find("GameSystems");
        if (systems != null)
        {
            foreach (var behaviour in systems.GetComponents<MonoBehaviour>())
            {
                if (behaviour != null && behaviour.GetType().Name == "MessageUI")
                    Undo.DestroyObjectImmediate(behaviour);
            }
        }

        // 스크립트 파일 삭제는 씬을 저장한 뒤에 해야 Missing Script가 남지 않음
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());

        foreach (var path in new[] { "Assets/skript/PointClick/MessageUI.cs", "Assets/skript/PointClick/PointClickPlayer.cs" })
        {
            if (AssetDatabase.LoadAssetAtPath<MonoScript>(path) != null)
                AssetDatabase.DeleteAsset(path);
        }
    }

    // ───────────────────────── 5. 대화 패널 연결 ─────────────────────────

    [MenuItem(Menu + "5. 대화 패널 연결 (Canvas의 Panel · Text)", priority = 61)]
    private static void ConnectDialoguePanel()
    {
        var canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[실습] 씬에 Canvas가 없습니다. UI → Panel, UI → Text - TextMeshPro를 먼저 만드세요.");
            return;
        }

        Transform panel = canvas.transform.Find("Panel");
        TMP_Text text = canvas.GetComponentInChildren<TMP_Text>(true);

        if (panel == null && text == null)
        {
            Debug.LogError("[실습] Canvas 아래에 'Panel'이나 TextMeshPro 텍스트가 없습니다.");
            return;
        }

        if (!canvas.TryGetComponent<DialoguePanel>(out var dialogue))
            dialogue = Undo.AddComponent<DialoguePanel>(canvas.gameObject);

        var so = new SerializedObject(dialogue);
        so.FindProperty("panel").objectReferenceValue = panel != null ? panel.gameObject : null;
        so.FindProperty("text").objectReferenceValue = text;
        so.ApplyModifiedProperties();

        MarkDirty();
        Debug.Log($"[실습] 대화 패널 연결 완료: Panel={(panel != null ? panel.name : "없음")}, Text={(text != null ? text.name : "없음")}. Ctrl+S로 저장하세요.");
    }

    private static void SetDisplayName(ClickableObject clickable, string displayName)
    {
        if (clickable == null) return;
        var so = new SerializedObject(clickable);
        so.FindProperty("displayName").stringValue = displayName;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ───────────────────────── 2. 클릭 방식 전환 ─────────────────────────

    [MenuItem(Menu + "2. 클릭 방식/① OnMouseDown", priority = 20)]
    private static void UseMouseDown() => Apply(Method.MouseDown);

    [MenuItem(Menu + "2. 클릭 방식/② Physics2D.OverlapPoint", priority = 21)]
    private static void UseOverlapPoint() => Apply(Method.OverlapPoint);

    [MenuItem(Menu + "2. 클릭 방식/③ Physics2D.GetRayIntersection", priority = 22)]
    private static void UseRay() => Apply(Method.Ray);

    [MenuItem(Menu + "2. 클릭 방식/④ IPointerClickHandler", priority = 23)]
    private static void UsePointerClick() => Apply(Method.PointerClick);

    [MenuItem(Menu + "2. 클릭 방식/⑤ 투명 UI Button", priority = 24)]
    private static void UseUIButton() => Apply(Method.UIButton);

    [MenuItem(Menu + "2. 클릭 방식/⑥ 직접 영역 판정", priority = 25)]
    private static void UseRectangle() => Apply(Method.Rectangle);

    [MenuItem(Menu + "2. 클릭 방식/⑦ Event Trigger → Pointer Click", priority = 26)]
    private static void UseEventTrigger() => Apply(Method.EventTrigger);

    [MenuItem(Menu + "3. 클릭 감지 모두 제거", priority = 40)]
    private static void RemoveAll()
    {
        var targets = GetTargets();
        if (targets == null) return;
        ClearAll(targets);
        MarkDirty();
        Debug.Log("[실습] 모든 클릭 감지 컴포넌트를 제거했습니다.");
    }

    private static void Apply(Method method)
    {
        var targets = GetTargets();
        if (targets == null) return;

        var cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("[실습] MainCamera 태그가 붙은 카메라가 없습니다.");
            return;
        }

        // 클릭 감지 방식은 한 번에 하나만: 이전 방식 정리
        ClearAll(targets);

        switch (method)
        {
            case Method.MouseDown:
                foreach (var t in targets) Undo.AddComponent<MouseDownClick>(t.gameObject);
                break;

            case Method.OverlapPoint:
                SetupManager(Undo.AddComponent<OverlapPointClick>(CreateManager()), cam);
                break;

            case Method.Ray:
                SetupManager(Undo.AddComponent<RayClick>(CreateManager()), cam);
                break;

            case Method.PointerClick:
                foreach (var t in targets) Undo.AddComponent<PointerClick>(t.gameObject);
                EnsureRaycaster(cam);
                EnsureEventSystem();
                break;

            case Method.UIButton:
                CreateButtons(targets, cam);
                EnsureEventSystem();
                break;

            case Method.Rectangle:
                foreach (var t in targets)
                {
                    var rect = Undo.AddComponent<RectangleClick>(t.gameObject);
                    var so = new SerializedObject(rect);
                    so.FindProperty("targetCamera").objectReferenceValue = cam;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                break;

            case Method.EventTrigger:
                foreach (var t in targets) AddEventTrigger(t.gameObject);
                EnsureRaycaster(cam);
                EnsureEventSystem();
                break;
        }

        MarkDirty();
        Debug.Log($"[실습] 클릭 방식 적용: {method}. Play 후 Game 뷰에서 Book · Key · NPC를 클릭하세요.");
    }

    private static ClickableObject[] GetTargets()
    {
        var result = new ClickableObject[TargetNames.Length];
        for (int i = 0; i < TargetNames.Length; i++)
        {
            var go = GameObject.Find(TargetNames[i]);
            if (go == null || !go.TryGetComponent(out result[i]))
            {
                Debug.LogError($"[실습] '{TargetNames[i]}'(ClickableObject 포함)이 없습니다. 먼저 [실습 → 1. Book · Key · NPC 만들기]를 실행하세요. " +
                               "Key를 숨긴 상태라면 다시 활성화하세요.");
                return null;
            }
        }
        return result;
    }

    // ───────────────────────── 정리 ─────────────────────────

    private static void ClearAll(ClickableObject[] targets)
    {
        foreach (var t in targets)
        {
            RemoveButtonListeners(t);
            DestroyComponent<MouseDownClick>(t.gameObject);
            DestroyComponent<PointerClick>(t.gameObject);
            DestroyComponent<RectangleClick>(t.gameObject);
            DestroyComponent<EventTriggerClick>(t.gameObject);
            DestroyComponent<EventTrigger>(t.gameObject);
        }

        DestroyByName(ManagerName);
        DestroyByName(CanvasName);

        var cam = Camera.main;
        if (cam != null) DestroyComponent<Physics2DRaycaster>(cam.gameObject);
    }

    // ⑤에서 추가한 "KeyButton.SetActive(false)" 같은 연결 제거
    private static void RemoveButtonListeners(ClickableObject clickable)
    {
        var ev = clickable.OnInteract;
        Undo.RecordObject(clickable, "Remove button listeners");
        for (int i = ev.GetPersistentEventCount() - 1; i >= 0; i--)
        {
            var target = ev.GetPersistentTarget(i);
            if (target == null || (target is GameObject go && go.name.EndsWith("Button")))
                UnityEventTools.RemovePersistentListener(ev, i);
        }
    }

    private static void DestroyComponent<T>(GameObject go) where T : Component
    {
        foreach (var c in go.GetComponents<T>())
            Undo.DestroyObjectImmediate(c);
    }

    private static void DestroyByName(string name)
    {
        var go = GameObject.Find(name);
        if (go != null) Undo.DestroyObjectImmediate(go);
    }

    // ───────────────────────── 방식별 준비 ─────────────────────────

    private static GameObject CreateManager()
    {
        var go = new GameObject(ManagerName);
        Undo.RegisterCreatedObjectUndo(go, "Create ClickManager");
        return go;
    }

    private static void SetupManager(Component manager, Camera cam)
    {
        var so = new SerializedObject(manager);
        so.FindProperty("targetCamera").objectReferenceValue = cam;
        so.FindProperty("clickableLayers").intValue = LayerMask.GetMask("Default");
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void EnsureRaycaster(Camera cam)
    {
        if (!cam.TryGetComponent<Physics2DRaycaster>(out var raycaster))
            raycaster = Undo.AddComponent<Physics2DRaycaster>(cam.gameObject);

        raycaster.eventMask = LayerMask.GetMask("Default");
        EditorUtility.SetDirty(raycaster);
    }

    private static void EnsureEventSystem()
    {
        var es = Object.FindAnyObjectByType<EventSystem>();
        if (es == null)
        {
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Undo.RegisterCreatedObjectUndo(go, "Create EventSystem");
            return;
        }

        if (es.GetComponent<BaseInputModule>() == null)
            Undo.AddComponent<StandaloneInputModule>(es.gameObject);
    }

    private static void CreateButtons(ClickableObject[] targets, Camera cam)
    {
        var canvasGo = new GameObject(CanvasName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(canvasGo, "Create Canvas");

        // 오브젝트 위에 정확히 겹치도록 월드 공간 캔버스 사용
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = cam;

        var canvasRect = (RectTransform)canvasGo.transform;
        canvasRect.position = Vector3.zero;
        canvasRect.sizeDelta = new Vector2(20f, 12f);
        canvasRect.localScale = Vector3.one;

        foreach (var t in targets)
        {
            var buttonGo = new GameObject(t.name + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonGo.transform.SetParent(canvasGo.transform, false);

            var rect = (RectTransform)buttonGo.transform;
            rect.position = t.transform.position;
            rect.sizeDelta = t.TryGetComponent<BoxCollider2D>(out var box)
                ? Vector2.Scale(box.size, t.transform.lossyScale)
                : Vector2.one;

            // Image는 끄지 말고 Alpha만 0
            buttonGo.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);

            var button = buttonGo.GetComponent<Button>();
            UnityEventTools.AddPersistentListener(button.onClick, t.Interact);

            // Key를 획득하면 KeyButton도 함께 숨김
            if (t.TryGetComponent<ItemPickup>(out _))
            {
                Undo.RecordObject(t, "Hide KeyButton on pickup");
                UnityEventTools.AddBoolPersistentListener(t.OnInteract, buttonGo.SetActive, false);
            }
        }
    }

    private static void AddEventTrigger(GameObject go)
    {
        var handler = Undo.AddComponent<EventTriggerClick>(go);
        var trigger = Undo.AddComponent<EventTrigger>(go);

        var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
        UnityEventTools.AddPersistentListener<BaseEventData>(entry.callback, handler.HandlePointerClick);
        trigger.triggers.Add(entry);

        EditorUtility.SetDirty(trigger);
    }

    private static void MarkDirty()
    {
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }
}

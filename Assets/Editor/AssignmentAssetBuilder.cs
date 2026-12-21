using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class AssignmentAssetBuilder
{
    const string Root = "Assets/Resources/Lumen/Assignment";
    const string Art = "Assets/Resources/Lumen";
    static readonly string[] FrameNames = { "Idle_0", "Idle_1", "Run_0", "Run_1", "Run_2", "Run_3" };

    [MenuItem("Tools/DreamJumb/Generate Assignment Assets")]
    public static void Generate()
    {
        Directory.CreateDirectory(Root);
        AssetDatabase.Refresh();
        foreach (var hero in HeroCatalog.All)
            if (!AssetDatabase.LoadAssetAtPath<AnimatorController>($"{Root}/{hero.Id}.controller"))
                BuildHeroAnimation(hero.Id);
        if (!AssetDatabase.LoadAssetAtPath<GameObject>($"{Root}/StageSpawner.prefab"))
            BuildPrefabs();
        if (!AssetDatabase.LoadAssetAtPath<AssignmentRules>($"{Root}/Rules.asset"))
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<AssignmentRules>(), $"{Root}/Rules.asset");
        AssetDatabase.SaveAssets();
        Debug.Log("Assignment assets ready.");
    }

    static void BuildHeroAnimation(string hero)
    {
        string sheetPath = $"{Root}/{hero}_Locomotion.png";
        var frames = FrameNames.Select(name => ReadTexture($"{Art}/Characters/{hero}/{name}.png")).ToArray();
        int width = frames[0].width;
        int height = frames[0].height;
        var sheet = new Texture2D(width * frames.Length, height, TextureFormat.RGBA32, false);
        for (int i = 0; i < frames.Length; i++)
        {
            sheet.SetPixels(i * width, 0, width, height, frames[i].GetPixels());
            Object.DestroyImmediate(frames[i]);
        }
        sheet.Apply();
        File.WriteAllBytes(sheetPath, sheet.EncodeToPNG());
        Object.DestroyImmediate(sheet);
        AssetDatabase.ImportAsset(sheetPath, ImportAssetOptions.ForceSynchronousImport);

        var importer = (TextureImporter)AssetImporter.GetAtPath(sheetPath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = 32;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var sprites = factory.GetSpriteEditorDataProviderFromObject(importer);
        sprites.InitSpriteEditorDataProvider();
        var rects = FrameNames.Select((name, i) => new SpriteRect
        {
            name = name,
            rect = new Rect(i * width, 0, width, height),
            pivot = new Vector2(.5f, .16f),
            alignment = SpriteAlignment.Custom,
            spriteID = GUID.Generate()
        }).ToArray();
        sprites.SetSpriteRects(rects);
        sprites.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(
            rects.Select(rect => new SpriteNameFileIdPair(rect.name, rect.spriteID)));
        sprites.Apply();
        importer.SaveAndReimport();

        var frameSprites = AssetDatabase.LoadAllAssetsAtPath(sheetPath).OfType<Sprite>().ToDictionary(sprite => sprite.name);
        var idle = MakeSpriteClip($"{hero}_Idle", FrameNames.Take(2).Select(name => frameSprites[name]).ToArray(), 2);
        var run = MakeSpriteClip($"{hero}_Run", FrameNames.Skip(2).Select(name => frameSprites[name]).ToArray(), 12);

        var controller = AnimatorController.CreateAnimatorControllerAtPath($"{Root}/{hero}.controller");
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        var machine = controller.layers[0].stateMachine;
        var idleState = machine.AddState("Idle", new Vector3(265, 50));
        var runState = machine.AddState("Run", new Vector3(500, 50));
        idleState.motion = idle;
        runState.motion = run;
        machine.defaultState = idleState;
        AddSpeedTransition(idleState, runState, AnimatorConditionMode.Greater);
        AddSpeedTransition(runState, idleState, AnimatorConditionMode.Less);
    }

    static Texture2D ReadTexture(string path)
    {
        var texture = new Texture2D(2, 2);
        if (!texture.LoadImage(File.ReadAllBytes(path)))
            throw new IOException($"Cannot import frame at {path}");
        return texture;
    }

    static AnimationClip MakeSpriteClip(string name, Sprite[] sprites, float frameRate)
    {
        var clip = new AnimationClip { frameRate = frameRate };
        var keys = new ObjectReferenceKeyframe[sprites.Length + 1];
        for (int i = 0; i < keys.Length; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i / frameRate, value = sprites[i % sprites.Length] };
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        EnableLoop(clip);
        AssetDatabase.CreateAsset(clip, $"{Root}/{name}.anim");
        return clip;
    }

    static void EnableLoop(AnimationClip clip)
    {
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
    }

    static void AddSpeedTransition(AnimatorState from, AnimatorState to, AnimatorConditionMode mode)
    {
        var transition = from.AddTransition(to);
        transition.hasExitTime = false;
        transition.duration = 0;
        transition.AddCondition(mode, .35f, "Speed");
    }

    static void BuildPrefabs()
    {
        var crystal = new GameObject("Crystal");
        AddTrigger(crystal, new Vector2(.42f, .6f), "Gem");
        var visual = new GameObject("Visual");
        visual.transform.SetParent(crystal.transform, false);
        AddSprite(visual, "Collectibles/Crystal_0.png");

        var bob = new AnimationClip { frameRate = 60 };
        var bobBinding = EditorCurveBinding.FloatCurve("Visual", typeof(Transform), "m_LocalPosition.y");
        AnimationUtility.SetEditorCurve(bob, bobBinding, new AnimationCurve(
            new Keyframe(0, 0, 0, 0), new Keyframe(.7f, .14f, 0, 0), new Keyframe(1.4f, 0, 0, 0)));
        EnableLoop(bob);
        AssetDatabase.CreateAsset(bob, $"{Root}/Crystal_Bob.anim");
        var crystalController = AnimatorController.CreateAnimatorControllerAtPath($"{Root}/Crystal.controller");
        crystalController.AddMotion(bob);
        crystal.AddComponent<Animator>().runtimeAnimatorController = crystalController;
        var crystalPrefab = SavePrefab(crystal);

        var enemy = new GameObject("Enemy");
        AddSprite(enemy, "Enemies/Slime_0.png");
        var body = enemy.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        enemy.AddComponent<AssignmentEnemy>();
        AddTrigger(enemy, new Vector2(.75f, .5f), "Enemy");
        var enemyPrefab = SavePrefab(enemy);

        var fast = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab);
        fast.name = "EnemyFast";
        SetProperty(fast.GetComponent<AssignmentEnemy>(), "patrolSpeed", property => property.floatValue = 2.65f);
        var renderer = fast.GetComponent<SpriteRenderer>();
        renderer.color = new Color(1, .57f, .49f);
        PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
        var fastPrefab = SavePrefab(fast);

        var spawner = new GameObject("StageSpawner");
        var component = spawner.AddComponent<AssignmentSpawner>();
        SetProperty(component, "crystalPrefab", property => property.objectReferenceValue = crystalPrefab);
        SetProperty(component, "enemyPrefab", property => property.objectReferenceValue = enemyPrefab);
        SetProperty(component, "fastEnemyVariant", property => property.objectReferenceValue = fastPrefab);
        SavePrefab(spawner);
    }

    static void SetProperty(Object target, string name, System.Action<SerializedProperty> update)
    {
        var serialized = new SerializedObject(target);
        update(serialized.FindProperty(name));
        serialized.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.RecordPrefabInstancePropertyModifications(target);
    }

    static void AddTrigger(GameObject target, Vector2 size, string kind)
    {
        var box = target.AddComponent<BoxCollider2D>();
        box.size = size;
        box.isTrigger = true;
        target.AddComponent<LumenMarker>().kind = kind;
    }

    static void AddSprite(GameObject target, string image)
    {
        var renderer = target.AddComponent<SpriteRenderer>();
        renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{Art}/{image}");
        renderer.sortingOrder = 5;
    }

    static GameObject SavePrefab(GameObject instance)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(instance, $"{Root}/{instance.name}.prefab");
        Object.DestroyImmediate(instance);
        return prefab;
    }
}

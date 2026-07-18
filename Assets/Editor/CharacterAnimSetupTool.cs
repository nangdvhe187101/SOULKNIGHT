using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;

[InitializeOnLoad]
public class CharacterAnimSetupTool : EditorWindow
{
    static CharacterAnimSetupTool()
    {
        EditorApplication.delayCall += AutoRunOnce;
    }

    private static void AutoRunOnce()
    {
        if (SessionState.GetBool("CharAnimSetupDone", false)) return;
        SessionState.SetBool("CharAnimSetupDone", true);

        SetupCharacterStatic("Tarkus", "Assets/Sprites/Enemy3/Pack sprite/tarkus", 
            "Tarkusidle", "Tarkusrun", "Tarkusfullattack", "Tarkusblock", "Tarkusdeath");
            
        SetupCharacterStatic("Gargoyle", "Assets/Sprites/Enemy3/Pack sprite/gargoyle", 
            "gargoylefly", "gargoylefly", "gargoylesliceattak1", "gargoyleidleground", "gargoyledeath");
            
        Debug.Log("Đã tự động tạo Animation cho Tarkus và Gargoyle thành công!");
    }

    [MenuItem("SoulKnight/Tạo Animation Tarkus & Gargoyle", false, 10)]
    public static void ShowWindow()
    {
        GetWindow<CharacterAnimSetupTool>("Character Anim Setup");
    }

    private void OnGUI()
    {
        GUILayout.Label("Tạo Hoạt Ảnh Nhân Vật", EditorStyles.boldLabel);
        if (GUILayout.Button("Chạy Tạo Animation", GUILayout.Height(40)))
        {
            AutoRunOnce();
            EditorUtility.DisplayDialog("Thành công", "Đã tạo Animation cho Tarkus và Gargoyle thành công!", "OK");
        }
    }

    private static void SetupCharacterStatic(string charName, string folderPath, string idleName, string walkName, string attackName, string hurtName, string dieName)
    {
        string outDir = "Assets/Animations/" + charName;
        if (!AssetDatabase.IsValidFolder("Assets/Animations")) AssetDatabase.CreateFolder("Assets", "Animations");
        if (!AssetDatabase.IsValidFolder(outDir)) AssetDatabase.CreateFolder("Assets/Animations", charName);

        // Tạo clip
        AnimationClip idleClip = CreateClip(folderPath, idleName, outDir, charName + "_Idle", true);
        AnimationClip walkClip = CreateClip(folderPath, walkName, outDir, charName + "_Walk", true);
        AnimationClip attackClip = CreateClip(folderPath, attackName, outDir, charName + "_Attack", false);
        AnimationClip hurtClip = CreateClip(folderPath, hurtName, outDir, charName + "_Hurt", false);
        AnimationClip dieClip = CreateClip(folderPath, dieName, outDir, charName + "_Die", false);

        // Tạo Animator Controller
        string controllerPath = outDir + "/" + charName + ".controller";
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

        // Add parameters
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Die", AnimatorControllerParameterType.Trigger);

        var rootStateMachine = controller.layers[0].stateMachine;

        // Create States
        var idleState = rootStateMachine.AddState("Idle");
        idleState.motion = idleClip;
        var walkState = rootStateMachine.AddState("Walk");
        walkState.motion = walkClip;
        var attackState = rootStateMachine.AddState("Attack");
        attackState.motion = attackClip;
        var hurtState = rootStateMachine.AddState("Hurt");
        hurtState.motion = hurtClip;
        var dieState = rootStateMachine.AddState("Die");
        dieState.motion = dieClip;

        rootStateMachine.defaultState = idleState;

        // Idle <-> Walk transitions
        var toWalk = idleState.AddTransition(walkState);
        toWalk.AddCondition(AnimatorConditionMode.Greater, 0.01f, "Speed");
        toWalk.hasExitTime = false;
        toWalk.duration = 0;

        var toIdle = walkState.AddTransition(idleState);
        toIdle.AddCondition(AnimatorConditionMode.Less, 0.01f, "Speed");
        toIdle.hasExitTime = false;
        toIdle.duration = 0;

        // AnyState -> Attack, Hurt, Die
        var toAttack = rootStateMachine.AddAnyStateTransition(attackState);
        toAttack.AddCondition(AnimatorConditionMode.If, 0, "attack");
        toAttack.hasExitTime = false;
        toAttack.duration = 0;

        var attackToIdle = attackState.AddTransition(idleState);
        attackToIdle.hasExitTime = true;
        attackToIdle.exitTime = 1f;
        attackToIdle.duration = 0;

        var toHurt = rootStateMachine.AddAnyStateTransition(hurtState);
        toHurt.AddCondition(AnimatorConditionMode.If, 0, "Hurt");
        toHurt.hasExitTime = false;
        toHurt.duration = 0;

        var hurtToIdle = hurtState.AddTransition(idleState);
        hurtToIdle.hasExitTime = true;
        hurtToIdle.exitTime = 1f;
        hurtToIdle.duration = 0;

        var toDie = rootStateMachine.AddAnyStateTransition(dieState);
        toDie.AddCondition(AnimatorConditionMode.If, 0, "Die");
        toDie.hasExitTime = false;
        toDie.duration = 0;

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
    }

    private static AnimationClip CreateClip(string folderPath, string spriteName, string outDir, string clipName, bool loop)
    {
        string spritePath = folderPath + "/" + spriteName + ".png";
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(spritePath);
        if (assets == null || assets.Length == 0)
        {
            Debug.LogWarning("Không tìm thấy sprite: " + spritePath);
            return null;
        }

        AnimationClip clip = new AnimationClip();
        clip.frameRate = 12f;
        if (loop)
        {
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
        }

        EditorCurveBinding spriteBinding = new EditorCurveBinding();
        spriteBinding.type = typeof(SpriteRenderer);
        spriteBinding.path = "";
        spriteBinding.propertyName = "m_Sprite";

        // Count actual sprites
        int spriteCount = 0;
        foreach (Object o in assets) if (o is Sprite) spriteCount++;

        ObjectReferenceKeyframe[] keyFrames = new ObjectReferenceKeyframe[spriteCount];
        int idx = 0;
        foreach (Object o in assets)
        {
            if (o is Sprite)
            {
                keyFrames[idx] = new ObjectReferenceKeyframe();
                keyFrames[idx].time = idx / clip.frameRate;
                keyFrames[idx].value = (Sprite)o;
                idx++;
            }
        }

        if (spriteCount > 0)
        {
            AnimationUtility.SetObjectReferenceCurve(clip, spriteBinding, keyFrames);
            string clipPath = outDir + "/" + clipName + ".anim";
            AssetDatabase.CreateAsset(clip, clipPath);
            return clip;
        }
        return null;
    }
}

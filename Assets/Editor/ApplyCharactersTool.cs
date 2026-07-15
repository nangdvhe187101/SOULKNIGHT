using UnityEngine;
using UnityEditor;

public class ApplyCharactersTool : EditorWindow
{
    [InitializeOnLoadMethod]
    static void AutoApply()
    {
        EditorApplication.delayCall += () => {
            if (SessionState.GetBool("CharApplyDone", false)) return;
            SessionState.SetBool("CharApplyDone", true);
            Apply();
        };
    }

    [MenuItem("SoulKnight/Áp dụng Tarkus và Gargoyle vào Game", false, 11)]
    public static void Apply()
    {
        // Apply Player
        GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Player.prefab");
        if (playerPrefab == null) 
        {
            // If no player prefab, let's look for one or create one
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Player")) AssetDatabase.CreateFolder("Assets/Prefabs", "Player");
            
            playerPrefab = new GameObject("TarkusPlayer");
            playerPrefab.AddComponent<SpriteRenderer>();
            playerPrefab.AddComponent<Animator>();
            playerPrefab.AddComponent<PlayerMove>();
            playerPrefab.AddComponent<BoxCollider2D>();
            var rb = playerPrefab.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            playerPrefab.tag = "Player";
            
            PrefabUtility.SaveAsPrefabAsset(playerPrefab, "Assets/Prefabs/Player/Player.prefab");
            DestroyImmediate(playerPrefab);
            playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Player.prefab");
        }

        if (playerPrefab != null)
        {
            string playerPrefabPath = AssetDatabase.GetAssetPath(playerPrefab);
            using (var scope = new PrefabUtility.EditPrefabContentsScope(playerPrefabPath))
            {
                var prefabRoot = scope.prefabContentsRoot;
                Animator anim = prefabRoot.GetComponentInChildren<Animator>();
                if (anim == null) anim = prefabRoot.AddComponent<Animator>();
                RuntimeAnimatorController tarkusAnim = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Tarkus/Tarkus.controller");
                if (tarkusAnim != null) anim.runtimeAnimatorController = tarkusAnim;

                SpriteRenderer sr = prefabRoot.GetComponentInChildren<SpriteRenderer>();
                if (sr == null) sr = prefabRoot.AddComponent<SpriteRenderer>();
                Sprite defaultSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Enemy3/Pack sprite/tarkus/Tarkusidle.png");
                if (defaultSprite != null) sr.sprite = defaultSprite;

                // Adjust Collider
                BoxCollider2D box = prefabRoot.GetComponentInChildren<BoxCollider2D>();
                if (box == null) box = prefabRoot.AddComponent<BoxCollider2D>();
                box.size = new Vector2(0.5f, 0.7f); // Approximate size
            }
        }

        // Create Gargoyle Prefab
        string gargoylePrefabPath = "Assets/Prefabs/Enemies/Gargoyle.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(gargoylePrefabPath) == null)
        {
            // Duplicate Bat or Boss to create Gargoyle
            string baseEnemyPath = "Assets/Prefabs/Enemies/Bat.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(baseEnemyPath) != null)
            {
                AssetDatabase.CopyAsset(baseEnemyPath, gargoylePrefabPath);
            }
        }

        GameObject gargoylePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(gargoylePrefabPath);
        if (gargoylePrefab != null)
        {
            using (var scope = new PrefabUtility.EditPrefabContentsScope(gargoylePrefabPath))
            {
                var prefabRoot = scope.prefabContentsRoot;
                
                // Scale down the Gargoyle
                prefabRoot.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
                
                Animator anim = prefabRoot.GetComponentInChildren<Animator>();
                if (anim != null)
                {
                    RuntimeAnimatorController gargoyleAnim = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Gargoyle/Gargoyle.controller");
                    if (gargoyleAnim != null) anim.runtimeAnimatorController = gargoyleAnim;
                }

                SpriteRenderer sr = prefabRoot.GetComponentInChildren<SpriteRenderer>();
                if (sr != null)
                {
                    Sprite defaultSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Enemy3/Pack sprite/gargoyle/gargoylefly.png");
                    if (defaultSprite != null) sr.sprite = defaultSprite;
                }
            }
        }
        
        Debug.Log("Đã áp dụng nhân vật Tarkus và Gargoyle thành công!");
    }
}

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menu: Fisher Game > Bouw wereld. Zet de eiland-FBX's in de scene, geeft ze colliders en voegt het spel toe.
public static class WereldBouwer
{
    static readonly string map = "Assets/FisherGame_Environment/Export/";

    static readonly string[] bestanden =
    {
        "Island_Home.fbx", "Island_FishMarket.fbx", "Island_BoatDealer.fbx", "Island_RodShop.fbx",
        "Island_Cave.fbx", "Seabed.fbx", "Sea_Details.fbx", "EasterEggs.fbx", "FishingZones.fbx"
    };

    // delen zonder collider (planten, vogels, lampen, bundels)
    static readonly string[] zonderCollider =
    {
        "Palm", "Tree", "Pine", "Bush", "Gull", "Kelp", "Lamp", "Flag", "School", "Beam", "FresnelLens", "FishingZone", "Sea_Placeholder"
    };

    const string sceneMap = "Assets/Scenes/";
    const string sceneNaam = "FisherGame.unity";

    // Bij het openen van het project wordt de scene automatisch gemaakt als hij er nog niet is.
    [InitializeOnLoadMethod]
    static void AutoScene()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (System.IO.File.Exists(sceneMap + sceneNaam)) return;
            if (AssetDatabase.LoadAssetAtPath<GameObject>(map + "Island_Home.fbx") == null) return;

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            Bouw();
            if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), sceneMap + sceneNaam);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(sceneMap + sceneNaam, true) };
            Debug.Log("FisherGame.unity gemaakt. Druk op Play.");
        };
    }

    [MenuItem("Fisher Game/Bouw wereld")]
    public static void Bouw()
    {
        if (GameObject.Find("Spel") != null)
        {
            Debug.LogWarning("De wereld is al gebouwd in deze scene.");
            return;
        }

        foreach (string naam in bestanden)
        {
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(map + naam);
            if (model == null)
            {
                Debug.LogWarning("Niet gevonden: " + map + naam);
                continue;
            }
            GameObject kopie = (GameObject)PrefabUtility.InstantiatePrefab(model);
            kopie.transform.position = Vector3.zero;
            kopie.transform.rotation = Quaternion.identity;
            ZetColliders(kopie);
        }

        GameObject bundel = GameObject.Find("Fish_Lighthouse_BeamRig");
        if (bundel != null && bundel.GetComponent<LighthouseRotator>() == null)
        {
            bundel.AddComponent<LighthouseRotator>();
        }

        GameObject spel = new GameObject("Spel");
        spel.AddComponent<SpelStarter>();
        Selection.activeGameObject = spel;
        Debug.Log("Wereld gebouwd. Druk op Play.");
    }

    static void ZetColliders(GameObject wortel)
    {
        foreach (MeshFilter mf in wortel.GetComponentsInChildren<MeshFilter>())
        {
            string n = mf.gameObject.name;
            bool overslaan = false;
            foreach (string deel in zonderCollider)
            {
                if (n.Contains(deel))
                {
                    overslaan = true;
                    break;
                }
            }
            if (overslaan) continue;
            if (mf.GetComponent<Collider>() != null) continue;
            mf.gameObject.AddComponent<MeshCollider>();
        }
    }
}

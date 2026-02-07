using UnityEngine;

public class Mig_29
{
    public static GameObject obj;
    public static GameObject cannopy;

    public static void spawnVehicle(string prefabName)
    {
        // Initialize Obj
        string bundlePath = JetMod.bundlePath;
        AssetBundle bundle = JetMod.bundle;

        GameObject prefab = bundle.LoadAsset<GameObject>(prefabName);
        if (prefab == null)
        {
            Debug.LogError($"Error: Prefab ✘ failed to load '{prefabName}' | from bundle '{bundlePath}'");
            return;
        }
        else
        {
            Debug.Log($"Prefab ✔️ loaded '{prefabName}' | from bundle '{bundlePath}'");
        }

        // Optional: Set parent, tag, layer, visuals, etc.

        obj = GameObject.Instantiate(prefab);

        // Add Seat Functionality
        GameObject seat = obj.findNested("Seat");
        seat.AddComponent<Seat>();
        seat.AddComponent<InjectionScripts.SeatInteractionTrigger>();
        

        // Add Cannopy Functionality
        cannopy = obj.findNested("Cannopy");
        GameObject targetObjectLeft = cannopy.findNested("cannopy interact left");
        GameObject targetObjectRight = cannopy.findNested("cannopy interact right");
        targetObjectLeft.AddComponent<InjectionScripts.interactCannopy>();
        targetObjectRight.AddComponent<InjectionScripts.interactCannopy>();


        // Spawn near Player
        Vector3 playerPos = Player.Get().transform.position + Player.Get().transform.forward * 10 + Player.Get().transform.up * 5;
        Quaternion playerRot = Player.Get().transform.rotation;
        obj.transform.rotation = playerRot;
        obj.transform.position = playerPos;

        // Check if and where spawned
        if (obj != null && obj.transform.position == playerPos)
        {
            Debug.Log($"Object ✔️ spawned at '{playerPos}'");
        }
        else
        {
            Debug.LogError($"Error: Object ✘ Failed to spawn at '{playerPos}'");
        }
    }
}
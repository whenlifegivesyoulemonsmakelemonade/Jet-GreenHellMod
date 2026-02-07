using UnityEngine;

public static class GameObjectChildFinder
{
    public static GameObject child;
    public static GameObject findNested(this GameObject obj,string childName) 
    {
        //Transform child = obj.transform.Find(childName);
        Transform[] allChildren = obj.GetComponentsInChildren<Transform>();
        foreach (Transform t in allChildren)
        {
            if (t.name == childName)
            {
                child = t.gameObject;
            }
        }
        if (child == null)
        {
            Debug.LogError($"Error: Nested finder ✘ didn't find '{childName}'");
            return null;
        }
        else
        {
            Debug.Log($"Nested finder ✔️ found '{childName}'");
            return child;
        }
    }
}

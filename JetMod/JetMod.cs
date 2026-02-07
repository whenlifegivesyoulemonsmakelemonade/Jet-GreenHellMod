using System.Collections;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class JetMod : Mod
{
    public static string bundleName = "vehicle";
    public static string bundlePath = bundleName + ".assets";
    public static AssetBundle bundle;

    public IEnumerator Start()
    {
        Debug.Log("JetMod: Initiating");
        AssetBundleCreateRequest request = AssetBundle.LoadFromMemoryAsync(GetEmbeddedFileBytes(bundlePath));
        yield return request;
        bundle = request.assetBundle;

        if (bundle == null)
        {
            Debug.LogError("Error: AssetBundle ✘ Failed to load '" + bundlePath + "'");
            yield break;
        }
        else
        {
            Debug.Log("AssetBundle ✔️ loaded '" + bundlePath + "'");
        }

        Debug.Log("JetMod: loaded");
    }


    public void OnModUnload()
    {
        GameObject obj = Mig_29.obj;
        Destroy(obj);
        Debug.Log("JetMod: objects removed");
        bundle.Unload(true);
        Debug.Log("JetMod: unloaded");
    }
}
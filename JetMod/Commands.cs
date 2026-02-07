using UnityEngine;

public class Commands
{
    [ConsoleCommand("spawn", "<modifier>")]
    public static void spawnObj(string[] args)
    {
        if (args.Length < 1)
        {
            Debug.LogError("Error: spawn ✘ too little Arguments");
        }

        var modifier = args[0];
        switch (modifier)
        {
            case "Mig-29":
                Mig_29.spawnVehicle(modifier);
                break;
            default:
                Debug.LogError($"Error: Object ✘ didn't find '{modifier}'");
                break;
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class InteractablesManager
{
    private static List<string> doorList = new List<string>();

    public static List<string> DoorList => doorList;

    private static List<int> upgradesList = new List<int>();

    public static List<int> UpgradesList => upgradesList;

    private static List<int> keysList = new List<int>();

    private static bool alreadyLoaded = false;

    public static int upgradeTokens = 0;

    public static int pendingHealthUpgrades = 0;

    public static int pendingAttackUpgrades = 0;

    public static void RegisterDoor(OpenDoorManager newDoor)
    {
        Debug.Log("Puerta registrada");
        doorList.Add(newDoor.GetDoorKey());
    }

    public static void RegisterUpgrade(PickUpMejora newUpgrade)
    {
        upgradesList.Add(newUpgrade.Id);
    }

    public static void RegisterKey(KeyPickUp newKey)
    {
        keysList.Add(newKey.GetKeyData().Id);
    }

    public static bool CheckIfDoorRegistered(OpenDoorManager doorCheck)
    {
        foreach (string door in doorList)
        {
            if (door == doorCheck.GetDoorKey())
            {
                return true;
            }
        }

        return false;
    }

    public static bool CheckIfKeyRegistered(KeyPickUp keyCheck)
    {
        foreach (int key in keysList)
        {
            if (key == keyCheck.GetKeyData().Id)
            {
                return true;
            }
        }

        return false;
    }

    public static bool CheckIfUpgradeRegistered(PickUpMejora upgradeCheck)
    {
        foreach (int upgrade in upgradesList)
        {
            if (upgrade == upgradeCheck.Id)
            {
                return true;
            }
        }

        return false;
    }

    public static void LoadRegisteredInteractables(List<string> registeredDoors, List<int> registeredUpgrades)
    {
        if (alreadyLoaded) return;
        alreadyLoaded = true;

        doorList = registeredDoors;
        upgradesList = registeredUpgrades;
    }

    public static void ClearAllRegisters()
    {
        doorList = GameSave.data.unlockedIds;
        //keysList = GameSave.data.keyIds;
        upgradesList = GameSave.data.upgradesIds;
        upgradeTokens = GameSave.data.availableUpgrades;
        pendingAttackUpgrades = GameSave.data.pendingAttackUpgrades;
        pendingHealthUpgrades = GameSave.data.pendingHealthUpgrades;
    }
}

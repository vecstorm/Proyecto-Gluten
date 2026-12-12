using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class InteractablesManager
{
    private static List<string> doorList = new List<string>();

    public static List<string> DoorList => doorList;

    private static List<PickUpMejora> upgradesList = new List<PickUpMejora>();

    private static List<int> keysList = new List<int>();

    private static bool alreadyLoadedDoors = false;

    public static void RegisterDoor(OpenDoorManager newDoor)
    {
        Debug.Log("Puerta registrada");
        doorList.Add(newDoor.GetDoorKey());
    }

    public static void RegisterUpgrade(PickUpMejora newUpgrade)
    {
        upgradesList.Add(newUpgrade);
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

    public static void LoadRegisteredDoors(List<string> registeredDoors)
    {
        if (alreadyLoadedDoors) return;
        alreadyLoadedDoors = true;

        doorList = registeredDoors;
    }

    public static void ClearAllRegisters()
    {
        doorList = GameSave.data.unlockedIds;
        keysList = GameSave.data.keyIds;
        upgradesList.Clear();
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

public class KeyDoorManager : MonoBehaviour
{
    private HashSet<int> keys = new HashSet<int>(); //Coleccion de llaves que tiene el personaje

    public HashSet<int> Keys => keys;

    public event Action OnKeyChanged;

    private void Start()
    {
        if (GameSave.data == null || !GameSave.data.hasSave)
        {
            GameSave.LoadFromDisk();
        }

        if (GameSave.data != null && GameSave.data.hasSave)
        {
            LoadKeysFromSave(GameSave.data);
        }
    }

    public void DumpKeysToSave(SaveData data)
    {
        if (data == null) return;
        data.keyIds = new List<int>(keys);
    }

    public void LoadKeysFromSave(SaveData data)
    {
        keys.Clear();
        if (data == null || data.keyIds == null) return;

        foreach (int id in data.keyIds)
        {
            keys.Add(id);
        }
    }

    public void SaveKey(KeyData key)
    {
        if (key == null) return;

        if (keys.Add(key.Id))
        {
            Debug.Log("llave obtenida" + key.Id);
            OnKeyChanged?.Invoke();
        }
        
    }

    public bool HasKey(KeyData key)
    {
        Debug.Log("no hay llave");
        if (key == null) return false;

        return keys.Contains(key.Id);
    }

    public void EraseKey(KeyData key)
    {
        if (key == null) return;

        if (keys.Remove(key.Id))
        {
            Debug.Log("Llave usada" + key.Id);
            OnKeyChanged?.Invoke();
        }
    }

    public void RestoreKeysFromSaveFile()
    {
        // Si tienes un método para leer el archivo de guardado en disco sin alterar
        // el estado en memoria de otras cosas, úsalo aquí; de lo contrario, recarga desde disco.
        GameSave.LoadFromDisk();

        if (GameSave.data != null && GameSave.data.hasSave)
        {
            LoadKeysFromSave(GameSave.data);
        }
        else
        {
            keys.Clear();
        }

        OnKeyChanged?.Invoke();
    }
}

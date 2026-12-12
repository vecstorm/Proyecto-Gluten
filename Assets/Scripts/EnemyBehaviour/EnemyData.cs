using UnityEngine;

[System.Serializable]
public class EnemyData
{
    [SerializeField] private string id = "";
    [SerializeField] private bool isDead;

    public EnemyData(string id, bool isDead)
    {
        this.id = id;
        this.isDead = isDead;
    }

    public string GetId()
    {
        return id;
    }

    public bool IsDead()
    {
        return isDead;
    }
}

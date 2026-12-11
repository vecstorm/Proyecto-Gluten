using UnityEngine;

public class EnemyData
{
    private string id = "";
    private bool isDead;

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

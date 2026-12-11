using UnityEngine;

public class XpDropEnemy : MonoBehaviour
{
    [SerializeField] private XpData xp;
	[SerializeField] private KeyData key;
	[SerializeField] private SkillData skill;

    EnemyAI enemyAI;

	private void Awake()
	{
        enemyAI = GetComponent<EnemyAI>();
	}

	private void OnEnable()
	{
        enemyAI.EnemyDied += DropXp;
	}

	private void OnDisable()
	{
        enemyAI.EnemyDied -= DropXp;
	}

	public void DropXp()
    {
        if (xp == null) return;

        GameObject xpObject = Instantiate(xp.xpPickUp, transform.position, Quaternion.identity);
		if (key)
		{
			GameObject keyObject = Instantiate(key.key, transform.position, Quaternion.identity);
		}

		if (skill)
		{
			GameObject skillObject = Instantiate(skill.prefab, transform.position, Quaternion.identity);
		}

        CollectableXp collectableXp = xpObject.GetComponent<CollectableXp>();

        if (collectableXp != null)
        {
            collectableXp.SetValueXp(xp.xp);
        }
    }
}

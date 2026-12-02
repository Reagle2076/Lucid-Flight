using UnityEngine;

public class AllEnemyController : MonoBehaviour
{
	public int hp;

	public int max_hp;

	public bool isAttacked;

	public float time_static;

	public bool isAggro;

	public Vector3 position_original;

	public GameObject Level1_enemies;

	public GameObject Level2_enemies;

	public GameObject Level1_InactiveEnemies;

	public GameObject Level2_InactiveEnemies;

	public bool hurt;

	public float hurtTimer;

	private void Start()
	{
		hp = 1;
		max_hp = 2;
		isAttacked = false;
		hurt = false;
	}

	private void Update()
	{
	}

	public void CancellStaticMode()
	{
		time_static -= Time.deltaTime;
		if (time_static <= 0f)
		{
			isAttacked = false;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (((Component)collision).gameObject.tag == "Bullet")
		{
			hp -= ((Component)collision).gameObject.GetComponent<bullet>().GetAtk();
			hurt = true;
			Debug.Log((object)"I encounter with a bullet");
		}
	}

	public void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.gameObject.tag == "Player")
		{
			collision.gameObject.GetComponent<PlayerControl>().BeingAttacked(1);
			Debug.Log((object)"I encounter with a player");
		}
	}

	public void CheckDeath()
	{
		if (hp <= 0)
		{
			if (((Object)(object)((Component)this).gameObject.transform.parent != (Object)null && ((Object)((Component)this).gameObject.transform.parent).name == "Level2_enemies") || ((Object)((Component)this).gameObject).name == "BirdBoss")
			{
				GameObject val = GameObject.Find("Level2_InactiveEnemies");
				((Component)this).gameObject.transform.parent = val.transform;
				((Component)this).gameObject.SetActive(false);
			}
			else
			{
				Object.Destroy((Object)(object)((Component)this).gameObject);
			}
		}
	}

	public void Reset()
	{
		((Component)this).transform.position = position_original;
		isAggro = false;
		hp = max_hp;
	}

	public void turnRed()
	{
		if (hurt)
		{
			((Component)this).gameObject.GetComponent<SpriteRenderer>().color = Color.red;
			if (hurtTimer > 0f)
			{
				hurtTimer -= Time.deltaTime;
			}
			else if (hurtTimer <= 0f)
			{
				((Component)this).gameObject.GetComponent<SpriteRenderer>().color = Color.white;
				hurtTimer = 0.2f;
				hurt = false;
			}
		}
	}
}

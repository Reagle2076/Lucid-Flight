using Unity.Mathematics;
using UnityEngine;

public class Ranged_Enemy : AllEnemyController
{
	public Animator animator;

	public float speed = 3f;

	public float stoppingDistance = 5f;

	public float retreatDistance = 5f;

	public float aggroDistance;

	private float timeBtwShots = 1f;

	public float startTimeBtwShots = 2f;

	public GameObject projectiles;

	public Transform player;

	private void Start()
	{
		max_hp = 1;
		hp = max_hp;
		position_original = ((Component)this).transform.position;
		player = GameObject.FindGameObjectWithTag("Player").transform;
		hurtTimer = 0.2f;
	}

	private void Update()
	{
		if ((Object)(object)player == (Object)null)
		{
			player = GameObject.FindGameObjectWithTag("Player").transform;
		}
		OnAggroRange();
		CheckDeath();
		turnRed();
		if (isAttacked)
		{
			CancellStaticMode();
			return;
		}
		Facing();
		if (isAggro)
		{
			if (Vector2.Distance(Vector2.op_Implicit(((Component)this).transform.position), Vector2.op_Implicit(player.position)) > stoppingDistance)
			{
				((Component)this).transform.position = Vector2.op_Implicit(Vector2.MoveTowards(Vector2.op_Implicit(((Component)this).transform.position), Vector2.op_Implicit(player.position), speed * Time.deltaTime));
			}
			else if (Vector2.Distance(Vector2.op_Implicit(((Component)this).transform.position), Vector2.op_Implicit(player.position)) < stoppingDistance && Vector2.Distance(Vector2.op_Implicit(((Component)this).transform.position), Vector2.op_Implicit(player.position)) > retreatDistance)
			{
				((Component)this).transform.position = ((Component)this).transform.position;
			}
			else if (Vector2.Distance(Vector2.op_Implicit(((Component)this).transform.position), Vector2.op_Implicit(player.position)) < retreatDistance)
			{
				((Component)this).transform.position = Vector2.op_Implicit(Vector2.MoveTowards(Vector2.op_Implicit(((Component)this).transform.position), Vector2.op_Implicit(player.position), (0f - speed) * Time.deltaTime));
			}
			if (timeBtwShots <= 0f)
			{
				animator.SetBool("isAttack", true);
				Debug.Log((object)"Is Shooting");
				GameObject val = Object.Instantiate<GameObject>(projectiles, ((Component)this).transform.position, quaternion.op_Implicit(quaternion.identity));
				timeBtwShots = startTimeBtwShots;
				Object.Destroy((Object)(object)val, 1f);
			}
			else
			{
				timeBtwShots -= Time.deltaTime;
			}
		}
	}

	private void OnAggroRange()
	{
		if ((Object)(object)player != (Object)null && Vector2.Distance(Vector2.op_Implicit(((Component)this).transform.position), Vector2.op_Implicit(player.position)) < aggroDistance)
		{
			isAggro = true;
		}
	}

	private void Facing()
	{
		if (((Component)this).transform.position.x - ((Component)player).transform.position.x > 0f)
		{
			((Component)this).transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		}
		else
		{
			((Component)this).transform.rotation = Quaternion.Euler(0f, 180f, 0f);
		}
	}

	public void StopAttack()
	{
		animator.SetBool("isAttack", false);
	}
}

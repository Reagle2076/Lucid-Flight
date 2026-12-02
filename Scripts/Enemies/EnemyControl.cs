using UnityEngine;

public class EnemyControl : AllEnemyController
{
	public float leftCap;

	public float rightCap;

	private Collider2D coll;

	private Rigidbody2D enemyRb;

	private GameObject player;

	public float aggroRange;

	private float aggroVerticleRange;

	private float aggroMovementSpeed;

	private float speed;

	private bool faceLeft = true;

	public Animator animator;

	public float prepareTime = 1.5f;

	private void Start()
	{
		max_hp = 2;
		hp = max_hp;
		position_original = ((Component)this).transform.position;
		player = GameObject.FindGameObjectWithTag("Player");
		enemyRb = ((Component)this).GetComponent<Rigidbody2D>();
		coll = ((Component)this).GetComponent<Collider2D>();
		aggroVerticleRange = 2f;
		aggroMovementSpeed = 1.5f;
		speed = 0.3f;
		hurtTimer = 0.2f;
	}

	private void Update()
	{
		if ((Object)(object)player == (Object)null)
		{
			player = GameObject.FindGameObjectWithTag("Player");
		}
		CheckDeath();
		OnAggroRange();
		if (!isAttacked)
		{
			if (isAggro)
			{
				if (prepareTime > 0f)
				{
					animator.SetBool("prepare", true);
					prepareTime -= Time.deltaTime;
					enemyRb.velocity = new Vector2(0f, 0f);
				}
				else if (((Component)this).transform.position.x - player.transform.position.x > 0f)
				{
					animator.SetBool("isAngry", true);
					enemyRb.velocity = new Vector2(0f - aggroMovementSpeed, 0f);
				}
				else
				{
					animator.SetBool("isAngry", true);
					enemyRb.velocity = new Vector2(aggroMovementSpeed, 0f);
				}
			}
			else
			{
				prepareTime = 1.5f;
				animator.SetBool("prepare", false);
				animator.SetBool("isAngry", false);
				if (faceLeft)
				{
					if (((Component)this).transform.position.x > leftCap)
					{
						if (((Component)this).transform.localScale.x != 1f)
						{
							((Component)this).transform.localScale = new Vector3(1f, 1f);
						}
						enemyRb.velocity = new Vector2(0f - speed, 0f);
					}
					else
					{
						faceLeft = false;
					}
				}
				else if (((Component)this).transform.position.x < rightCap)
				{
					if (((Component)this).transform.localScale.x != -1f)
					{
						((Component)this).transform.localScale = new Vector3(-1f, 1f);
					}
					enemyRb.velocity = new Vector2(speed, 0f);
				}
				else
				{
					faceLeft = true;
				}
			}
		}
		else
		{
			CancellStaticMode();
		}
		turnRed();
	}

	private void OnAggroRange()
	{
		if ((Object)(object)player != (Object)null)
		{
			if (Mathf.Abs(((Component)this).transform.position.x - player.transform.position.x) < aggroRange && Mathf.Abs(((Component)this).transform.position.y - player.transform.position.y) < aggroVerticleRange)
			{
				isAggro = true;
			}
			else
			{
				isAggro = false;
			}
		}
	}
}

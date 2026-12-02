using UnityEngine;

public class BirdBossControll : AllEnemyController
{
	private float stationaryTime;

	public float originalStationaryTime;

	public Animator animator;

	public float speed;

	private Transform playerTransform;

	private Vector2 target;

	private Vector2 playerOrigialPosition;

	private bool chargeMode;

	private bool towardsLeft;

	private bool towardsTop;

	private float additionalTransform;

	public int mode;

	public Transform catchPoint;

	public GameObject float_target;

	private void Start()
	{
		mode = 0;
		position_original = ((Component)this).transform.position;
		max_hp = 6;
		hp = max_hp;
		originalStationaryTime = 5f;
		speed = 7f;
		additionalTransform = 3f;
		stationaryTime = originalStationaryTime;
		playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
		target = new Vector2(playerTransform.position.x, playerTransform.position.y);
		hurtTimer = 0.2f;
	}

	private void Update()
	{
		CheckDeath();
		if (mode == 3)
		{
			CheckDeath();
			Charge();
			turnRed();
		}
		else if (mode == 2)
		{
			if (Vector3.Distance(position_original, ((Component)this).transform.position) <= 0.01f)
			{
				mode = 3;
				((Component)this).transform.GetChild(0).parent = null;
			}
			else
			{
				((Component)this).transform.position = Vector3.MoveTowards(((Component)this).transform.position, position_original, 3f * speed * Time.deltaTime);
			}
		}
		else if (mode == 1)
		{
			if (Vector3.Distance(catchPoint.position, ((Component)this).transform.position) <= 0.01f)
			{
				float_target.transform.parent = ((Component)this).transform;
				mode = 2;
			}
			else
			{
				((Component)this).transform.position = Vector3.MoveTowards(((Component)this).transform.position, catchPoint.position, 3f * speed * Time.deltaTime);
			}
		}
	}

	public void BossReset()
	{
		mode = 0;
		((Component)this).transform.position = position_original;
		hp = max_hp;
		originalStationaryTime = 5f;
		speed = 7f;
		additionalTransform = 2.5f;
		stationaryTime = originalStationaryTime;
		playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
		target = new Vector2(playerTransform.position.x, playerTransform.position.y);
	}

	private void CheckForCharge()
	{
		stationaryTime -= Time.deltaTime;
		if (stationaryTime <= 0f)
		{
			target = new Vector2(playerTransform.position.x, playerTransform.position.y);
			playerOrigialPosition = new Vector2(target.x, target.y);
			towardsLeft = !(((Component)this).transform.position.x - target.x < 0f);
			towardsTop = ((Component)this).transform.position.y - target.y < 0f;
			playerOrigialPosition += AdditionalPosition();
			chargeMode = true;
			stationaryTime = originalStationaryTime;
		}
	}

	private void Charge()
	{
		CheckForCharge();
		animator.SetBool("Dash", chargeMode);
		if (chargeMode)
		{
			if ((towardsLeft && ((Component)this).transform.position.x - target.x <= 0f - additionalTransform) || (!towardsLeft && ((Component)this).transform.position.x - target.x >= additionalTransform))
			{
				Debug.Log((object)"exiting chase");
				((Component)this).transform.rotation = Quaternion.Euler(0f, 0f, 0f);
				chargeMode = false;
			}
			else
			{
				((Component)this).transform.position = Vector2.op_Implicit(Vector2.MoveTowards(Vector2.op_Implicit(((Component)this).transform.position), playerOrigialPosition, speed * Time.deltaTime));
			}
		}
		else if (Vector3.Distance(playerTransform.position, ((Component)this).transform.position) > 2.7f)
		{
			((Component)this).transform.position = Vector3.MoveTowards(((Component)this).transform.position, playerTransform.position, 3f * speed * Time.deltaTime);
		}
	}

	private Vector2 AdditionalPosition()
	{
		if (towardsLeft)
		{
			if (towardsTop)
			{
				((Component)this).transform.rotation = Quaternion.Euler(180f, 180f, 0f);
				return new Vector2(additionalTransform * -1f, additionalTransform);
			}
			((Component)this).transform.rotation = Quaternion.Euler(0f, 180f, 0f);
			return new Vector2(0f - additionalTransform, 0f - additionalTransform);
		}
		if (towardsTop)
		{
			((Component)this).transform.rotation = Quaternion.Euler(180f, 0f, 0f);
			return new Vector2(additionalTransform, additionalTransform);
		}
		((Component)this).transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		return new Vector2(additionalTransform, additionalTransform * -1f);
	}

	public void OnTriggerEnter2D(Collider2D collision)
	{
		if (((Component)collision).gameObject.tag == "Player")
		{
			((Component)collision).gameObject.GetComponent<PlayerControl>().BeingAttacked(1);
			Debug.Log((object)"I encounter with a player");
		}
		if (((Component)collision).gameObject.tag == "Bullet")
		{
			hp -= ((Component)collision).gameObject.GetComponent<bullet>().GetAtk();
			Debug.Log((object)"I encounter with a bullet");
		}
	}
}

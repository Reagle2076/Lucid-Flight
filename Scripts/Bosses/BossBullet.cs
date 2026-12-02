using UnityEngine;

public class BossBullet : Enemy_bullet
{
	private bool isMoving;

	private void Start()
	{
		isMoving = false;
	}

	private void Update()
	{
		if (isMoving)
		{
			((Component)this).transform.position = Vector2.op_Implicit(Vector2.MoveTowards(Vector2.op_Implicit(((Component)this).transform.position), target, speed * Time.deltaTime));
			if (((Component)this).transform.position.x == target.x && ((Component)this).transform.position.y == target.y)
			{
				Object.Destroy((Object)(object)((Component)this).gameObject);
			}
		}
	}

	public void StartMoving()
	{
		isMoving = true;
	}

	public void SetTarget(int index)
	{
		player = GameObject.FindGameObjectWithTag("Player").transform;
		target = new Vector2(player.position.x, player.position.y);
		target += new Vector2((float)index * 0.7f, 0f);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (((Component)collision).gameObject.tag == "Player")
		{
			((Component)collision).gameObject.GetComponent<PlayerControl>().BeingAttacked(1);
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		if (((Component)collision).gameObject.tag == "ForeGround")
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		if (((Component)collision).gameObject.tag == "Bullet")
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}
}

using UnityEngine;

public class Enemy_bullet : MonoBehaviour
{
	public float speed;

	public Transform player;

	public Vector2 target;

	private int damage;

	private void Start()
	{
		damage = 1;
		player = GameObject.FindGameObjectWithTag("Player").transform;
		target = new Vector2(player.position.x, player.position.y);
	}

	private void Update()
	{
		((Component)this).transform.position = Vector2.op_Implicit(Vector2.MoveTowards(Vector2.op_Implicit(((Component)this).transform.position), target, speed * Time.deltaTime));
		if (((Component)this).transform.position.x == target.x && ((Component)this).transform.position.y == target.y)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (((Component)collision).gameObject.tag == "Player")
		{
			((Component)collision).gameObject.GetComponent<PlayerControl>().BeingAttacked(damage);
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

	public void SetDamage(int d)
	{
		damage = d;
	}
}

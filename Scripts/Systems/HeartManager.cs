using UnityEngine;

public class HeartManager : MonoBehaviour
{
	private SpriteRenderer spriteR;

	public float maxCap;

	public float minCap;

	public float floatTimer;

	public float flashTimer;

	public int UpOrDown;

	public float speed;

	private void Start()
	{
		spriteR = ((Component)this).gameObject.GetComponent<SpriteRenderer>();
		maxCap = ((Component)this).transform.position.y + 1f;
		minCap = ((Component)this).transform.position.y - 1f;
		floatTimer = 0.1f;
		flashTimer = 0.4f;
		UpOrDown = 1;
		speed = 0.9f;
	}

	private void Update()
	{
		if (flashTimer > 0.2f)
		{
			flashTimer -= Time.deltaTime;
			spriteR.color = Color.white;
		}
		else if (flashTimer > 0f)
		{
			flashTimer -= Time.deltaTime;
			spriteR.color = Color.grey;
		}
		else
		{
			flashTimer = 0.4f;
		}
		if (((Component)this).transform.position.y >= maxCap || ((Component)this).transform.position.y <= minCap)
		{
			floatTimer -= Time.deltaTime;
			if (floatTimer <= 0f)
			{
				if (((Component)this).transform.position.y >= maxCap)
				{
					UpOrDown = 0;
					Transform transform = ((Component)this).transform;
					transform.position += new Vector3(0f, -0.005f * speed, 0f);
				}
				else
				{
					UpOrDown = 1;
					Transform transform2 = ((Component)this).transform;
					transform2.position += new Vector3(0f, 0.005f * speed, 0f);
				}
			}
		}
		else if (((Component)this).transform.position.y < maxCap && UpOrDown == 1)
		{
			Transform transform3 = ((Component)this).transform;
			transform3.position += new Vector3(0f, 0.005f * speed, 0f);
			floatTimer = 0.1f;
		}
		else if (((Component)this).transform.position.y > minCap && UpOrDown == 0)
		{
			Transform transform4 = ((Component)this).transform;
			transform4.position += new Vector3(0f, -0.005f * speed, 0f);
			floatTimer = 0.1f;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (((Component)collision).gameObject.tag == "Player")
		{
			if (((Component)collision).gameObject.GetComponent<PlayerControl>().hp < ((Component)collision).gameObject.GetComponent<PlayerControl>().max_hp)
			{
				((Component)collision).gameObject.GetComponent<PlayerControl>().hp++;
			}
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}
}

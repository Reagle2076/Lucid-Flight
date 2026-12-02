using UnityEngine;

public class Float_Manager : MonoBehaviour
{
	public float maxCap;

	public float minCap;

	public int HorOrVer;

	public float floatTimer;

	public float myFloatTimer;

	public int UpOrDown;

	public float speed;

	private Vector3 position_original;

	private void Start()
	{
		floatTimer = myFloatTimer;
		UpOrDown = 1;
		position_original = ((Component)this).transform.position;
	}

	private void Update()
	{
		if (HorOrVer == 1)
		{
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
				floatTimer = myFloatTimer;
			}
			else if (((Component)this).transform.position.y > minCap && UpOrDown == 0)
			{
				Transform transform4 = ((Component)this).transform;
				transform4.position += new Vector3(0f, -0.005f * speed, 0f);
				floatTimer = myFloatTimer;
			}
		}
		else if (((Component)this).transform.position.x >= maxCap || ((Component)this).transform.position.x <= minCap)
		{
			floatTimer -= Time.deltaTime;
			if (floatTimer <= 0f)
			{
				if (((Component)this).transform.position.x >= maxCap)
				{
					UpOrDown = 0;
					Transform transform5 = ((Component)this).transform;
					transform5.position += new Vector3(-0.005f * speed, 0f, 0f);
				}
				else
				{
					UpOrDown = 1;
					Transform transform6 = ((Component)this).transform;
					transform6.position += new Vector3(0.005f * speed, 0f, 0f);
				}
			}
		}
		else if (((Component)this).transform.position.x < maxCap && UpOrDown == 1)
		{
			Transform transform7 = ((Component)this).transform;
			transform7.position += new Vector3(0.005f * speed, 0f, 0f);
			floatTimer = myFloatTimer;
		}
		else if (((Component)this).transform.position.x > minCap && UpOrDown == 0)
		{
			Transform transform8 = ((Component)this).transform;
			transform8.position += new Vector3(-0.005f * speed, 0f, 0f);
			floatTimer = myFloatTimer;
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.gameObject.tag == "Player")
		{
			Debug.Log((object)"on moving plat");
			collision.gameObject.transform.parent = ((Component)this).transform;
		}
	}

	private void OnCollisionExit2D(Collision2D collision)
	{
		collision.gameObject.transform.parent = null;
	}

	public void Reset()
	{
		speed = 1f;
		((Component)this).transform.position = position_original;
	}
}

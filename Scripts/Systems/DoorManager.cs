using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorManager : MonoBehaviour
{
	public float maxCap;

	public float minCap;

	public int HorOrVer;

	public float floatTimer;

	public int UpOrDown;

	public float speed;

	public string name_nextScene;

	public bool isClear;

	private void Start()
	{
		isClear = false;
		floatTimer = 0.1f;
		UpOrDown = 1;
		speed = 0.6f;
	}

	private void Update()
	{
		GameObject val = GameObject.Find("Level1_enemies");
		if (GameObject.Find("Level2_enemies").transform.childCount == 0 && val.transform.childCount == 0)
		{
			isClear = true;
		}
		if (maxCap == minCap)
		{
			return;
		}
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
				floatTimer = 0.1f;
			}
			else if (((Component)this).transform.position.y > minCap && UpOrDown == 0)
			{
				Transform transform4 = ((Component)this).transform;
				transform4.position += new Vector3(0f, -0.005f * speed, 0f);
				floatTimer = 0.1f;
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
			floatTimer = 0.1f;
		}
		else if (((Component)this).transform.position.x > minCap && UpOrDown == 0)
		{
			Transform transform8 = ((Component)this).transform;
			transform8.position += new Vector3(-0.005f * speed, 0f, 0f);
			floatTimer = 0.1f;
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (!(collision.gameObject.tag == "Player"))
		{
			return;
		}
		if (isClear)
		{
			if (name_nextScene != "StartMenu")
			{
				SceneManager.LoadScene(name_nextScene, (LoadSceneMode)0);
				return;
			}
			Object.Destroy((Object)(object)GameObject.Find("Player"));
			SceneManager.LoadScene(name_nextScene, (LoadSceneMode)0);
		}
		else
		{
			GameObject.Find("Canvas").GetComponent<CanvasManagement>().PopupMessage("Please Clear enemies.");
		}
	}
}

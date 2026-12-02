using Unity.Mathematics;
using UnityEngine;

public class BossTrigger : MonoBehaviour
{
	public GameObject boss;

	public GameObject currentBoss;

	private bool bossSummoned;

	private bool boardShowed;

	private void Start()
	{
		bossSummoned = false;
	}

	private void Update()
	{
		if ((Object)(object)currentBoss == (Object)null && bossSummoned && !boardShowed)
		{
			Debug.Log((object)"I opened the canvas in BossTrigger");
			GameObject val = GameObject.Find("Player");
			val.GetComponent<PlayerControl>().powerUp_max++;
			val.GetComponent<PlayerControl>().checkIfAllEnemiesElimenated();
			boardShowed = true;
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	public void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.gameObject.tag == "Player" && !bossSummoned)
		{
			currentBoss = Object.Instantiate<GameObject>(boss, new Vector3(((Component)this).transform.position.x - 1.3f, 0.5f, 0f), quaternion.op_Implicit(quaternion.identity));
			bossSummoned = true;
		}
	}
}

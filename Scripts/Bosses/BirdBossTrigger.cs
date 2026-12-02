using UnityEngine;

public class BirdBossTrigger : MonoBehaviour
{
	public GameObject float_target;

	public GameObject boss;

	public bool isClear;

	private void Start()
	{
		isClear = false;
	}

	private void Update()
	{
		GameObject val = GameObject.Find("Level1_enemies");
		if (GameObject.Find("Level2_enemies").transform.childCount == 0 && val.transform.childCount == 0)
		{
			isClear = true;
		}
		else
		{
			isClear = false;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (((Component)collision).gameObject.tag == "Player" && isClear)
		{
			float_target.GetComponent<Float_Manager>().speed = 0f;
			boss.GetComponent<BirdBossControll>().mode = 1;
			GameObject.Find("CM vcam1").GetComponent<CameraManager>().setCamera2();
		}
	}
}

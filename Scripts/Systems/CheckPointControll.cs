using UnityEngine;

public class CheckPointControll : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (((Component)collision).gameObject.tag == "Player")
		{
			PlayerControl component = ((Component)collision).gameObject.GetComponent<PlayerControl>();
			component.hp = component.max_hp;
			component.isOnLevel2 = true;
			component.hp = component.max_hp;
			component.lv1playerStat = new PlayerStat
			{
				max_hp = component.max_hp,
				hp = component.max_hp,
				jump_limit = component.jump_limit,
				max_jump = component.max_jump,
				melee_ATK = component.melee_ATK,
				powerUpNum = component.powerUpNum,
				powerUp_max = component.powerUp_max,
				ranged_ATK = component.ranged_ATK
			};
			GameObject.Find("CM vcam1").GetComponent<CameraManager>().setCamera();
		}
	}
}

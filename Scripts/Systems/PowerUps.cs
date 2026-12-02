using UnityEngine;

public class PowerUps : MonoBehaviour
{
	private PlayerControl player;

	private bool temp = true;

	private void Start()
	{
		player = ((Component)this).gameObject.GetComponent<PlayerControl>();
	}

	private void Update()
	{
		Debug.Log((object)"powerup");
		if (temp)
		{
			player.max_jump++;
			temp = false;
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.gameObject.tag == "ForeGround")
		{
			Debug.Log((object)"power up");
			player.jump_limit++;
		}
	}
}

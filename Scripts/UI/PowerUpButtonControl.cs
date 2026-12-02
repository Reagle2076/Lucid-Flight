using UnityEngine;
using UnityEngine.UI;

public class PowerUpButtonControl : MonoBehaviour
{
	public string text;

	private Image image;

	public GameObject popup;

	private void Start()
	{
		image = ((Component)this).GetComponent<Image>();
	}

	private void Update()
	{
	}

	public void OnClick()
	{
		Debug.Log((object)"I click A BUTTON");
		Debug.Log((object)text);
		if (text == "Speed Up")
		{
			GameObject.Find("Player").GetComponent<PlayerControl>().PowerUpSpeedUp();
		}
		else if (text == "Melee ATK Boost")
		{
			GameObject.Find("Player").GetComponent<PlayerControl>().PowerUpRangedATK();
		}
		else if (text == "Double Jump")
		{
			GameObject.Find("Player").GetComponent<PlayerControl>().PowerUpJump();
		}
		else if (text == "MAX HP Boost")
		{
			GameObject.Find("Player").GetComponent<PlayerControl>().PowerUpHpBoost();
		}
		GameObject.Find("Player").GetComponent<PlayerControl>().ResumeGame();
		popup.SetActive(false);
	}

	public void SetImage()
	{
		Sprite[] array = Resources.LoadAll<Sprite>("Art3/Beta/Powerup_Elements");
		if (text == "Speed Up")
		{
			image.sprite = array[3];
		}
		else if (text == "Melee ATK Boost")
		{
			image.sprite = array[1];
		}
		else if (text == "Double Jump")
		{
			image.sprite = array[4];
		}
		else if (text == "MAX HP Boost")
		{
			image.sprite = array[2];
		}
	}
}

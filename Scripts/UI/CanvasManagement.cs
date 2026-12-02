using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CanvasManagement : MonoBehaviour
{
	private Image[] images;

	public Image h1;

	public Image h2;

	public Image h3;

	public Image h4;

	public Image h5;

	public Image h6;

	public Image h7;

	public Image h8;

	public Image h9;

	public Image h10;

	private GameObject player;

	public GameObject popup;

	public GameObject powerUpsBoard;

	public Text text;

	private PlayerControl pc;

	public float startTime;

	public float time_popup;

	public Button b1;

	public Button b2;

	public Button b3;

	public Button[] buttons;

	private void Start()
	{
		images = new Image[10] { h1, h2, h3, h4, h5, h6, h7, h8, h9, h10 };
		buttons = new Button[3] { b1, b2, b3 };
		startTime = 0f;
		powerUpsBoard.SetActive(false);
	}

	private void Update()
	{
		player = GameObject.FindWithTag("Player");
		if ((Object)(object)player != (Object)null)
		{
			pc = player.GetComponent<PlayerControl>();
		}
		for (int i = 0; i < images.Length; i++)
		{
			if (i >= pc.hp)
			{
				((Behaviour)images[i]).enabled = false;
			}
			else
			{
				((Behaviour)images[i]).enabled = true;
			}
		}
		if (startTime > 0f)
		{
			startTime -= Time.deltaTime;
		}
		else
		{
			popup.SetActive(false);
		}
	}

	public void PopupMessage(string s)
	{
		popup.SetActive(true);
		text.text = s;
		startTime = time_popup;
	}

	public void PowerUpButtonInitial(List<string> powerUps)
	{
		powerUpsBoard.SetActive(true);
		GameObject.Find("Player").GetComponent<PlayerControl>().PauseGame();
		List<string> list = new List<string>();
		foreach (string powerUp in powerUps)
		{
			list.Add(powerUp);
		}
		Button[] array = buttons;
		foreach (Button obj in array)
		{
			Debug.Log((object)("There are " + list.Count + " powers ups"));
			int index = Random.Range(0, list.Count);
			((Component)obj).GetComponent<PowerUpButtonControl>().text = list[index];
			((Component)obj).GetComponent<PowerUpButtonControl>().SetImage();
			list.RemoveAt(index);
		}
	}
}

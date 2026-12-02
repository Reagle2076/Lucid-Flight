using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartButton : MonoBehaviour
{
	public GameObject lantern;

	private GameObject currentLantern;

	private Image textImage;

	private void Start()
	{
		textImage = ((Component)this).GetComponent<Image>();
		((Graphic)textImage).color = Color.gray;
	}

	private void Update()
	{
	}

	public void OnClick()
	{
		Debug.Log((object)"You have clicked the button!");
		SceneManager.LoadScene("The_Level", (LoadSceneMode)0);
	}

	public void ButtonOnHover()
	{
		Debug.Log((object)"Mouse is over GameObject.");
		currentLantern = Object.Instantiate<GameObject>(lantern, new Vector3(((Component)this).transform.position.x, ((Component)this).transform.position.y + 60f), Quaternion.identity, ((Component)this).transform.parent);
		((Graphic)textImage).color = Color.yellow;
	}

	public void ButtonExitHover()
	{
		Debug.Log((object)"Mouse is Exit.");
		Object.Destroy((Object)(object)currentLantern);
		((Graphic)textImage).color = Color.grey;
	}
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerControl : MonoBehaviour
{
	public int hp;

	private Rigidbody2D player;

	private Collider2D coll;

	private bool isLeft;

	private bool game_not_end;

	public bool isGrounded = true;

	private float RangedCountDown = 1f;

	private bool inCastMode;

	private bool hasStagger;

	public int max_hp = 3;

	public int powerUpNum;

	public int powerUp_max;

	private GameObject canvas;

	private float rangedKeyDownTime;

	private float currentKeyDownTime;

	private float attackedTime;

	[SerializeField]
	private LayerMask ground;

	[SerializeField]
	private float speed = 15f;

	[SerializeField]
	private float jumpForce = 60f;

	public GameObject bullet;

	public GameObject chargeBar;

	public GameObject pic;

	private GameObject checkpoint;

	public Transform startPositon;

	private ChargeBar ChargeBar;

	public Vector3 originalTransform;

	public Transform shootingPoint;

	public Transform attackLocation;

	public float attackRange;

	public int melee_ATK;

	public int ranged_ATK;

	public LayerMask enemies;

	public int jump_limit;

	public int max_jump;

	public string name_scene;

	public Animator anim;

	private List<string> powerUps = new List<string>();

	public bool isOnLevel2;

	public bool canControl;

	public int TotalLife;

	public PlayerStat lv1playerStat = new PlayerStat();

	private void Awake()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Player");
		if (array.Length > 1)
		{
			Object.Destroy((Object)(object)array[0]);
		}
	}

	private void Start()
	{
		TotalLife = 3;
		isOnLevel2 = false;
		anim = ((Component)this).GetComponent<Animator>();
		powerUp_max = 0;
		Debug.Log((object)"Game Start");
		((Component)this).transform.position = new Vector3(-10f, 0f, 0f);
		ChargeBar = chargeBar.GetComponent<ChargeBar>();
		ChargeBar.SetChargeBarValue(0f);
		originalTransform = ((Component)this).transform.position;
		max_jump = 1;
		jump_limit = max_jump;
		attackRange = 0.45f;
		canControl = true;
		game_not_end = true;
		hasStagger = true;
		hp = max_hp;
		melee_ATK = 1;
		ranged_ATK = 1;
		player = ((Component)this).GetComponent<Rigidbody2D>();
		coll = ((Component)this).GetComponent<Collider2D>();
		Scene activeScene = SceneManager.GetActiveScene();
		name_scene = activeScene.name;
		checkpoint = GameObject.Find("CheckPoint");
		PowerUpsInitial();
	}

	private void Update()
	{
		if (Input.GetKeyDown((KeyCode)27))
		{
			Application.Quit();
		}
		string text = name_scene;
		Scene activeScene = SceneManager.GetActiveScene();
		if (text != activeScene.name)
		{
			((Component)this).transform.position = GameObject.Find("StartPosition").transform.position;
			activeScene = SceneManager.GetActiveScene();
			name_scene = activeScene.name;
		}
		if (hp <= 0 || ((Component)this).transform.position.y < -2f)
		{
			game_not_end = false;
			Reset();
		}
		else
		{
			if (!game_not_end)
			{
				return;
			}
			checkIfAllEnemiesElimenated();
			if (inCastMode)
			{
				Vector3 val = Camera.main.ScreenToWorldPoint(Input.mousePosition);
				float num = (val.y - shootingPoint.position.y) / (val.x - shootingPoint.position.x);
				num = Mathf.Atan(num) / 3.14f * 180f;
				if (!isLeft && val.x < shootingPoint.position.x)
				{
					((Component)this).transform.Rotate(0f, 180f, 0f);
					isLeft = true;
				}
				else if (isLeft && val.x > shootingPoint.position.x)
				{
					((Component)this).transform.Rotate(0f, 180f, 0f);
					isLeft = false;
				}
				if (isLeft)
				{
					anim.SetFloat("shootingDegree", -1f * num);
				}
				else
				{
					anim.SetFloat("shootingDegree", num);
				}
				currentKeyDownTime = Time.time - rangedKeyDownTime;
				ChargeBar.SetChargeBarValue(currentKeyDownTime / RangedCountDown);
			}
			if (canControl)
			{
				Movement();
				Attack();
			}
			if (attackedTime >= 0f)
			{
				attackedTime -= Time.deltaTime;
			}
			else
			{
				anim.SetBool("isAttacked", false);
			}
		}
	}

	private void Reset()
	{
		if (!isOnLevel2)
		{
			SceneManager.LoadScene("The_Level", (LoadSceneMode)0);
			TotalLife--;
			return;
		}
		GameObject.Find("BirdBoss").GetComponent<BirdBossControll>().BossReset();
		GameObject.Find("L2_Float_7").GetComponent<Float_Manager>().Reset();
		TotalLife--;
		player.position = Vector2.op_Implicit(checkpoint.transform.position);
		powerUpNum = lv1playerStat.powerUpNum;
		powerUp_max = lv1playerStat.powerUp_max;
		melee_ATK = lv1playerStat.melee_ATK;
		ranged_ATK = lv1playerStat.ranged_ATK;
		jump_limit = lv1playerStat.jump_limit;
		max_jump = lv1playerStat.max_jump;
		max_hp = lv1playerStat.max_hp;
		hp = max_hp;
		GameObject val = GameObject.Find("Level2_InactiveEnemies");
		GameObject val2 = GameObject.Find("Level2_enemies");
		foreach (Transform item in val.transform)
		{
			((Component)item).gameObject.SetActive(true);
			item.parent = val2.transform;
		}
		foreach (Transform item2 in val2.transform)
		{
			((Component)item2).gameObject.GetComponent<AllEnemyController>().Reset();
		}
		game_not_end = true;
	}

	private void Movement()
	{
		float axis = Input.GetAxis("Horizontal");
		if (axis < 0f && !inCastMode)
		{
			anim.SetBool("isMoving", true);
			Vector3 val = new Vector3(Input.GetAxis("Horizontal"), 0f, 0f);
			Transform transform = ((Component)this).transform;
			transform.position -= val * Time.deltaTime * (0f - speed);
			if (!isLeft)
			{
				((Component)this).transform.Rotate(0f, 180f, 0f);
				isLeft = true;
			}
		}
		else if (axis > 0f && !inCastMode)
		{
			anim.SetBool("isMoving", true);
			Vector3 val2 = new Vector3(Input.GetAxis("Horizontal"), 0f, 0f);
			Transform transform2 = ((Component)this).transform;
			transform2.position += val2 * Time.deltaTime * speed;
			if (isLeft)
			{
				((Component)this).transform.Rotate(0f, 180f, 0f);
				isLeft = false;
			}
		}
		else
		{
			anim.SetBool("isMoving", false);
		}
		if (Input.GetButtonDown("Jump") && jump_limit > 0)
		{
			anim.SetBool("isJumping", true);
			player.velocity = new Vector2(player.velocity.x, jumpForce);
			jump_limit--;
			isGrounded = false;
		}
	}

	private void Attack()
	{
		if (Input.GetButtonDown("Fire1"))
		{
			rangedKeyDownTime = Time.time;
			player.velocity = Vector2.op_Implicit(new Vector3(0f, 0f, 0f));
			inCastMode = true;
			anim.SetBool("isShooting", true);
		}
		if (Input.GetButtonUp("Fire1"))
		{
			anim.SetBool("isShooting", false);
			rangedKeyDownTime = Time.time - rangedKeyDownTime;
			if (rangedKeyDownTime >= RangedCountDown)
			{
				Vector3 val = Camera.main.ScreenToWorldPoint(Input.mousePosition);
				float num = (val.y - shootingPoint.position.y) / (val.x - shootingPoint.position.x);
				num = Mathf.Atan(num) / 3.14f * 180f;
				Debug.Log((object)("Angle: " + num));
				GameObject val2 = Object.Instantiate<GameObject>(bullet, shootingPoint.position, shootingPoint.rotation);
				val2.GetComponent<bullet>().SetAtk(ranged_ATK);
				if (isLeft)
				{
					val2.transform.Rotate(0f, 0f, -1f * num, (Space)1);
				}
				else
				{
					val2.transform.Rotate(0f, 0f, num, (Space)1);
				}
				Object.Destroy((Object)(object)val2, 0.6f);
			}
			inCastMode = false;
			ChargeBar.SetChargeBarValue(0f);
		}
		if (Input.GetKeyDown((KeyCode)101))
		{
			anim.SetBool("isAttacking", true);
			Collider2D[] array = Physics2D.OverlapCircleAll(Vector2.op_Implicit(attackLocation.position), attackRange, LayerMask.op_Implicit(enemies));
			if (array.Length != 0)
			{
				Debug.Log((object)"I hit!!!");
			}
			if (array.Length != 0)
			{
				Collider2D[] array2 = array;
				foreach (Collider2D val3 in array2)
				{
					AllEnemyController component = ((Component)val3).gameObject.GetComponent<AllEnemyController>();
					Rigidbody2D component2 = ((Component)val3).gameObject.GetComponent<Rigidbody2D>();
					component.hp -= melee_ATK;
					component.hurt = true;
					Debug.Log((object)(((Object)val3).name + " lost " + melee_ATK + " hp."));
					if (hasStagger)
					{
						component.time_static = 0.5f;
						component.isAttacked = true;
						if (isLeft)
						{
							component2.velocity = new Vector2(-1f, 0f);
						}
						else
						{
							component2.velocity = new Vector2(1f, 0f);
						}
					}
				}
			}
		}
		if (Input.GetKeyUp((KeyCode)101))
		{
			anim.SetBool("isAttacking", false);
		}
	}

	public IEnumerator StartCountdown()
	{
		float num = RangedCountDown;
		while (num > 0f)
		{
			player.velocity = new Vector2(0f, 0f);
			yield return (object)new WaitForSeconds(num);
			num = 0f;
			inCastMode = true;
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		Physics2D.IsTouchingLayers(coll, LayerMask.op_Implicit(ground));
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (((Object)((Component)collision).gameObject).name == "Layer")
		{
			anim.SetBool("isJumping", false);
			jump_limit = max_jump;
			isGrounded = true;
		}
	}

	public void checkIfAllEnemiesElimenated()
	{
		GameObject val = GameObject.Find("Level1_enemies");
		GameObject val2 = GameObject.Find("Level2_enemies");
		if (val.transform.childCount == 0 && val2.transform.childCount > 0 && powerUp_max == 0)
		{
			Debug.Log((object)"Levle 1 enemies elinated");
			powerUp_max++;
		}
		if (val2.transform.childCount == 0 && val.transform.childCount == 0 && powerUp_max == 2)
		{
			GameObject.Find("door").GetComponent<DoorManager>().isClear = true;
			powerUp_max++;
		}
		if (powerUpNum < powerUp_max)
		{
			Debug.Log((object)"I open the power up boards");
			canvas = GameObject.Find("Canvas");
			canvas.GetComponent<CanvasManagement>().PowerUpButtonInitial(powerUps);
			powerUpNum++;
		}
	}

	private void PowerUpsInitial()
	{
		powerUps.Add("Melee ATK Boost");
		powerUps.Add("Double Jump");
		powerUps.Add("Speed Up");
		powerUps.Add("MAX HP Boost");
	}

	public void PowerUpJump()
	{
		max_jump++;
		jump_limit = max_jump;
	}

	public void PowerUpMeleeATK()
	{
		melee_ATK++;
	}

	public void PowerUpRangedATK()
	{
		ranged_ATK++;
	}

	public void PowerUpHpBoost()
	{
		max_hp++;
		hp++;
	}

	public void PowerUpSpeedUp()
	{
		RangedCountDown *= 0.75f;
	}

	public void PowerUpStagger()
	{
		hasStagger = true;
	}

	public void BeingAttacked(int damage)
	{
		hp -= damage;
		anim.SetBool("isAttacked", true);
		attackedTime = 0.1f;
	}

	public void SetActivePic()
	{
		Debug.Log((object)"Punch!");
		if (isLeft)
		{
			GameObject val = Object.Instantiate<GameObject>(pic, attackLocation.position - new Vector3(attackRange - 0.15f, -0.03f, 0f), ((Component)this).transform.rotation);
			val.transform.parent = ((Component)this).transform;
			Object.Destroy((Object)(object)val, 0.15f);
		}
		else
		{
			GameObject val2 = Object.Instantiate<GameObject>(pic, attackLocation.position + new Vector3(attackRange - 0.15f, 0.03f, 0f), ((Component)this).transform.rotation);
			Object.Destroy((Object)(object)val2, 0.15f);
			val2.transform.parent = ((Component)this).transform;
			Object.Destroy((Object)(object)val2, 0.15f);
		}
	}

	public void PauseGame()
	{
		anim.SetBool("isAttacking", false);
		anim.SetBool("isShooting", false);
		anim.SetBool("isAttacked", false);
		anim.SetBool("isJumping", false);
		anim.SetBool("isMoving", false);
		canControl = false;
	}

	public void ResumeGame()
	{
		canControl = true;
	}
}

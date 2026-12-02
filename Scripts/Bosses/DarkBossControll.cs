using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class DarkBossControll : AllEnemyController
{
	private Collider2D coll;

	private Rigidbody2D enemyRb;

	private GameObject player;

	private bool faceLeft = true;

	private float stationaryTime;

	private float attackWaitedTime;

	private List<List<float>> positionList;

	private List<string> attackModeList;

	private float currentBossAttackWaitedTime;

	private int numAttack;

	private bool minionSummoned;

	public float originalStationary;

	public Animator animator;

	public GameObject projectiles;

	public GameObject minion;

	private void Start()
	{
		max_hp = 15;
		hp = max_hp;
		player = GameObject.FindGameObjectWithTag("Player");
		enemyRb = ((Component)this).GetComponent<Rigidbody2D>();
		coll = ((Component)this).GetComponent<Collider2D>();
		originalStationary = 5f;
		stationaryTime = originalStationary;
		attackWaitedTime = 6f;
		numAttack = 0;
		positionList = GenerateBossPosition();
		attackModeList = GenerateBossAttackMode();
		hurtTimer = 0.2f;
	}

	private void Update()
	{
		Facing();
		CheckDeath();
		WaitForTeleport();
		CheckSummonStatus();
		turnRed();
	}

	private void WaitForTeleport()
	{
		stationaryTime -= Time.deltaTime;
		if (stationaryTime <= 0f)
		{
			Teleport();
			stationaryTime = originalStationary;
		}
	}

	private void Teleport()
	{
		List<float> list = positionList[Random.Range(0, positionList.Count)];
		((Component)this).transform.position = new Vector3(list[0], list[1], 0f);
		animator.SetBool("attack", true);
	}

	private void Attack()
	{
		if (hp >= max_hp / 2)
		{
			GameObject val = Object.Instantiate<GameObject>(projectiles, ((Component)this).transform.position, quaternion.op_Implicit(quaternion.identity));
			val.GetComponent<BossBullet>().SetTarget(0);
			Object.Destroy((Object)(object)val, 3f);
			return;
		}
		GameObject val2 = Object.Instantiate<GameObject>(projectiles, ((Component)this).transform.position, quaternion.op_Implicit(quaternion.identity));
		val2.GetComponent<BossBullet>().SetTarget(0);
		Object.Destroy((Object)(object)val2, 3f);
		GameObject val3 = Object.Instantiate<GameObject>(projectiles, ((Component)this).transform.position, quaternion.op_Implicit(quaternion.identity));
		val3.GetComponent<BossBullet>().SetTarget(1);
		Object.Destroy((Object)(object)val3, 3f);
		GameObject val4 = Object.Instantiate<GameObject>(projectiles, ((Component)this).transform.position, quaternion.op_Implicit(quaternion.identity));
		val4.GetComponent<BossBullet>().SetTarget(-1);
		Object.Destroy((Object)(object)val4, 3f);
		GameObject val5 = Object.Instantiate<GameObject>(projectiles, ((Component)this).transform.position, quaternion.op_Implicit(quaternion.identity));
		val5.GetComponent<BossBullet>().SetTarget(-2);
		Object.Destroy((Object)(object)val5, 3f);
		GameObject val6 = Object.Instantiate<GameObject>(projectiles, ((Component)this).transform.position, quaternion.op_Implicit(quaternion.identity));
		val6.GetComponent<BossBullet>().SetTarget(2);
		Object.Destroy((Object)(object)val6, 3f);
	}

	private List<List<float>> GenerateBossPosition()
	{
		return new List<List<float>>
		{
			new List<float> { 18f, 0.6f },
			new List<float> { 16f, 0.4f },
			new List<float> { 18f, -0.15f },
			new List<float> { 15f, -0.3f }
		};
	}

	private List<string> GenerateBossAttackMode()
	{
		return new List<string> { "MultiRange", "Range" };
	}

	private void Facing()
	{
		if (((Component)this).transform.position.x - player.transform.position.x > 0f)
		{
			((Component)this).transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		}
		else
		{
			((Component)this).transform.rotation = Quaternion.Euler(0f, 180f, 0f);
		}
	}

	private void CheckSummonStatus()
	{
		if (hp <= 10 && hp > 5 && !minionSummoned)
		{
			Debug.Log((object)"summon7");
			Object.Instantiate<GameObject>(minion, new Vector3(((Component)this).transform.position.x - 1f, 0.015f, 0f), quaternion.op_Implicit(quaternion.identity));
			minionSummoned = true;
		}
		if (hp <= 5 && minionSummoned)
		{
			Debug.Log((object)"summon3");
			Object.Instantiate<GameObject>(minion, new Vector3(((Component)this).transform.position.x - 1f, 0.1f, 0f), quaternion.op_Implicit(quaternion.identity));
			Object.Instantiate<GameObject>(minion, new Vector3(((Component)this).transform.position.x - 1.1f, 0.01f, 0f), quaternion.op_Implicit(quaternion.identity));
			minionSummoned = false;
		}
	}

	public void AttackFinish()
	{
		animator.SetBool("attack", false);
	}
}

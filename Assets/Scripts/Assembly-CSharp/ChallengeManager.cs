using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChallengeManager : MonoBehaviour
{
	[Serializable]
	public class Challenge
	{
		[HideInInspector]
		public string name;

		[HideInInspector]
		public int index;

		[HideInInspector]
		public ShopInfo shop;

		[HideInInspector]
		public sMapNode destination;

		[HideInInspector]
		public GameObject payloadPrefab;

		[NonSerialized]
		public ChallengeSet set;

		public int difficulty = 1;

		public float timeToBeat = 120f;

		public void SetInfo(ChallengeSet set, int i)
		{
			index = i;
			name = set.name;
			destination = set.destination;
			shop = set.shop;
			payloadPrefab = set.payloadPrefab;
			this.set = set;
		}
	}

	[Serializable]
	public class ChallengeSet
	{
		public string name;

		public ShopInfo shop;

		public sMapNode destination;

		public GameObject payloadPrefab;

		[Space]
		public float bestTime;

		[Space]
		public bool complete;

		public int progress;

		public Challenge[] challenges;

		public Challenge currentChallenge => challenges[progress];
	}

	public List<ChallengeSet> challengeSets;

	private jobBoard jobBoard;

	private bool challengeInProgress;

	private float challengeTimer;

	private void Start()
	{
		jobBoard = GetComponent<jobBoard>();
		foreach (ChallengeSet challengeSet in challengeSets)
		{
			for (int i = 0; i < challengeSet.challenges.Length; i++)
			{
				challengeSet.challenges[i].SetInfo(challengeSet, i);
			}
			challengeSet.bestTime = PlayerPrefs.GetFloat(challengeSet.name + "_BestTime", 0f);
		}
	}

	private void Update()
	{
		if (challengeInProgress)
		{
			challengeTimer += Time.deltaTime;
			jobBoard.hud.DrawWorldPointLabel(jobBoard.navigation.car.transform.position, GetMinutes(challengeTimer));
		}
	}

	public void StartChallenge(Challenge challenge)
	{
		challengeInProgress = true;
		challengeTimer = 0f;
	}

	public void CompleteChallenge(Challenge challenge)
	{
		challengeInProgress = false;
		List<string> list = new List<string>();
		if (challengeTimer < challenge.timeToBeat)
		{
			if (!challenge.set.complete)
			{
				list.Add("Challenge complete!");
			}
			challenge.set.progress = challenge.index + 1;
			if (challenge.set.progress >= challenge.set.challenges.Length)
			{
				challenge.set.complete = true;
				challenge.set.progress = challenge.set.challenges.Length - 1;
			}
		}
		else
		{
			list.Add("Challenge failed.");
		}
		if (challenge.set.bestTime == 0f || challengeTimer < challenge.set.bestTime)
		{
			challenge.set.bestTime = challengeTimer;
			PlayerPrefs.SetFloat(challenge.set.name + "_BestTime", challengeTimer);
			list.Add("New best time!");
		}
		list.Add("time:\n " + GetMinutes(challengeTimer));
		StartCoroutine(DisplayMessages(list, 2f, 4f));
	}

	private IEnumerator DisplayMessages(List<string> messages, float delay, float duration)
	{
		foreach (string message in messages)
		{
			yield return DisplayMessage(message, delay, duration);
		}
	}

	private IEnumerator DisplayMessage(string message, float delay, float duration)
	{
		yield return new WaitForSeconds(delay);
		jobBoard.hud.DisplayText(message, duration);
	}

	public void CancelChallenge(Challenge challenge)
	{
		challengeInProgress = false;
	}

	public string GetMinutes(float secconds)
	{
		string text = (int)secconds / 60 + ":";
		string text2 = ((int)(secconds % 60f)).ToString() ?? "";
		if (text2.Length < 2)
		{
			text2 = "0" + text2;
		}
		return text + text2;
	}

	public List<Challenge> GetClosestChallenges(int count)
	{
		List<Challenge> list = new List<Challenge>();
		foreach (ChallengeSet challengeSet in challengeSets)
		{
			list.Add(challengeSet.currentChallenge);
		}
		List<Challenge> list2 = new List<Challenge>();
		for (int i = 0; i < count; i++)
		{
			if (list.Count == 0)
			{
				break;
			}
			Challenge closestChallenge = GetClosestChallenge(list);
			list.Remove(closestChallenge);
			list2.Add(closestChallenge);
		}
		return list2;
	}

	private Challenge GetClosestChallenge(List<Challenge> challengePool)
	{
		Challenge challenge = null;
		foreach (Challenge item in challengePool)
		{
			if (challenge == null || Vector3.Distance(item.shop.transform.position, jobBoard.navigation.car.transform.position) < Vector3.Distance(challenge.shop.transform.position, jobBoard.navigation.car.transform.position))
			{
				challenge = item;
			}
		}
		return challenge;
	}
}

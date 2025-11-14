using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimalMakeSound : MonoBehaviour
{
	public AnimalSound ans;

	private void OnTriggerEnter2D(Collider2D other)
	{
		Debug.Log(ans.Sound);
	}
}

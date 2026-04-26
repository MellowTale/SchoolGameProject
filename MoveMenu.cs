using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveMenu : MonoBehaviour {
	IEnumerator movemenu()
	{
		yield return new WaitForSeconds(2.0f);
		//遅らせたい処理
		SceneManager.LoadScene("menu");
	}

	void Update () {
		if(Input.GetKeyDown(KeyCode.Q))
		{
			StartCoroutine("movemenu");
		}
	}
}

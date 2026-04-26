using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Fadeout : MonoBehaviour {
	float alfa;
	float speed = 0.03f;
	float red, green, blue;
	bool key;
	IEnumerator fadeout()
	{
		yield return new WaitForSeconds(0.5f);
		//遅らせたい処理
		alfa += speed;
	}
	void Start () {
			red = GetComponent<Image>().color.r;
			green = GetComponent<Image>().color.g;
			blue = GetComponent<Image>().color.b;
			key = false;
	}

	void Update () {
		GetComponent<Image>().color = new Color(red, green, blue, alfa);
		if(Input.GetKeyDown(KeyCode.Q))
		{
			key = true;
		}
		if(key == true)
		{
			StartCoroutine("fadeout");
		}
	}
}

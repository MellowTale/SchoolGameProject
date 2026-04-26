using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WordLightAccel : MonoBehaviour {
	public float speed = 1.5f;
	private Text text;
	private float time;
	private enum ObjType
	{ TEXT, };
	private ObjType thisObjType = ObjType.TEXT;

	IEnumerator deleteword()
	{
		yield return new WaitForSeconds(0.92f);
		//遅らせたい処理
		Destroy(text.gameObject);
	}

	void Start()
	{
		if (this.gameObject.GetComponent<Text>())
		{
			thisObjType = ObjType.TEXT;
			text = this.gameObject.GetComponent<Text>();
		}
	}

	void Update ()
	{
		if (Input.GetKeyDown(KeyCode.Q))
		{
			StartCoroutine("deleteword");
			speed += 2.5f;
		}
		if (thisObjType == ObjType.TEXT)
		{
			text.color = GetAlphaColor(text.color);
		}
	}

	Color GetAlphaColor(Color color) {
			time += Time.deltaTime * 5.0f * speed;
			color.a = Mathf.Sin(time) * 0.5f + 0.5f;

			return color;
	}
}

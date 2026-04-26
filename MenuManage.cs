using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuManage : MonoBehaviour {
	public float speed = 1.0f;
	public float speedm = 2.3f;
	public float speeds = 0.1f;
	public float v = 15;
	public int pick1;
	public int pick2_1;
	public int pick2_2;
	public Image image1;
	public Image image2;
	public Image image3;
	public Image frame1;
	public Image frame2;
	public Image frame3;
	public Text text1_1;
	public Text text1_2;
	public Text text2_1;
	public Text text2_2;
	public Text text3_1;
	public Text text3_2;
	public GameObject B;
	public GameObject M;
	public GameObject W;
	public GameObject HR;
	public Image hrframe1_1;
	public Image hrframe1_2;
	public Image hrframe1_3;
	public Image hrframe2_1;
	public Image hrframe2_2;
	public Image hrframe2_3;
	private bool push1;
	private bool push2;
	private bool push3;
	private bool mode;
	private bool qcheck;
	private bool hr;
	private float a;
	private float b;
	private float c;
	private float time;
	private float startTime1;
	private float startTime2;
	private float startTime3;
	private float startTime4;
	float realtime1 = 1;
	float realtime2 = 1;
	float realtime3 = 1;
	float realtime4 = 1;
	private Vector3 startPositionB;
	private Vector3 startPositionM;
	private Vector3 startPositionW;
	private Vector3 startPositionHR;
	[SerializeField] Vector3 endPositionB;
	[SerializeField] Vector3 endPositionM;
	[SerializeField] Vector3 endPositionW;
	[SerializeField] Vector3 endPositionHR;
	private Image frame;
	private Image hrframe1;
	private Image hrframe2;
	private Text text;

	IEnumerator splash1()
	{
		yield return new WaitForSeconds(a);
		//遅らせたい処理
		push1 = true;
		startTime1 = Time.timeSinceLevelLoad;
		startTime4 = Time.timeSinceLevelLoad;
		startPositionB = B.transform.position;
		startPositionHR = HR.transform.position;
	}
	IEnumerator splash2()
	{
		yield return new WaitForSeconds(b);
		//遅らせたい処理
		push2 = true;
		startTime2 = Time.timeSinceLevelLoad;
		startPositionM = M.transform.position;
	}
	IEnumerator splash3()
	{
		yield return new WaitForSeconds(c);
		//遅らせたい処理
		push3 = true;
		startTime3 = Time.timeSinceLevelLoad;
		startPositionW = W.transform.position;
	}
/*
	IEnumerator stop1()
	{
		yield return new WaitForSeconds(a+0.1f);
		push1 = false;
		float step = speed * Time.deltaTime;
		frame1.transform.position = Vector3.MoveTowards(transform.position, direction, step);
		image1.transform.position = Vector3.MoveTowards(transform.position, direction, step);
		frame1.transform.Translate(-2*v, 0, 0);
		image1.transform.Translate(-2*v, 0, 0);
	}
*/
/*
	IEnumerator stop2()
	{
		yield return new WaitForSeconds(b+0.1f);
		push2 = false;
		frame2.transform.Translate(v, v, 0);
		image2.transform.Translate(v, v, 0);
	}
*/
/*
	IEnumerator stop3()
	{
		yield return new WaitForSeconds(c+0.1f);
		//遅らせたい処理
		push3 = false;
		frame3.transform.Translate(v, -v, 0);
		image3.transform.Translate(v, -v, 0);
	}
*/
	IEnumerator stopbool()
	{
		yield return new WaitForSeconds(speedm+0.5f);
		mode = false;
		hr = true;
		pick2_1 = 1;
		pick2_2 = 1;
//		frame3.transform.Translate(v, -v, 0);
//		image3.transform.Translate(v, -v, 0);
	}
	IEnumerator respeed()
	{
		yield return new WaitForSeconds(3.0f);
		speed = 1.0f;
	}

	void Start()
	{
		pick1 = 1;
		pick2_1 = 0;
		push1 = false;
		push2 = false;
		push3 = false;
		mode = true;
		qcheck = true;
		hr = false;
	}

	void Update()
	{
		if(mode == true)
		{
			if(Input.GetKeyDown(KeyCode.W))
			{
				if(pick1 != 1)
				{
					pick1 -= 1;
				} else {
					pick1 += 2;
				}
			}
			if(Input.GetKeyDown(KeyCode.A))
			{
				if(pick1 == 1)
				{
					pick1 += 2;
				} else if(pick1 == 2) {
					pick1 -= 1;
				} else if(pick1 == 3) {
					pick1 -= 2;
				}
			}
			if(Input.GetKeyDown(KeyCode.S))
			{
				if(pick1 != 3)
				{
					pick1 += 1;
				} else {
					pick1 -= 2;
				}
			}
			if(Input.GetKeyDown(KeyCode.D))
			{
				if(pick1 != 3)
				{
					pick1 += 1;
				} else {
					pick1 -= 2;
				}
			}
			if(pick1 == 1)
			{
				frame = frame1;
				text = text1_1;
				a = speedm;
				b = speeds;
				c = speeds;
				Image frame2c = frame2.GetComponent<Image>();
				frame2c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
				Image frame3c = frame3.GetComponent<Image>();
				frame3c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
				Text text2c = text2_1.GetComponent<Text>();
				text2c.color = new Color(0.0f, 0.0f, 0.0f, 0.5f);
				Text text3c = text3_1.GetComponent<Text>();
				text3c.color = new Color(0.0f, 0.0f, 0.0f, 0.5f);
			}
			if(pick1 == 2)
			{
				frame = frame2;
				text = text2_1;
				a = speeds;
				b = speedm;
				c = speeds;
				Image frame1c = frame1.GetComponent<Image>();
				frame1c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
				Image frame3c = frame3.GetComponent<Image>();
				frame3c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
				Text text1c = text1_1.GetComponent<Text>();
				text1c.color = new Color(0.0f, 0.0f, 0.0f, 0.5f);
				Text text3c = text3_1.GetComponent<Text>();
				text3c.color = new Color(0.0f, 0.0f, 0.0f, 0.5f);
			}
			if(pick1 == 3)
			{
				frame = frame3;
				text = text3_1;
				a = speeds;
				b = speeds;
				c = speedm;
				Image frame1c = frame1.GetComponent<Image>();
				frame1c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
				Image frame2c = frame2.GetComponent<Image>();
				frame2c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
				Text text1c = text1_1.GetComponent<Text>();
				text1c.color = new Color(0.0f, 0.0f, 0.0f, 0.5f);
				Text text2c = text2_1.GetComponent<Text>();
				text2c.color = new Color(0.0f, 0.0f, 0.0f, 0.5f);
			}
			if((Input.GetKeyDown(KeyCode.Q)) && (qcheck == true))
			{
				StartCoroutine("splash1");
				StartCoroutine("splash2");
				StartCoroutine("splash3");
//				StartCoroutine("stop1");
//				StartCoroutine("stop2");
//				StartCoroutine("stop3");
				StartCoroutine("stopbool");
				speed += 1.5f;
				StartCoroutine("respeed");
				qcheck = false;
			}
			if(push1 == true)
			{
				if (realtime1 <= 0)
				{
					B.transform.position = endPositionB;
					return;
				}
				var diff = Time.timeSinceLevelLoad - startTime1;
				if (diff > realtime1)
				{
					B.transform.position = endPositionB;
				}
				var rate1 = diff / realtime1;
				B.transform.position = Vector3.Lerp (startPositionB, endPositionB, rate1);
				if(pick1 == 1)
				{
					if (realtime4 <= 0)
					{
						HR.transform.position = endPositionHR;
						return;
					}
					var diffh = Time.timeSinceLevelLoad - startTime4;
					if (diffh > realtime4)
					{
						HR.transform.position = endPositionHR;
					}
					var rate4 = diffh / realtime4;
					HR.transform.position = Vector3.Lerp (startPositionHR, endPositionHR, rate4);
				}
			}
			if(push2 == true)
			{
				if (realtime2 <= 0)
				{
					M.transform.position = endPositionM;
					return;
				}
				var diff = Time.timeSinceLevelLoad - startTime2;
				if (diff > realtime2)
				{
					M.transform.position = endPositionM;
				}
				var rate2 = diff / realtime2;
				M.transform.position = Vector3.Lerp (startPositionM, endPositionM, rate2);
			}
			if(push3 == true)
			{
				if (realtime3 <= 0)
				{
					W.transform.position = endPositionW;
					return;
				}
				var diff = Time.timeSinceLevelLoad - startTime3;
				if (diff > realtime3)
				{
					W.transform.position = endPositionW;
				}
				var rate3 = diff / realtime3;
				W.transform.position = Vector3.Lerp (startPositionW, endPositionW, rate3);
			}
			frame.color = GetAlphaColor(frame.color);
			text.color = GetAlphaColor(text.color);
		}

		if(hr == true)
		{
			if(Input.GetKeyDown(KeyCode.W))
			{
				if(pick2_1 != 1)
				{
					pick2_1 -= 1;
				} else {
					pick2_1 += 2;
				}
			}
			if(Input.GetKeyDown(KeyCode.A))
			{
				if(pick2_1 == 1)
				{
					pick1 += 2;
				} else if(pick1 == 2) {
					pick1 -= 1;
				} else if(pick1 == 3) {
					pick1 -= 2;
				}
			}
			if(Input.GetKeyDown(KeyCode.S))
			{
				if(pick2_1 != 3)
				{
					pick2_1 += 1;
				} else {
					pick2_1 -= 2;
				}
			}
			if(Input.GetKeyDown(KeyCode.D))
			{
				if(pick1 != 3)
				{
					pick1 += 1;
				} else {
					pick1 -= 2;
				}
			}
			if(Input.GetKeyDown(KeyCode.T))
			{
				if(pick2_2 != 1)
				{
					pick2_2 -= 1;
				} else {
					pick2_2 += 2;
				}
			}
			if(Input.GetKeyDown(KeyCode.F))
			{
				if(pick2_2 == 1)
				{
					pick1 += 2;
				} else if(pick1 == 2) {
					pick1 -= 1;
				} else if(pick1 == 3) {
					pick1 -= 2;
				}
			}
			if(Input.GetKeyDown(KeyCode.G))
			{
				if(pick2_2 != 3)
				{
					pick2_2 += 1;
				} else {
					pick2_2 -= 2;
				}
			}
			if(Input.GetKeyDown(KeyCode.H))
			{
				if(pick2_2 != 3)
				{
					pick1 += 1;
				} else {
					pick1 -= 2;
				}
			}
			if(pick2_1 == 1)
			{
				hrframe1 = hrframe1_1;
				Image hrframe1_2c = hrframe1_2.GetComponent<Image>();
				hrframe1_2c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
				Image hrframe1_3c = hrframe1_3.GetComponent<Image>();
				hrframe1_3c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
			}
			if(pick2_1 == 2)
			{
				hrframe1 = hrframe1_2;
				Image hrframe1_1c = hrframe1_1.GetComponent<Image>();
				hrframe1_1c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
				Image hrframe1_3c = hrframe1_3.GetComponent<Image>();
				hrframe1_3c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
			}
			if(pick2_1 == 3)
			{
				hrframe1 = hrframe1_3;
				Image hrframe1_1c = hrframe1_1.GetComponent<Image>();
				hrframe1_1c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
				Image hrframe1_2c = hrframe1_2.GetComponent<Image>();
				hrframe1_2c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
			}
			if(pick2_2 == 1)
			{
				hrframe2 = hrframe2_1;
				Image hrframe2_2c = hrframe2_2.GetComponent<Image>();
				hrframe2_2c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
				Image hrframe2_3c = hrframe2_3.GetComponent<Image>();
				hrframe2_3c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
			}
			if(pick2_2 == 2)
			{
				hrframe2 = hrframe2_2;
				Image hrframe2_1c = hrframe2_1.GetComponent<Image>();
				hrframe2_1c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
				Image hrframe2_3c = hrframe2_3.GetComponent<Image>();
				hrframe2_3c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
			}
			if(pick2_2 == 3)
			{
				hrframe2 = hrframe2_3;
				Image hrframe2_1c = hrframe2_1.GetComponent<Image>();
				hrframe2_1c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
				Image hrframe2_2c = hrframe2_2.GetComponent<Image>();
				hrframe2_2c.color = new Color(255.0f, 255.0f, 255.0f, 0.0f);
			}
			hrframe1.color = GetAlphaColor(hrframe1.color);
			hrframe2.color = GetAlphaColor(hrframe2.color);
		}
	}

	Color GetAlphaColor(Color color)
	{
		time += Time.deltaTime * 5.0f * speed;
		color.a = Mathf.Sin(time) * 0.5f + 0.5f;
		return color;
	}
}

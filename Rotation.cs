using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotation : MonoBehaviour {
	public int speed = 4;
	public float move = 0.15f;
	public float high = 3.5f;
	GameObject Player1;
	GameObject Player2;
	Renderer targetRenderer;
	private Collider meshcollider;
	void Start ()
	{
		Player1 = GameObject.FindGameObjectWithTag("Player1");
		Player2 = GameObject.FindGameObjectWithTag("Player2");
		targetRenderer = GetComponent<Renderer>();
		meshcollider = GetComponent<Collider>();
	}
	void FixedUpdate ()
	{
		Vector3 cosmopos = this.transform.position;
		Vector3 Player1pos = Player1.transform.position;
		Vector3 Player2pos = Player2.transform.position;
		float dis1 = Vector3.Distance(Player1pos,cosmopos);
		float dis2 = Vector3.Distance(Player2pos,cosmopos);

		if(dis1 < 100 || dis2 < 100)
		{
			targetRenderer.enabled = true;
			meshcollider.enabled = true;
			if(targetRenderer.isVisible)
			{
				transform.position = new Vector3(transform.position.x, high + Mathf.Sin (Time.frameCount * move ) * 0.3f,transform.position.z);

				Transform rotatetrans = this.transform;

				rotatetrans.Rotate (0,speed,0,Space.World);
			}
		}
		if(dis1 > 100 && dis2 > 100)
		{
			targetRenderer.enabled = false;
			meshcollider.enabled = false;		}
	}
}

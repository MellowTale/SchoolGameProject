using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOpen : MonoBehaviour {
private Vector3 tmp;
	void Start () {
		tmp = this.gameObject.transform.position;
	}
	void OnTriggerStay (Collider player)
	{
		if(player.gameObject.tag == "Player1" || player.gameObject.tag == "Player2")
		{
			this.gameObject.transform.position = new Vector3(tmp.x, tmp.y, tmp.z - 2.5f);
		}
	}
	// Update is called once per frame
	void OnTriggerExit () {
		this.gameObject.transform.position = new Vector3(tmp.x, tmp.y, tmp.z);
	}
}

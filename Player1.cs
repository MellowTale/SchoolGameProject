using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Player1 : MonoBehaviour {
	private Animator animator;
	private const string isWalk = "isWalk";
	private const string isRun = "isRun";
	private const string isJump = "isJump";
	public GameObject came;
	public float movement = 4f;
	private float moveX = 0f;
	private float moveZ = 0f;
	float dgr = 0;
	public Text score;
	public Text invite;
	public GameObject wintext;
	public Image rungauge;
	private int count = 0;
	private float bomb = 0;
	public GameObject canvas;
	public GameObject imbomb;
	public GameObject Goal;
	public AudioClip cosmo;
	public AudioClip speedup;
	public AudioClip bombse;
	public Light gray;
	AudioSource audioSource;
	private bool ground;
	private Rigidbody rb;
	//bool ground = true;

	public static void Pause()
	{
		if(Time.timeScale != 0)
		{
			Time.timeScale = 0;
		} else {
			Time.timeScale = 1.0f;
		}
	}
	IEnumerator runningtime()
	{
		yield return new WaitForSeconds(5.0f);
		//遅らせたい処理
		movement = 4f;
	}
	IEnumerator dark()
	{
		yield return new WaitForSeconds(30.0f);
		//遅らせたい処理
		gray.color = Color.Lerp(Color.black,Color.white,0.8f);
	}
	IEnumerator result()
	{
		yield return new WaitForSeconds(5.0f);
		//遅らせたい処理
		SceneManager.LoadScene("title");
	}
	void Start () {
		this.animator = GetComponent<Animator>();
		score.text = "0";
		count = 0;
		bomb = 0;
		audioSource = GetComponent<AudioSource>();
		ground = true;
		rb = GetComponent<Rigidbody>();
		//ground = true;
	}

/*
	void OnCollisionExit(Collision collision) {
		ground = false;
	}
	void OnCollisionStay(Collision collision) {
		ground = true;
	}
*/

	void OnTriggerEnter (Collider item)
	{
		if(item.gameObject.tag == "CosmoPiece")
		{
			Destroy (item.gameObject);
			audioSource.PlayOneShot(cosmo);
			count += 1;
			score.text = count.ToString();
			if(count == 100){
				Instantiate (Goal);
				gray.color = Color.Lerp(Color.black,Color.white,0.1f);
				StartCoroutine("dark");
				Text prefab = Instantiate (invite);
				prefab.transform.SetParent(canvas.transform, false);
			}
		}
		if(item.gameObject.tag == "Drink")
		{
			StopCoroutine("runningtime");
			Destroy (item.gameObject);
			audioSource.PlayOneShot(speedup);
			movement = 6f;
			StartCoroutine ("runningtime");
			GameObject prefab = Instantiate (rungauge);
			prefab.transform.SetParent(canvas.transform, false);
		}
		if(item.gameObject.tag == "Bomb")
		{
			Destroy (item.gameObject);
			audioSource.PlayOneShot(bombse);
			bomb += 1;
			GameObject prefab = Instantiate (imbomb, new Vector3 (bomb*65-65-365f, 185f, 0.0f), Quaternion.identity);
			prefab.transform.SetParent(canvas.transform, false);
		}
		if(item.gameObject.tag == "Goal1")
		{
			GameObject prefab = Instantiate (wintext);
			prefab.transform.SetParent(canvas.transform, false);
			StartCoroutine("result");
//			Time.timeScale = 0;
		}
	}
	void OnCollisionStay (Collision hover)
	{
		if(hover.gameObject.tag == "floor")
		{
			ground = true;
		}
	}
	void OnCollisionExit (Collision hover)
	{
		if(hover.gameObject.tag == "floor")
		{
			ground = false;
		}
	}

	void FixedUpdate () {
		var cameraForward = Vector3.Scale(
			came.transform.forward , new Vector3(1, 0, 1)
		).normalized;
		var vertical = cameraForward * Input.GetAxis("Vertical");
		var horizontal = came.transform.right * Input.GetAxis("Horizontal");
		var direction = vertical + horizontal;
		moveX = direction.x * Time.deltaTime * movement;
		moveZ = direction.z * Time.deltaTime * movement;
		if(Input.GetKey(KeyCode.I)){
			this.animator.SetBool(isRun,true);
			moveX *= 1.3f;
			moveZ *= 1.3f;
		}else{
			this.animator.SetBool(isRun,false);
		}
		transform.Translate(moveX, 0f, moveZ, Space.World);
		if(moveX != 0 || moveZ != 0){
			transform.rotation = Quaternion.LookRotation(direction);
			this.animator.SetBool(isWalk,true);
		}else{
			this.animator.SetBool(isWalk,false);
		}
		/*
		if(Input.GetKey(KeyCode.Space) && ground == true){
			this.animator.SetBool(isJump,true);
		}else{
			this.animator.SetBool(isJump,false);
		}
		*/
		Vector3 v = transform.position;
		if(Input.GetKey(KeyCode.P)){
			came.transform.RotateAround(v,new Vector3(0,9f,0),2.0f);
			dgr -= 2.0f;
		}
		if(Input.GetKey(KeyCode.O)){
			came.transform.RotateAround(v,new Vector3(0,9f,0),-2.0f);
			dgr += 2.0f;
		}
		float d = (2 * Mathf.PI) * (dgr / 360);
		float x = Mathf.Sin(d);
		float y = Mathf.Cos(d);
		x *= 9f;
		y *= 9f;
		v.x += 1.5f * x;
		v.y += 5f;
		v.z -= 1.5f * y;
		came.transform.position = v;
		if(ground == false)
		{
			rb.AddForce(0, -50, 0);
		}
	}
}

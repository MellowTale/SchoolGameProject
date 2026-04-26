using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuAnim : MonoBehaviour {
	private Animator animator;
	public Animator animhr1;
	public Animator animhr2;
	public Animator hrclick1;
	public Animator hrclick2;
	public Text year1T;
	public Text year2T;
	public Text class1T;
	public Text class2T;
	private int menu;
	private int pick;
	private int HR1;
	private int HR2;
	public int year1;
	public int year2;
	public int class1;
	public int class2;
	private bool P1class;
	private bool P2class;

	void Start () {
		animator = GetComponent <Animator> ();
		animator.SetBool("Open", !animator.GetBool("Open"));
		hrclick1.SetInteger("HR",1);
		hrclick2.SetInteger("HR",1);
		year1T.text = "1";
		year2T.text = "1";
		class1T.text = "1";
		class2T.text = "1";
		menu = 1;
		pick = 1;
		HR1 = 1;
		HR2 = 1;
		year1 = 1;
		year2 = 1;
		class1 = 1;
		class2 = 1;
		P1class = false;
		P2class = false;
		animator.SetInteger("Pick",1);
	}

	IEnumerator scene()
	{
		yield return new WaitForSeconds(3.0f);
		//遅らせたい処理
		SceneManager.LoadScene("school");
	}

	void Update()
	{
		year1T.text = year1.ToString();
		year2T.text = year2.ToString();
		class1T.text = class1.ToString();
		class2T.text = class2.ToString();

		if(menu == 1){
			if(Input.GetKeyDown(KeyCode.W))
			{
				if(pick == 1)
				{
					animator.SetInteger("Pick",3);
					pick = 3;
				} else if (pick == 2){
					animator.SetInteger("Pick",1);
					pick = 1;
				} else if (pick == 3){
					animator.SetInteger("Pick",2);
					pick = 2;
				}
			}
			if(Input.GetKeyDown(KeyCode.A))
			{
				if(pick == 1)
				{
					animator.SetInteger("Pick",3);
					pick = 3;
				} else if (pick == 2){
					animator.SetInteger("Pick",1);
					pick = 1;
				} else if (pick == 3){
					animator.SetInteger("Pick",2);
					pick = 2;
				}
			}
			if(Input.GetKeyDown(KeyCode.S))
			{
				if(pick == 1)
				{
					animator.SetInteger("Pick",2);
					pick = 2;
				} else if (pick == 2){
					animator.SetInteger("Pick",3);
					pick = 3;
				} else if (pick == 3){
					animator.SetInteger("Pick",1);
					pick = 1;
				}
			}
			if(Input.GetKeyDown(KeyCode.D))
			{
				if(pick == 1)
				{
					animator.SetInteger("Pick",2);
					pick = 2;
				} else if (pick == 2){
					animator.SetInteger("Pick",3);
					pick = 3;
				} else if (pick == 3){
					animator.SetInteger("Pick",1);
					pick = 1;
				}
			}
			if(Input.GetKeyDown(KeyCode.Q))
			{
				if(pick == 1)
				{
					menu = 2;
					animator.SetBool("Push", !animator.GetBool("Push"));
					StartCoroutine("scene");
				}
			}
		}
		if(menu == 2)
		{
			if(P1class == false){
				if(Input.GetKeyDown(KeyCode.W))
				{
					if(HR1 == 1)
					{
						HR1 = 3;
						animhr1.SetInteger("HR",3);
						hrclick1.SetInteger("HR",3);
					} else if(HR1 == 2){
						HR1 = 1;
						animhr1.SetInteger("HR",1);
						hrclick1.SetInteger("HR",1);
					} else if(HR1 == 3){
						HR1 = 2;
						animhr1.SetInteger("HR",2);
						hrclick1.SetInteger("HR",2);
					}
				}
				if(Input.GetKeyDown(KeyCode.A))
				{
					hrclick1.SetTrigger("L");
					if(HR1 == 1)
					{
						if(year1 != 1)
						{
							year1 -= 1;
						} else {
							year1 = 3;
						}
					} else if(HR1 == 2)
					{
						if(class1 != 1)
						{
							class1 -= 1;
						} else {
							class1 = 7;
						}
					}
				}
				if(Input.GetKeyDown(KeyCode.S))
				{
					if(HR1 == 1)
					{
						HR1 = 2;
						animhr1.SetInteger("HR",2);
						hrclick1.SetInteger("HR",2);
					} else if(HR1 == 2){
						HR1 = 3;
						animhr1.SetInteger("HR",3);
						hrclick1.SetInteger("HR",3);
					} else if(HR1 == 3){
						HR1 = 1;
						animhr1.SetInteger("HR",1);
						hrclick1.SetInteger("HR",1);
					}
				}
				if(Input.GetKeyDown(KeyCode.D))
				{
					hrclick1.SetTrigger("R");
					if(HR1 == 1)
					{
						if(year1 != 3)
						{
							year1 += 1;
						} else {
							year1 = 1;
						}
					} else if(HR1 == 2)
					{
						if(class1 != 7)
						{
							class1 += 1;
						} else {
							class1 = 1;
						}
					}
				}
				if(Input.GetKeyDown(KeyCode.Q))
				{
					if(HR1 == 3)
					{
						animhr1.SetInteger("HR",4);
						P1class = true;
					}
				}
			}

			if(P2class == false){
				if(Input.GetKeyDown(KeyCode.T))
				{
					if(HR2 == 1)
					{
						HR2 = 3;
						animhr2.SetInteger("HR",3);
						hrclick2.SetInteger("HR",3);
					} else if(HR2 == 2){
						HR2 = 1;
						animhr2.SetInteger("HR",1);
						hrclick2.SetInteger("HR",1);
					} else if(HR2 == 3){
						HR2 = 2;
						animhr2.SetInteger("HR",2);
						hrclick2.SetInteger("HR",2);
					}
				}
				if(Input.GetKeyDown(KeyCode.F))
				{
					hrclick2.SetTrigger("L");
					if(HR2 == 1)
					{
						if(year2 != 1)
						{
							year2 -= 1;
						} else {
							year2 = 3;
						}
					} else if(HR2 == 2)
					{
						if(class2 != 1)
						{
							class2 -= 1;
						} else {
							class2 = 7;
						}
					}
				}
				if(Input.GetKeyDown(KeyCode.G))
				{
					if(HR2 == 1)
					{
						HR2 = 2;
						animhr2.SetInteger("HR",2);
						hrclick2.SetInteger("HR",2);
					} else if(HR2 == 2){
						HR2 = 3;
						animhr2.SetInteger("HR",3);
						hrclick2.SetInteger("HR",3);
					} else if(HR2 == 3){
						HR2 = 1;
						animhr2.SetInteger("HR",1);
						hrclick2.SetInteger("HR",1);
					}
				}
				if(Input.GetKeyDown(KeyCode.H))
				{
					hrclick2.SetTrigger("R");
					if(HR2 == 1)
					{
						if(year2 != 3)
						{
							year2 += 1;
						} else {
							year2 = 1;
						}
					} else if(HR2 == 2)
					{
						if(class2 != 7)
						{
							class2 += 1;
						} else {
							class2 = 1;
						}
					}
				}
				if(Input.GetKeyDown(KeyCode.R))
				{
					if(HR2 == 3)
					{
						animhr2.SetInteger("HR",4);
						P2class = true;
					}
				}
			}
			if(P1class == true && P2class == true)
			{
				SceneManager.LoadScene("school");
			}
		}
	}
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Recipe", menuName = "Recipe")]
public class Recipe : ScriptableObject
{
	public int ID;

	public int input01;
	public int input02;
	public int input03;

	public Sprite sprite_1;	
	public Sprite sprite_2;
	public Sprite Out;

	public GameObject result;
}

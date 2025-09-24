using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class score_adder : MonoBehaviour
{
    // Start is called before the first frame update
    public int score = 0;
    public Text scoretext;
    public void score_add()
    {
        score = score + 1;
        scoretext.text = score.ToString();
    }

}

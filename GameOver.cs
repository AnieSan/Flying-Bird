using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public GameObject gameover_scene;
    // Start is called before the first frame update
    public void gameover()
    {
        gameover_scene.SetActive(true);
    }
}

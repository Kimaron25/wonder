using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SceneTr : MonoBehaviour
{
    public int SceneNumber;

    public void transition()
    {
        SceneManager.LoadScene(SceneNumber);
    }

}

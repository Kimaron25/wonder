using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class inputInInventory : MonoBehaviour
{
    public int SceneNumber;
    public Transform playerTransform;

    public void transition()

    {

        Player.setXcoords(Mathf.RoundToInt(playerTransform.position.x));
        Player.setYcoords(Mathf.RoundToInt(playerTransform.position.y));

        SceneManager.LoadScene(SceneNumber);
    }

}

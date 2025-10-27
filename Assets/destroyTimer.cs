using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class destroyTimer : MonoBehaviour
{
    Timer timer;

    void Start()
    {
        timer = gameObject.AddComponent<Timer>();
        timer.Duration = 10f;
        timer.Run();
    }

    void Update()
    {
        if (timer.Finished)
        {
            Debug.Log("The 10-second timer finished!");
            Debug.Log("The Ball will be Destroyed");
            Destroy(gameObject);
        }
    }
}
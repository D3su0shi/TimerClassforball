using UnityEngine;

public class TestTimer : MonoBehaviour
{
    Timer timer;
    float startTimer;
    void Start()
    {
        timer = gameObject.AddComponent<Timer>();
        timer.Duration = 5;
        timer.Run();
        startTimer = Time.time;
    }

    void Update()
    {
        if (timer.Finished)
        {
            float elapsedTime = Time.time - startTimer;
            Debug.Log("Time ran for " + elapsedTime + " Seconds");
            startTimer = Time.time;
            timer.Run();
        }
    }


}
using UnityEngine;

public class timer : MonoBehaviour
{

    float timerMax = 1;
    float timerActive;
    private bool timerOn = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        timerActive -= Time.deltaTime;

        if (timerActive >= timerMax)
        {

            timerOn = true;

            Destroy(gameObject);
            

        }
        
        Debug.Log(timerActive);

    }
}

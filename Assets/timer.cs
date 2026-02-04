using UnityEngine;

public class timer : MonoBehaviour
{

    public float timerValue;
    public float timerMaxValue;

    public SliderJoint2D timerVisuals;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        timerVisuals.maxValue = timerMaxValue;

    }

    // Update is called once per frame
    void Update()
    {

        timerValue += Time.deltaTime;

        if(timerValue > timerMaxValue)
        {
            timerValue = 0;

        }

        timerVisuals.value = timerValue;


    }
}

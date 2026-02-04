using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class spriteRotate : MonoBehaviour
{

    public float sliderPos;

    public UnityEngine.UI.Slider slider;

    Vector3 sliderTracker;
    Vector3 sliderTracker2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        sliderPos = slider.value;


        sliderTracker.x = sliderPos / 2;
        sliderTracker.z = sliderPos / 1.3f;
        sliderTracker.y = sliderPos;

        //sliderTracker2.y = Mathf.Cos(sliderPos);
        //sliderTracker2.x = Mathf.Cos(sliderPos);


        transform.Rotate(sliderTracker);
        //transform.Translate(sliderTracker2);
        
    }
}

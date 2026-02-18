using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

public class sensor : MonoBehaviour
{
    public SpriteRenderer hazard;
    
    public bool isInHazard = false;
    public scro bullet;
    public UnityEvent OnEnterSensor;
    public UnityEvent OnExitSensor;
    public UnityEvent<float> OnRandomNumber;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (hazard.bounds.Contains(transform.position))
        {
            if (isInHazard == true)
            {
                
               

            }
            else
            {
                //entered the hazard for the first time
                OnRandomNumber.Invoke(Random.Range(1f,100f));
                OnEnterSensor.Invoke();
                isInHazard = true;
                bullet.explode = true;
            }
            
        }
        else
        {

            if (isInHazard == false)
            {



            }
            else
            {
                //entered the hazard for the first time
                OnExitSensor.Invoke();
               
                isInHazard = false;
            }
        }

       

        

    }



    public void ShowNumber(float number)
    {

        Debug.Log(number);

    }

}

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class characterController : MonoBehaviour
{

    Vector2 playerPos;
    Vector2 accelleration;
    Vector2 velocity;


    float speed = 1.1f;
    float jumpPwr;
    bool isGrounded;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {


        gameObject.transform.position = playerPos;

        playerPos = accelleration * velocity;


        accelleration.x = speed;
        



        

       



    }


    public void playerMove()
    {

        if(Input.GetKeyDown("a")){



        }

        if (Input.GetKeyDown("d"))
        {



        }

    }

}

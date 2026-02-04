using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class clickToMove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        


        //was the button pressed this frame? I don't know! lets find out!
        //also setting the position of the game object to said button.
     if (   Mouse.current.leftButton.isPressed == true && !EventSystem.current.IsPointerOverGameObject())
        {

           Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            transform.position = mousePos;



        }


    }
}

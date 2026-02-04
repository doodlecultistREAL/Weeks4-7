using JetBrains.Annotations;
using UnityEngine;

public class toggle : MonoBehaviour
{

    public void toggleBird() {


       
        //sets true if false, false if true.
        if(gameObject.activeInHierarchy == true)
        {

            gameObject.SetActive(false);

        }
        else
        {

            gameObject.SetActive(true);

        }

}




}

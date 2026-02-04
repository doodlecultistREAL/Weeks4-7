using JetBrains.Annotations;
using UnityEngine;

public class toggle : MonoBehaviour
{

    public void toggleBird() {


       
      //the freak toggler. turns on if off, and off if on.

            gameObject.SetActive(!gameObject.activeInHierarchy);

   
       

}




}

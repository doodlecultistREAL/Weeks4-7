using JetBrains.Annotations;
using UnityEngine;

public class colorToggle : MonoBehaviour
{

    public SpriteRenderer objectColor;
    public Color colorNew;

    float red, blue, green;


    private void Update()
    {
        objectColor.color = colorNew;
        colorNew.a = 1;
    }
    public void toggleBird() {




        colorNew.r = Random.Range(0f, 1f);
        colorNew.g = Random.Range(0f, 1f);
        colorNew.b = Random.Range(0f, 1f);
        //randomize the color values using a range.

       

   
       

}




}

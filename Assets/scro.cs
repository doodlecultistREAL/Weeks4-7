using Unity.VisualScripting;
using UnityEngine;

public class scro : MonoBehaviour
{

    Vector2 ballPos;
    float ballSpeed = 1f;
    float boundary = 7;
    public SpriteRenderer player;
    public bool explode = false;
    float timer;
     Vector2 ballAdd;
    public SpriteRenderer lara;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {



        if (!explode)
        {
            if (transform.position.x > boundary)
            {

                ballPos.x = -boundary;

            }
            transform.position = ballPos;

            ballPos.y = Mathf.Sin(ballSpeed * Time.time);
            ballPos.x += ballSpeed * Time.deltaTime;

            transform.Rotate(ballPos * Time.deltaTime);
        }
        else
        {
           
            
            timer += Time.deltaTime;

            transform.localScale += Vector3.one * Time.deltaTime;

            player.color = Color.Lerp(player.color, Color.clear, timer);

            if (timer >= 1){

                Destroy(gameObject);

            }

            Debug.Log(timer);
        }





    }
}

using Unity.VisualScripting;
using UnityEngine;

public class bulletSpawner : MonoBehaviour
{

    public GameObject bulletSpawn;
        public SpriteRenderer target;

    public scro bullet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        Instantiate(bulletSpawn);
        bullet.lara = target;
 

    }
}

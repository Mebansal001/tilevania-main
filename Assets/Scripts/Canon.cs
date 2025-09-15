using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Canon : MonoBehaviour
{
    [SerializeField] GameObject Bullet;
    [SerializeField] Transform gun;
    void Start()
    {
        fire();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void fire(){
        Instantiate(Bullet,gun.position,transform.rotation);
        Invoke("fire",2f);
    }
}

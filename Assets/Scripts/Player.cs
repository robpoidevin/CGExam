using UnityEngine;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetAxis("Horizontal") > 0)
        {
            transform.position += Vector3.forward * Time.deltaTime*5;
        }
        if (Input.GetAxis("Horizontal") < 0)
        {
            transform.position -= Vector3.forward * Time.deltaTime*5;
        }
        if (Input.GetAxis("Vertical") > 0)
        {
            transform.position += Vector3.left * Time.deltaTime*5;
        }
        if (Input.GetAxis("Vertical") < 0)
        {
            transform.position -= Vector3.left * Time.deltaTime*5;
        }
    }
}

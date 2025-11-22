using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpwanScript : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject pipe;
    public float spwanRate = 2;
    private float timer = 0;
    public float heightOffSet = 10;
    void Start()
    {
        spwanPipe();
    }

    // Update is called once per frame
    void Update()
    {   
        if (timer < spwanRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            spwanPipe();
            timer = 0;
        }
        
    }

    void spwanPipe()
    {
        float lowestPoint = transform.position.y - heightOffSet;
        float highestPoint = transform.position.y + heightOffSet;
        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint),0), transform.rotation);
    }
}

using UnityEngine;

public class Vector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Vector3 playerPos = new Vector3(3.0f, 4.0f, 5.0f);
        //playerPos.x += 8.0f;
        //playerPos.y += 5.0f;
        //playerPos.z += 4.0f;
        //Debug.Log(playerPos);

        Vector3 startPos = new Vector3(2.0f, 1.0f, 3.0f);
        Vector3 endPos = new Vector3(8.0f, 5.0f, 6.0f);
        Vector3 dir = endPos - startPos;
        Debug.Log(dir);

        float len = dir.magnitude;
        Debug.Log(len);
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}

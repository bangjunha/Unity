using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCtrl : MonoBehaviour
{
        Rigidbody rigid;
        float jumpForce = 250.0f;
        float walkForce = 5.0f;
        GameObject item;
        int score = 0;

    // Start is called before the first frame update
    void Start()
    {
        this.rigid = GetComponent<Rigidbody>();
        this.item = GameObject.Find("Item");
    }

    // Update is called once per frame
    void Update()
    {
        // 점프한다.
        if(Input.GetKeyDown(KeyCode.Space) && this.rigid.linearVelocity.y == 0.0f) 
        {
            this.rigid.AddForce(transform.up * this.jumpForce);
        }

        // 앞뒤 좌우 이동
        int key = 0;

           
        Debug.Log("Move!");
        if(Input.GetKey(KeyCode.RightArrow))
        {
            key = 1;
            this.rigid.AddForce(transform.right * key * this.walkForce);
        }
        else if(Input.GetKey(KeyCode.LeftArrow))
        {
            key = -1;
            this.rigid.AddForce(transform.right * key * this.walkForce);
        }
        else if(Input.GetKey(KeyCode.UpArrow))
        {
            key = 1;
            this.rigid.AddForce(transform.forward * key * this.walkForce);
        }
        else if(Input.GetKey(KeyCode.DownArrow))
        {
            key = -1;
            this.rigid.AddForce(transform.forward * key * this.walkForce);
        }            
        
    }

    // 목표지점 도착
    void OnTriggerEnter(Collider other) 
    {
        
        Debug.Log("아이템 획득!");

        score += 10;

        if(score >= 0)
        {
            this.item.GetComponent<Text>().text = "Score: " + score.ToString(); 
        }

        Destroy(other.gameObject);
    }
         
}

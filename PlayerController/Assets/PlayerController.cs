using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // 한 번 클릭할 때 이동할 거리
    public float moveSpeed = 1.0f; 

    //W버튼
    public void MoveUp()
    {
        transform.Translate(0, moveSpeed, 0);
    }
    //S버튼
    public void MoveDown()
    {
        transform.Translate(0, -moveSpeed, 0);
    }
    //F버튼
    public void MoveForward()
    {
        transform.Translate(0, 0, moveSpeed);
    }
    //B버튼
    public void MoveBackward()
    {
        transform.Translate(0, 0, -moveSpeed);
    }
    //A버튼
    public void MoveLeft()
    {
        transform.Translate(-moveSpeed, 0, 0);
    }
    //D버튼
    public void MoveRight()
    {
        transform.Translate(moveSpeed, 0, 0);
    }
}
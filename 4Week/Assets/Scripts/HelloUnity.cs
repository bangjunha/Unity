using UnityEngine;
public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Debug.Log("Hello Unity!!");
        Debug.Log("Capsule: " + transform.position);
        //string str = "happy";
        //int num = 123;

        //string message = str + num;
        //Debug.Log(message);

        //int hp = 180;
        //switch (hp) {
        //    case int n when (n <= 50):
        //        Debug.Log("도망!");
        //        break;

        //    case int n when (n >= 200):
        //        Debug.Log("공격!");
        //        break;

        //    default: 
        //        Debug.Log("방어!");
        //        break;
        //}

        int sum = 0;
        int n = 1;
        while (n <= 10)
        {
            sum += n;
            n++;
        }
        Debug.Log(sum);

    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(Time.deltaTime);
    }
}


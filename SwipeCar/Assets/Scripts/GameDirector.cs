using UnityEngine;
using UnityEngine.UI; // old버전은 이렇게

public class GameDirector : MonoBehaviour
{
    GameObject car;
    GameObject flag;
    GameObject distance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.car = GameObject.Find("car_0");
        this.flag = GameObject.Find("flag_0");
        this.distance = GameObject.Find("distance");
    }

    // Update is called once per frame
    void Update()
    {
        float lenght = this.flag.transform.position.x - this.car.transform.position.x;
        this.distance.GetComponent<Text>().text = "Distance " + lenght.ToString("F2") + "m";
    }
}

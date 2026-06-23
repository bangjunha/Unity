using UnityEngine;
using TMPro; // TextMeshPro를 사용하는 데 필요하다.

public class GameDirector2 : MonoBehaviour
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
        float length = this.flag.transform.position.x - this.car.transform.position.x;
        // this.distance.GetComponent<TextMeshProUGUI>().text = "Distance " + lenght.ToString("F2") + "m";

        // TextMeshPro 컴포넌트 가져오기
        TextMeshProUGUI distanceText = this.distance.GetComponent<TextMeshProUGUI>();

        if (length < 0)
        {
            // 자동차가 목표 깃발 지점을 지나쳤을 경우
            distanceText.text = "목표지점 초과";
        }
        else if (length <= 15.0f)
        {
            // 자동차와 목표 깃발까지의 거리가 0~15 이하인 경우
            distanceText.text = "목표지점까지 거리: " + length.ToString("F2") + " m";
        }
        else
        {
            // 자동차와 목표 깃발까지의 거리 15를 초과한 경우
            distanceText.text = "출발점 미달";
        }
    }
}

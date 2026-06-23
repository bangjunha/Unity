using UnityEngine;

public class ItemGenerator : MonoBehaviour
{
    public GameObject applePrefab;
    public GameObject bombPrefab;
    public GameObject BamsongiPrefab;
    float span = 1.0f;
    float delta = 0;
    //폭탄과 밤송이 비율 변수로 분리
    int bombRatio = 1;
    int bamsongiRatio = 1;
    float speed = -0.03f;

    // 폭탄 비율과 밤송이 비율을 각각 받도록 수정
    public void SetParameter(float span, float speed, int bombRatio, int bamsongiRatio)
    {
        this.span = span;
        this.speed = speed;
        this.bombRatio = bombRatio;
        this.bamsongiRatio = bamsongiRatio;
    }

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.span)
        {
            this.delta = 0;
            GameObject item;
            int dice = Random.Range(1, 11);

            // 주사위 값에 따른 아이템 생성 확률 로직 변경
            if (dice <= this.bombRatio)
            {
                // 폭탄 확률 처리
                item = Instantiate(bombPrefab);
            }
            else if (dice <= this.bombRatio + this.bamsongiRatio) 
            {
                // 폭탄 확률 구간 다음을 밤송이가 차지
                item = Instantiate(BamsongiPrefab);
            }
            else
            {
                // 그 외의 나머지 확률은 사과 생성
                item = Instantiate(applePrefab);
            }
            float x = Random.Range(-1, 2);
            float z = Random.Range(-1, 2);
            item.transform.position = new Vector3(x, 4, z);
            item.GetComponent<ItemController>().dropSpeed = this.speed;
        }
    }
}
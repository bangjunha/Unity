using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    void Start()
    {
        //Player에서 Dest까지의 거리 출력
        MeasureDistance("Dest");
    }

    void Update()
    {
        //매 프레임마다 x 좌표를 0.1f씩 이동
        transform.position += new Vector3(0.1f, 0, 0);

        //매 프레임마다 Dest (2)까지의 거리 출력
        MeasureDistance("Dest (2)");
    }

    void MeasureDistance(string name)
    {
        GameObject target = GameObject.Find(name);

        if (target != null)
        {
            // 1. 방향 벡터 구하기 (종점 - 시점)
            Vector3 direction = target.transform.position - transform.position;

            // 2. 벡터의 길이(거 리) 구하기
            float distance = direction.magnitude;

            Debug.Log(name + "까지의 거리: " + distance);
        }
        else
        {
            Debug.LogWarning(name + " 오브젝트를 찾을 수 없습니다.");
        }
    }
}
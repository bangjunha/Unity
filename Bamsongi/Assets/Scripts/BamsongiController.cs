using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BamsongiController : MonoBehaviour
{
    private bool isHit = false; // 중복 점수 획득 방지용 변수

    public void Shoot(Vector3 dir)
    {
        GetComponent<Rigidbody>().AddForce(dir);
    }

    void OnCollisionEnter(Collision other)
    {
        GetComponent<Rigidbody>().isKinematic = true;
        GetComponent<ParticleSystem>().Play();

        // 부딪힌 오브젝트의 태그가 "Target"이고, 아직 점수를 얻지 않은 상태라면
        if (!isHit && other.gameObject.CompareTag("Target"))
        {
            isHit = true; // 중복 체크 방지

            // 씬에 있는 BamsongiGenerator(감독)를 찾아 점수 증가 함수 호출
            BamsongiGenerator generator = FindAnyObjectByType<BamsongiGenerator>();
            if (generator != null)
            {
                generator.AddScore();
            }
        }
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        // Shoot(new Vector3(0, 200, 2000));
    }
}
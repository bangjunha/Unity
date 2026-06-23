using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // TextMeshPro를 사용하기 위한 네임스페이스

public class BamsongiGenerator : MonoBehaviour
{
    public GameObject bamsongiPrefab;
    public TextMeshProUGUI scoreText; // UI 텍스트 연결 변수

    private int shotCount = 0; // 발사 횟수 카운트
    private int score = 0;     // 점수

    void Start()
    {
        UpdateScoreUI(); // 시작 시 UI 텍스트 초기화
    }

    void Update()
    {
        // 클릭 시 && 발사 횟수가 10회 미만일 때만 작동
        if (Input.GetMouseButtonDown(0) && shotCount < 10) 
        {
            shotCount++; // 발사 횟수 1 증가

            GameObject bamsongi = Instantiate(bamsongiPrefab);
            
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Vector3 worldDir = ray.direction;
            
            bamsongi.GetComponent<BamsongiController>().Shoot(worldDir.normalized * 2000);
        }
    }

    // 과녁에 맞았을 때 점수를 증가시키는 함수
    public void AddScore()
    {
        score += 10;
        UpdateScoreUI();
    }

    // UI 텍스트를 갱신하는 함수
    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "점수 : " + score + " 점";
        }
    }
}
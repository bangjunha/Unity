using UnityEngine;
using TMPro;    // TextMeshPro를 사용할 때는 잊지 않도록 주의!!
using UnityEngine.SceneManagement;

public class GameDirector : MonoBehaviour
{
    GameObject timerText;
    GameObject pointText;
    float time = 40.0f;
    int point = 0;
    GameObject generator;

    public void GetApple()
    {
        this.point += 100;
    }

    public void GetBomb()
    {
        this.point /= 2;
    }

     public void GetBomSongi()
    {
        this.point -= 100;
    }

    void Start()
    {
        this.timerText = GameObject.Find("Time");
        this.pointText = GameObject.Find("Point");
        this.generator = GameObject.Find("ItemGenerator");
    }

    void Update()
    {
        this.time -= Time.deltaTime;

        if (this.time < 0)
        {
            this.time = 0;
            this.generator.GetComponent<ItemGenerator>().SetParameter(10000.0f, 0, 0, 0);
            SceneManager.LoadScene("ClearScene");
        }
        // 남은 시간 구간별 설정
        else if (0 <= this.time && this.time < 8)
        {
            this.generator.GetComponent<ItemGenerator>().SetParameter(0.7f, -0.04f, 2, 1);
        }
        else if (8 <= this.time && this.time < 20)
        {
            this.generator.GetComponent<ItemGenerator>().SetParameter(0.5f, -0.05f, 4, 2);
        }
        else if (20 <= this.time && this.time < 32)
        {
            this.generator.GetComponent<ItemGenerator>().SetParameter(0.8f, -0.04f, 3, 1);
        }
        else if (32 <= this.time && this.time < 40)
        {
            this.generator.GetComponent<ItemGenerator>().SetParameter(1.0f, -0.03f, 1, 1);
        }

        this.timerText.GetComponent<TextMeshProUGUI>().text = this.time.ToString("F1");
        this.pointText.GetComponent<TextMeshProUGUI>().text = this.point.ToString() + " point";
    }
}
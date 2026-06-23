using UnityEngine;
using UnityEngine.InputSystem; //입력을 감지하는데 필요!!
public class NewMonoBehaviourScript : MonoBehaviour
{
    float rotSpeed = 0; //회전 속도

    // 유니티 에디터에서 연결해 줄 오디오와 파티클 변수 선언
    public AudioSource myAudio;
    public ParticleSystem myParticle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //프레임레이트를 60으로 고정한다
        Application.targetFrameRate = 60;
    }

    // Update is called once per frame
    void Update()
    {
        //클릭하면 회전 속도를 설정한다.
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            this.rotSpeed = 100;

            // 룰렛이 회전할 때 오디오와 파티클을 재생한다.
            if (myAudio != null) myAudio.Play();
            if (myParticle != null) myParticle.Play();
        }

        //회전 속도만큼 룰렛을 회전시킨다.
        transform.Rotate(0, 0, this.rotSpeed);

        //룰렛을 감속시킨다
        this.rotSpeed *= 0.96f;
    }
}
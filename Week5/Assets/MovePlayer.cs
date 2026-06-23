using UnityEngine;
using UnityEngine.InputSystem;
public class MovePlayer : MonoBehaviour
{
    AudioSource mAudioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mAudioSource = GetComponent<AudioSource>();
        mAudioSource.playOnAwake = false;
    }
    // Update is called once per frame
    void Update()
    {
        // if (Input.GetKey("up"))
        // {
        //     transform.Translate(Vector3.up * Time.deltaTime);
        //     mAudioSource.Play();
        // }
        // if (Input.GetKey("down"))
        //     transform.Translate(Vector3.down * Time.deltaTime);


        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            transform.Translate(Vector3.up * Time.deltaTime);
            mAudioSource.Play();
        }
        if (Mouse.current.rightButton.wasPressedThisFrame)
            transform.Translate(Vector3.down * Time.deltaTime);

        if (Input.GetKey("right"))
            transform.Translate(Vector3.right * Time.deltaTime);
        
        if (Input.GetKey("left"))
            transform.Translate(Vector3.left * Time.deltaTime);    

        if (Input.GetKey("f"))
            transform.Translate(Vector3.forward * Time.deltaTime);
        
        if (Input.GetKey("b"))
            transform.Translate(Vector3.back * Time.deltaTime);   
        
    }
}

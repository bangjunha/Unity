using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; // 씬 전환 시 반드시 포함.

public class ClearDirector : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame) {
            SceneManager.LoadScene("GameScene");
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Temp Class
public class TitleManager : MonoBehaviour
{
    public void Update()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Scenes/InGame");
            enabled = false;
        }
    }
}
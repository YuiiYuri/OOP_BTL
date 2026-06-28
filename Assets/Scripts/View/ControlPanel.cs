using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlPanel : MonoBehaviour
{
    public void Pause()
    {
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        Time.timeScale = 1f;
    }

    public void SpeedX1()
    {
        Time.timeScale = 1f;
    }

    public void SpeedX2()
    {
        Time.timeScale = 2f;
    }

    public void SpeedX5()
    {
        Time.timeScale = 5f;
    }

    public void ResetSimulation()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitSimulation()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
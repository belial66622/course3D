using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndGame : MonoBehaviour
{
    [SerializeField] GameObject canvas;
    [SerializeField] Button Button;

    private void Start()
    {
        Button.onClick.AddListener(RestartGame);
    }

    private void OnDestroy()
    {
        Button.onClick.RemoveAllListeners();
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void End()
    {
        canvas.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}

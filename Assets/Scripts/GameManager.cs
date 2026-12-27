using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Menyimpan skor dan nyawa, menampilkan UI, serta menentukan menang / kalah.
public class GameManager : MonoBehaviour
{
    [SerializeField] private int lives = 3;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TextMeshProUGUI resultText;

    private int count;
    private int totalPickups;

    public bool IsGameOver { get; private set; }

    private void Start()
    {
        totalPickups = GameObject.FindGameObjectsWithTag("PickUp").Length;
        resultPanel.SetActive(false);
        UpdateUI();
    }

    private void Update()
    {
        // Tekan R kapan saja untuk mengulang permainan.
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void AddPoint()
    {
        count++;
        UpdateUI();
        if (count >= totalPickups) EndGame("You Win!");
    }

    public void LoseLife()
    {
        lives--;
        UpdateUI();
        if (lives <= 0) EndGame("Game Over");
    }

    private void EndGame(string message)
    {
        IsGameOver = true;
        resultText.text = message + "\n<size=50%>Press R to restart</size>";
        resultPanel.SetActive(true);
    }

    private void UpdateUI()
    {
        countText.text = "Count: " + count + " / " + totalPickups;
        livesText.text = "Lives: " + lives;
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private float matchDuration = 240f;
    [SerializeField] private ResultScreen resultScreen;

    public float TimeLeft { get; private set; }
    public bool IsLastMinute => TimeLeft <= 60f;
    public bool MatchEnded { get; private set; }

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        TimeLeft = matchDuration;
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    private void Update()
    {
        if (MatchEnded) return;

        TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
        if (TimeLeft <= 0f) EndByTime();
    }

    private void EndByTime()
    {
        int playerTowers = CountTowers(Team.Player);
        int enemyTowers = CountTowers(Team.Enemy);
        if (playerTowers != enemyTowers)
        {
            EndMatch(playerTowers > enemyTowers ? Team.Player : Team.Enemy);
            return;
        }

        float playerHp = TotalHealth(Team.Player);
        float enemyHp = TotalHealth(Team.Enemy);
        if (!Mathf.Approximately(playerHp, enemyHp))
        {
            EndMatch(playerHp > enemyHp ? Team.Player : Team.Enemy);
            return;
        }

        EndMatch(null);
    }

    private static int CountTowers(Team team)
    {
        int count = 0;
        foreach (var h in Health.All)
            if (!h.IsDead && h.Team == team && h.Type == TargetType.Building) count++;
        return count;
    }

    private static float TotalHealth(Team team)
    {
        float total = 0f;
        foreach (var h in Health.All)
            if (!h.IsDead && h.Team == team && h.Type == TargetType.Building) total += h.Current;
        return total;
    }

    public void EndMatch(Team? winner)
    {
        if (MatchEnded) return;
        MatchEnded = true;

        MatchResult result = winner == null ? MatchResult.Draw
                           : winner == Team.Player ? MatchResult.Victory : MatchResult.Defeat;
        int destroyed = Mathf.Clamp(3 - CountTowers(Team.Enemy), 0, 3);
        int stars = result == MatchResult.Victory ? Mathf.Max(1, destroyed) : destroyed;
        string sub = "Enemy towers destroyed: " + destroyed + " / 3";

        if (resultScreen != null)
        {
            resultScreen.Show(result, stars, sub);
        }
        else
        {
            if (resultText != null)
                resultText.text = result == MatchResult.Draw ? "DRAW" : result == MatchResult.Victory ? "VICTORY" : "DEFEAT";
            if (resultPanel != null) resultPanel.SetActive(true);
        }

        if (winner == Team.Player) GameAudio.Victory();
        else if (winner == Team.Enemy) GameAudio.Defeat();
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
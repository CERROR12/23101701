using UnityEngine;
using TMPro;

public class ShootingRangeManager : MonoBehaviour
{
    public enum Difficulty { None, Easy, Normal, Hard }

    [Header("프리팹 및 스폰 위치")]
    public GameObject enemyPrefab;
    public Transform[] frontSpawnPoints; // 앞쪽 3줄 (쉬움, 보통)
    public Transform[] backSpawnPoints;  // 뒤쪽 2줄 (어려움)

    [Header("게임 규칙 설정")]
    public int targetKillCount = 10;     // 목표 처치 수 (10명)
    public float spawnDelay = 0.8f;      // 다음 적 스폰 대기 시간
    public float easyRandomRange = 3f;   // 쉬움 모드 랜덤 좌우 폭

    [Header("타이머 및 최단 기록 UI")]
    public TextMeshProUGUI timerText;       // 현재 경과 시간 텍스트
    public TextMeshProUGUI easyBestText;    // 쉬움 최단 기록 텍스트
    public TextMeshProUGUI normalBestText;  // 보통 최단 기록 텍스트
    public TextMeshProUGUI hardBestText;    // 어려움 최단 기록 텍스트
    public TextMeshProUGUI statusText;      // 진행 상태 텍스트 (선택)

    private Difficulty currentDifficulty = Difficulty.None;
    private int currentKills = 0;
    private bool isGameActive = false;
    private GameObject currentEnemy;

    // 타이머 및 최고 기록 변수
    private float elapsedTime = 0f;
    private float bestEasyTime = float.MaxValue;
    private float bestNormalTime = float.MaxValue;
    private float bestHardTime = float.MaxValue;

    void Start()
    {
        LoadBestRecords();
        UpdateTimerUI();
        UpdateBestRecordUI();
    }

    void Update()
    {
        // 게임이 진행 중일 때만 타이머 증가
        if (isGameActive)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    // --- 버튼 3개에 연결할 함수들 (누를 때마다 타이머 0초 초기화) ---
    public void StartEasyMode()
    {
        StartGame(Difficulty.Easy);
    }

    public void StartNormalMode()
    {
        StartGame(Difficulty.Normal);
    }

    public void StartHardMode()
    {
        StartGame(Difficulty.Hard);
    }

    private void StartGame(Difficulty difficulty)
    {
        CancelInvoke(nameof(SpawnNextEnemy));
        if (currentEnemy != null)
        {
            Destroy(currentEnemy);
        }

        currentDifficulty = difficulty;
        currentKills = 0;
        elapsedTime = 0f; // 타이머 초기화
        isGameActive = true;

        UpdateTimerUI();
        UpdateStatusUI($"START ({difficulty}) - 0 / {targetKillCount}");
        SpawnNextEnemy();
    }

    private void SpawnNextEnemy()
    {
        if (!isGameActive) return;

        Transform chosenPoint = null;
        bool shouldMove = false;
        Vector3 spawnPosition = Vector3.zero;

        switch (currentDifficulty)
        {
            case Difficulty.Easy:
                chosenPoint = frontSpawnPoints[Random.Range(0, frontSpawnPoints.Length)];
                shouldMove = false;
                float randomOffset = Random.Range(-easyRandomRange, easyRandomRange);
                spawnPosition = chosenPoint.position + chosenPoint.right * randomOffset;
                break;

            case Difficulty.Normal:
                chosenPoint = frontSpawnPoints[Random.Range(0, frontSpawnPoints.Length)];
                shouldMove = true;
                spawnPosition = chosenPoint.position;
                break;

            case Difficulty.Hard:
                chosenPoint = backSpawnPoints[Random.Range(0, backSpawnPoints.Length)];
                shouldMove = true;
                spawnPosition = chosenPoint.position;
                break;
        }

        currentEnemy = Instantiate(enemyPrefab, spawnPosition, chosenPoint.rotation);
        EnemyTarget targetScript = currentEnemy.GetComponent<EnemyTarget>();
        if (targetScript != null)
        {
            targetScript.Setup(this, shouldMove);
        }
    }

    public void OnEnemyKilled()
    {
        if (!isGameActive) return;

        currentKills++;
        UpdateStatusUI($"KILL ({currentDifficulty}) - {currentKills} / {targetKillCount}");

        if (currentKills >= targetKillCount)
        {
            EndGame();
        }
        else
        {
            Invoke(nameof(SpawnNextEnemy), spawnDelay);
        }
    }

    private void EndGame()
    {
        isGameActive = false; // 타이머 정지
        CheckAndSaveBestRecord(currentDifficulty, elapsedTime);
        UpdateStatusUI($"CLEAR! ({elapsedTime:F2}s)");
        currentDifficulty = Difficulty.None;
    }

    // --- 최단 기록 비교 및 저장 ---
    private void CheckAndSaveBestRecord(Difficulty difficulty, float clearTime)
    {
        switch (difficulty)
        {
            case Difficulty.Easy:
                if (clearTime < bestEasyTime)
                {
                    bestEasyTime = clearTime;
                    PlayerPrefs.SetFloat("BestTime_Easy", bestEasyTime);
                }
                break;

            case Difficulty.Normal:
                if (clearTime < bestNormalTime)
                {
                    bestNormalTime = clearTime;
                    PlayerPrefs.SetFloat("BestTime_Normal", bestNormalTime);
                }
                break;

            case Difficulty.Hard:
                if (clearTime < bestHardTime)
                {
                    bestHardTime = clearTime;
                    PlayerPrefs.SetFloat("BestTime_Hard", bestHardTime);
                }
                break;
        }

        PlayerPrefs.Save();
        UpdateBestRecordUI();
    }

    private void LoadBestRecords()
    {
        bestEasyTime = PlayerPrefs.GetFloat("BestTime_Easy", float.MaxValue);
        bestNormalTime = PlayerPrefs.GetFloat("BestTime_Normal", float.MaxValue);
        bestHardTime = PlayerPrefs.GetFloat("BestTime_Hard", float.MaxValue);
    }

    // --- UI 텍스트 갱신 ---
    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = $"TIME : {elapsedTime:F2}s";
        }
    }

    private void UpdateBestRecordUI()
    {
        if (easyBestText != null)
            easyBestText.text = bestEasyTime < float.MaxValue ? $"EASY BEST : {bestEasyTime:F2}s" : "EASY BEST : --.--s";

        if (normalBestText != null)
            normalBestText.text = bestNormalTime < float.MaxValue ? $"NORMAL BEST : {bestNormalTime:F2}s" : "NORMAL BEST : --.--s";

        if (hardBestText != null)
            hardBestText.text = bestHardTime < float.MaxValue ? $"HARD BEST : {bestHardTime:F2}s" : "HARD BEST : --.--s";
    }

    private void UpdateStatusUI(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
        Debug.Log(message);
    }

    // (선택 사항) 기록 전체 초기화 버튼에 연결할 수 있는 함수
    public void ResetAllRecords()
    {
        PlayerPrefs.DeleteKey("BestTime_Easy");
        PlayerPrefs.DeleteKey("BestTime_Normal");
        PlayerPrefs.DeleteKey("BestTime_Hard");
        bestEasyTime = float.MaxValue;
        bestNormalTime = float.MaxValue;
        bestHardTime = float.MaxValue;
        UpdateBestRecordUI();
    }
}
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private LevelDatabase levelDatabase;
    [SerializeField] private bool IsEnableCheat;
    [SerializeField] private int level_Index;
    [SerializeField] private GameObject moneyUI;
    [SerializeField] private int startingMoney = 300;
    [SerializeField] private int moneyPerLevel = 10;
    [SerializeField] private float moneyAnimationDuration = 0.4f;

    private GameObject currentLevelInstance;
    private int currentLevelIndex = -1;
    private int currentMoney;
    private TMP_Text moneyText;
    private Text legacyMoneyText;
    private Coroutine moneyAnimation;

    private void Start()
    {
        CacheMoneyUI();
        currentMoney = startingMoney;
        UpdateMoneyUI(currentMoney);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBackground();
        }

        LoadLevel(IsEnableCheat ? level_Index : 0);
    }

    public void CompleteCurrentLevel()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayContinueButtonEffect();
        }

        if (levelDatabase == null || levelDatabase.levels == null)
        {
            Debug.LogError("Cannot load the next level because the LevelDatabase is missing.");
            return;
        }

        IncreaseMoney(moneyPerLevel);

        LoadLevel(currentLevelIndex + 1);
    }

    private void CacheMoneyUI()
    {
        if (moneyUI == null)
        {
            return;
        }

        moneyText = moneyUI.GetComponentInChildren<TMP_Text>(true);

        if (moneyText == null)
        {
            legacyMoneyText = moneyUI.GetComponentInChildren<Text>(true);
        }
    }

    private void IncreaseMoney(int amount)
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayAddMoneyEffect();
        }

        int targetMoney = currentMoney + amount;

        if (moneyAnimation != null)
        {
            StopCoroutine(moneyAnimation);
        }

        moneyAnimation = StartCoroutine(AnimateMoney(currentMoney, targetMoney));
        currentMoney = targetMoney;
    }

    private IEnumerator AnimateMoney(int fromValue, int toValue)
    {
        if (moneyAnimationDuration <= 0f)
        {
            UpdateMoneyUI(toValue);
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < moneyAnimationDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / moneyAnimationDuration);
            int displayedMoney = Mathf.RoundToInt(Mathf.Lerp(fromValue, toValue, progress));
            UpdateMoneyUI(displayedMoney);
            yield return null;
        }

        UpdateMoneyUI(toValue);
        moneyAnimation = null;
    }

    private void UpdateMoneyUI(int value)
    {
        if (moneyText != null)
        {
            moneyText.text = value.ToString();
        }
        else if (legacyMoneyText != null)
        {
            legacyMoneyText.text = value.ToString();
        }
    }

    private void LoadLevel(int levelIndex)
    {
        if (levelDatabase == null)
        {
            Debug.LogError("LevelDatabase has not been assigned to GameManager.");
            return;
        }

        if (levelDatabase.levels == null || levelDatabase.levels.Count == 0)
        {
            Debug.LogError("LevelDatabase does not contain any levels.");
            return;
        }

        if (levelIndex < 0 || levelIndex >= levelDatabase.levels.Count)
        {
            Debug.Log("All levels have been completed.");
            return;
        }

        LevelData levelData = levelDatabase.levels[levelIndex];

        if (levelData == null || levelData.levelPrefab == null)
        {
            Debug.LogError($"Level at index {levelIndex} does not have a valid prefab.");
            return;
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBackground();
        }

        if (currentLevelInstance != null)
        {
            Destroy(currentLevelInstance);
        }

        currentLevelInstance = Instantiate(levelData.levelPrefab, this.gameObject.transform);
        currentLevelIndex = levelIndex;
    }
}

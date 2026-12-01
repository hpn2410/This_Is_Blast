using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private LevelDatabase levelDatabase;
    [SerializeField] private bool IsEnableCheat;
    [SerializeField] private int level_Index;

    private GameObject currentLevelInstance;
    private int currentLevelIndex = -1;

    private void Start()
    {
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

        LoadLevel(currentLevelIndex + 1);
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

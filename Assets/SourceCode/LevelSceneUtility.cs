using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelSceneUtility
{
    public static bool IsLevelAvailable(int levelID)
    {
        return ResolveLevelSceneName(levelID, null) != null;
    }

    public static bool IsLevelAvailable(int levelID, IList<string> configuredNames)
    {
        return ResolveLevelSceneName(levelID, configuredNames) != null;
    }

    public static string ResolveLevelSceneName(int levelID)
    {
        return ResolveLevelSceneName(levelID, null);
    }

    public static string ResolveLevelSceneName(int levelID, IList<string> configuredNames)
    {
        if (levelID <= 0)
            return null;

        int sceneIndex = levelID - 1;
        if (configuredNames != null &&
            sceneIndex >= 0 &&
            sceneIndex < configuredNames.Count &&
            !string.IsNullOrWhiteSpace(configuredNames[sceneIndex]))
        {
            string configuredName = configuredNames[sceneIndex].Trim();
            if (Application.CanStreamedLevelBeLoaded(configuredName))
                return configuredName;
        }

        string[] candidates =
        {
            "Level " + levelID,
            "lv" + levelID,
            "LV" + levelID,
            "Lv" + levelID,
            "Level" + levelID,
            "level " + levelID
        };

        for (int i = 0; i < candidates.Length; i++)
        {
            if (Application.CanStreamedLevelBeLoaded(candidates[i]))
                return candidates[i];
        }

        return null;
    }

    public static bool TryGetLevelNumber(string sceneName, out int levelID)
    {
        levelID = 0;
        if (string.IsNullOrWhiteSpace(sceneName))
            return false;

        string suffix;
        if (sceneName.StartsWith("Level", StringComparison.OrdinalIgnoreCase))
            suffix = sceneName.Substring("Level".Length).Trim();
        else if (sceneName.StartsWith("lv", StringComparison.OrdinalIgnoreCase))
            suffix = sceneName.Substring(2).Trim();
        else
            return false;

        return int.TryParse(suffix, out levelID) && levelID > 0;
    }
}

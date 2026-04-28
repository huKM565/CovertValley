using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public List<int> levelStars = new List<int>();
    public List<bool> levelDeaths = new List<bool>();

    public int GetStars(int level)
    {
        int index = level - 1;
        if (index < 0 || index >= levelStars.Count) return 0;
        return levelStars[index];
    }

    public void SetStars(int level, int stars)
    {
        int index = level - 1;
        while (levelStars.Count <= index)
            levelStars.Add(0);
        levelStars[index] = stars;
    }

    public bool GetDied(int level)
    {
        int index = level - 1;
        if (index < 0 || index >= levelDeaths.Count) return false;
        return levelDeaths[index];
    }

    public void SetDied(int level, bool died)
    {
        int index = level - 1;
        while (levelDeaths.Count <= index)
            levelDeaths.Add(false);
        levelDeaths[index] = died;
    }
}

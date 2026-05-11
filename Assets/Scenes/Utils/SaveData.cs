using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public List<int> levelStars = new List<int>();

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
}

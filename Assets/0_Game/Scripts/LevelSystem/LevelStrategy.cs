using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Level System/Level Strategy")]
public class LevelStrategy : ScriptableObject
{
    public List<LevelSetup> levelSetups;
    public float baseExperience = 100f;
    public float experienceRatePerLevel = .2f;
    public float experienceIncreasePerTap = 10f;

    public float GetRequiredExperienceToLevelUp(int level)
    {
        if (level == 1)
            return 0;

        LevelSetup levelSetup = levelSetups.Find(levelSetup => levelSetup.level == level);

        if (levelSetup != null)
        {
            return levelSetup.requiredExperience;
        }

        return CalculateRequiredExperience(level);
    }

    public int CalculateLevel(float experience)
    {
        if (experience == 0)
        {
            return 1;
        }

        List<LevelSetup> foundLevelSetups = levelSetups.FindAll(levelSetup => experience <= levelSetup.requiredExperience);

        if (foundLevelSetups.Count != 0)
        {
            BasicComparer comparer = new BasicComparer();

            foundLevelSetups.Sort((prev, cur) => comparer.Compare(prev.requiredExperience, cur.requiredExperience));
            return foundLevelSetups[0].level;
        }

        float notRoundedLevelValue = Mathf.Log(2, experience) * .2f;

        return Mathf.CeilToInt(notRoundedLevelValue);
    }

    float CalculateRequiredExperience(int level)
    {
        float requiredExperience = Mathf.Pow(level / .05f, 2);

        return requiredExperience;
    }
}

[System.Serializable]
public class LevelSetup
{
    public int level;
    public int requiredExperience;
}

public class BasicComparer : Comparer<int>
{
    public override int Compare(int x, int y)
    {
        return x.CompareTo(y);
    }
}

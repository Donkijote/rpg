using UnityEngine;

namespace RPG.Stats
{
    [CreateAssetMenu(fileName = "Progression", menuName = "Stats/New Progression", order = 0)]
    public class Progression : ScriptableObject
    {
        [SerializeField] ProgressionCharacterClass[] characterClasses = null;

        public float GetStat(Stat stat, CharacterClass characterClass, int level)
        {
            foreach (ProgressionCharacterClass item in characterClasses)
            {
                if (item.characterClass != characterClass) continue;

                foreach (ProgressionStat progressionStat in item.stats)
                {
                    if (progressionStat.stat != stat) continue;

                    if (progressionStat.levels.Length < level) continue;

                    return progressionStat.levels[level - 1];

                }
            }

            return 0;
        }

        [System.Serializable]
        class ProgressionCharacterClass
        {
            [SerializeField] public CharacterClass characterClass;
            // [SerializeField] public float[] health;
            [SerializeField] public ProgressionStat[] stats;

        }

        [System.Serializable]
        class ProgressionStat
        {
            [SerializeField] public Stat stat;
            [SerializeField] public float[] levels;

        }

    }
}
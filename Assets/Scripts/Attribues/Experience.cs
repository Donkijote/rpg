using Newtonsoft.Json.Linq;

using RPG.Saving;

using UnityEngine;

namespace RPG.Attribues
{
    public class Experience : MonoBehaviour, IJsonSavable
    {

        [SerializeField] float experiencePoints = 0;

        public void GainExperience(float experience)
        {
            experiencePoints += experience;
        }

        public float GetExperiencePoints() { return experiencePoints; }

        public JToken CaptureAsJToken()
        {
            return JToken.FromObject(experiencePoints);
        }

        public void RestoreFromJToken(JToken state)
        {
            experiencePoints = state.ToObject<float>();
        }
    }
}
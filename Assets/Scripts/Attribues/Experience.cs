using UnityEngine;

namespace RPG.Attribues
{
    public class Experience : MonoBehaviour
    {

        [SerializeField] float experiencePoints = 0;


        public void GainExperience(float experience)
        {
            experiencePoints += experience;
        }
    }
}
using System;

using TMPro;

using UnityEngine;

namespace RPG.Attribues
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class ExperienceDisplay : MonoBehaviour
    {

        Experience experience;

        private void Awake()
        {
            experience = GameObject.FindWithTag("Player").GetComponent<Experience>();
        }

        private void Update()
        {
            GetComponent<TextMeshProUGUI>().text = String.Format("{0:0}", experience.GetExperiencePoints());
        }
    }
}
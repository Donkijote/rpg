using System;

using RPG.Attributes;

using TMPro;

using UnityEngine;

namespace RPG.Attribues
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class HealthDisplay : MonoBehaviour
    {
        Health health;

        private void Awake()
        {
            health = GameObject.FindWithTag("Player").GetComponent<Health>();
        }

        void Update()
        {
            GetComponent<TextMeshProUGUI>().text = String.Format("{0:0}/{1:0}", health.GetHealthPoints(), health.GetMaxHealthPoints());
        }
    }
}
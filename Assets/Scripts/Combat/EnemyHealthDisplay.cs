using System;

using TMPro;

using UnityEngine;

namespace RPG.Combat
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class EnemyHealthDisplay : MonoBehaviour
    {
        Fighter fighter;

        private void Awake()
        {
            fighter = GameObject.FindWithTag("Player").GetComponent<Fighter>();
        }

        void Update()
        {
            if (fighter.GetTarget() == null)
            {
                GetComponent<TextMeshProUGUI>().text = "N/A";
            }
            else
            {
                GetComponent<TextMeshProUGUI>().text = String.Format("{0:0}%", fighter.GetTarget().GetPercentage());
            }
        }
    }
}
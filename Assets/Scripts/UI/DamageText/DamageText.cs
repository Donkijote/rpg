using System.Globalization;
using TMPro;
using UnityEngine;

namespace RPG.UI.DamageText
{
    public class DamageText : MonoBehaviour
    {
        public void DestroyText()
        {
            Destroy(gameObject);
        }

        public void SetValue(float value)
        {
            GetComponent<TextMeshPro>().text = string.Format(CultureInfo.InvariantCulture, "{0:0.0}", value);
        }
    }
}
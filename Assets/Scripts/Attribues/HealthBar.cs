using UnityEngine;

namespace RPG.Attributes
{
    public class HealthBar : MonoBehaviour
    {
        [SerializeField] private Health health;
        [SerializeField] private RectTransform foreground;
        [SerializeField] private Canvas canvas;

        private void Update()
        {
            var fraction = health.GetFraction();
            if (Mathf.Approximately(fraction, 0) || Mathf.Approximately(fraction, 1))
            {
                canvas.enabled = false;
                return;
            }

            canvas.enabled = true;
            foreground.localScale = new Vector3(fraction, 1, 1);
        }
    }
}
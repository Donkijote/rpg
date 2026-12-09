using RPG.Saving;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RPG.SceneManagement
{
    [RequireComponent(typeof(JsonSavingSystem))]
    [RequireComponent(typeof(Fader))]
    public class SavingWrapper : MonoBehaviour
    {
        const string defaultSaveFile = "save";
        [SerializeField] float fadeInTime = 1f;

       IEnumerator Start()
        {
            Fader fader = GetComponent<Fader>();
            Debug.Log($"Fader: {fader.name}");
            yield return fader.FadeOut(0.2f);
            Debug.Log($"Faded out");
            yield return GetComponent<JsonSavingSystem>().LoadLastScene(defaultSaveFile);
            Debug.Log($"Loaded last scene");            
            Debug.Log($"Fading in");
            yield return fader.FadeIn(fadeInTime);
            Debug.Log($"Faded in");
        }

        private void Update()
        {
            if (Keyboard.current.lKey.wasPressedThisFrame)
            {
                Load();
            }
            else if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                Save();
            }
        }

        public void Save()
        {
            GetComponent<JsonSavingSystem>().Save(defaultSaveFile);
        }

        public void Load()
        {
            GetComponent<JsonSavingSystem>().Load(defaultSaveFile);
        }
    }

}
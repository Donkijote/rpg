using System.Collections;

using RPG.Saving;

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

        private void Awake()
        {
            StartCoroutine(LoadLastScene());
        }

        IEnumerator LoadLastScene()
        {
            yield return GetComponent<JsonSavingSystem>().LoadLastScene(defaultSaveFile);
            Fader fader = GetComponent<Fader>();
            yield return fader.FadeOut(0.2f);
            yield return fader.FadeIn(fadeInTime);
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
            else if (Keyboard.current.deleteKey.wasPressedThisFrame)
            {
                Delete();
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

        public void Delete()
        {
            GetComponent<JsonSavingSystem>().Delete(defaultSaveFile);
        }
    }

}
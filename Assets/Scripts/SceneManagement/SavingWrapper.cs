using RPG.Saving;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RPG.SceneManagement
{
    [RequireComponent(typeof(SavingSystem))]
    public class SavingWrapper : MonoBehaviour
    {
        const string defaultSaveFile = "save";

        // Update is called once per frame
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

        private void Save()
        {
            GetComponent<SavingSystem>().Save(defaultSaveFile);
        }

        private void Load()
        {
            GetComponent<SavingSystem>().Load(defaultSaveFile);
        }
    }

}
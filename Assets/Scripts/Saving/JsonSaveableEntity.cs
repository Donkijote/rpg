using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RPG.Saving
{
    [ExecuteAlways]
    public class JsonSaveableEntity : MonoBehaviour
    {
        [SerializeField] string uniqueIdentifier = "";

        static Dictionary<string, JsonSaveableEntity> globalLookup = new Dictionary<string, JsonSaveableEntity>();

        public string GetUniqueIdentifier()
        {
            return uniqueIdentifier;
        }

        public JToken CaptureAsJtoken()
        {
            JObject state = new JObject();
            IDictionary<string, JToken> stateDictionary = state;
            foreach (IJsonSavable savable in GetComponents<IJsonSavable>())
            {
                JToken token = savable.CaptureAsJToken();
                string component = savable.GetType().ToString();
                Debug.Log($"{name} Capture {component} = {token}");
                stateDictionary[savable.GetType().ToString()] = token;
            }
            return state;
        }

        public void RestoreFromJToken(JToken tokenState)
        {
            JObject state = tokenState.ToObject<JObject>();
            IDictionary<string, JToken> stateDictionary = state;

            foreach (IJsonSavable savable in GetComponents<IJsonSavable>())
            {
                string component = savable.GetType().ToString();
                if (stateDictionary.ContainsKey(component))
                {
                    JToken componentState = stateDictionary[component];
                    Debug.Log($"{name} Restore {component} => {componentState}");
                    savable.RestoreFromJToken(componentState);
                }
            }
        }

        #if UNITY_EDITOR
        private void Update()
        {
            if (Application.IsPlaying(gameObject)) return;
            if (string.IsNullOrEmpty(gameObject.scene.path)) return;

            SerializedObject serializedObject = new SerializedObject(this);
            SerializedProperty property = serializedObject.FindProperty("uniqueIdentifier");

            if (string.IsNullOrEmpty(property.stringValue) || !IsUnique(property.stringValue))
            {
                property.stringValue = System.Guid.NewGuid().ToString();
                serializedObject.ApplyModifiedProperties();
            }

            globalLookup[property.stringValue] = this;
        }
        #endif

        private bool IsUnique(string stringValue)
        {
            if (!globalLookup.ContainsKey(stringValue)) return true;

            if(globalLookup[stringValue] == this) return true;

            if(globalLookup[stringValue] == null)
            {
                globalLookup.Remove(stringValue);
                return true;
            }

            if(globalLookup[stringValue].GetUniqueIdentifier() != stringValue)
            {
                globalLookup.Remove(stringValue);
                return true;
            }

            return false;
        }
    }
}

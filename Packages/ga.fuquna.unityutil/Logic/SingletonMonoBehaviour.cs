using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityUtil
{
    public class SingletonMonoBehaviour<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;
        
        // ReSharper disable once StaticMemberInGenericType
        private static bool _first = true;

        static SingletonMonoBehaviour()
        {
            SingletonMonoBehaviourResetRegistry.Register(ResetStaticFields);
        }
        
        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<T>();

                    if (_instance == null)
                    {
                        Debug.LogError($"{typeof(T)} is nothing");
                    }
                }

                return _instance;
            }
        }
        
        public static T GetInstance()
        {
            if (_first && _instance == null)
            {
                _first = false;
                _instance = FindFirstObjectByType<T>();
            }
            return _instance;
        }
        
        public static void ResetStaticFields()
        {
            _instance = null;
            _first = true;
        }

        protected virtual void OnDestroy()
        {
            if (_instance == this)
            {
                ResetStaticFields();
            }
        }
    }

    public static class SingletonMonoBehaviourResetRegistry
    {
        private static readonly HashSet<Action> ResetActions = new();

        internal static void Register(Action resetAction)
        {
            ResetActions.Add(resetAction);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            foreach (var resetAction in ResetActions)
            {
                resetAction();
            }
        }
    }
}
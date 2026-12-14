using System.Collections.Generic;
using UnityEngine;

namespace GameObjectActivationManagers
{
    public abstract class GameObjectActivationManager : MonoBehaviour, IInitializable
    {
        [SerializeField] private bool activeOnStart = false;

        // NOTE:
        // Initialize "GameObjects" property in Initialize method.
        public IReadOnlyList<GameObject> GameObjects   { get; protected set; }
        public bool                      IsInitialized { get; protected set; }

        public abstract bool Initialize();

        // NOTE:
        // Deactivating this GameObject or its ancestors also deactivates this manager.
        // Use this to exclude them from the targets.
        protected bool IsSelfOrAncestor(GameObject target)
        {
            return transform.IsChildOf(target.transform);
        }

        protected virtual void Start()
        {
            if (!IsInitialized)
            {
                Initialize();
            }

            SetActive(activeOnStart);
        }

        public void SetActive(bool value)
        {
            if (!IsInitialized)
            {
                Initialize();
            }

            if (GameObjects == null)
            {
                return;
            }

            foreach (var gameObject in GameObjects)
            {
                if (gameObject != null)
                {
                    gameObject.SetActive(value);
                }
            }
        }
    }
}
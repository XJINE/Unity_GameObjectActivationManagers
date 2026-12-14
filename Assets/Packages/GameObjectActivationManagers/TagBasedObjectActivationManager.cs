using System;
using System.Linq;
using UnityEngine;

namespace GameObjectActivationManagers
{
    public class TagBasedObjectActivationManager : GameObjectActivationManager
    {
        [SerializeField]
        private string targetTag;
        public  string TargetTag => targetTag;

        public override bool Initialize()
        {
            if (string.IsNullOrEmpty(targetTag))
            {
                Debug.LogWarning($"{nameof(TagBasedObjectActivationManager)}: {nameof(targetTag)} is not set.", this);

                GameObjects   = Array.Empty<GameObject>();
                IsInitialized = false;

                return false;
            }

            // NOTE:
            // GameObject.FindGameObjectsWithTag cannot find inactive GameObjects.
            GameObjects = FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                         .Select(transform => transform.gameObject)
                         .Where(gameObject => gameObject.CompareTag(targetTag) && !IsSelfOrAncestor(gameObject))
                         .OrderBy(gameObject => gameObject.name)
                         .ToList().AsReadOnly();

            IsInitialized = true;

            return true;
        }
    }
}
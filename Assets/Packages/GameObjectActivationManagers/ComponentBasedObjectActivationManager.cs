using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace GameObjectActivationManagers
{
    public abstract class ComponentBasedObjectActivationManager<T> : GameObjectActivationManager where T : Component
    {
        public IReadOnlyList<T> Components { get; protected set; }

        public override bool Initialize()
        {
            Components = FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                        .Where(component => !IsSelfOrAncestor(component.gameObject))
                        .OrderBy(component => component.gameObject.name)
                        .ToList().AsReadOnly();

            // NOTE:
            // A GameObject may have multiple T components.
            GameObjects = Components.Select(component => component.gameObject).Distinct().ToList().AsReadOnly();

            IsInitialized = true;
            return true;
        }
    }
}
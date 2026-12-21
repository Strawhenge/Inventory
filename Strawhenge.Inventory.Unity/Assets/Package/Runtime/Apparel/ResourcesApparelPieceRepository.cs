using FunctionalUtilities;
using Strawhenge.Inventory.Apparel;
using Strawhenge.Inventory.Unity.Apparel.ApparelPieceData;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Strawhenge.Inventory.Unity.Apparel
{
    public class ResourcesApparelPieceRepository : IApparelPieceRepository
    {
        static ResourcesApparelPieceRepository _instance;

        [Obsolete("Use `Create` instead.")]
        public static ResourcesApparelPieceRepository GetOrCreateInstance()
        {
            _instance ??= Create(string.Empty);
            return _instance;
        }

        public static ResourcesApparelPieceRepository Create(string resourcesPath)
        {
            var apparelPieces = Resources
                .LoadAll<ApparelPieceScriptableObject>(resourcesPath ?? string.Empty);

            if (apparelPieces.Length == 0)
                Debug.LogWarning($"No apparel pieces found in Resources path '{resourcesPath}'.");
            
            var apparelPiecesByName = new Dictionary<string, ApparelPieceScriptableObject>();
            foreach (var apparelPiece in apparelPieces)
            {
                if (apparelPiecesByName.ContainsKey(apparelPiece.name))
                    Debug.LogWarning($"Duplicate apparel pieces named '{apparelPiece.name}'.", apparelPiece);

                apparelPiecesByName[apparelPiece.name] = apparelPiece;
            }

            return new ResourcesApparelPieceRepository(apparelPiecesByName);
        }

        readonly Dictionary<string, ApparelPieceScriptableObject> _apparelPiecesByName;

        ResourcesApparelPieceRepository(Dictionary<string, ApparelPieceScriptableObject> apparelPiecesByName)
        {
            _apparelPiecesByName = apparelPiecesByName;
        }

        public Maybe<ApparelPiece> FindByName(string name)
        {
            return _apparelPiecesByName
                .MaybeGetValue(name)
                .Map(x => x.ToApparelPiece());
        }
    }
}
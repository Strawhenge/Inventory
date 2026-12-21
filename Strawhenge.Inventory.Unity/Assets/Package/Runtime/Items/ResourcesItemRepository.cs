using FunctionalUtilities;
using Strawhenge.Inventory.Items;
using Strawhenge.Inventory.Unity.Items.ItemData;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Strawhenge.Inventory.Unity.Items
{
    public class ResourcesItemRepository : IItemRepository
    {
        static ResourcesItemRepository _instance;

        [Obsolete("Use `Create` instead.")]
        public static ResourcesItemRepository GetOrCreateInstance()
        {
            _instance ??= Create(string.Empty);
            return _instance;
        }

        public static ResourcesItemRepository Create(string resourcesPath)
        {
            var items = Resources.LoadAll<ItemScriptableObject>(resourcesPath ?? string.Empty);

            if (items.Length == 0)
                Debug.LogWarning($"No items found in Resources path '{resourcesPath}'.");

            var itemsByName = new Dictionary<string, ItemScriptableObject>();
            foreach (var item in items)
            {
                if (itemsByName.ContainsKey(item.name))
                    Debug.LogWarning($"Duplicate item named '{item.name}'.", item);

                itemsByName[item.name] = item;
            }

            return new ResourcesItemRepository(itemsByName);
        }

        readonly Dictionary<string, ItemScriptableObject> _itemsByName;

        ResourcesItemRepository(Dictionary<string, ItemScriptableObject> itemsByName)
        {
            _itemsByName = itemsByName;
        }

        public Maybe<Item> FindByName(string name)
        {
            return _itemsByName
                .MaybeGetValue(name)
                .Map(x => x.ToItem());
        }
    }
}
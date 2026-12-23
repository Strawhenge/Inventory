using Strawhenge.Common.Unity.Serialization.SerializedSource;
using Strawhenge.Inventory.Effects;
using Strawhenge.Inventory.Unity.Effects;
using Strawhenge.Inventory.Unity.Items.ConsumeAnimationSettings;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Strawhenge.Inventory.Unity.Items.ConsumableData
{
    [CreateAssetMenu(menuName = "Strawhenge/Inventory/Consumable")]
    public class ConsumableDataScriptableObject : ScriptableObject, IConsumableData
    {
        [SerializeField] SerializedSource<
            IConsumeAnimationSettings,
            SerializedConsumeAnimationSettings,
            ConsumeAnimationSettingsScriptableObject> _animationSettings;

        [SerializeField] EffectScriptableObject[] _effects;

        public IConsumeAnimationSettings AnimationSettings =>
            _animationSettings
                .GetValueOrDefault(() => NullConsumeAnimationSettings.Instance);

        public IEnumerable<EffectData> Effects => _effects.Select(x => x.Data);
    }
}
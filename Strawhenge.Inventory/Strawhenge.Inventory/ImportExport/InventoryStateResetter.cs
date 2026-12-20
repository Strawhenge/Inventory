using Strawhenge.Common.Logging;

namespace Strawhenge.Inventory.ImportExport
{
    class InventoryStateResetter
    {
        readonly Inventory _inventory;
        readonly ILogger _logger;

        public InventoryStateResetter(Inventory inventory, ILogger logger)
        {
            _inventory = inventory;
            _logger = logger;
        }

        public void Reset()
        {
            _inventory.Interrupt();
            _logger.LogInformation("Resetting inventory...");

            ResetItems();
            ResetApparel();
        }

        void ResetItems()
        {
            _inventory.Hands.ItemInLeftHand.Do(x => x.Discard());
            _inventory.Hands.ItemInRightHand.Do(x => x.Discard());

            foreach (var inventoryHolster in _inventory.Holsters)
                inventoryHolster.CurrentItem.Do(x => x.Discard());

            foreach (var item in _inventory.StoredItems.Items)
                item.Discard();
        }

        void ResetApparel()
        {
            foreach (var apparelSlot in _inventory.ApparelSlots)
                apparelSlot.CurrentPiece.Do(x => x.Discard());
        }
    }
}
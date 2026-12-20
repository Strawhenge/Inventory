using System;
using Strawhenge.Inventory.Effects;
using Strawhenge.Inventory.Items;
using Xunit;
using Xunit.Abstractions;

namespace Strawhenge.Inventory.Tests.InventoryTests
{
    public class InterruptTests
    {
        const string Drink = "Drink";

        readonly InventoryTestContext _context;
        readonly Inventory _inventory;
        readonly InventoryItem _drink;

        public InterruptTests(ITestOutputHelper testOutputHelper)
        {
            _context = new InventoryTestContext(testOutputHelper);
            _inventory = _context.Inventory;

            _drink = _inventory.CreateItem(ItemBuilder
                .Create(Drink, ItemSize.OneHanded, isStorable: false, weight: 0)
                .SetConsumable(Array.Empty<EffectData>())
                .Build());
        }

        [Fact]
        public void Should_finish_consuming_item_when_consuming()
        {
            _context.StayInProgress("ConsumeRightHand");
            _drink.HoldRightHand();

            VerifyInterruptFinishesConsuming();
        }

        [Fact]
        public void Should_finish_consuming_item_when_drawing_item_to_consume()
        {
            _context.StayInProgress("AppearRightHand");

            VerifyInterruptFinishesConsuming();
        }

        void VerifyInterruptFinishesConsuming()
        {
            var isConsumed = false;
            var consumable = _drink.Consumable.VerifyIsSome();
            consumable.ConsumeRightHand(() => isConsumed = true);
            Assert.False(isConsumed);

            _inventory.Interrupt();

            Assert.True(isConsumed);
            _inventory.Hands.ItemInRightHand.VerifyIsNone();
            _context.VerifyProcedures(
                (Drink, "AppearRightHand"),
                (Drink, "ConsumeRightHand"),
                (Drink, "DisappearRightHand"));
        }
    }
}

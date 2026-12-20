using System;
using System.Linq;
using Strawhenge.Inventory.Apparel;
using Strawhenge.Inventory.Effects;
using Strawhenge.Inventory.ImportExport;
using Strawhenge.Inventory.Items;
using Xunit;
using Xunit.Abstractions;

namespace Strawhenge.Inventory.Tests.InventoryTests
{
    public class ResetTests
    {
        const string Hammer = "Hammer";
        const string Knife = "Knife";
        const string Drink = "Drink";
        const string Hat = "Hat";
        const string Hip = "Hip";
        const string Back = "Back";
        const string Head = "Head";

        readonly InventoryTestContext _context;
        readonly Inventory _inventory;
        readonly InventoryState _defaultState;

        public ResetTests(ITestOutputHelper testOutputHelper)
        {
            _context = new InventoryTestContext(testOutputHelper);
            _context.AddHolster(Hip);
            _context.AddHolster(Back);
            _context.AddApparelSlot(Head);
            _context.SetStorageCapacity(1);
            _inventory = _context.Inventory;

            var hammer = ItemBuilder
                .Create(Hammer, ItemSize.OneHanded, isStorable: false, weight: 0)
                .AddHolster(Hip)
                .Build();

            var knife = ItemBuilder
                .Create(Knife, ItemSize.OneHanded, isStorable: false, weight: 0)
                .AddHolster(Back)
                .Build();

            var drink = ItemBuilder
                .Create(Drink, ItemSize.OneHanded, isStorable: true, weight: 1)
                .SetConsumable(Array.Empty<EffectData>())
                .Build();

            var hat = ApparelPieceBuilder
                .Create(Hat, Head, Array.Empty<EffectData>(), _ =>
                {
                })
                .Build();

            _defaultState = new InventoryState(
                new[]
                {
                    new ItemState(hammer, holster: Hip),
                    new ItemState(knife, holster: Back),
                    new ItemState(drink, isInStorage: true)
                },
                new[] { new ApparelPieceState(hat) });

            _inventory.ImportState(_defaultState);
        }

        [Fact]
        public void Should_empty_inventory()
        {
            GetHolsteredItem(Hip).HoldRightHand();

            _inventory.Reset();

            VerifyInventoryIsEmpty();
        }

        [Fact]
        public void Should_remove_items_without_dropping_them()
        {
            GetHolsteredItem(Hip).HoldRightHand();

            _inventory.Reset();

            _context.VerifyProcedures(
                (Hammer, Hip, "Show"),
                (Knife, Back, "Show"),
                (Hammer, Hip, "DrawRightHand"),
                (Hammer, "DisappearRightHand"),
                (Knife, Back, "Hide"));
        }

        [Fact]
        public void Should_remove_apparel_without_dropping_it()
        {
            _inventory.Reset();

            _context.VerifyApparelViewCalls(
                (Hat, "Show"),
                (Hat, "Hide"));
        }

        [Fact]
        public void Should_invoke_resetted_once_inventory_is_empty()
        {
            var invokedCount = 0;
            _inventory.Resetted += () =>
            {
                invokedCount++;
                VerifyInventoryIsEmpty();
            };

            _inventory.Reset();

            Assert.Equal(1, invokedCount);
        }

        [Fact]
        public void Should_restore_default_state_when_imported_on_resetted()
        {
            _inventory.Resetted += () => _inventory.ImportState(_defaultState);
            GetHolsteredItem(Hip).Drop();
            GetStoredItem().Discard();

            _inventory.Reset();

            VerifyInventoryIsInDefaultState();
        }

        [Fact]
        public void Should_finish_drawing_item_before_removing_it()
        {
            _inventory.Resetted += () => _inventory.ImportState(_defaultState);
            _context.StayInProgress("DrawRightHand");
            GetHolsteredItem(Hip).HoldRightHand();

            _inventory.Reset();

            VerifyInventoryIsInDefaultState();
            _context.VerifyProcedures(
                (Hammer, Hip, "Show"),
                (Knife, Back, "Show"),
                (Hammer, Hip, "DrawRightHand"),
                (Hammer, "DisappearRightHand"),
                (Knife, Back, "Hide"),
                (Hammer, Hip, "Show"),
                (Knife, Back, "Show"));
        }

        [Fact]
        public void Should_finish_putting_item_away_before_removing_it()
        {
            _inventory.Resetted += () => _inventory.ImportState(_defaultState);
            var hammer = GetHolsteredItem(Hip);
            hammer.HoldRightHand();
            _context.StayInProgress("PutAwayRightHand");
            hammer.PutAway();

            _inventory.Reset();

            VerifyInventoryIsInDefaultState();
            _context.VerifyProcedures(
                (Hammer, Hip, "Show"),
                (Knife, Back, "Show"),
                (Hammer, Hip, "DrawRightHand"),
                (Hammer, Hip, "PutAwayRightHand"),
                (Hammer, Hip, "Hide"),
                (Knife, Back, "Hide"),
                (Hammer, Hip, "Show"),
                (Knife, Back, "Show"));
        }

        [Fact]
        public void Should_finish_consuming_item()
        {
            _inventory.Resetted += () => _inventory.ImportState(_defaultState);
            _context.StayInProgress("ConsumeRightHand");
            GetStoredItem().Consumable.VerifyIsSome().ConsumeRightHand();

            _inventory.Reset();

            VerifyInventoryIsInDefaultState();
            _context.VerifyProcedures(
                (Hammer, Hip, "Show"),
                (Knife, Back, "Show"),
                (Drink, "DrawRightHand"),
                (Drink, "ConsumeRightHand"),
                (Drink, "DisappearRightHand"),
                (Hammer, Hip, "Hide"),
                (Knife, Back, "Hide"),
                (Hammer, Hip, "Show"),
                (Knife, Back, "Show"));
        }

        InventoryItem GetHolsteredItem(string holsterName) =>
            _inventory.Holsters[holsterName].VerifyIsSome().CurrentItem.VerifyIsSome();

        InventoryItem GetStoredItem() => _inventory.StoredItems.Items.Single();

        void VerifyInventoryIsEmpty()
        {
            Assert.Empty(_inventory.Hands.Items);
            Assert.Empty(_inventory.Holsters.Items);
            Assert.Empty(_inventory.StoredItems.Items);
            Assert.Equal(0, _inventory.StoredItems.TotalItemsWeight);
            _inventory.ApparelSlots[Head].VerifyIsSome().CurrentPiece.VerifyIsNone();
        }

        void VerifyInventoryIsInDefaultState()
        {
            Assert.Empty(_inventory.Hands.Items);
            Assert.Equal(Hammer, GetHolsteredItem(Hip).Name);
            Assert.Equal(Knife, GetHolsteredItem(Back).Name);
            Assert.Equal(Drink, GetStoredItem().Name);
            Assert.Equal(Hat, _inventory.ApparelSlots[Head].VerifyIsSome().CurrentPiece.VerifyIsSome().Name);
        }
    }
}

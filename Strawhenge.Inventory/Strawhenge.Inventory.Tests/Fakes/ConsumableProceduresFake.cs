using Strawhenge.Inventory.Items;
using Strawhenge.Inventory.Procedures;

namespace Strawhenge.Inventory.Tests
{
    class ConsumableProceduresFake : IConsumableProcedures
    {
        readonly ProcedureTracker _procedureTracker;
        readonly string _itemName;

        public ConsumableProceduresFake(ProcedureTracker procedureTracker, string itemName)
        {
            _procedureTracker = procedureTracker;
            _itemName = itemName;
        }

        public Procedure ConsumeLeftHand() => CreateProcedure(nameof(ConsumeLeftHand));

        public Procedure ConsumeRightHand() => CreateProcedure(nameof(ConsumeRightHand));

        Procedure CreateProcedure(string procedureName)
        {
            var procedure = new TrackableProcedure(_itemName, procedureName);
            _procedureTracker.Track(procedure);
            return procedure;
        }
    }
}

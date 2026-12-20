using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Strawhenge.Inventory.Tests
{
    class ProcedureTracker
    {
        readonly List<ProcedureInfo> _completedProcedures = new List<ProcedureInfo>();
        readonly HashSet<string> _staysInProgress = new HashSet<string>();
        readonly TestOutputLogger _logger;

        public ProcedureTracker(TestOutputLogger logger)
        {
            _logger = logger;
        }

        public void StayInProgress(string procedureName) => _staysInProgress.Add(procedureName);

        public void Track(TrackableProcedure procedure)
        {
            procedure.StaysInProgress = _staysInProgress.Contains(procedure.ProcedureName);
            procedure.Completed += Log;
        }

        void Log(ProcedureInfo procedure)
        {
            _completedProcedures.Add(procedure);
            _logger.LogInformation(procedure.ToString());
        }

        public void VerifyProcedures(ProcedureInfo[] expectedProcedures)
        {
            var expected = expectedProcedures
                .Select(x => x.ToString())
                .ToArray();

            var actual = _completedProcedures
                .Select(x => x.ToString())
                .ToArray();

            Assert.Equal(expected, actual);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using FunctionalUtilities;

namespace Strawhenge.Inventory.Procedures
{
    public class ProcedureQueue
    {
        readonly Queue<Func<Procedure>> _procedures = new Queue<Func<Procedure>>();

        Maybe<ProcedureProgress> _currentProgress = Maybe.None<ProcedureProgress>();
        bool _isPaused;
        bool _isSkipping;

        public void Schedule(Procedure procedure) => Schedule(() => procedure);

        public void Schedule(Func<Procedure> createProcedure)
        {
            _procedures.Enqueue(createProcedure);
            Next();
        }

        public void Pause()
        {
            _isPaused = true;
        }

        public void Resume()
        {
            _isPaused = false;
            Next();
        }

        public void SkipCurrentProcedure()
        {
            _currentProgress.Do(p => p.Skip());
            _currentProgress = Maybe.None<ProcedureProgress>();
            Next();
        }

        public void SkipAllScheduledProcedures()
        {
            _isSkipping = true;

            try
            {
                _currentProgress.Do(p => p.Skip());
                _currentProgress = Maybe.None<ProcedureProgress>();

                // Skipping a procedure can schedule more, which are skipped too.
                while (_procedures.Any())
                    _procedures.Dequeue().Invoke().Skip();
            }
            finally
            {
                _isSkipping = false;
            }
        }

        void Next()
        {
            if (_isPaused || _isSkipping || !_procedures.Any() || IsProcedureInProgress) return;

            var procedure = _procedures.Dequeue().Invoke();
            var progress = new ProcedureProgress(procedure, OnComplete);
            _currentProgress = Maybe.Some(progress);
            progress.Begin();

            void OnComplete()
            {
                _currentProgress = Maybe.None<ProcedureProgress>();
                Next();
            }
        }

        bool IsProcedureInProgress => _currentProgress
            .Map(_ => true)
            .Reduce(() => false);
    }
}
using Strawhenge.Common.Unity.Animation;
using Strawhenge.Common.Unity.Extensions;
using System;
using UnityEngine;

namespace Strawhenge.Inventory.Unity.Animation
{
    class ProduceItemAnimationHandler
    {
        readonly Animator _animator;
        readonly StateMachineEvents<DrawItemStateMachine> _drawItemEvents;
        readonly StateMachineEvents<PutAwayItemStateMachine> _putAwayItemEvents;

        public event Action GrabItem;
        public event Action ReleaseItem;
        public event Action DrawEnded;
        public event Action PutAwayEnded;

        public ProduceItemAnimationHandler(Animator animator)
        {
            _animator = animator;

            var eventsScript = animator.GetOrAddComponent<AnimationEventReceiverScript>();
            eventsScript.GrabItemFromHolster += OnGrabItem;
            eventsScript.ReleaseItemIntoHolster += OnReleaseItem;

            _drawItemEvents = animator.AddEvents<DrawItemStateMachine>(
                subscribe: stateMachine => stateMachine.OnEnded = OnDrawItemEnded,
                unsubscribe: _ => { });

            _putAwayItemEvents = animator.AddEvents<PutAwayItemStateMachine>(
                subscribe: stateMachine => stateMachine.OnEnded = OnPutAwayItemEnded,
                unsubscribe: _ => { });
        }

        public void DrawItem(int drawItemId)
        {
            _drawItemEvents.PrepareIfRequired();

            _animator.SetInteger(AnimatorParameters.DrawItemId, drawItemId);
            _animator.SetTrigger(AnimatorParameters.DrawItem);
        }

        public void PutAwayItem(int putAwayItemId)
        {
            _putAwayItemEvents.PrepareIfRequired();

            _animator.SetInteger(AnimatorParameters.PutAwayItemId, putAwayItemId);
            _animator.SetTrigger(AnimatorParameters.PutAwayItem);
        }

        public void Interrupt()
        {
            _animator.SetTrigger(AnimatorParameters.Interrupt);
        }

        void OnGrabItem() => GrabItem?.Invoke();

        void OnReleaseItem() => ReleaseItem?.Invoke();

        void OnDrawItemEnded() => DrawEnded?.Invoke();

        void OnPutAwayItemEnded() => PutAwayEnded?.Invoke();
    }
}
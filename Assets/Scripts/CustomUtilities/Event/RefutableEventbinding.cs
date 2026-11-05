using System;
using UnityEngine;

namespace CustomUtility.Event
{
    public sealed class RefutableEventbinding<T> : IEventBindings<T>
    {
        private event Action<T> onEvent;
        private event Action onEventNoArgs;
        public event Func<bool> canPublishNoArgs;
        public event Func<T, bool> canPublishArgs;

        public event Action<T> OnEvent
        {
            add => onEvent += value;
            remove => onEvent -= value;
        }
        
        public event Action OnEventNoArgs
        {
            add => onEventNoArgs += value;
            remove => onEventNoArgs -= value;
        }

        public void PublishOnEvent(T arg)
        {
            if (canPublish(arg))
            {
                onEvent?.Invoke(arg);
            }
        }

        public void PublishOnEventNoArgs()
        {
            if (canPublish())
            {
                onEventNoArgs?.Invoke();
            }
        }

        private bool canPublish(T arg)
        {
            // Får enbart retur värdet av den som är sist se
            // https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/delegates/using-delegates
            bool result = true;
            if (canPublishArgs == null) return CheckingWasNull(nameof(canPublishArgs));
            foreach (Delegate @delegate in canPublishArgs.GetInvocationList())
            {
                // Rider förslag. Ska förhindra dålig conversion?
                Func<T, bool> handler = (Func<T, bool>)@delegate;
                result &= handler(arg);
            }

            return result;
        }

        private bool canPublish()
        {
            bool result = true;
            if (canPublishNoArgs == null) return CheckingWasNull(nameof(canPublishNoArgs));
            foreach (Delegate @delegate in canPublishNoArgs.GetInvocationList())
            {
                Func<bool> handler = (Func<bool>)@delegate;
                result &= handler();
            }

            return result;
        }

        private bool CheckingWasNull(string eventName)
        {
            Logging.LogRegularStringMessage($"Was not able to publish {eventName} because it was null. Other events will not be able to be published", ErrorSeverity.Error);
            return false;
        }
    }
}
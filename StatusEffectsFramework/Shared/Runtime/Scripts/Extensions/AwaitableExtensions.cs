#if UNITY_2023_1_OR_NEWER
using System;
using System.Threading;
using UnityEngine;

namespace StatusEffectsFramework
{
    /// <summary>
    /// Helpers for waiting on conditions with <see cref="Awaitable"/>.
    /// </summary>
    public static class AwaitableExtensions
    {
        /// <summary>
        /// Waits, checking every frame, until <paramref name="condition"/> returns true or the token is canceled.
        /// </summary>
        public static async Awaitable WaitUntil(Func<bool> condition, CancellationToken cancellationToken)
        {
            // Token checked first so the condition isn't called again once its owner has stopped, matching UniTask.WaitUntil.
            while (!cancellationToken.IsCancellationRequested && !condition())
                await Awaitable.NextFrameAsync();
        }

        /// <summary>
        /// Waits until the token is canceled.
        /// </summary>
        public static async Awaitable WaitUntilCanceled(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
                await Awaitable.NextFrameAsync();
        }
    }
}
#endif
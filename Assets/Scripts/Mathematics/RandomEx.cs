using UnityEngine;

namespace Mathematics
{
    public class RandomEx
    {
        /// <summary>
        ///   <para>
        ///     Draws a single sample from a normal (Gaussian) distribution with the given
        ///     <c>mean</c> and <c>stdDev</c> (standard deviation), using the Box–Muller
        ///     transform.
        ///   </para>
        ///   <para>
        ///     Box–Muller turns two independent uniform randoms <c>u1, u2 ∈ (0, 1]</c> into
        ///     one standard normal (mean 0, std dev 1):
        ///     <code>
        ///       z = √(−2·ln u1) · cos(2π·u2)
        ///     </code>
        ///     The √(−2·ln u1) part sets the *magnitude* (heavy in the middle, thin tails -
        ///     the bell shape), the cos(2π·u2) part sets the *sign/direction* uniformly.
        ///     Scaling by <c>stdDev</c> and shifting by <c>mean</c> moves the bell to the
        ///     requested location and width: about 68% of samples fall within ±1 stdDev of
        ///     the mean, about 95% within ±2.
        ///   </para>
        /// </summary>
        /// <param name="mean">Centre of the distribution.</param>
        /// <param name="stdDev">Spread of the distribution (σ).</param>
        /// <returns>A random sample, typically within a few stdDev of the mean.</returns>
        public static float Gaussian(float mean, float stdDev)
        {
            // Random.value is [0, 1). 1 - value is (0, 1], which matters because
            // Log(0) = -infinity would poison the whole result.
            var u1 = 1f - Random.value;
            var u2 = Random.value;

            var z = Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Cos(2f * Mathf.PI * u2);

            return mean + z * stdDev;
        }
    }
}

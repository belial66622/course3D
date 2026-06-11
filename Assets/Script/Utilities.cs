using System;
using System.Collections;

namespace Assets.Script
{
    public static class Utilities
    {
        private static Random rand= new ();
        public static float Randomizer()
        {
            return (float)rand.NextDouble();
        }

        public static IEnumerator Delay(float time,Action action = null)
        {
            float t = 0;
            while (t < 1)
            {
                yield return null;
                t += UnityEngine.Time.deltaTime / time;
            }
            action?.Invoke();
        }
    }
}

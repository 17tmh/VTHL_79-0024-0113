using System;

namespace ProfiConfig.Utils
{
    public static class ArrayExtensionMethods
    {
        public static T[] SubArray<T>(this T[] sourceArray, int offset, int length)
        {
            T[] destinationArray = new T[length];
            Array.Copy(sourceArray, offset, destinationArray, 0, length);
            return destinationArray;
        }
    }
}

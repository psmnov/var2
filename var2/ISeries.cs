using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace var2
{
    internal interface ISeries
    {
        public int GetFirst();
        public int GetSecond();
        public int GetNext(int current, int previous);
        public void ForEach(int count, Action<int> action);
    }
    public class Fibonacci : ISeries
    {
        public int GetFirst()
        {
            return 0;
        }

        public int GetSecond()
        {
            return 1;
        }

        public int GetNext(int current, int previous)
        {
            return current+previous;
        }

        public void ForEach(int count, Action<int> action)
        {
            SeriesIteration.ForEach(this, count, action);
        }
    }
    public class Euler : ISeries
    {
        public int GetFirst()
        {
            return 1;
        }

        public int GetSecond()
        {
            return 1;
        }

        public int GetNext(int current, int previous)
        {
            return current + previous + 1;
        }

        public void ForEach(int count, Action<int> action)
        {
            SeriesIteration.ForEach(this, count, action);
        }
    }
    
    internal static class SeriesIteration
    {
        internal static void ForEach(ISeries series, int count, Action<int> action)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            ArgumentNullException.ThrowIfNull(action);

            if (count == 0)
                return;

            int previous = series.GetFirst();
            action(previous);

            if (count == 1)
                return;

            int current = series.GetSecond();
            action(current);

            for (int index = 2; index < count; index++)
            {
                int next = series.GetNext(current, previous);
                action(next);
                previous = current;
                current = next;
            }
        }
    }
}

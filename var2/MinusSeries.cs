namespace var2
{
    internal sealed class MinusSeries : ISeries
    {
        private readonly ISeries series;

        public MinusSeries(ISeries series)
        {
            ArgumentNullException.ThrowIfNull(series);
            this.series = series;
        }

        public int GetFirst()
        {
            return checked(-series.GetFirst());
        }

        public int GetSecond()
        {
            return checked(-series.GetSecond());
        }

        public int GetNext(int current, int previous)
        {
            return checked(-series.GetNext(-current, -previous));
        }

        public void ForEach(int count, Action<int> action)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            ArgumentNullException.ThrowIfNull(action);
            series.ForEach(count, value => action(checked(-value)));
        }
    }
}

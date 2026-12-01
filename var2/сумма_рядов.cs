namespace var2
{
    internal sealed class сумма_рядов : ISeries
    {
        private readonly ISeries[] components;

        public сумма_рядов(params ISeries[] components)
        {
            ArgumentNullException.ThrowIfNull(components);
            if (Array.Exists(components, component => component is null))
                throw new ArgumentException("Components must be non-null.", nameof(components));

            this.components = (ISeries[])components.Clone();
        }

        public int GetFirst()
        {
            return checked((int)components.Sum(component => (long)component.GetFirst()));
        }

        public int GetSecond()
        {
            return checked((int)components.Sum(component => (long)component.GetSecond()));
        }

        public int GetNext(int current, int previous)
        {
            throw new NotSupportedException(
                "The next sum requires the individual component values. Use ForEach to iterate the sum.");
        }

        public void ForEach(int count, Action<int> action)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            ArgumentNullException.ThrowIfNull(action);
            if (count == 0)
                return;

            var totals = new long[count];
            foreach (ISeries component in components)
            {
                int index = 0;
                component.ForEach(count, value => totals[index++] += value);
            }

            foreach (long total in totals)
            {
                action(checked((int)total));
            }
        }
    }
}

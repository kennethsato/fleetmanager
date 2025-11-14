namespace FleetManager.Api.Models
{
    public sealed class ChassisId : IEquatable<ChassisId>
    {
        public string Series { get; }
        public uint Number { get; }

        public ChassisId(string series, uint number)
        {
            if (string.IsNullOrWhiteSpace(series))
                throw new ArgumentException("Chassis series must be provided", nameof(series));

            Series = series.Trim();
            Number = number;
        }

        public override bool Equals(object? obj) => Equals(obj as ChassisId);

        public bool Equals(ChassisId? other)
        {
            if (other is null) return false;
            return Series.Equals(other.Series, StringComparison.OrdinalIgnoreCase)
                   && Number == other.Number;
        }

        public override int GetHashCode() => HashCode.Combine(Series.ToUpperInvariant(), Number);

        public override string ToString() => $"{Series}-{Number}";
    }
}

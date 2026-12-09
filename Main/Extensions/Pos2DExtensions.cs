namespace AdventOfCode.Extensions;

internal static class Pos2DExtensions
{
    extension(Pos2D pos)
    {
        internal IEnumerable<Pos2D> Neighbors
        {
            get
            {
                return Get();
                IEnumerable<Pos2D> Get()
                {
                    yield return (pos.X, pos.Y - 1L);
                    yield return (pos.X + 1L, pos.Y);
                    yield return (pos.X, pos.Y + 1L);
                    yield return (pos.X - 1L, pos.Y);
                }
            }
        }
    }
}
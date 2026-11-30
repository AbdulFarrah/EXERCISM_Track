public struct Coord
{
    public Coord(ushort x, ushort y)
    {
        X = x;
        Y = y;
    }

    public ushort X { get; }
    public ushort Y { get; }
}

public struct Plot
{
    public Plot(Coord first,Coord second,Coord third,Coord fourth)
    {
        FIRST=first;
        SECOND=second;
        THIRD=third;
        FOURTH=fourth;
    }
    public Coord FIRST {get; }
    public Coord SECOND {get; }
    public Coord THIRD {get; }
    public Coord FOURTH {get; }
}

public class ClaimsHandler
{
private List<Plot> plots = new List<Plot>();

    public void StakeClaim(Plot plot) => plots.Add(plot);

    public bool IsClaimStaked(Plot plot) => plots.Contains(plot);

    public bool IsLastClaim(Plot plot)
    {
        if (plots.Count == 0) return false;
        return plots[plots.Count - 1].Equals(plot);
    }
    
    public Plot GetClaimWithLongestSide()
{
    if (plots.Count == 0)
        return default;
        
    Plot best = default;
    int bestLength = -1;

    foreach (Plot p in plots)
    {
        double dx1 = p.SECOND.X - p.FIRST.X;
        double dy1 = p.SECOND.Y - p.FIRST.Y;
        double side1 = Math.Sqrt(dx1 * dx1 + dy1 * dy1);
        double dx2 = p.THIRD.X - p.SECOND.X;
        double dy2 = p.THIRD.Y - p.SECOND.Y;
        double side2 = Math.Sqrt(dx2 * dx2 + dy2 * dy2);
        double dx3 = p.FOURTH.X - p.THIRD.X;
        double dy3 = p.FOURTH.Y - p.THIRD.Y;
        double side3 = Math.Sqrt(dx3 * dx3 + dy3 * dy3);
        double dx4 = p.FIRST.X - p.FOURTH.X;
        double dy4 = p.FIRST.Y - p.FOURTH.Y;
        double side4 = Math.Sqrt(dx4 * dx4 + dy4 * dy4);
        double longest = side1;
        if (side2 > longest) longest = side2;
        if (side3 > longest) longest = side3;
        if (side4 > longest) longest = side4;

        if (longest > bestLength)
        {
            bestLength = (int)longest;
            best = p;
        }
    }
    return best;
}
}

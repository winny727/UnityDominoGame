public struct HexCoord
{
    public int q; // 列
    public int r; // 行

    public HexCoord(int q, int r)
    {
        this.q = q;
        this.r = r;
    }

    public static HexCoord operator +(HexCoord a, HexCoord b)
    {
        return new HexCoord(a.q + b.q, a.r + b.r);
    }
}
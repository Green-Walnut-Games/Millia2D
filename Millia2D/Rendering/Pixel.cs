public struct Pixel
{
    public double R;
    public double G;
    public double B;
    public double A;

    public Pixel(double r, double g, double b, double a)
    {
        R = r;
        G = g;
        B = b;
        A = a;
    }

    public byte[] ToBytes()
    {
        byte[] arr = { (byte)R, (byte)G, (byte)B, (byte)A };
        return arr;
    }
}

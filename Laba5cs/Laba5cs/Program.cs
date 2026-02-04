using System;

class Point
{
    private double x;
    private double y;

    // Default constructor ----------------------------

    public Point()
    {
        x = 0;
        y = 0;
    }

    //Constructor w parameters -------------------------

    public Point(double x, double y)
    {
        this.x = x;
        this.y = y;
    }

    //Properties for acsess ----------------------------

    public double X
    {
        get { return x; }
        set { x = value; }
    }

    public double Y
    {
        get { return y; }
        set { y = value; }
    }

    //Moving X n' Y -----------------------------------

    public void MoveX(double dx)
    {
        x += dx;
    }

    public void MoveY(double dy)
    {
        y += dy;
    }

    //Distance to origin ------------------------------

    public double DistanceToOrigin()
    {
        return Math.Sqrt(x * x + y * y);
    }

    //Distance from/to --------------------------------

    public double DistanceTo(Point other)
    {
        double dx = x - other.x;
        double dy = y - other.y;

        return Math.Sqrt(dx * dx + dy * dy);
    }

    //Coordinates output ------------------------------

    public void Display()
    {
        Console.WriteLine($"[COORDINATES]:// ({x:F2}, {y:F2})");
    }

    //Keyboard entering -------------------------------

    public void Read()
    {
        Console.Write("[INPUT_X]:// ");
        x = Convert.ToDouble(Console.ReadLine());

        Console.Write("[INPUT_Y]:// ");
        y = Convert.ToDouble(Console.ReadLine());
    }
}

//==========================================================

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("< // CREATING THE [FIRST_POINT]: // >");
        Point p1 = new Point();
        p1.Read();

        Console.WriteLine("\n< // CREATING THE [SECOND_POINT]: // >");
        Point p2 = new Point();
        p2.Read();

        Console.WriteLine("\n< // [FIRST_POINT] // >");

        p1.Display();

        Console.WriteLine($"[DISTANCE_TO_ORIGIN]: {p1.DistanceToOrigin():F2} < ...");

        Console.WriteLine("\n< // [SECOND_POINT] // >");

        p2.Display();

        Console.WriteLine($"[DISTANCE_TO_ORIGIN]: {p2.DistanceToOrigin():F2} < ...");

        Console.WriteLine($"\n[DISTANCE_BETWEEN]: {p1.DistanceTo(p2):F2} < ...");

        Console.WriteLine("\n>:: [MOVING_BY_X]: 5 <");

        p1.MoveX(5);
        p1.Display();

        Console.WriteLine(">:: [MOVING_BY_Y]: -3 <");

        p2.MoveY(-3);
        p2.Display();

        Console.WriteLine($"\n[DISTANCE_BETWEEN]: {p1.DistanceTo(p2):F2} // (UPDATED) < ...");

    }


}
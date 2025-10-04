namespace Assigments
{
    internal struct Point
    {
        public int X{ get; set; }
        public int Y{ get; set; }

        public Point( int x , int y)
        {
            X = x;
            Y = y;
        }
        public double calcDistace(Point p2) => Math.Sqrt(Math.Pow(p2.X - this.X, 2) + Math.Pow(p2.Y - this.Y, 2));
    }
}

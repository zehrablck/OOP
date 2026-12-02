namespace lab_7
{
    public interface IResizable
    {
        void Scale(double factor);
    }
    class Rect : Shape, IResizable
    {
        public double W, H;

        public Rect(double width, double height) : base("Rect")
        {
            W = width;
            H = height;
        }

        public override double Area()
        {
            return W * H;
        }
        public void Scale(double factor)
        {
            W *= factor;
            H *= factor;
        }
    }
}

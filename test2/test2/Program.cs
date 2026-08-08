
using System;

namespace test2
{
    class Box
    {
        private double length;
        private double width;
        private double height;

        public Box(double length, double width, double height)
        {
            this.length = length;
            this.width = width;
            this.height = height;
        }

        public void setLength(double length)
        {
            this.length = length;
        }

        public void setWidth(double width)
        {
            this.width = width;
        }

        public void setHeight(double height)
        {
            this.height = height;
        }

        public double getVolume()
        {
            return length * width * height;
        }
    }

    class BoxTester
    {
        static void Main(string[] args)
        {
            Box box1 = new Box();
            Box box2 = new Box();
            double volume;

            box1.setHeight(0.9);
            box1.setLength(1.1);
            box1.setWidth(1.0);

            volume = box1.getVolume();
            Console.WriteLine("volume = {0}", volume);
        }
    }
}

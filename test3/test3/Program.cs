using System;

namespace Test3
{
    class Shape
    {
        public Shape()
        {
            Console.WriteLine("构造一个Shape");
        }
        ~Shape()
        {
            Console.WriteLine("Shape已删除");
        }
        
        protected float width;
        protected float height;

        public void setWidth(float val)
        {
            this.width = val;
        }

        public void setHeight(float val)
        {
            this.height = val;
        }
    }

    class Rectangle: Shape
    {
        public float getArea()
        {
            return width * height;
        }
    }

    class RectangleTester
    {
        static void Main(string[] args)
        {
            Rectangle r = new Rectangle();
            r.setWidth(10);
            r.setHeight(10);
            Console.WriteLine("area= {0}", r.getArea());
        }
    }


}


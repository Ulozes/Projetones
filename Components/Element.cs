using System;
using System.Collections.Generic;
using System.Text;

namespace Projetones.Components
{
    internal class Light : Element
    {
        public Light() : base("Light")
        {

        }

        override public void Step()
        {
            Console.WriteLine("Luz");
        }
    }
    internal class Fire : Element
    {
        public Fire() : base("Fire")
        {

        }

        override public void Step()
        {
            Console.WriteLine("Fogo");
        }
    }
    internal class Ground : Element
    {
        public Ground() : base("Ground")
        {

        }

        override public void Step()
        {
            Console.WriteLine("Terra");
        }
    }
}
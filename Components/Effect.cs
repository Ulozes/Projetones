using System;
using System.Collections.Generic;
using System.Text;

namespace Projetones.Components
{
    internal class Bounce : Effect
    {
        public Bounce() : base("Bounce")
        {

        }

        override public void Step()
        {
            Console.WriteLine("Quicou");
        }
    }
    internal class Explosion : Effect
    {
        public Explosion() : base("Explosion")
        {

        }

        override public void Step()
        {
            Console.WriteLine("Explodiu");
        }
    }
    internal class Impact : Effect
    {
        public Impact() : base("Impact")
        {

        }

        override public void Step()
        {
            Console.WriteLine("Empurrou");
        }
    }

}

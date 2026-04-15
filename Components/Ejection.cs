using System;
using System.Collections.Generic;
using System.Text;

namespace Projetones.Components
{
    internal class Projectile : Ejection
    {
        public Projectile() : base("Projectile")
        {

        }

        override public void Step()
        {
            Console.WriteLine("Projétil");
        }
    }
    internal class Laser : Ejection
    {
        public Laser() : base("Laser")
        {

        }

        override public void Step()
        {
            Console.WriteLine("Laser");
        }
    }
    internal class Self : Ejection
    {
        public Self() : base("Self")
        {

        }

        override public void Step()
        {
            Console.WriteLine("Si mesmo");
        }
    }
}

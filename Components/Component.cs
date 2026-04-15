using System;
using System.Collections.Generic;
using System.Text;

namespace Projetones.Components
{
    internal abstract class Component
    {
        public string CompType;
        public string CompName;

        public Component(string pred)
        {
            CompType = pred;
        }

        abstract public void Step();
    }

    internal abstract class Element : Component
    {
        public Element(string pred) : base("Element")
        {
            CompName = pred;
        }


    }

    internal abstract class Ejection : Component
    {
        public Ejection(string pred) : base("Ejection")
        {
            CompName = pred;
        }
    }

    internal abstract class Effect : Component
    {
        public Effect(string pred) : base("Effect")
        {
            CompName = pred;
        }
    }
}

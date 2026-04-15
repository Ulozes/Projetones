using System;
using System.Collections.Generic;
using System.Text;

namespace Projetones
{
    internal class Mage
    {
        private string Name;
        private int Memory;
        private int Control;
        private int Energy;

        public Mage(string name, int memory, int control, int energy)
        {
            Name = name;
            Memory = memory;
            Control = control;
            Energy = energy;
        }
    }
}

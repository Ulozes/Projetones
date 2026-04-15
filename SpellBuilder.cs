using System;
using System.Collections.Generic;
using System.Text;
using Projetones.Components;

namespace Projetones
{
    internal abstract class SpellBuilder
    {
        string SpellName;
        string OwnerName;
        List<Component> CompList;

        public SpellBuilder(string oName, string sName, List<Component> list)
        {
            OwnerName = oName;
            SpellName = sName;
            CompList = list;
        }

        public List<Action<Component>> SpellStep(List<Action<Component>>spell)
        {
            return spell;
        }
    }
}

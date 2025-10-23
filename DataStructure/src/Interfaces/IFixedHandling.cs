using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructure.src.Interfaces
{
    public interface IFixedHandling
    {
        public bool Add(int value);
        public bool Remove();
        public bool Length();
        public int Amount(int value);
        public int SearchByPosition(int index);
        public int SearchByValue(int value);
    }
}

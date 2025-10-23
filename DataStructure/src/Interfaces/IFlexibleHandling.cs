using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructure.src.Interfaces
{
    //com interface eu estou dizendo que quem implementar ela irá se comportar como ela e se ocmportar tem a ver com metodos
    public interface IFlexibleHandling
    {
        //lista encadeada, lista circular, lista normal
        //Em uma lista existe a flexibilidade de escolher onde add e remover

        public bool AddLast(int value); //na ultima posição por padrao
        public bool AddToPosition(int value, int index);
        public bool RemoveByPosition(int index);
        public bool RemoveByValue(int value); //primeira ocorrência?
        public int SearchByPosition(int index);
        public int SearchByValue(int value);
        public int Amount(int value);
        public int Length();
    }
}

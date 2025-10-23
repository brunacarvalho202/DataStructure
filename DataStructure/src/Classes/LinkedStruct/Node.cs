using DataStructure.src.Classes.Array;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructure.src.Classes.LinkedStruct
{
    public class Node
    {
        //o nó tem o valor e o ponteiro/ref para o proximo nó
        //lista nao tem index, só array, entao adc o atributo de posição?
        public int Value;
        public Node NextNode; //como referenciar o proximo como ponteiro?

        public Node(int value)
        {
            Value = value;
            NextNode = null;
        }

        //por referencia em vez de copia
    }
}

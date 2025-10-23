using DataStructure.src.Classes.LinkedStruct;
using DataStructure.src.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructure.src.Classes.LinkedList
{
    public class LinkedList : IFlexibleHandling
    {
        public Node no;

        public LinkedList()
        {
            no = null;
        }

        public bool IsEmptyList()
        {
            return no == null;
        }

        public bool AddLast(int value)
        {
            bool sucesso = true;

            if (IsEmptyList())
            {
                no = new Node(value);

                return sucesso;

            }
            else
            {
                Node novoNo = new Node(value);
                no.NextNode = novoNo;

                return sucesso;
            }
        }

        public bool AddToPosition(int value, int index)
        {
            throw new NotImplementedException();
        }

        public int Length()
        {
            throw new NotImplementedException();
        } //vira propriedade em vez de método?

        public bool RemoveByPosition(int index)
        {
            throw new NotImplementedException();
        }

        public bool RemoveByValue(int value)
        {
            throw new NotImplementedException();
        }

        public int SearchByPosition(int index)
        {
            throw new NotImplementedException();
        }

        public int SearchByValue(int value)
        {
            throw new NotImplementedException();
        }

        public int Amount(int value)
        {
            throw new NotImplementedException();
        }
    }
}

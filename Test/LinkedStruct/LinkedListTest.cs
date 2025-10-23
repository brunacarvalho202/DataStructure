using DataStructure.src.Classes.LinkedList;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Test.LinkedStruct
{
    [TestClass]
    public class LinkedListTest
    {
        LinkedList linkedList;

        [TestInitialize]
        public void Initialize()
        {
            linkedList = new LinkedList();
        }

        [TestMethod]
        public void CheckStatusInitial_Test()
        {
            bool isNull = linkedList.IsEmptyList();
            Assert.IsTrue(isNull);
        }

        [TestMethod]
        public void AddLast_OnEmptyList_Test() { //fluxo de adição lista vazia

            linkedList.AddLast(2);

            Assert.AreEqual(2, linkedList.no.Value);
            Assert.IsNull(linkedList.no.NextNode);
        }
    }
}


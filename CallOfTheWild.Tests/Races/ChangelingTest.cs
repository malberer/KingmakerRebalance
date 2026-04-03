using System;
using CallOfTheWild.Races;
using JetBrains.Annotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CallOfTheWild.Tests.Races
{
    [TestClass]
    [TestSubject(typeof(Changeling))]
    public class ChangelingTest
    {

        [TestMethod]
        public void test()
        {
            var s = Guid.NewGuid().ToString("N");
            Console.WriteLine(s);
        }
    }
}
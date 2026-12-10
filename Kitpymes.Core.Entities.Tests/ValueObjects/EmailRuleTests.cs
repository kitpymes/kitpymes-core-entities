using Kitpymes.Core.Entities.ValueObjects;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Kitpymes.Core.Entities.Tests.ValueObjects
{
    // Desde la 4.0.0, Email.Create rechaza lo que sólo aceptaba la regla anterior: punto al principio de la parte
    // local o dos seguidos, salto de línea al final, más de 64 caracteres antes de la @ o más de 254 en total.
    [TestClass]
    public class EmailRuleTests
    {
        [TestMethod]
        public void Create_Rejects_What_Only_The_Previous_Rule_Accepted()
        {
            var emails = new[]
            {
                ".ana@empresa.com",
                "ana..@empresa.com",
                "an..a@empresa.com",
                "ana@empresa.com\n",
                new string('a', 65) + "@empresa.es",
                new string('a', 64) + "@" + new string('b', 187) + ".co",
            };

            for (var i = 0; i < emails.Length; i++)
            {
                var email = emails[i];
                Assert.ThrowsExactly<ArgumentException>(() => Email.Create(email), "Caso número " + i);
            }
        }

        [TestMethod]
        public void Create_Accepts_The_Longest()
        {
            var email = new string('a', 64) + "@" + new string('b', 186) + ".co";

            Assert.AreEqual(254, email.Length);
            Assert.AreEqual(email, Email.Create(email).Value);
        }
    }
}

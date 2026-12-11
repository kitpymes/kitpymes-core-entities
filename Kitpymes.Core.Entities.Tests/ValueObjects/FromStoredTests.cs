using Kitpymes.Core.Entities.ValueObjects;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kitpymes.Core.Entities.Tests.ValueObjects
{
    // FromStored reconstruye lo guardado tal cual: sin validar, sin normalizar y sin lanzar.
    [TestClass]
    public class FromStoredTests
    {
        // Como lo llamaría la capa de datos: sólo a través del genérico.
        private static TVo Stored<TVo>(string? value)
            where TVo : ValueObjectBase, IStoredValueObject<TVo, string>
            => TVo.FromStored(value);

        public static IEnumerable<object?[]> Rejected =>
        [
            ["Email", "sin-arroba"],
            ["Email", "ana@@kitpymes.com"],
            ["Email", " ana@kitpymes.com "],
            ["Name", "Ana<script>"],
            ["Name", "Ana1"],
            ["Subdomain", "Con Espacios"],
            ["Subdomain", "con/barra"],
            ["TenantName", "con-guion"],
            ["TenantName", "con espacio"],
        ];

        public static IEnumerable<object?[]> Valid =>
        [
            ["Email", "ana@kitpymes.com"],
            ["Name", "Ana"],
            ["Subdomain", "acme"],
            ["TenantName", "Acme_1"],
        ];

        private static Func<string?, ValueObjectBase> Create(string type) => type switch
        {
            "Email" => v => Email.Create(v),
            "Name" => v => Name.Create(v),
            "Subdomain" => v => Subdomain.Create(v),
            "TenantName" => v => TenantName.Create(v),
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };

        private static Func<string?, ValueObjectBase> FromStored(string type) => type switch
        {
            "Email" => v => Stored<Email>(v),
            "Name" => v => Stored<Name>(v),
            "Subdomain" => v => Stored<Subdomain>(v),
            "TenantName" => v => Stored<TenantName>(v),
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };

        private static string? ValueOf(ValueObjectBase vo) => vo switch
        {
            Email e => e.Value,
            Name n => n.Value,
            Subdomain s => s.Value,
            TenantName t => t.Value,
            _ => throw new ArgumentOutOfRangeException(nameof(vo)),
        };

        [TestMethod]
        [DynamicData(nameof(Rejected))]
        public void FromStored_Passing_ValueCreateRejects_Returns_ExactValueWithoutThrowing(string type, string value)
        {
            Assert.Throws<ArgumentException>(() => Create(type)(value), $"El caso no sirve: {type}.Create acepta '{value}'.");

            var stored = FromStored(type)(value);

            Assert.AreEqual(type, stored.GetType().Name);
            Assert.AreEqual(value, ValueOf(stored), "FromStored cambia el valor guardado.");
        }

        [TestMethod]
        [DynamicData(nameof(Valid))]
        public void FromStored_Passing_ValidValue_Returns_EqualToCreate(string type, string value)
        {
            var created = Create(type)(value);
            var stored = FromStored(type)(value);

            Assert.AreEqual(created, stored);
            Assert.IsTrue(created == stored);
            Assert.AreEqual(created.GetHashCode(), stored.GetHashCode());
            Assert.AreEqual(ValueOf(created), ValueOf(stored));
        }

        [TestMethod]
        [DataRow("Email")]
        [DataRow("Name")]
        [DataRow("Subdomain")]
        [DataRow("TenantName")]
        public void FromStored_Passing_Null_Returns_NullValue(string type)
        {
            var stored = FromStored(type)(null);

            Assert.AreEqual(type, stored.GetType().Name);
            Assert.IsNull(ValueOf(stored));
        }

        [TestMethod]
        public void FromStored_Passing_SubdomainWithCapitals_Returns_ValueAsStored()
        {
            var stored = Stored<Subdomain>("Acme");

            Assert.AreEqual("Acme", stored.Value, "FromStored pasa a minúsculas como Create.");
            Assert.AreNotEqual(Subdomain.Create("Acme"), stored);
            Assert.AreEqual(Subdomain.Create("acme"), Stored<Subdomain>("acme"));
        }

        [TestMethod]
        public void FromStored_Is_Not_Public_On_The_Class()
        {
            foreach (var type in new[] { typeof(Email), typeof(Name), typeof(Subdomain), typeof(TenantName) })
            {
                Assert.IsFalse(type.GetMethods().Any(m => m.Name == "FromStored"), $"{type.Name}.FromStored se puede llamar sin el genérico.");
            }
        }

        // Lo guardado puede traer caracteres que Create no admite: al normalizar un nombre se quitan todos,
        // también la arroba, que sólo se conserva al normalizar un correo.
        [TestMethod]
        public void ToNormalize_Passing_StoredNameWithAt_Returns_WithoutAt()
        {
            Assert.AreEqual("AnaPerez", Stored<Name>("Ana@Perez").ToNormalize());
            Assert.AreEqual("AcmeSL", Stored<TenantName>("Acme@SL").ToNormalize());
            Assert.AreEqual("ana@kitpymescom", Stored<Email>("ana@kitpymes.com").ToNormalize());
        }
    }
}

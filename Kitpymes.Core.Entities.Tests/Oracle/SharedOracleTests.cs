using Kitpymes.Core.Entities.Enumerations;
using Kitpymes.Core.Entities.ValueObjects;
using Kitpymes.Core.Shared.Extensions;
using Kitpymes.Core.Shared.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace Kitpymes.Core.Entities.Tests.Oracle
{
    // Entities 3.0.0 ya no depende de Kitpymes.Core.Shared: copia internamente lo que usaba.
    // Estos tests comparan con Shared: las mismas entradas se aceptan o se rechazan igual y con el mismo mensaje. Sólo
    // cambia la excepción (de SharedException a las de .NET). La regla del correo de la 4.0.0 es la de Shared 3.0.0: la
    // regla simple de la 2.1.2 (privada allí; los tests usan Shared 2.1.2), con los límites de longitud y sin salto de
    // línea al final. Con Shared 3.0.0, comparar con Regexp.ForEmail y ToIsEmail.
    [TestClass]
    public class SharedOracleTests
    {
        private static readonly string SharedEmailRule = (string)typeof(Regexp)
            .GetField("EmailRule", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
            .GetRawConstantValue()!;

        private static bool SharedIsEmail(string? value)
            => value is not null
                && value.Length <= 254
                && value.IndexOf('@', StringComparison.Ordinal) <= 64
                && !value.EndsWith('\n')
                && System.Text.RegularExpressions.Regex.IsMatch(value, SharedEmailRule, System.Text.RegularExpressions.RegexOptions.CultureInvariant);

        // El mensaje de Shared para un correo que no vale (no lleva el valor): el de un caso que rechazan las dos reglas.
        private static string? ForSharedRejection(string? value) => value is null || !value.ToIsEmail() ? value : "no-es-un-correo";

        private static string SharedMessage(Action action)
        {
            try
            {
                action();
            }
            catch (SharedException exception)
            {
                return exception.Message;
            }

            Assert.Fail("Shared no lanzó SharedException.");
            return string.Empty;
        }

        private static void AssertSameRejection<TException>(Action entities, Action shared, string parameter)
            where TException : ArgumentException
        {
            var expected = SharedMessage(shared);

            var exception = Assert.ThrowsExactly<TException>(entities);

            Assert.AreEqual(parameter, exception.ParamName);
            Assert.AreEqual(new ArgumentException(expected, parameter).Message, exception.Message);
        }

        private static void AssertSameRejection(string? value, Action entities, Action shared, string parameter)
        {
            if (value is null)
            {
                AssertSameRejection<ArgumentNullException>(entities, shared, parameter);
            }
            else
            {
                AssertSameRejection<ArgumentException>(entities, shared, parameter);
            }
        }

        [TestMethod]
        [DataRow("ana@kitpymes.com")]
        [DataRow("a.b-c_1@d-e.es")]
        [DataRow("ana@kitpymes.co.uk")]
        [DataRow("ana@kitpymes")]
        [DataRow("ana kitpymes.com")]
        [DataRow("ana@kitpymes.comercial")]
        [DataRow("ñ@kitpymes.com")]
        [DataRow("ana+facturas@gmail.com")]
        [DataRow("ana@dominio.info")]
        [DataRow("ana@estudio.travel")]
        [DataRow("ana@tienda.online")]
        [DataRow("ana@empresa.com.ar")]
        [DataRow("ana@ayto.gob.es")]
        [DataRow("ana@uni.ac.uk")]
        [DataRow("ana@mail.empresa.com")]
        [DataRow("ana@a.b.c.empresa.es")]
        [DataRow("o'neil@empresa.ie")]
        [DataRow("ana_lopez-g@empresa.es")]
        [DataRow("ANA@EMPRESA.ES")]
        [DataRow("ana@xn--and-6ma2c.com")]
        [DataRow("1234@empresa.es")]
        [DataRow("a@b.co")]
        [DataRow("ana.lopez@empresa.es")]
        [DataRow("josé@empresa.es")]
        [DataRow("ana@ñandú.es")]
        [DataRow("a@b.c")]
        [DataRow("taro.@docomo.ne.jp")]
        [DataRow("ana@-empresa.com")]
        [DataRow("ana@empresa-.com")]
        [DataRow("ana")]
        [DataRow("a@b@c.com")]
        [DataRow("ana@empresa")]
        [DataRow("ana@.com")]
        [DataRow("ana@empresa.")]
        [DataRow("ana@empresa..com")]
        [DataRow(".ana@empresa.com")]
        [DataRow("ana..@empresa.com")]
        [DataRow("an..a@empresa.com")]
        [DataRow("@empresa.com")]
        [DataRow("ana lopez@empresa.com")]
        [DataRow(" ana@empresa.com")]
        [DataRow("ana@empresa.com ")]
        [DataRow("<ana@empresa.com>")]
        [DataRow("Ana <ana@empresa.com>")]
        [DataRow("a,b@empresa.com")]
        [DataRow("\"ana\"@empresa.com")]
        [DataRow("ana@[1.2.3.4]")]
        [DataRow("ana;b@empresa.com")]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow(null)]
        public void Email_Accepts_And_Rejects_Like_Shared(string? email)
        {
            if (SharedIsEmail(email))
            {
                Assert.AreEqual(email, Email.Create(email).Value);
            }
            else
            {
                AssertSameRejection(email, () => Email.Create(email), () => ForSharedRejection(email).ToThrowIfNotEmail("email"), "email");
            }
        }

        // Los casos de la regla del correo que no caben en DataRow (saltos de línea, control, invisibles).
        [TestMethod]
        public void Email_Control_And_Invisible_Like_Shared()
        {
            var emails = new[]
            {
                "ana@empresa.com\n",
                "ana@empresa.com\r\nBcc: otro@empresa.com",
                "ana\t@empresa.com",
                "ana\u0000@empresa.com",
                "ana@empresa.com\u00A0",
                "ana@empresa.com\u2028",
                "ana\u200B@empresa.com",
                "ana@\u202Emoc.asrepme",
                "\uFEFFana@empresa.com",
                "ana\u00AD@empresa.com",
                "ana\uD800@empresa.com",
            };

            for (var i = 0; i < emails.Length; i++)
            {
                if (SharedIsEmail(emails[i]))
                {
                    Assert.AreEqual(emails[i], Email.Create(emails[i]).Value, "Caso número " + i);
                }
                else
                {
                    Assert.ThrowsExactly<ArgumentException>(() => Email.Create(emails[i]), "Caso número " + i);
                }
            }
        }

        // La regla del correo es la misma cadena que la de Shared, con las mismas opciones (las muestras de arriba
        // son la segunda red).
        [TestMethod]
        public void Email_Is_The_Same_Rule_As_Shared()
        {
            var field = typeof(Email).Assembly.GetType("Kitpymes.Core.Entities.Internal.InternalExtensions")!
                .GetField("ForEmail", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;

            Assert.AreEqual(SharedEmailRule, field.GetRawConstantValue());
        }

        [TestMethod]
        [DataRow("Ana")]
        [DataRow("José María")]
        [DataRow("Ñandú Øster ħ")]
        [DataRow("Ana1")]
        [DataRow("O'Neil")]
        [DataRow("")]
        [DataRow(null)]
        public void Name_Accepts_And_Rejects_Like_Shared(string? name)
        {
            if (name.ToIsName())
            {
                Assert.AreEqual(name, Name.Create(name).Value);
                Assert.AreEqual(name, FullName.Create(name).FirstName);
            }
            else
            {
                AssertSameRejection(name, () => Name.Create(name), () => name.ToThrowIfNotName("name"), "name");
                AssertSameRejection(name, () => FullName.Create(name), () => name.ToThrowIfNotName("firstName"), "firstName");
            }
        }

        [TestMethod]
        [DataRow("kitpymes")]
        [DataRow("Mi-Sub.dominio_1")]
        [DataRow("con espacio")]
        [DataRow("ñ")]
        [DataRow("")]
        [DataRow(null)]
        public void Subdomain_Accepts_And_Rejects_Like_Shared(string? subdomain)
        {
            if (subdomain.ToIsSubdomain())
            {
                Assert.AreEqual(subdomain.ToLowerInvariant(), Subdomain.Create(subdomain).Value);
            }
            else
            {
                AssertSameRejection(subdomain, () => Subdomain.Create(subdomain), () => subdomain.ToThrowIfNotSubdomain("subdomain"), "subdomain");
            }
        }

        [TestMethod]
        [DataRow("José María")]
        [DataRow("  Ação Ñandú  ")]
        [DataRow("Çé ħ")]
        [DataRow("Ana")]
        public void ToNormalize_Is_The_Same_As_Shared(string value)
        {
            Assert.AreEqual(value.ToNormalize(), Name.Create(value).ToNormalize());
        }

        [TestMethod]
        [DataRow("josé.maría-1@kitpymes.com")]
        [DataRow("ana_ñ@kitpymes.es")]
        public void Email_ToNormalize_Is_The_Same_As_Shared(string value)
        {
            Assert.AreEqual(value.ToReplaceSpecialChars("@"), Email.Create(value).ToNormalize());
        }

        [TestMethod]
        [DataRow("kitpymes_01")]
        public void TenantName_ToNormalize_Is_The_Same_As_Shared(string value)
        {
            Assert.AreEqual(value.ToNormalize(), TenantName.Create(value).ToNormalize());
        }

        [TestMethod]
        [DataRow(null, "456")]
        [DataRow("", "456")]
        [DataRow(" ", "456")]
        public void Address_Required_Like_Shared(string? street, string postalCode)
        {
            AssertSameRejection(street, () => Address.Create(street!, 1, postalCode, "Busot", "Alicante", "España"), () => street.ToThrowIfNullOrEmpty("street"), "street");
        }

        [TestMethod]
        [DataRow("postalCode", null)]
        [DataRow("postalCode", " ")]
        [DataRow("city", null)]
        [DataRow("city", "")]
        [DataRow("state", null)]
        [DataRow("state", " ")]
        [DataRow("country", null)]
        [DataRow("country", "")]
        public void Address_Other_Fields_Required_Like_Shared(string field, string? value)
        {
            var address = Address.Create("Mayor", 1, "03580", "Busot", "Alicante", "España");
            Action change = field switch
            {
                "postalCode" => () => address.ChangePostalCode(value),
                "city" => () => address.ChangeCity(value),
                "state" => () => address.ChangeState(value),
                _ => () => address.ChangeCountry(value),
            };

            AssertSameRejection(value, change, () => value.ToThrowIfNullOrEmpty(field), field);
        }

        [TestMethod]
        [DataRow("Ana1")]
        [DataRow("")]
        [DataRow(null)]
        public void FullName_Last_And_Middle_Like_Shared(string? name)
        {
            var fullName = FullName.Create("Ana");

            AssertSameRejection(name, () => fullName.ChangeLastName(name), () => name.ToThrowIfNotName("lastName"), "lastName");
            AssertSameRejection(name, () => fullName.ChangeMiddleName(name), () => name.ToThrowIfNotName("middleName"), "middleName");
        }

        [TestMethod]
        [DataRow(-1L)]
        [DataRow(0L)]
        [DataRow(1L)]
        [DataRow(long.MaxValue)]
        public void Telephone_Number_Accepted_And_Rejected_Like_Shared(long number)
        {
            if (number.ToIsLess(1))
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => Telephone.Create("34", number));
            }
            else
            {
                Assert.AreEqual(number, Telephone.Create("34", number).Number);
            }
        }

        [TestMethod]
        [DataRow(-2)]
        [DataRow(-1)]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(int.MaxValue)]
        public void Enumeration_Id_Accepted_And_Rejected_Like_Shared(int id)
        {
            if (id.ToIsOutRange(0, 3))
            {
                Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = new CardEnum(id, "x", "x"));
            }
            else
            {
                Assert.AreEqual(id, new CardEnum(id, "x", "x").Id);
            }
        }

        [TestMethod]
        public void Currency_Without_Culture_Like_Shared()
        {
            CultureInfo? none = Currency.GetCultureInfo(Currency.CodeName.None);

            Assert.IsNull(none);
            AssertSameRejection<ArgumentNullException>(() => Currency.Create(Currency.CodeName.None), () => none.ToThrowIfNullOrEmpty("GetCultureInfo(codeString)"), "GetCultureInfo(codeString)");
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        public void Address_Number_Less_Than_One_Like_Shared(int number)
        {
            AssertSameRejection<ArgumentOutOfRangeException>(() => Address.Create("Mayor", number, "03580", "Busot", "Alicante", "España"), () => number.ToThrowIfLess(1, "number"), "number");
        }

        [TestMethod]
        [DataRow(0L)]
        [DataRow(-5L)]
        public void Telephone_Number_Less_Than_One_Like_Shared(long number)
        {
            AssertSameRejection<ArgumentOutOfRangeException>(() => Telephone.Create("34", number), () => number.ToThrowIfLess(1, "number"), "number");
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        public void Telephone_Prefix_Required_Like_Shared(string? prefix)
        {
            AssertSameRejection(prefix, () => Telephone.Create(prefix, 600000000), () => prefix.ToThrowIfNullOrEmpty("prefix"), "prefix");
        }

        [TestMethod]
        [DataRow(-1)]
        [DataRow(-10)]
        public void Money_Decimals_Less_Than_Zero_Like_Shared(int numbeOfDecimals)
        {
            var currency = Currency.Create(Currency.CodeName.EUR);

            AssertSameRejection<ArgumentOutOfRangeException>(() => Money.Create(10, currency, numbeOfDecimals), () => numbeOfDecimals.ToThrowIfLess(0, "numbeOfDecimals"), "numbeOfDecimals");
        }

        [TestMethod]
        [DataRow(-1)]
        [DataRow(4)]
        public void Enumeration_Id_Out_Of_Range_Like_Shared(int id)
        {
            AssertSameRejection<ArgumentOutOfRangeException>(() => _ = new CardEnum(id, "x", "x"), () => id.ToThrowIfOutRange(0, 3, "id"), "id");
            AssertSameRejection<ArgumentOutOfRangeException>(() => _ = new SubscriptionEnum(id, "x", "x"), () => id.ToThrowIfOutRange(0, 3, "id"), "id");
        }

        [TestMethod]
        [DataRow(-1)]
        [DataRow(2)]
        public void StatusEnum_Id_Out_Of_Range_Like_Shared(int id)
        {
            AssertSameRejection<ArgumentOutOfRangeException>(() => _ = new StatusEnum(id, "x"), () => id.ToThrowIfOutRange(0, 1, "id"), "id");
        }

        [TestMethod]
        [DataRow(3)]
        public void GenderEnum_Id_Out_Of_Range_Like_Shared(int id)
        {
            AssertSameRejection<ArgumentOutOfRangeException>(() => _ = new GenderEnum(id, "x", "x"), () => id.ToThrowIfOutRange(0, 2, "id"), "id");
        }

        [TestMethod]
        [DataRow(5)]
        public void LogEnum_Id_Out_Of_Range_Like_Shared(int id)
        {
            AssertSameRejection<ArgumentOutOfRangeException>(() => _ = new LogEnum(id, "x", "x"), () => id.ToThrowIfOutRange(0, 4, "id"), "id");
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(3)]
        public void Enumeration_Id_In_Range_Is_Accepted(int id)
        {
            Assert.AreEqual(id, new CardEnum(id, "x", "x").Id);
        }
    }
}

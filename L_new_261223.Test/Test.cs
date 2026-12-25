using L_new_261223;

namespace L_new_261223.Test
{
    public class Test
    {
        [Fact]
        public void TestPkwTagespreis()
        {
            Fahrzeug pkw1 = new Pkw(45, "EER4441", "bmw", new DateTime(2023, 10, 30, 10, 34, 6));
            pkw1.ToString();
            Assert.Equal(45, pkw1.Tagespreis());
        }

        [Fact]
        public void TestElektroautoTagespreis()
        {
            Fahrzeug e1 = new Elektroauto(600, 60, "EER4441", "bmw", new DateTime(2023, 10, 30, 10, 34, 6));
            Assert.Equal(54, e1.Tagespreis());
        }

        [Fact]
        public void TestKleinbusTagespreis()
        {
            Fahrzeug k1 = new Kleinbus(9, 70, "EER4441", "bmw", new DateTime(2023, 10, 30, 10, 34, 6));
            Assert.Equal(102, k1.Tagespreis());
        }

        [Fact]
        public void TestLkwTagespreis()
        {
            Fahrzeug lkw1 = new Lkw(7.5m, 24, "EER4441", "bmw", new DateTime(2023, 10, 30, 10, 34, 6));
            Assert.Equal(180, lkw1.Tagespreis());
        }





        [Fact]
        public void TestPkwDatenUngueltig()
        {
            Assert.Throws<System.ArgumentException>(() => new Pkw(-4, "EER4441", "mercedes", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Pkw(4, "EER", "mercedes", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Pkw(4, "EER4441", "", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Pkw(4, "EER4441", "mercedes", new DateTime(1212, 11, 04, 10, 55, 45)));
        }

        [Fact]
        public void TestElektroautoDatenUngueltig()
        {
            Assert.Throws<System.ArgumentException>(() => new Elektroauto(-550000, 4, "EER4441", "mercedes", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Elektroauto(550000, -4, "EER4441", "mercedes", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Elektroauto(550000, 4, "EER", "mercedes", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Elektroauto(550000, 4, "EER4441", "", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Elektroauto(550000, 4, "EER4441", "mercedes", new DateTime(1212, 11, 04, 10, 55, 45)));
        }

        [Fact]
        public void TestKleinbusDatenUngueltig()
        {
            Assert.Throws<System.ArgumentException>(() => new Kleinbus(222222, 4, "EER4441", "mercedes", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Kleinbus(7, -4, "EER4441", "mercedes", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Kleinbus(7, 4, "EER", "mercedes", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Kleinbus(7, 4, "EER4441", "", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Kleinbus(7, 4, "EER4441", "mercedes", new DateTime(1212, 11, 04, 10, 55, 45)));
        }

        [Fact]
        public void TestLkwDatenUngueltig()
        {
            Assert.Throws<System.ArgumentException>(() => new Lkw(-8, 4, "EER4441", "mercedes", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Lkw(8, -4, "EER4441", "mercedes", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Lkw(8, 4, "EER", "mercedes", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Lkw(8, 4, "EER4441", "", new DateTime(2017, 11, 04, 10, 55, 45)));
            Assert.Throws<System.ArgumentException>(() => new Lkw(8, 4, "EER4441", "mercedes", new DateTime(1212, 11, 04, 10, 55, 45)));
        }




        [Fact]
        public void TestGleichheit()
        {
            Fahrzeug a = new Pkw(45, "EER4441", "bmw", new DateTime(2017, 11, 04, 10, 55, 45));
            Fahrzeug b = new Pkw(60, "eer4441", "xxx", new DateTime(2017, 11, 04, 10, 55, 45));
            Fahrzeug c = new Pkw(45, "EER7878", "bmw", new DateTime(2017, 11, 04, 10, 55, 45));

            Assert.True(a.Equals(b));
            Assert.True(a == b);

            Assert.False(a.Equals(c));
            Assert.True(a != c);

            Assert.False(a.Equals(null));
            Assert.False(a == null);
        }





        [Fact]
        public void TestAufnehmen()
        {
            var v = new Verleih();
            Fahrzeug a = new Pkw(45, "EER4441", "bmw", new DateTime(2017, 11, 04, 10, 55, 45));
            Fahrzeug b = new Pkw(45, "EER4441", "bmw", new DateTime(2017, 11, 04, 10, 55, 45));

            Assert.True(v.Aufnehmen(a));
            Assert.False(v.Aufnehmen(b));
        }



        [Fact]
        public void TestAusscheiden()
        {
            var v = new Verleih();
            v.Aufnehmen(new Pkw(45, "EER4441", "bmw", new DateTime(2017, 11, 04, 10, 55, 45)));

            Assert.False(v.Ausscheiden("erfh5353"));
            Assert.True(v.Ausscheiden("EER4441"));
        }


        [Fact]
        public void TestAlteAusscheiden()
        {
            var v = new Verleih();
            v.Aufnehmen(new Pkw(45, "aaaaaa1", "bmw", new DateTime(2017, 11, 04, 10, 55, 45)));
            v.Aufnehmen(new Pkw(67, "aaaaaa2", "bmw", new DateTime(2013, 11, 04, 10, 55, 45)));
            v.Aufnehmen(new Pkw(44, "aaaaaa3", "bmw", new DateTime(2009, 11, 04, 10, 55, 45)));

            Assert.Equal(2, v.AlteAusscheiden(new DateTime(2015, 11, 04, 10, 55, 45)));
        }



    }
}

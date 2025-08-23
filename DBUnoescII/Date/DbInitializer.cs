using System.Diagnostics;
using DBUnoescII.Data;
using DBUnoescII.Models;
using DBUnoescII.Models;

namespace DBUnoescII.Date
{
    public static class DbInitializer
    {
        public static void Initialize(FlowerContext context)
        {
            context.Database.EnsureCreated();

            // Look for any students.
            if (context.Client.Any())
            {
                return;   // DB has been seeded
            }

            var clients = new Clients[]
            {
            new Clients{FirstMidName="Luan",LastName="Cardoso",EnrollmentDate=DateTime.Parse("2012-08-03")},
            new Clients{FirstMidName="Jose",LastName="Alves",EnrollmentDate=DateTime.Parse("2015-02-08")},
            new Clients{FirstMidName="Mauro",LastName="Cesar",EnrollmentDate=DateTime.Parse("2020-03-10")},
            new Clients{FirstMidName="Gytis",LastName="Barzdukas",EnrollmentDate=DateTime.Parse("2002-09-01")},
            new Clients{FirstMidName="Yan",LastName="Li",EnrollmentDate=DateTime.Parse("2002-09-01")},
            new Clients{FirstMidName="Peggy",LastName="Justice",EnrollmentDate=DateTime.Parse("2001-09-01")},
            new Clients{FirstMidName="Laura",LastName="Norman",EnrollmentDate=DateTime.Parse("2003-09-01")},
            new Clients{FirstMidName="Nino",LastName="Olivetto",EnrollmentDate=DateTime.Parse("2005-09-01")},
            new Clients{FirstMidName="Buceta",LastName="Olivetto",EnrollmentDate=DateTime.Parse("2005-09-01")}
            };
            foreach (Clients s in clients)
            {
                context.Client.Add(s);
            }

            // Look for any students.
            if (context.Client.Any())
            {
                return;   // DB has been seeded
            }

            var flower = new Flower[]
            {
            new Flower{Name="Jasmim"},
            new Flower{Name="Rosa"},
            new Flower{Name="Lirio"},
            new Flower{Name="Petunia"},
            new Flower{Name="Violeta"},
            new Flower{Name="Alfazema"},
            new Flower{Name="Copo de Leite"}
            };
            foreach (Flower s in flower)
            {
                context.Flowers.Add(s);
            }

            context.SaveChanges();

        }
    }
}

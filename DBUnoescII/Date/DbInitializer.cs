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
            new Clients{FirstMidName="Carson",LastName="Alexander",EnrollmentDate=DateTime.Parse("2005-09-01")},
            new Clients{FirstMidName="Meredith",LastName="Alonso",EnrollmentDate=DateTime.Parse("2002-09-01")},
            new Clients{FirstMidName="Arturo",LastName="Anand",EnrollmentDate=DateTime.Parse("2003-09-01")},
            new Clients{FirstMidName="Gytis",LastName="Barzdukas",EnrollmentDate=DateTime.Parse("2002-09-01")},
            new Clients{FirstMidName="Yan",LastName="Li",EnrollmentDate=DateTime.Parse("2002-09-01")},
            new Clients{FirstMidName="Peggy",LastName="Justice",EnrollmentDate=DateTime.Parse("2001-09-01")},
            new Clients{FirstMidName="Laura",LastName="Norman",EnrollmentDate=DateTime.Parse("2003-09-01")},
            new Clients{FirstMidName="Nino",LastName="Olivetto",EnrollmentDate=DateTime.Parse("2005-09-01")}
            };
            foreach (Clients s in clients)
            {
                context.Client.Add(s);
            }
            context.SaveChanges();

        }
    }
}

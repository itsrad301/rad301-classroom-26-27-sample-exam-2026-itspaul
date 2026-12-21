using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Sample_exam_DataModel_2026
{
    public class FlightContext: DbContext
    {
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Passenger> Passengers { get; set; }

        public FlightContext()
        {
            
        }
        // Used when adding as a service in the MVC project and when migrations are done from the MVC project 
        public FlightContext(DbContextOptions<FlightContext> options) : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Used when migrations and seeding are done from the class library project
            var myconnectionstring = "Data Source = (localdb)\\mssqllocaldb;Database=FlightDBS0000095;Trusted_Connection=True;";
            optionsBuilder.UseSqlServer(myconnectionstring)
                
              .LogTo(Console.WriteLine,
                     new[] { DbLoggerCategory.Database.Command.Name },
                     LogLevel.Information).
                        EnableSensitiveDataLogging(true); base.OnConfiguring(optionsBuilder);
        }
        // Week 10 lab code used here and amended
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Flight>().HasData(Get<FlightMapper, Flight>("Sample_exam_DataModel_2026.Flights.csv").ToArray());
            modelBuilder.Entity<Passenger>().HasData(Get<PassengerMapper, Passenger>("Sample_exam_DataModel_2026.Passenger.csv").ToArray());
        }

        public static List<T> Get<U, T>(string resourceName) where U : ClassMap where T : class
        {
            // Get the current assembly
            Assembly assembly = Assembly.GetExecutingAssembly();
            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {   // create a stream reader
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    CsvConfiguration configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
                    { HasHeaderRecord = true, HeaderValidated = null, MissingFieldFound = null };
                    // create a csv reader dor the stream
                    CsvReader csvReader = new CsvReader(reader, configuration);
                    csvReader.Context.RegisterClassMap<U>();
                    return csvReader.GetRecords<T>().ToList();
                }
            }
        }
    }
}

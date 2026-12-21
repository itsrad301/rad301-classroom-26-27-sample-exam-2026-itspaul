using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sample_exam_DataModel_2026
{
    public class FlightMapper:ClassMap<Flight>
    {
        public FlightMapper()
        {
            string format = "dd/MM/yyyy";
            var msMY = CultureInfo.GetCultureInfo("en-ie");

            Map(m => m.FlightID).Name("FlightID");
            Map(m => m.FlightNumber).Name("FlightNumber");
            Map(m => m.DepartureDate).Name("DepartureDate")
                .TypeConverterOption.Format(format)
                .TypeConverterOption.CultureInfo(msMY);
            Map(m => m.Origin).Name("Origin");
            Map(m => m.Destination).Name("Destination");
            Map(m => m.Country).Name("Country");
            Map(m => m.MaxSeats).Name("MaxSeats");
        }
    }
}

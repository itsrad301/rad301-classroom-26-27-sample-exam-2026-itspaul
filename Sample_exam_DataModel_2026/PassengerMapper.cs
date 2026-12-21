using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sample_exam_DataModel_2026
{
    public class PassengerMapper:ClassMap<Passenger>    
    {
        public PassengerMapper()
        {

            Map(m => m.PassengerID).Name("PassengerID");
            Map(m => m.Name).Name("Name");
            Map(m => m.TicketType).Name("TicketType");
            Map(m => m.TicketPrice).Name("TicketPrice");
            Map(m => m.BaggageCharge).Name("BaggageCharge");
            Map(m => m.FlightNumber).Name("FlightNumber");
        }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sample_exam_DataModel_2026
{
    public class Passenger
    {
        [Key]
        public int PassengerID { get; set; }
        public string? Name { get; set; }
        public string? TicketType { get; set; }
        public decimal TicketPrice { get; set; }
        public decimal BaggageCharge { get; set; }
        // Foreign key for Flight
        [ForeignKey("Flight")]
        public int? FlightNumber { get; set; }
        public Flight? Flight { get; set; }
    }
}
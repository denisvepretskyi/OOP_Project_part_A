using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_A
{
    public class Concert : IConcert
    {

        public string Date { get; set; }
        public string Time { get; set; }

        public int TicketPrice { get; set; }
        public int TicketQuantity { get; set; }

        public List<Ticket> Tickets { get; private set; }
        public List<Goer> Goers { get; private set; }

        public Band Band { get; set; }


        public Concert(Band band, string date, string time, int ticketPrice)
        {
            throw new NotImplementedException();
        }

         public void GenerateTickets(int ticketQuantity)
         {
            throw new NotImplementedException();
         }

        public Ticket SaleTicket()
        {
            throw new NotImplementedException();
        }

        public bool AddGoerToList(Goer goer)
        {
            throw new NotImplementedException();
        }
    }
}

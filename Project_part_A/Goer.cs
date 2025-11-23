using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_A
{
    public class Goer : IInformable, IGoer
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Ticket Ticket { get; set; }

        public Goer(string name, int age)
        {
            throw new NotImplementedException();
        }

        
        public Ticket BuyTicket(Concert concert)
        {
            throw new NotImplementedException();            
        }

        public bool ReturnTicket(Concert concert)
        {
            throw new NotImplementedException();
        }

        public string GetInfo()
        {
            throw new NotImplementedException();
        }
    }
}

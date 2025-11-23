using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_part_A
{
    public class Band : IInformable, IBand
    {
        public string Name { get; set; }
        private string Genre { get; set; }

        public bool IsChecked { get; private set; }

        public Band(string name, string genre)
        {
            throw new NotImplementedException();
        }

        public string GetInfo()
        {
            throw new NotImplementedException();
        }


        public void SoundCheck()
        {
            throw new NotImplementedException();
        }

        public bool PlayConcert()
        {
            throw new NotImplementedException();
        }
    }
}

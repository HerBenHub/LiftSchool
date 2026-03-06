using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Lift
{
    public class Data
    {

        public List<Lift> ReadAll()
        {
            List<Lift> lifts = new List<Lift>();
            
            using(StreamReader sr = new StreamReader("lift.txt"))
            {
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    string[] parts = line.Split(' ');
                    Lift lift = new Lift();
                    lift.Ido = DateTime.Parse(parts[0]);
                    lift.CardId = int.Parse(parts[1]);
                    lift.Indulo = int.Parse(parts[2]);
                    lift.Cel = int.Parse(parts[3]);
                    lifts.Add(lift);
                }
            }

            return lifts;
        }
    }
}

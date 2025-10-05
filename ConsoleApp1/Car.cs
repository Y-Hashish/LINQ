using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Car  
        : IEquatable<Car>
    {
        public double price;
        public string number;
        public int speed { get; set; }
        public int model { get; set; }
        public string color { get; set; }
        public  List<string> safty { get; set; }

        public bool Equals(Car? other)
        {
            if (other == null) return false;
            return this.price == other.price && this.number == other.number && this.speed == other.speed && this.model == other.model && this.color == other.color && this.safty.SequenceEqual(other.safty);
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(price, model, number);
        }
    }
}

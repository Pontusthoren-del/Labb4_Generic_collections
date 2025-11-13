using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb4_Generic_collections
{
    internal class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public MenuItem(int id, string name, decimal price)
        {
            Id = id;
            Name = name;
            Price = price;
        }
        //Retunerar en sträng med rättens namn och pris i valutaformat.
        public override string ToString()
        {
            return $"{Id} - {Name} - {Price:C}";
        }
    }
}

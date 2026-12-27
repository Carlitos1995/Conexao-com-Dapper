using System;
using System.Collections.Generic;


namespace BaltaDataAcess.Models
{
    public class Carreira
    {
        public Carreira()
        {
            Items = new List<CareerItem>();
        }
        public Guid Id { get; set; }

        public string Titulo { get; set; }

        public IList<CareerItem> Items { get; set; }
    }
}
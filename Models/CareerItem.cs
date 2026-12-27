using System;

namespace BaltaDataAcess.Models
{
    public class CareerItem
    {
        public Guid Id { get; set; }

        public string Titulo { get; set; }

        public Course Course { get; set; }
    }
}
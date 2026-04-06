using System;
using System.Collections.Generic;
using System.Text;

namespace Pract__7_LABORATORY
{
    public class Sample
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public DateTime DateTaken { get; set; }
        public string Status { get; set; }
        public string Result { get; set; }

        public Sample(int id, string type, DateTime dateTaken, string status, string result)
        {
            Id = id;
            Type = type;
            DateTaken = dateTaken;
            Status = status;
            Result = result;
        }

        public override string ToString()
        {
            return $"№: {Id}, Тип: {Type}, Дата: {DateTaken.ToShortDateString()}, Статус: {Status}, Результат: {Result}";
        }
    }
}

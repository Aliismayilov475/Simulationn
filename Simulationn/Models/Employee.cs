using Mpa201.Models.Common;

namespace Mpa201.Models
{
    public class Employee:BaseEntity
    {
       
        public string FullName { get; set; }
        public string Title { get; set; }
        public string ImagePath { get; set; }
        public int PositionId { get; set; }
        public Position Position  { get; set; }
    }
}

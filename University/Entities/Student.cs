using University.Entities.Common;

namespace University.Entities
{
    public class Student:BaseEntity
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }

    }
}

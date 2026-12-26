namespace JavaScriptRWDDemo.Models
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Status => Age >= 18 ? "Adult" : "Minor";
    }
}


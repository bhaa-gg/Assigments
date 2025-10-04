namespace Assigments
{
    internal struct Person
    {
        public int Age { set; get; }
        public string Name { set; get; }

        public Person(  int age , string name)
        {
            Age = age;
            Name = name;
        }
        public override string ToString()
        {
            return $"name = {Name} ,age = {Age}";
        }
    }
}

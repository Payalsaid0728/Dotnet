class Program
{
    static void Main()
    {
        Dog d = new Dog();

        d.Eat();  // Inherited from Animal class
        d.Bark(); // Dog's own method
    }
}

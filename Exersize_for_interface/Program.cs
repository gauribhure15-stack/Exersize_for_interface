
//1.Create an interface for animals where different animals produce different sounds.


//using System;


//    public interface IAnimal
//    {
//        void MakeSound();
//    }


//    public class Dog : IAnimal
//    {
//        public void MakeSound()
//        {
//            Console.WriteLine("Woof!");
//        }
//    }


//    public class Cat : IAnimal
//    {
//        public void MakeSound()
//        {
//            Console.WriteLine("Meow!");
//        }
//    }
//    class Program
//    {
//        public static void Main(string[] args)
//        {
//            IAnimal dog= new Dog();
//            IAnimal cat = new Cat();

//        dog.MakeSound();
//    cat.MakeSound();
//    Console.WriteLine();


//    }
//}

//2.Design a vehicle interface that allows starting and stopping different vehicle types.

//using System;
//public interface IVehicle
//{
//    public void starting();
//    public void stoping();
//}
//public class Car:IVehicle
//{
//    public void starting()
//    {
//        Console.WriteLine("Car is Start");
//    }
//    public void stoping()
//    {
//        Console.WriteLine("Car is Stop");
//    }
//}
//public class Program
//{
//    public static void Main(string[]args)
//    {
//        IVehicle car=new Car();
//        car.starting();
//        car.stoping();
//        Console.WriteLine();
//    }
//}

//3.Create an interface that forces every person to introduce themselves using their name.

//using System;
//using System.Threading.Channels;


//public interface IPerson
//{
//   public void Introduce();
//}


//public class Student : IPerson
//{
//    public string Name { get; set; }

//    public Student(string name)
//    {
//        Name = name;
//    }

//    public void Introduce()
//    {
//        Console.WriteLine("Hi, my name is " + Name + ". I am a student.");
//    }
//}


//public class Teacher : IPerson
//{
//    public string Name { get; set; }

//    public Teacher(string name)
//    {
//        Name = name;
//    }

//    public void Introduce()
//    {
//        Console.WriteLine("Hello, my name is " + Name + ". I am a teacher.");
//    }
//}
//public class Program
//{
//    static void Main(string[] args)
//    {
//        IPerson student = new Student("Gauri");
//        IPerson teacher = new Teacher("Mrs. Joshi");

//        student.Introduce();
//        teacher.Introduce();

//        Console.WriteLine();
//    }

//    }

//4.Write a method that accepts any object implementing an animal interface and makes it perform its behavior.



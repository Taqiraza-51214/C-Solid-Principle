using Microsoft.VisualBasic;
using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
// SOLID is a set of five important principles in Object-Oriented Programming to make code:

// ✔ Easy to understand
// ✔ Easy to maintain
// ✔ Easy to extend
// ✔ Less buggy
// SOLID stands for:

//S — Single Responsibility Principle (SRP)

//O — Open/Closed Principle (OCP)

//L — Liskov Substitution Principle (LSP)

//I — Interface Segregation Principle (ISP)

//D — Dependency Inversion Principle (DIP)

// 1- Single Responsibility Principle (SRP)

//A class should have only one reason to change.

//Meaning:
//➡ A class should do only one job, not multiple tasks.

//Bad Example

//public class UserService
//{
//    public void AddUser(string name)
//{
//    // save to database
//}

//public void SendEmail(string email)
//{
//    // send email
//}
//}
// Problem:
// One class is doing two jobs → User management + Email sending.

//✅ Good Example (SRP)

public class UserService
{
    public void AddUser(string name)
    {
        // save to database
    }
}

public class EmailService
{
    public void SendEmail(string email)
    {
        // send email
    }
}
//Now each class has one responsibility.

//2- Open / Closed Principle(OCP)

//Software should be open for extension, but closed for modification.

//Meaning:
//➡ You should be able to add new features WITHOUT modifying existing code.

//Bad Example

//public class Discount
//{
//    public double GetDiscount(string type)
//    {
//        if (type == "Student") return 10;
//        if (type == "Senior") return 15;
//        return 0;
//    }
//}
//If you add a new discount type, you must modify the class → Violation.

//Good Example (OCP)

//Use inheritance or polymorphism:

//public abstract class Discount
//{
//    public abstract double GetDiscount();
//}

//public class StudentDiscount : Discount
//{
//    public override double GetDiscount() => 10;
//}

//public class SeniorDiscount : Discount
//{
//    public override double GetDiscount() => 15;
//}
//If you need a new discount, you add a new class but do NOT change old classes.   

//3- Liskov Substitution Principle (LSP)

//Child classes should replace parent classes without breaking anything.

//Meaning:
//➡ Subclasses must behave like their parent class.

//Bad Example

//public class Bird
//{
//    public virtual void Fly() { }
//}

//public class Ostrich : Bird
//{
//    public override void Fly()
//    {
//        throw new Exception("Ostrich cannot fly!");
//    }
//}
////Ostrich violates LSP because it changes expected behavior.
//// Good Example
//public abstract class Bird { }

//public interface IFlyable
//{
//    void Fly();
//}

//public class Sparrow : Bird, IFlyable
//{
//    public void Fly() { }
//}

//public class Ostrich : Bird
//{
//    // does not implement IFlyable
//}
//4.Interface Segregation Principle(ISP)

//Do not force a class to implement methods it does not need.

//Meaning:
//➡ Make small interfaces, not large ones.

//❌ Bad Example

//public interface IWorker
//{
//    void Work();
//    void Eat();
//}
//A Robot doesn’t eat, but it is forced to implement Eat() → Violation.

//Good Example (ISP)

//public interface IWork
//{
//    void Work();
//}

//public interface IEat
//{
//    void Eat();
//}

//public class Human : IWork, IEat
//{
//    public void Work() { }
//    public void Eat() { }
//}

//public class Robot : IWork
//{
//    public void Work() { }
//}
//Classes now implement only what they need.

//5.Dependency Inversion Principle(DIP)

//High - level modules should not depend on low-level modules. Both should depend on abstractions.

//Meaning:
//➡ Code should depend on interfaces, not concrete classes.

// ❌ Bad Example

//public class FileLogger
//{
//    public void Log(string message) { }
//}

//public class UserService
//{
//    private FileLogger logger = new FileLogger();  // tightly coupled

//    public void AddUser()
//    {
//        logger.Log("User added");
//    }
//}
//UserService depends on a specific logger class.
//Good Example (DIP)
//public interface ILogger
//{
//    void Log(string message);
//}

//public class FileLogger : ILogger
//{
//    public void Log(string message) { }
//}

//public class UserService
//{
//    private readonly ILogger logger;

//    public UserService(ILogger logger)
//    {
//        this.logger = logger;
//    }

//    public void AddUser()
//    {
//        logger.Log("User added");
//    }
//}
//Now you can pass any logger (DatabaseLogger, CloudLogger, etc.) → loosely coupled.
using System;

// ==========================================
// Part 01: Theoretical Questions
// ==========================================

// Q1
// An interface defines a contract that a class must follow. It specifies what a class can do, 
// not how it does it. We use interfaces instead of concrete classes to code against behavior, 
// not classes. 
// Three benefits of using interfaces:
// 1. Enable polymorphism without inheritance.
// 2. Remove tight coupling between classes (enables loose coupling and testability).
// 3. Enable multiple inheritance of behavior.

// Q2 - a
// The problem is a Method Name Conflict. Both interfaces have Greet(). Currently, the class 
// implements it once, so both interfaces share the exact same behavior and output "Hello / Ahlan".

// Q2 - b
// We fix this using Explicit Interface Implementation. We remove the "public" access modifier 
// and add the interface name before the method. 
// Example: void IEnglishSpeaker.Greet() { ... }

// Q2 - c
// No, you cannot call it directly on a Translator object. Explicit members are hidden from 
// the class reference. You MUST cast to the interface reference first to call them.
// Example: ((IEnglishSpeaker)translator).Greet();

// Q3
// A shallow copy copies the object but copies references for reference-type fields (they are shared). 
// A deep copy copies the object and all nested objects, creating fully independent duplicates.
// Use shallow copy when the object is immutable, has no nested reference state, and performance is critical.
// Use deep copy when objects must be isolated and modifications should not affect the original.
// The risk of a shallow copy is that changing a shared inner reference object affects both copies.

// Q4
// Output:
// Dev - Testing
// QA - Testing
// Explanation: ShallowCopy() creates a new Employee object, so the Title (string) is independent. 
// However, Dept is a reference type and is shared between both objects. Changing e2.Dept.Name 
// to "Testing" affects e1 as well.

// ==========================================
// Part 02: Practical 
// ==========================================

namespace MovieTicketBookingSystem
{
    // 1. Unified Printing
    public interface IPrintable
    {
        void Print();
    }

    // 2. Booking & Cancellation
    public interface IBookable
    {
        void Book();
        void Cancel();
    }

    // Utility class
    public class BookingHelper
    {
        public static void PrintAll(IPrintable[] printables)
        {
            for (int i = 0; i < printables.Length; i++)
            {
                if (printables[i] != null)
                {
                    printables[i].Print();
                }
            }
        }
    }

    // Base Ticket Class
    public abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        public int Id;
        public string MovieName;
        public double Price;
        public bool IsBooked;

        public void Book()
        {
            if (IsBooked)
            {
                Console.WriteLine("Booking failed: Ticket is already booked.");
            }
            else
            {
                IsBooked = true;
            }
        }

        public void Cancel()
        {
            if (!IsBooked)
            {
                Console.WriteLine("Cancellation failed: Ticket is not booked.");
            }
            else
            {
                IsBooked = false;
            }
        }

        public double GetPriceAfterTax()
        {
            // Adding 14% tax to match expected output (80 -> 91.2)
            return Price + (Price * 0.14);
        }

        public abstract void Print();

        // 3. Ticket Cloning
        public virtual object Clone()
        {
            // MemberwiseClone handles shallow copy. 
            // Strings are immutable, so this acts safely like a deep copy for our current fields.
            return this.MemberwiseClone();
        }
    }

    public class StandardTicket : Ticket
    {
        public string Seat;

        public override void Print()
        {
            string bookedStatus = IsBooked ? "Yes" : "No";
            Console.WriteLine($"[Ticket #{Id}] {MovieName} | Standard | Seat: {Seat} | Price: {Price} | After Tax: {GetPriceAfterTax()} | Booked: {bookedStatus}");
        }
    }

    public class VIPTicket : Ticket
    {
        public bool HasLoungeAccess;
        public double LoungeFee;

        public override void Print()
        {
            string bookedStatus = IsBooked ? "Yes" : "No";
            string loungeStatus = HasLoungeAccess ? "Yes" : "No";
            Console.WriteLine($"[Ticket #{Id}] {MovieName} | VIP | Lounge: {loungeStatus} | Fee: {LoungeFee} | Price: {Price} | After Tax: {GetPriceAfterTax()} | Booked: {bookedStatus}");
        }

        public override object Clone()
        {
            // Creating a full independent copy
            VIPTicket copy = (VIPTicket)this.MemberwiseClone();
            return copy;
        }
    }

    public class IMAXTicket : Ticket
    {
        public bool Is3D;

        public override void Print()
        {
            string bookedStatus = IsBooked ? "Yes" : "No";
            string threeDStatus = Is3D ? "Yes" : "No";
            Console.WriteLine($"[Ticket #{Id}] {MovieName} | IMAX | 3D: {threeDStatus} | Price: {Price} | After Tax: {GetPriceAfterTax()} | Booked: {bookedStatus}");
        }
    }

    public class Cinema : IPrintable
    {
        public Ticket[] Tickets;
        public int TicketCount;

        public Cinema()
        {
            Tickets = new Ticket[10];
            TicketCount = 0;
        }

        public void AddTicket(Ticket ticket)
        {
            if (TicketCount < Tickets.Length)
            {
                Tickets[TicketCount] = ticket;
                TicketCount++;
            }
        }

        public void Print()
        {
            for (int i = 0; i < TicketCount; i++)
            {
                Tickets[i].Print();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // a. Create a Cinema and open it.
            Console.WriteLine("=== Cinema Opened ===");
            Cinema cinema = new Cinema();

            // b. Create one of each ticket type, book all three, and add to Cinema.
            StandardTicket t1 = new StandardTicket { Id = 1, MovieName = "Inception", Seat = "A5", Price = 80 };
            VIPTicket t2 = new VIPTicket { Id = 2, MovieName = "Avengers", HasLoungeAccess = true, LoungeFee = 50, Price = 200 };
            IMAXTicket t3 = new IMAXTicket { Id = 3, MovieName = "Dune", Is3D = true, Price = 130 };

            t1.Book();
            t2.Book();
            t3.Book();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            // c. Print all tickets through the Cinema.
            Console.WriteLine("--- All Tickets");
            cinema.Print();

            // d. Clone a VIP ticket, change movie name, and print both to prove independence.
            Console.WriteLine("-- Clone Test");
            VIPTicket t4 = (VIPTicket)t2.Clone();
            t4.Id = 4;
            t4.MovieName = "Interstellar";
            t4.Cancel(); // Ensure it shows Booked: No for clone only

            Console.WriteLine("Original:");
            t2.Print();
            Console.WriteLine("Clone:");
            t4.Print();

            // e. Cancel one ticket and reprint it.
            Console.WriteLine("--- After Cancellation");
            t1.Cancel();
            t1.Print();

            // f. Use utility method to print an array of printable tickets.
            Console.WriteLine("--- BookingHelper.PrintAll");
            IPrintable[] printableArray = new IPrintable[] { t1, t2, t3 };
            BookingHelper.PrintAll(printableArray);

            // g. Close the Cinema.
            Console.WriteLine("=== Cinema Closed ===");
        }
    }
}
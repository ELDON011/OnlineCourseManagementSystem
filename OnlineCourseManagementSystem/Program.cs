using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineCourseManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Course c1, c2;
            c1=new Course();
            c2=new Course();

            c1.SetCousreName("c#");
            c1.SetInstructor("harsha");
            c1.SetOriginalPrice(100);
            c1.SetDiscountPercentage(50);
            c1.SetEnrollmentCount(100);

            c2.SetCousreName(".net");
            c2.SetInstructor("harsha");
            c2.SetOriginalPrice(100);
            c2.SetDiscountPercentage(80);
            c2.SetEnrollmentCount(120);

            c1.CalculateDisc();
            c2.CalculateDisc();

            c1.CalculateEnrollmentCount();
            c2.CalculateEnrollmentCount();

            System.Console.WriteLine("welcome");
            System.Console.WriteLine("Course no 1");
            System.Console.WriteLine("Course Name : " + c1.GetCousreName());
            System.Console.WriteLine("Instractor: " + c1.GetInstructor());
            System.Console.WriteLine("Orginal Price: " + c1.GetOriginalPrice());
            System.Console.WriteLine("Discount : " + c1.GetDiscountPercentage()+ "%");
            System.Console.WriteLine("Final Price: " + c1.GetFinalPrice());
            System.Console.WriteLine("Enrollment Count: " + c1.GetEnrollmentCount());

            System.Console.WriteLine();
            System.Console.WriteLine("Course no 2");
            System.Console.WriteLine("Course Name : " + c2.GetCousreName());
            System.Console.WriteLine("Instractor: " + c2.GetInstructor());
            System.Console.WriteLine("Orginal Price: " + c2.GetOriginalPrice());
            System.Console.WriteLine("Discount : " + c2.GetDiscountPercentage() + "%");
            System.Console.WriteLine("Final Price: " + c2.GetFinalPrice());
            System.Console.WriteLine("Enrollment Count: " + c2.GetEnrollmentCount());

            System.Console.ReadKey();


        }
    }
}

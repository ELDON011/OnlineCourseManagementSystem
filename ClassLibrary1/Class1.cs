
    public class Course
    {

    private string CourseName;
    private string Instructor;
    private double OriginalPrice;
    private double DiscountPercentage;
    private int EnrollmentCount;
    private double FinalPrice;

    public void SetCousreName(string cousreName)
    {
     this.CourseName = cousreName;   
    }
    public string GetCousreName()
    {
        return this.CourseName;
    }
     public void SetInstructor(string instructor)
    {
        this.Instructor = instructor; 
    }
    public string GetInstructor()
    {
        return this.Instructor; 
    }
    public void SetOriginalPrice(double originalPrice)
    {
        this.OriginalPrice = originalPrice;
    }
    public double GetOriginalPrice()
    {
        return this.OriginalPrice;
    }
   
    public void SetDiscountPercentage(double discountPercentage)
    {
       this.DiscountPercentage = discountPercentage;
    }

    public double GetDiscountPercentage()
    {
        return this.DiscountPercentage;
    }

    public void CalculateDisc()
    {
        double discountAmount = this.OriginalPrice * (this.DiscountPercentage / 100);
        this.FinalPrice = this.OriginalPrice - discountAmount;
    }
    public double GetFinalPrice()
    {
        return this.FinalPrice;
    }

    public void CalculateEnrollmentCount()
    {
        if (this.EnrollmentCount > 100)
        {
            System.Console.WriteLine("Best Seller"+this.CourseName);
        }
        else
        {
            System.Console.WriteLine("New Release"+this.CourseName);
        }
    }
    public void SetEnrollmentCount(int enrollmentCount)
    {
        this.EnrollmentCount = enrollmentCount;
    }
    public int GetEnrollmentCount()
    {
        return this.EnrollmentCount;
    }
}


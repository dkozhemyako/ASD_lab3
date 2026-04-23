using System;

public class Student
{
    private readonly string lastName;
    private readonly string firstName;
    private readonly int course;
    private readonly string studentCardNumber;
    private readonly string gender;
    private readonly string residence;

    public string LastName { get { return lastName; } }
    public string FirstName { get { return firstName; } }
    public int Course { get { return course; } }
    public string StudentCardNumber { get { return studentCardNumber; } }
    public string Gender { get { return gender; } }
    public string Residence { get { return residence; } }

    public Student(string lastName, string firstName, int course, string studentCardNumber, string gender, string residence)
    {
        if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("lastName is required");
        if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentException("firstName is required");
        if (course <= 0) throw new ArgumentException("course must be positive");
        if (string.IsNullOrWhiteSpace(studentCardNumber)) throw new ArgumentException("studentCardNumber is required");
        if (string.IsNullOrWhiteSpace(gender)) throw new ArgumentException("gender is required");
        if (string.IsNullOrWhiteSpace(residence)) throw new ArgumentException("residence is required");

        this.lastName = lastName;
        this.firstName = firstName;
        this.course = course;
        this.studentCardNumber = studentCardNumber;
        this.gender = gender;
        this.residence = residence;
    }

    
    public string GetKey()
    {
        return studentCardNumber;
    }
}
using System;

namespace Majula.Core.Models;

public class Customer
{
    public int Id { get; private set; }
    public string FName { get; set; }
    public string LName { get; set; }
    public string  Adress { get; set; }
    public string Home { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public bool Member { get; set; }
}

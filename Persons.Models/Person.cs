using System;

namespace Persons.Models;

public partial class Person
{
    public Guid Id { get; init; }
    public string LastName { get; set; }
    public string FirstName { get; set; }
}
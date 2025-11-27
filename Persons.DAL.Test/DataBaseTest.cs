using System;
using System.Collections.Generic;
using Persons.Models;

namespace Persons.DAL.Test;

public class DataBaseTest
{
    private const string ConnectionString 
        = "Server=127.0.0.1;Port=5432;Database=postgres;User Id=postgres;Password=1234;Search Path=test;";

    private const string IdOne = "BA22764A-4891-4C55-BDE3-09AA5C092B21";
    private const string IdTwo = "F77186C4-4176-4600-837E-DF9FEB7DAFEC";
    private readonly Person _person;
    private readonly DataBase _db;
    
    public DataBaseTest()
    {
        DataBaseTestInit.InitDbForTest(ConnectionString); //???

        _db = new DataBase(ConnectionString);
        _person = new Person()
        {
            Id = Guid.Parse(IdOne),
            LastName = "Anonimus",
            FirstName = "Anonim"
        };
    }

    [Fact]
    public void GetAll_Test()
    {
        DataBaseTestInit.InitDbForTest(ConnectionString);

        var expectedPersons = new List<Person>() { _person };

        var actualPersons = _db.GetAll();
        
        Assert.Multiple(
            () => Assert.NotEmpty(actualPersons),
            () => Assert.Equal(expectedPersons, actualPersons));
    }

    [Fact]
    public void GetById_Test()
    {
        DataBaseTestInit.InitDbForTest(ConnectionString);

        var expectedPerson = _person;

        var id = Guid.Parse(IdOne);
        var actualPerson = _db.GetById(id);
        
        Assert.Equal(expectedPerson, actualPerson);
    }
    
    [Fact]
    public void Add_Test()
    {
        DataBaseTestInit.InitDbForTest(ConnectionString);

        var newPerson = new Person()
        {
            Id = Guid.Parse(IdTwo),
            LastName = "Anonimus",
            FirstName = "Anonim"
        };
        
        _db.Add(newPerson);
        
        var expectedPersons = new List<Person>() { _person, newPerson };
        
        var actualPersons = _db.GetAll();
        
        Assert.Equal(expectedPersons, actualPersons);
    }

    [Fact]
    public void Delete_Test()
    {
        DataBaseTestInit.InitDbForTest(ConnectionString);
        
        _db.Delete(Guid.Parse(IdOne));

        var actualPersons = _db.GetAll();
        
        Assert.Empty(actualPersons);
    }
}
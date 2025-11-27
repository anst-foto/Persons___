using System;
using System.Collections.Generic;
using Dapper;
using Npgsql;
using Persons.Models;

namespace Persons.DAL;

public class DataBase : ICrud<Person>
{
    private readonly NpgsqlConnection _connection;

    public DataBase(string connectionString)
    {
        _connection = new NpgsqlConnection(connectionString);

        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
    }

    public IEnumerable<Person> GetAll()
    {
        _connection.Open();

        const string sql = "SELECT * FROM table_persons";
        var persons = _connection.Query<Person>(sql);
        
        _connection.Close();

        return persons;
    }

    public Person GetById(Guid id)
    {
        _connection.Open();

        const string sql = "SELECT * FROM table_persons WHERE id = @Id";
        var person = _connection.QuerySingle<Person>(sql, new {Id = id});
        
        _connection.Close();

        return person;
    }

    private void Exec(string sql, Person? person = null, Guid? id = null)
    {
        _connection.Open();

        if (person is null && id is not null)
        {
            _connection.Execute(sql, new {Id = id});
        } else if (person is not null && id is null)
        {
            _connection.Execute(sql, person);
        }
        else
        {
            throw new DbException("Ошибка выполнения запроса");
        }
        
        _connection.Close();
    }
    
    public void Add(Person entity)
    {
        const string sql = """
                           INSERT INTO table_persons(last_name, first_name) 
                           VALUES(@LastName, @FirstName);
                           """;
        Exec(sql, entity, null);
    }

    public void Update(Person entity)
    {
        const string sql = """
                           UPDATE table_persons
                           SET last_name = @LastName,
                               first_name = @FirstName
                           WHERE id = @Id;
                           """;
        Exec(sql, entity, null);
    }

    public void Delete(Guid id)
    {
        const string sql = "DELETE FROM table_persons WHERE id = @Id;";
        Exec(sql, person: null, id);
    }
}
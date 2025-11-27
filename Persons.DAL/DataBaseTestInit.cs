using Dapper;
using Npgsql;

namespace Persons.DAL;

public static class DataBaseTestInit
{
    private const string InitSql = """
                                   DROP TABLE table_persons;

                                   CREATE TABLE table_persons(
                                       id uuid NOT NULL DEFAULT uuidv7() PRIMARY KEY,
                                       last_name TEXT NOT NULL CHECK ( last_name <> '' ),
                                       first_name TEXT NOT NULL CHECK ( first_name <> '' )
                                   );

                                   INSERT INTO table_persons(id, last_name, first_name) 
                                   VALUES('BA22764A-4891-4C55-BDE3-09AA5C092B21', 'Anonimus', 'Anonim'); 
                                   """;

    public static void InitDbForTest(string connectionString)
    {
        var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        connection.Execute(InitSql);
        connection.Close();
    }
}
using System;

namespace Persons.DAL;

public class DbException(string message) : Exception(message);
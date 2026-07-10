using Generics;
using System;
using System.Text.Json.Serialization;

namespace MyApp // Generics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BaseDataStore<User> datastore = new();
        }
    }
}
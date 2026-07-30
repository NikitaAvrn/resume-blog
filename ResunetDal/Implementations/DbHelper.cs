using System;
using Npgsql;
using Resunet.DAL.Models;
using Dapper;

namespace Resunet.DAL
{
    public class DbHelper
    {
        public static string ConnString = "User ID=postgres;Password=password;Host=localhost;Port=5432;Database=resunet";

        public static async Task<int?> ExecuteAsync(string sql, object? model)
        {
            using (var connection = new NpgsqlConnection(DbHelper.ConnString))
            {
                await connection.OpenAsync();
                return await connection.QueryFirstOrDefaultAsync<int?>(sql, model);
            }
        }

        public static async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? model)
        {
            using (var connection = new NpgsqlConnection(DbHelper.ConnString))
            {
                await connection.OpenAsync();
                return await connection.QueryAsync<T>(sql, model);
            }
        }

        public static async Task<T?> QuerySingleAsync<T>(string sql, object? model)
        {
            using (var connection = new NpgsqlConnection(DbHelper.ConnString))
            {
                await connection.OpenAsync();
                return await connection.QuerySingleOrDefaultAsync<T>(sql, model);
            }
        }
    }
}
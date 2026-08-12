using Biblioteca.Common;
using Biblioteca.DAL.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Biblioteca.DAL.Repositories
{
    public class DatabaseRepository(IOptions<AppSettings> appSettings) : IDatabaseRepository
    {
        private readonly string _connectionString = appSettings.Value.ConnectionString;

        public async Task<List<T>> GetDataByQueryAsync<T>(string query, DynamicParameters? parameters = null)
        {
            try
            {
                await using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                var result = await connection.QueryAsync<T>(query, parameters);
                return result.ToList();
            }
            catch (Exception e)
            {
                throw new Exception("Error en la consulta GetDataByQueryAsync: " + e.Message, e);
            }
        }

        public async Task<int> InsertAsync(string query, DynamicParameters? parameters = null)
        {
            try
            {
                await using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                // ExecuteScalarAsync lee correctamente el valor devuelto por SELECT CAST(SCOPE_IDENTITY() AS INT)
                var result = await connection.ExecuteScalarAsync<int>(query, parameters);
                return result;
            }
            catch (Exception e)
            {
                throw new Exception("Error en la consulta InsertAsync: " + e.Message, e);
            }
        }

        public async Task<T?> UpdateAsync<T>(string query, DynamicParameters? parameters = null)
        {
            try
            {
                await using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                var result = await connection.QueryAsync<T>(query, parameters);
                var list = result.ToList();

                if (list.Any())
                {
                    return list.FirstOrDefault();
                }

                return default;
            }
            catch (Exception e)
            {
                throw new Exception("Error en la consulta UpdateAsync: " + e.Message, e);
            }
        }

        public async Task<bool> DeleteAsync(string query, DynamicParameters? parameters = null)
        {
            try
            {
                await using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                // Para DELETE usamos ExecuteAsync (devuelve las filas afectadas)
                var rowsAffected = await connection.ExecuteAsync(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception e)
            {
                throw new Exception("Error en la consulta DeleteAsync: " + e.Message, e);
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Biblioteca.DAL.Interfaces;
using Biblioteca.Entites.Models;
using Dapper;

namespace Biblioteca.DAL.Repositories
{
    public class AutorRepository(IDatabaseRepository databaseRepository) : IAutorRepository
    {
        public async Task<List<Autor>> GetAutoresAsync()
        {
            var query = "SELECT * FROM Autores";
            return await databaseRepository.GetDataByQueryAsync<Autor>(query);
        }

        public async Task<Autor?> GetAutorByIdAsync(int id)
        {
            var query = "SELECT * FROM Autores WHERE Id = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            var result = await databaseRepository.GetDataByQueryAsync<Autor>(query, parameters);
            return result.FirstOrDefault();
        }

        public async Task<int> InsertAutorAsync(Autor autor)
        {
            // Usamos CAST(SCOPE_IDENTITY() AS INT) para asegurar el retorno del ID autoincrementable generado
            var query = "INSERT INTO Autores (Nombre, Apellido) VALUES (@Nombre, @Apellido); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            var parameters = new DynamicParameters();
            parameters.Add("@Nombre", autor.Nombre);
            parameters.Add("@Apellido", autor.Apellido);

            return await databaseRepository.InsertAsync(query, parameters);
        }

        public async Task<Autor?> UpdateAutorAsync(Autor autor)
        {
            var query = "UPDATE Autores SET Nombre = @Nombre, Apellido = @Apellido WHERE Id = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", autor.Id);
            parameters.Add("@Nombre", autor.Nombre);
            parameters.Add("@Apellido", autor.Apellido);

            await databaseRepository.UpdateAsync<Autor>(query, parameters);
            return autor;
        }

        public async Task<bool> DeleteAutorAsync(int id)
        {
            var query = "DELETE FROM Autores WHERE Id = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);

            return await databaseRepository.DeleteAsync(query, parameters);
        }
    }
}

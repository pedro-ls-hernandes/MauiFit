using SQLite;
using MauiFit.Models;

namespace MauiFit.Helpers
{
    public class SQLiteDataBaseHelper
    {
        readonly SQLiteAsyncConnection _conn;

        public SQLiteDataBaseHelper (string path)
        {
            _conn = new SQLiteAsyncConnection (path);
            _conn.CreateTableAsync<Atividade>().Wait();
        }
        
        public Task<List<Atividade>> GetAllRows()
        {
            return _conn.Table<Atividade>().OrderByDescending(i => i.Id).ToListAsync();
        }
        public Task<Atividade> GetById(int id)
        {
            return _conn.Table<Atividade>().FirstAsync(i => i.Id == id);
        }
        public Task<int> Insert(Atividade a)
        {
            return _conn.InsertAsync(a);
        }
        public Task<List<Atividade>> Update(Atividade a)
        {
            string sql = "UPDATE Atividade SET Descricao=?, Data=? " + 
                "Quantidade=?, Preco=?, Observacoes=? WHERE Id=?";

            return _conn.QueryAsync<Atividade>(
                sql, 
                a.Descricao, 
                a.Data, 
                a.Peso, 
                a.Observacoes, 
                a.Id);
        }
        public Task<int> Delete(int id)
        {
            return _conn.Table<Atividade>().DeleteAsync(i => i.Id == id);
        }
        public Task<List<Atividade>> GetAll()
        {
            return _conn.Table<Atividade>().ToListAsync();
        }
        public Task<List<Atividade>> Search(string a)
        {
            string sql = "SELECT * FROM Produto " + "WHERE descricao LIKE '%" + a + "%'";

            return _conn.QueryAsync<Atividade>(sql);
        }
    }
}

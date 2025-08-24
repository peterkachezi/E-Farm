
using Efarm.DTO.OrderModule;
using SQLite;

namespace Efarm.Services
{
    public class LocalDbService
    {
        private const string DB_NAME = "OrderDb.db3";

        private readonly SQLiteAsyncConnection _conn;
        public LocalDbService()
        {
            _conn = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, DB_NAME));

            _conn.CreateTableAsync<OrderDetail>();
        }

        public async Task<List<OrderDetail>> GetOrders(Guid MemberID)
        {
            return await _conn.Table<OrderDetail>().Where(x=>x.MemberID== MemberID).ToListAsync();
        }

        public async Task<OrderDetail> GetById(Guid Id)
        {
            return await _conn.Table<OrderDetail>().Where(x => x.Id == Id).FirstOrDefaultAsync();
        }

        public async Task Create(OrderDetail order)
        {
             await _conn.InsertAsync(order);
        }
        public async Task Update(OrderDetail order)
        {
            await _conn.UpdateAsync(order);
        }


    }
}

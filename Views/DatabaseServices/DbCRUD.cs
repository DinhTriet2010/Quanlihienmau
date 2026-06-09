using Microsoft.EntityFrameworkCore;
using QuanLyHienMau.Data;
using System.Linq.Expressions;

namespace QuanLyHienMau.DatabaseServices
{
    public class DbCRUD
    {
        private readonly ApplicationDbContext _context;

        public DbCRUD(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. READ (Tìm kiếm) - Đã có
        public async Task<T?> FindAsync<T>(Expression<Func<T, bool>> match) where T : class
        {
            return await _context.Set<T>().FirstOrDefaultAsync(match);
        }

        // 2. READ ALL (Lấy danh sách tất cả)
        public async Task<List<T>> GetAllAsync<T>() where T : class
        {
            return await _context.Set<T>().ToListAsync();
        }

        // 3. CREATE (Thêm mới)
        public async Task<bool> CreateAsync<T>(T entity) where T : class
        {
            try
            {
                await _context.Set<T>().AddAsync(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                // Bạn có thể log lỗi ở đây nếu cần
                return false;
            }
        }

        // 4. UPDATE (Cập nhật)
        public async Task<bool> UpdateAsync<T>(T entity) where T : class
        {
            try
            {
                _context.Set<T>().Update(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // 5. DELETE (Xóa)
        public async Task<bool> DeleteAsync<T>(T entity) where T : class
        {
            try
            {
                _context.Set<T>().Remove(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
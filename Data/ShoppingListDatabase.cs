using SQLite;
using BradeaPintiutaMariabelaLab7.Models;

namespace BradeaPintiutaMariabelaLab7.Data;

public class ShoppingListDatabase
{
    SQLiteAsyncConnection? database;

    // Creează conexiunea și tabelul la prima utilizare.
    async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (database is not null)
            return database;

        database = new SQLiteAsyncConnection(
            Constants.DatabasePath,
            Constants.Flags);

        await database.CreateTableAsync<ShopList>();
        return database;
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<ShopList>()
                       .OrderByDescending(s => s.Date)
                       .ToListAsync();
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        var db = await GetConnectionAsync();
        text = text?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(text))
            return await GetShopListsAsync();

        return await db.Table<ShopList>()
                       .Where(s => s.Description.Contains(text))
                       .OrderByDescending(s => s.Date)
                       .ToListAsync();
    }

    public async Task<ShopList?> GetShopListAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.Table<ShopList>()
                       .Where(s => s.ID == id)
                       .FirstOrDefaultAsync();
    }

    public async Task<int> SaveShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();

        if (slist.ID != 0)
            return await db.UpdateAsync(slist);

        return await db.InsertAsync(slist);
    }

    public async Task<int> DeleteShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();
        return await db.DeleteAsync(slist);
    }
}
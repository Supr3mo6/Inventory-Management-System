using System.Data;
using MySqlConnector;
using ProductInventorySystem.Models;

namespace ProductInventorySystem.Data;

public class SupplierRepository
{
    public async Task<List<Supplier>> GetAllAsync()
    {
        var list = new List<Supplier>();
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT supplier_id, supplier_name, 
                   COALESCE(contact_person, '') AS contact_person,
                   COALESCE(phone, '') AS phone,
                   COALESCE(email, '') AS email,
                   COALESCE(address, '') AS address
            FROM suppliers 
            ORDER BY supplier_name ASC;";

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Supplier
            {
                SupplierId = reader.GetInt32("supplier_id"),
                SupplierName = reader.GetString("supplier_name"),
                ContactPerson = reader.GetString("contact_person"),
                Phone = reader.GetString("phone"),
                Email = reader.GetString("email"),
                Address = reader.GetString("address")
            });
        }
        return list;
    }

    public async Task<int> AddAsync(Supplier supplier)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO suppliers (supplier_name, contact_person, phone, email, address)
            VALUES (@name, @contact, @phone, @email, @address);
            SELECT LAST_INSERT_ID();";

        cmd.Parameters.AddWithValue("@name", supplier.SupplierName.Trim());
        cmd.Parameters.AddWithValue("@contact", string.IsNullOrWhiteSpace(supplier.ContactPerson) ? DBNull.Value : supplier.ContactPerson.Trim());
        cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(supplier.Phone) ? DBNull.Value : supplier.Phone.Trim());
        cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(supplier.Email) ? DBNull.Value : supplier.Email.Trim());
        cmd.Parameters.AddWithValue("@address", string.IsNullOrWhiteSpace(supplier.Address) ? DBNull.Value : supplier.Address.Trim());

        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> UpdateAsync(Supplier supplier)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE suppliers 
            SET supplier_name = @name, contact_person = @contact, phone = @phone, email = @email, address = @address
            WHERE supplier_id = @id;";

        cmd.Parameters.AddWithValue("@id", supplier.SupplierId);
        cmd.Parameters.AddWithValue("@name", supplier.SupplierName.Trim());
        cmd.Parameters.AddWithValue("@contact", string.IsNullOrWhiteSpace(supplier.ContactPerson) ? DBNull.Value : supplier.ContactPerson.Trim());
        cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(supplier.Phone) ? DBNull.Value : supplier.Phone.Trim());
        cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(supplier.Email) ? DBNull.Value : supplier.Email.Trim());
        cmd.Parameters.AddWithValue("@address", string.IsNullOrWhiteSpace(supplier.Address) ? DBNull.Value : supplier.Address.Trim());

        return (await cmd.ExecuteNonQueryAsync()) > 0;
    }

    public async Task<bool> DeleteAsync(int supplierId)
    {
        await using var conn = DatabaseHelper.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"DELETE FROM suppliers WHERE supplier_id = @id;";
        cmd.Parameters.AddWithValue("@id", supplierId);

        return (await cmd.ExecuteNonQueryAsync()) > 0;
    }
}

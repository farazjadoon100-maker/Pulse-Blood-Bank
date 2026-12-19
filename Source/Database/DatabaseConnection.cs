using System;
using System.Data;
using System.IO;
using System.Xml.Linq;
using MySql.Data.MySqlClient;
namespace BloodBankSystem
{
   // One connection per operation. A write belongs to a single transaction.
   internal sealed class Db : IDisposable
   {
      private readonly MySqlConnection connection;
      private readonly MySqlTransaction transaction;
      public Db(bool write = false)
      {
         try
         {
            string settings = Environment.GetEnvironmentVariable("BLOODBANK_CONNECTION");
            if (string.IsNullOrWhiteSpace(settings))
               settings = XElement.Load(Path.Combine(AppContext.BaseDirectory, "Database.config")).Value.Trim();
            connection = new MySqlConnection(settings);
            connection.Open();
            if (write) transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
         }
         catch (Exception)
         {
            connection?.Dispose();
            throw new InputError("Cannot connect. Check MySQL, Database.config and the setup script.");
         }
      }
      // @p0, @p1 and the remaining placeholders always receive separate values.
      private MySqlCommand Command(string sql, object[] values)
      {
         var command = new MySqlCommand(sql, connection, transaction);
         for (int i = 0; i < values.Length; i++)
            command.Parameters.AddWithValue("@p" + i, values[i] ?? DBNull.Value);
         return command;
      }
      public DataTable Query(string sql, params object[] values)
      {
         using (var command = Command(sql, values))
         using (var reader = command.ExecuteReader())
         {
            var table = new DataTable();

            table.Load(reader);
            return table;
         }
      }
      public DataRow One(string sql, params object[] values)
      {
         DataTable rows = Query(sql, values);
         Rules.Require(rows.Rows.Count == 1, "Record unavailable. Refresh and try again.");
         return rows.Rows[0];
      }
      public int Number(string sql, params object[] values)
      {
         using (var command = Command(sql, values))
            return Convert.ToInt32(command.ExecuteScalar());
      }
      public int Run(string sql, params object[] values)
      {
         try
         {
            using (var command = Command(sql, values))
               return command.ExecuteNonQuery();
         }
         catch (MySqlException error) when (error.Number == 1062)
         {
            throw new InputError("Duplicate entry. Check username, email, donor phone or collection date and reference.");
         }
      }
      public int Insert(string sql, params object[] values)
      {
         Run(sql, values);
         return Number("SELECT LAST_INSERT_ID()");
      }
      public void Save() { transaction.Commit(); }
      public void Dispose()
      {
         // Connector/NET rolls back any transaction that has not committed.
         try { transaction?.Dispose(); }
         finally { connection.Dispose(); }
      }
   }
}

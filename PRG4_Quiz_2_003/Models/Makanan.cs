using System.Data.Common;
using System.Data.SqlClient;

namespace PRG4_Quiz_2_003.Models
{
    public class Makanan
    {
        private readonly string _connectionString;

        private readonly SqlConnection connection;

        public Makanan(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");

            connection = new SqlConnection(_connectionString);
        }

        public List<MakananModel> getAllData()
        {
            List<MakananModel> makananList = new List<MakananModel>();
            try
            {
                string query = "select * from makanan where Status='Aktif'";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while(reader.Read())
                {
                    MakananModel makanan = new MakananModel
                    {
                        id = Convert.ToInt32(reader["IdMakanan"].ToString()),
                        nama = reader["NamaMakanan"].ToString(),
                        jenis = reader["JenisMakanan"].ToString(),
                        tglproduksi = DateTime.Parse(reader["TanggalProduksi"].ToString()),
                        tglkadaluarsa = DateTime.Parse(reader["TanggalKadaluarsa"].ToString()),
                        stok = Convert.ToInt32(reader["Stock"].ToString()),
                        harga = Convert.ToInt32(reader["Harga"].ToString()),
                        status = reader["Status"].ToString()

                    };
                    makananList.Add(makanan);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return makananList;
        }
        public MakananModel getData(int id)
        {
            MakananModel makananList = new MakananModel();
            try
            {
                string query = "select * from makanan where IdMakanan=@p1";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", id);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                reader.Read();
                makananList.id = Convert.ToInt32(reader["IdMakanan"].ToString());
                makananList.nama = reader["NamaMakanan"].ToString();
                makananList.jenis = reader["JenisMakanan"].ToString();
                makananList.tglproduksi = DateTime.Parse(reader["TanggalProduksi"].ToString());
                makananList.tglkadaluarsa = DateTime.Parse(reader["TanggalKadaluarsa"].ToString());
                makananList.stok = Convert.ToInt32(reader["Stock"].ToString());
                makananList.harga = Convert.ToInt32(reader["Harga"].ToString());
                makananList.status = reader["Status"].ToString();

                reader.Close();
                connection.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return makananList;
        }

        public void insertData(MakananModel makananList)
        {
            try
            {
                string query = "insert into makanan values(@p1,@p2,@p3,@p4,@p5,@p6,@p7)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", makananList.nama);
                command.Parameters.AddWithValue("@p2", makananList.jenis);
                command.Parameters.AddWithValue("@p3", makananList.tglproduksi);
                command.Parameters.AddWithValue("@p4", makananList.tglkadaluarsa);
                command.Parameters.AddWithValue("@p5", makananList.stok);
                command.Parameters.AddWithValue("@p6", makananList.harga);
                command.Parameters.AddWithValue("@p7", "Aktif");

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void updatetData(MakananModel makananModel)
        {
            try
            {
                string query = "update makanan " +
                    "set NamaMakanan = @p2" +
                    ",JenisMakanan = @p3" +
                    ",TanggalProduksi = @p4" +
                    ",TanggalKadaluarsa = @p5" +
                    ",Stock = @p6" +
                    ",Harga = @p7" +
                    ",Status = @p8" +
                    " where IdMakanan = @p1";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", makananModel.id);
                command.Parameters.AddWithValue("@p2", makananModel.nama);
                command.Parameters.AddWithValue("@p3", makananModel.jenis);
                command.Parameters.AddWithValue("@p4", makananModel.tglproduksi);
                command.Parameters.AddWithValue("@p5", makananModel.tglkadaluarsa);
                command.Parameters.AddWithValue("@p6", makananModel.stok);
                command.Parameters.AddWithValue("@p7", makananModel.harga);
                command.Parameters.AddWithValue("@p8", makananModel.status);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void DeleteData(int id)
        {
            try
            {
                string query = "UPDATE makanan SET Status = 'Tidak Aktif' WHERE IdMakanan = @p1";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", id);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


    }
}

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NguyenHuuLuan_233092_DH23TIN02
{
    internal class ChuoiKN
    {
        public static string KN = @"Data Source=LAPTOP-P3I15ULT\LUAN;Initial Catalog=QuanLyThuVien;Integrated Security=True;Encrypt=False";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(KN);
        }
    }
}

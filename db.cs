using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstanbulMapProjesi { 
public static class Db
{
    // TÜM PROJE BU BAĞLANTIYI KULLANACAK
    public static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("ISTANBUL_DB_CONNECTION") ??
        "Server=localhost;Database=IstanbulTransportDB;Uid=root;Pwd=;Charset=utf8mb4;";
}
}

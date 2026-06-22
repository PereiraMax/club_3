using System;
using System.Collections.Generic;
using System.Text;

namespace Club
{
    public class ConexionDB
    {
        public string server { get; set; }
        public string database { get; set; }
        public string uid { get; set; }
        public string pwd { get; set; }
        public ConexionDB()
        {
            server = "localhost";
            database = "club";
            uid = "root"; // ej: root
            pwd = "";
        }
        public string ConnectionString
        {
            get { return $"Server={server};Database={database};Uid={uid};Pwd={pwd};"; }
        }
        public ConexionDB GetConexionDB()
        {
            return this;
        }
    }
}

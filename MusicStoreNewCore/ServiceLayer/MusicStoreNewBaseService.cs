using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicStoreNewCore.ServiceLayer
{
    public class MusicStoreNewBaseService
    {
        protected string _connectionString;
        public MusicStoreNewBaseService()
        {
            _connectionString = ConfigurationManager.AppSettings["MyDatabaseConnection"];
        }
    }
}

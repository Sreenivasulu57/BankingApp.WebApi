using System.Collections.Generic;

namespace BankingApp.Model
{
    public class Data
    {
        public Dictionary<string, List<Account>> ListData { get; set; }

        public Data()
        {
            ListData = new Dictionary<string, List<Account>>();
        }
    }
}

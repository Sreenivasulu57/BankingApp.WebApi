using BankingApp.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingApp.Service
{
    public class JsonService
    {
        public async Task<Data> DeSerializeDataAsync(string jsonPath)
        {
            Data jsondata = null;

            if (File.Exists(jsonPath))
            {
                string deserialJson = await File.ReadAllTextAsync(jsonPath);

                if (!string.IsNullOrWhiteSpace(deserialJson))
                {
                    jsondata = JsonConvert.DeserializeObject<Data>(deserialJson);
                }
                else
                {
                    jsondata = new Data();
                    if (jsondata.ListData == null)
                    {
                        jsondata.ListData = new Dictionary<string, List<Account>>();
                    }
                }
            }

            return jsondata;
        }

        public async Task SerlizeDataAsync(string jsonPath, Data data)
        {
            var serialJson = JsonConvert.SerializeObject(data, Formatting.Indented);
            await File.WriteAllTextAsync(jsonPath, serialJson);
        }

    }
}

using BankingApp.Model;
using BankingApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingApp.Service
{
    public class BankService
    {
        private readonly string _jsonPath;
        private readonly JsonService _jsonService;

        public BankService(JsonService jsonService, string jsonPath)
        {
            _jsonService = jsonService;
            _jsonPath = jsonPath;

            if (!File.Exists(_jsonPath))
            {
                var initialData = new Data();
                initialData.ListData["ListOfAccounts"] = new List<Account>();
                File.WriteAllText(_jsonPath, JsonConvert.SerializeObject(initialData, Formatting.Indented));
            }
        }
        public async Task<AccountResponse> CreateAccount(Account account)
        {
            Data data = await _jsonService.DeSerializeDataAsync(_jsonPath);

            if (!data.ListData.ContainsKey("ListOfAccounts"))
                data.ListData["ListOfAccounts"] = new List<Account>();

            var accounts = data.ListData["ListOfAccounts"];
            account.AccountNo = accounts.Count == 0 ? 35701555890L : accounts.Last().AccountNo + 1;
            account.Balance = 0;
            accounts.Add(account);

            await _jsonService.SerlizeDataAsync(_jsonPath, data);

            return new AccountResponse
            {
                Success = true,
                Account = account,
                Message = "Account created successfully"
            };
        }
        public async Task<AccountResponse> Deposit(long accountNo, int amount)
        {
            Data data = await _jsonService.DeSerializeDataAsync(_jsonPath);
            if (!data.ListData.TryGetValue("ListOfAccounts", out var accounts))
                return new AccountResponse { Success = false, Message = "No accounts found" };

            var account = accounts.FirstOrDefault(a => a.AccountNo == accountNo);
            if (account == null || amount <= 0)
                return new AccountResponse { Success = false, Message = "Invalid account or amount" };

            account.Balance += amount;
            await _jsonService.SerlizeDataAsync(_jsonPath, data);

            return new AccountResponse { Success = true, Account = account, Message = "Deposit successful" };
        }

        public async Task<AccountResponse> Withdraw(long accountNo, int amount)
        {
            Data data = await _jsonService.DeSerializeDataAsync(_jsonPath);
            if (!data.ListData.TryGetValue("ListOfAccounts", out var accounts))
                return new AccountResponse { Success = false, Message = "No accounts found" };

            var account = accounts.FirstOrDefault(a => a.AccountNo == accountNo);
            if (account == null || amount <= 0 || account.Balance < amount)
                return new AccountResponse { Success = false, Message = "Invalid account or insufficient balance" };

            account.Balance -= amount;
            await _jsonService.SerlizeDataAsync(_jsonPath, data);

            return new AccountResponse { Success = true, Account = account, Message = "Withdrawal successful" };
        }

        public async Task<Account?> GetAccount(long accountNo)
        {
            var data = await _jsonService.DeSerializeDataAsync(_jsonPath);

            if (!data.ListData.TryGetValue("ListOfAccounts", out var accounts))
                return null;

            return accounts.FirstOrDefault(a => a.AccountNo == accountNo);
        }

        public async Task<List<Account>> GetAllAccounts()
        {
            var data = await _jsonService.DeSerializeDataAsync(_jsonPath);

            if (data.ListData.TryGetValue("ListOfAccounts", out var accounts))
                return accounts.ToList(); 

            return new List<Account>(); 
        }


    }
}

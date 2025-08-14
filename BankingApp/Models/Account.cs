using System.ComponentModel.DataAnnotations;
namespace BankingApp.Model
{
    public class Account
    {
        public long AccountNo { get; set; }

        [Required(ErrorMessage = "Holder name is required.")]
        [StringLength(100, MinimumLength = 3)]
        public string HolderName { get; set; }

        [IndianPhone]
        public long Phone { get; set; }

        [AadhaarNumber]
        public long AadharNo { get; set; }

        public int Balance { get; set; } = 0;
    }
}

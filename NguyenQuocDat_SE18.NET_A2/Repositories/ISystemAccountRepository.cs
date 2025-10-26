using NguyenQuocDat_SE18C.NET_A2.Models;

namespace NguyenQuocDat_SE18C.NET_A2.Repositories
{
    public interface ISystemAccountRepository
    {
        SystemAccount? GetAccountByEmailAndPassword(string email, string password);
        SystemAccount? GetAccountById(short accountId);
        List<SystemAccount> GetAllAccounts();
        void AddAccount(SystemAccount account);
        void UpdateAccount(SystemAccount account);
        void DeleteAccount(short accountId);
        bool AccountExists(short accountId);
        List<SystemAccount> SearchAccounts(string searchTerm);
    }
}

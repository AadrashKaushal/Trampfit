using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Trampfit.Data.Entities;
using Trampfit.Data.Repositories.GenericRepo;

namespace Trampfit.Data.Repositories.AccountRepo
{
    public class AccountRepo : IAccountRepo
    {
        private readonly GenericRepo<UserMaster> _userRepo;
        public AccountRepo(GenericRepo<UserMaster> userRepo) 
        {
            _userRepo = userRepo;
        }
        #region sign up
        public void RegisterUser(UserMaster registerUsers)
        {
            _userRepo.Add(registerUsers);
            _userRepo.SaveChanges();
        }
        #endregion
    }
}

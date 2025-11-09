using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trampfit.Data.Entities;

namespace Trampfit.Data.Repositories.AccountRepo
{
    public interface IAccountRepo
    {
        #region 
        /// <summary>
        /// Registers a new user by validating the provided details, 
        /// </summary>
        /// <param name="registerUsers">
        /// The <see cref="UserMaster"/> entity containing registration information.
        /// </param>
        void RegisterUser(UserMaster registerUsers);
        #endregion
    }
}

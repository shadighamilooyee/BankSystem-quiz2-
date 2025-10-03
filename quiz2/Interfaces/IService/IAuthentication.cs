using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quiz2.Interfaces.IService
{
    public interface IAuthentication
    {
        bool Login(string cardnumber, string password);
    }
}

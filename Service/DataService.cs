using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class DataService
    {
        private readonly DataRepo repo;

        public DataService()
        {
            repo = new DataRepo();
        }

        public List<Employee> GetEmployees()
        {
            return repo.GetEmployees();
        }

        public List<Function> GetFunctions()
        {
            return repo.GetFunctions();
        }

        public bool InsertTrans(Trans trans)
        {
            return repo.InsertTrans(trans);
        }
    }
}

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

        public int InitializeUpload(int recordCount, string deviceId)
        {
            return repo.InitializeUpload(recordCount, deviceId);
        }

        public bool ValidateUpload(int uploadID, int uploadedCount)
        {
            return repo.ValidateUpload(uploadID, uploadedCount);
        }

        public void MarkUploadComplete(int uploadID)
        {
            repo.MarkUploadComplete(uploadID);
        }

        public void MarkUploadIncomplete(int uploadID)
        {
            repo.MarkUploadIncomplete(uploadID);
        }

        public List<Employee> GetEmployees()
        {
            return repo.GetEmployees();
        }

        public List<Function> GetFunctions()
        {
            return repo.GetFunctions();
        }

        public InsertResult InsertTrans(Trans trans)
        {
            return repo.InsertTrans(trans);
        }
    }
}

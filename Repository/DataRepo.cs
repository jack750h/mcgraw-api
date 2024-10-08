using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class DataRepo
    {
        private readonly DataAccess db;

        public DataRepo()
        {
            db = new DataAccess();
        }

        public int InitializeUpload(int recordCount, string deviceId)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@RecordCount", SqlDbType.Int, 0, recordCount, ParameterDirection.Input),
                new ParmStruct("@DeviceID", SqlDbType.VarChar, 0, deviceId, ParameterDirection.Input),
                new ParmStruct("@UploadID", SqlDbType.Int, 0, 0, ParameterDirection.Output)
            };

            db.SendData("spInitializeUpload", parms);

            return (int)parms.Where(x => x.Name == "@UploadID").FirstOrDefault().Value;
        }

        public bool ValidateUpload(int uploadID, int uploadedCount)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            int expectedUpload = Convert.ToInt32(db.GetValue("spValidateUpload", parms));

            return (expectedUpload == uploadedCount);
        }

        public void MarkUploadComplete(int uploadID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            db.SendData("spMarkUploadComplete", parms);
        }

        public void MarkUploadIncomplete(int uploadID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@UploadID", SqlDbType.Int, 0, uploadID, ParameterDirection.Input)
            };

            db.SendData("spMarkUploadIncomplete", parms);
        }

        public List<Employee> GetEmployees()
        {
            List<Employee> info = new List<Employee>();


            DataTable dt = db.GetData("spGetEmployees");
            
            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateEmployeeObj(row));
            }

            return info;
        }

        public List<Function> GetFunctions()
        {
            List<Function> info = new List<Function>();


            DataTable dt = db.GetData("spGetFuncitons");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateFunctionObj(row));
            }

            return info;
        }

        public InsertResult InsertTrans(Trans trans)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@pCardNo", SqlDbType.Int, 0, trans.CardNo, ParameterDirection.Input),
                new ParmStruct("@piDate", SqlDbType.Int, 0, trans.Date, ParameterDirection.Input),
                new ParmStruct("@piTime", SqlDbType.Int, 0, trans.Time, ParameterDirection.Input),
                new ParmStruct("@pStatus", SqlDbType.VarChar, 5, trans.Status, ParameterDirection.Input),
                new ParmStruct("@psMsg", SqlDbType.VarChar, 50, trans.Msg, ParameterDirection.Input),
                new ParmStruct("@pDevIP", SqlDbType.VarChar, 50, trans.DeviceIP, ParameterDirection.Input),
                new ParmStruct("@Success", SqlDbType.Bit, 0, 0, ParameterDirection.Output)
            };

            try
            {
                int rowsAffected = db.SendData("spInsertTransFromAndroid", parms);
                bool success = (bool)parms.First(p => p.Name == "@Success").Value;

                if (success)
                    return InsertResult.Success;
                else if (rowsAffected == 0)
                    return InsertResult.AlreadyExists;
                else
                    return InsertResult.OtherFailure;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                    return InsertResult.AlreadyExists;
                throw; // Rethrow other SQL exceptions
            }
        }


        private static Employee PopulateEmployeeObj(DataRow row)
        {
            Employee info = new Employee
            {
                EmplNo = Convert.ToInt32(row["EmplNo"]),
                First_Name = row["First_Name"].ToString(),
                Last_Name = row["Last_Name"].ToString(),
                Category = row["category"].ToString()
            };

            if (row.IsNull("Card"))
                info.Card = 0;
            else
                info.Card = Convert.ToInt32(row["Card"]);
            if (row.IsNull("Reg_Dept"))
                info.Reg_Dept = 0;
            else
                info.Reg_Dept = Convert.ToInt32(row["Reg_Dept"]);
            if (row.IsNull("Supervisor"))
                info.Supervisor = 0;
            else
                info.Supervisor = Convert.ToInt32(row["Supervisor"]);

            return info;
        }

        private static Function PopulateFunctionObj(DataRow row)
        {
            Function info = new Function
            {
                FunctionNo = Convert.ToInt32(row["FunctionNo"]),
                Description = row["Description"].ToString(),
                Enabled = row["Enabled"].ToString(),
                DepartmentNo = Convert.ToInt32(row["DepartmentNo"])
            };

            return info;
        }
    }
}

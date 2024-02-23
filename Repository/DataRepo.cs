using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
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

        public bool InsertTrans(Trans trans)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@pCardNo", SqlDbType.Int, 0, trans.CardNo, ParameterDirection.Input),
                new ParmStruct("@piDate", SqlDbType.Int, 0, trans.Date, ParameterDirection.Input),
                new ParmStruct("@piTime", SqlDbType.Int, 0, trans.Time, ParameterDirection.Input),
                new ParmStruct("@pStatus", SqlDbType.VarChar, 0, trans.Status, ParameterDirection.Input),
                new ParmStruct("@pState", SqlDbType.Int, 0, trans.State, ParameterDirection.Input),
                new ParmStruct("@psMsg", SqlDbType.VarChar, 0, trans.Msg, ParameterDirection.Input),
                new ParmStruct("@pEmplNo", SqlDbType.VarChar, 0, trans.EmplNo, ParameterDirection.Input),
                new ParmStruct("@pScanID", SqlDbType.VarChar, 0, trans.ScanID, ParameterDirection.Input),
                new ParmStruct("@pPayWeek", SqlDbType.Int, 0, trans.PayWeek, ParameterDirection.Input),
                new ParmStruct("@pDevIP", SqlDbType.VarChar, 0, trans.DeviceIP, ParameterDirection.Input)
            };

            return db.SendData("SP_Trans", parms) > 0;
        }

        private static Employee PopulateEmployeeObj(DataRow row)
        {
            return new Employee
            {
                EmplNo = Convert.ToInt32(row["EmplNo"] ?? 0),
                Card = Convert.ToInt32(row["Card"] ?? 0),
                First_Name = row["First_Name"].ToString(),
                Last_Name = row["Last_Name"].ToString(),
                Category = Convert.ToInt32(row["Category"] ?? 0),
                Reg_Dept = Convert.ToInt32(row["Reg_Dept"] ?? 0),
                Supervisor = Convert.ToInt32(row["Supervisor"] ?? 0)
            };
        }

        private static Function PopulateFunctionObj(DataRow row)
        {
            return new Function
            {
                FunctionNo = Convert.ToInt32(row["FunctionNo"] ?? 0),
                Description = row["Description"].ToString(),
                Enabled = row["Enabled"].ToString(),
                DepartmentNo = Convert.ToInt32(row["DepartmentNo"] ?? 0),
                ClockList = row["ClockList"].ToString(),
                UpdateList = row["UpdateList"].ToString(),
                FKeyNo = Convert.ToInt32(row["FKeyNo"] ?? 0),
                PaidTime = row["PaidTime"].ToString(),
                GLCODE = row["GLCODE"].ToString(),
                PayCode = row["PayCode"].ToString(),
                PayRate = Convert.ToDecimal(row["PayRate"] ?? 0)
            };
        }
    }
}

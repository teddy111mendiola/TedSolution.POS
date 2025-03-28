using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Windows.Forms;
namespace TedSolutionDAL
{
    class SQLManager
    {
        #region Variable Declaration
        DataAccessLayerHelper DALHelper;
        SqlConnection _conn = new SqlConnection(ConfigurationManager.ConnectionStrings["POS_Database"].ConnectionString);
        SqlCommand _cmd;
        SqlDataAdapter _adapter;
        DataTable _dt;
        string _conString;

        #endregion

        #region Get Method

        public DataTable GetDataBySQLString(string _query)
        {

            try
            {
                _dt = new DataTable();
                _conn.Open();
                _cmd = new SqlCommand();
                _cmd.CommandText = _query;
                _cmd.CommandType = CommandType.Text;
                _cmd.Connection = _conn;
                _cmd.CommandTimeout = 600;
                //_adapter = new SqlDataAdapter();
                //_adapter.SelectCommand = _cmd;
                _adapter = new SqlDataAdapter(_cmd);
                _adapter.SelectCommand.CommandTimeout = 3000;
                _adapter.Fill(_dt);

                
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - SQLManager.GetDataBySQLString");

                MessageBox.Show(ex.Message, "TedSolutionPOS - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                throw ex;
            }
            finally
            {
                _conn.Close();
                _dt.Dispose();
            }

            return _dt;
        }
        public DataTable GetDataByStoredProcedure(string spName)
        {
            try
            {
                _dt = new DataTable();
                _conn.Open();
                _cmd = new SqlCommand();
                _cmd.CommandText = spName;
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.Connection = _conn;
                _adapter = new SqlDataAdapter(_cmd);
                _adapter.SelectCommand.CommandTimeout = 3000;
                _adapter.Fill(_dt);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - SQLManager.GetDataByStoredProcedure");

                MessageBox.Show(ex.Message, "TedSolutionPOS - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                throw ex;
            }
            finally
            {
                _conn.Close();
                _cmd.Dispose();
            }
            return _dt;
        }

        public DataTable GetDataByStoredProcedureWithParameter(string spName, Dictionary<string, object> dictio)
        {
            try
            {
                _dt = new DataTable();
                _conn.Open();
                _cmd = new SqlCommand();
                _cmd.CommandText = spName;
                _cmd.CommandType = CommandType.StoredProcedure;
                _cmd.Connection = _conn;
                MapParameterEntityByPair(dictio);
                _adapter = new SqlDataAdapter(_cmd);
                _adapter.SelectCommand.CommandTimeout = 3000;
                _adapter.Fill(_dt);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - SQLManager.GetDataByStoredProcedureWithParameter");

                MessageBox.Show(ex.Message, "TedSolutionPOS - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                throw ex;
            }
            finally
            {
                _conn.Close();
                _cmd.Dispose();
            }
            return _dt;
        }

        public string GetMainConnectionString()
        {
            string _conString = ConfigurationManager.ConnectionStrings["POS_Database"].ConnectionString;

            return _conString;
        }
        #endregion

        #region Insert Method
        public long InsertDataBySQLString(string _query)
        {
            long returnValue;
            try
            {
                _conn.Open();
                _cmd = new SqlCommand();
                _cmd.CommandText = _query;
                _cmd.Connection = _conn;
                _cmd.CommandType = CommandType.Text;
                returnValue = _cmd.ExecuteNonQuery();


            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - SQLManager.InsertDataBySQLString");

                MessageBox.Show(ex.Message, "TedSolutionPOS - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                throw ex;
            }
            finally
            {
                _conn.Close();
                _cmd.Dispose();
            }

            return returnValue;
        }
        public long InsertDataByStoredProcedure(string spName, Dictionary<string, object> dictio)
        {
            long returnValue;
            try
            {
                _conn.Open();
                _cmd = new SqlCommand();
                _cmd.CommandText = spName;
                _cmd.Connection = _conn;
                _cmd.CommandType = CommandType.StoredProcedure;
                MapParameterEntityByPair(dictio);
                returnValue = (long)_cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - SQLManager.InsertDataByStoredProcedure");

                MessageBox.Show(ex.Message, "TedSolutionPOS - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                throw ex;
            }
            finally
            {
                _conn.Close();
                _cmd.Dispose();
            }

            return returnValue;
        }
        #endregion

        #region Update Method
        public long UpdateDataBySQLString(string _query)
        {
            long returnValue;
            try
            {
                _conn.Open();
                _cmd = new SqlCommand();
                _cmd.CommandText = _query;
                _cmd.Connection = _conn;
                _cmd.CommandType = CommandType.Text;
                returnValue = (long)_cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - SQLManager.UpdateDataBySQLString");

                MessageBox.Show(ex.Message, "TedSolutionPOS - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                throw ex;
            }
            finally
            {
                _conn.Close();
                _cmd.Dispose();
            }
            return returnValue;
        }
        public long UpdateDataByStoredProcedure(string spName, Dictionary<string, object> dictio)
        {
            long returnValue;
            try
            {
                _conn.Open();
                _cmd = new SqlCommand();
                _cmd.CommandText = spName;
                _cmd.Connection = _conn;
                _cmd.CommandType = CommandType.StoredProcedure;
                MapParameterEntityByPair(dictio);
                returnValue = _cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - SQLManager.UpdateDataByStoredProcedure");

                MessageBox.Show(ex.Message, "TedSolutionPOS - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                throw ex;
            }
            finally
            {
                _conn.Close();
                _cmd.Dispose();
            }

            return returnValue;
        }
        #endregion

        #region Delete Method
        public long DeleteDataBySQLString(string _query)
        {
            long returnValue;
            try
            {
                _conn.Open();
                _cmd = new SqlCommand();
                _cmd.CommandText = _query;
                _cmd.Connection = _conn;
                _cmd.CommandType = CommandType.Text;
                returnValue = _cmd.ExecuteNonQuery();


            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - SQLManager.DeleteDataBySQLString");

                MessageBox.Show(ex.Message, "TedSolutionPOS - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                throw ex;
            }
            finally
            {
                _conn.Close();
                _cmd.Dispose();
            }

            return returnValue;

        }
        public long DeleteDataByStoredProcedure(string spName, Dictionary<string, object> dictio)
        {
            long returnValue = 0;
            try
            {
                _conn.Open();
                _cmd = new SqlCommand();
                _cmd.CommandText = spName;
                _cmd.Connection = _conn;
                _cmd.CommandType = CommandType.StoredProcedure;
                MapParameterEntityByPair(dictio);
                returnValue = _cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - SQLManager.DeleteDataByStoredProcedure");

                MessageBox.Show(ex.Message, "TedSolutionPOS - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                throw ex;
            }
            finally
            {
                _conn.Close();
                _cmd.Dispose();
            }

            return returnValue;
        }
        #endregion

        private void MapParameterEntityByPair(Dictionary<string, object> dictio)
        {
            _cmd.Parameters.Clear();

            if (dictio.Count != 0)
            {
                foreach (KeyValuePair<string, object> parameter in dictio)
                {
                    _cmd.Parameters.AddWithValue(parameter.Key, parameter.Value);
                }
            }
        }
    }
}

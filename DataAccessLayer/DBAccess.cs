using PayersPointPOS.BusinessLogic;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PayersPointPOS.DataAccessLayer
{
    class DBAccess
    {
        private static SqlConnection cnn;
        private static SqlDataAdapter dap;
        public static string cnnStrg;

        private static void OpenConnection()
        {
            cnnStrg = "Data Source=KAYLAPTOP;Initial Catalog=PayersPoint;Persist Security Info=True;User ID=sa;Password=Kayuzz1;MultipleActiveResultSets=true";
            //cnnStrg = "Data Source=KAYDESKTOP;Initial Catalog=PayersPoint;Persist Security Info=True;User ID=sa;Password=Kayuzz1;MultipleActiveResultSets=true";
            try
            {
                if (cnn == null)
                {
                    cnn = new SqlConnection(@cnnStrg);
                    cnn.Open();
                }
                else
                {
                    if (cnn.State != System.Data.ConnectionState.Open)
                    {
                        cnn = new SqlConnection(@cnnStrg);
                        cnn.Open();
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void CloseConnection()
        {
            try
            {
                if (!(cnn == null))
                {
                    if (cnn.State == System.Data.ConnectionState.Open)
                    {
                        cnn.Close();
                        cnn.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        public static DataTable FillDataTable(string Query, DataTable Table)
        {
            try
            {
                OpenConnection();
                dap = new SqlDataAdapter(Query, cnn);
                dap.Fill(Table);
                dap.Dispose();
                CloseConnection();
                return Table;
            } catch (Exception ex)
            {
                return null;
            }
        }

        public static bool ExecuteQuery(string query)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cnnStrg))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool ExecuteQueryPic(string query, byte[] pic)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cnnStrg))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Data", pic);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static int ExecuteQueryPKId(string query)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cnnStrg))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        int generatedID = Convert.ToInt32(cmd.ExecuteScalar());
                        conn.Close();
                        return generatedID;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public static void LoadLVRecord(string Query, string TableName, ListView lstViewObj, int cols)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cnnStrg))
                {
                    using (SqlCommand cmd = new SqlCommand(Query, conn))
                    {
                        SqlDataAdapter dap = new SqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        DataTable dt;
                        dap.Fill(ds, TableName);
                        dt = ds.Tables[TableName];
                        lstViewObj.Items.Clear();
                        for (int i = 0; i <= dt.Rows.Count - 1; i++)
                        {
                            lstViewObj.Items.Add(dt.Rows[i].ItemArray[0].ToString());
                            for (int j = 1; j <= cols; j++)
                            {
                                lstViewObj.Items[i].SubItems.Add(dt.Rows[i].ItemArray[j].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static SqlDataReader ExecuteReader(string Query)
        {
            try
            {
                SqlDataReader objDR;
                cnn = new SqlConnection(cnnStrg);
                OpenConnection();
                SqlCommand cmd = new SqlCommand(Query, cnn);
                objDR = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                cmd.Dispose();
                return objDR;
            } catch (Exception ex)
            {
                return null;
            }
        }

        //Populate Combobox
        public static void FillComboBox(string quStr, string memberName, string valueName, ComboBox ddlObj)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cnnStrg))
                {
                    using (SqlCommand cmd = new SqlCommand(quStr, conn))
                    {
                        SqlDataAdapter dap = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        dap.Fill(dt);
                        DataRow dr;
                        dr = dt.NewRow();
                        dr.ItemArray = new object[] { 0, "--Select--" };
                        dt.Rows.InsertAt(dr, 0);
                        ddlObj.DataSource = dt;
                        ddlObj.DisplayMember = memberName;    
                        ddlObj.ValueMember = valueName;       
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            } 
        }

        public static bool IsDuplicate(string queStr)
        {
            try
            {
                cnn = new SqlConnection(cnnStrg);
                OpenConnection();

                SqlCommand cmd = new SqlCommand(queStr, cnn);
                SqlDataReader dat = cmd.ExecuteReader();
                if (dat.HasRows)
                {
                    cmd.Dispose();
                    dat.Close();
                    return true;
                }
                cmd.Dispose();
                dat.Close();
                CloseConnection();
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool DataGridBinding(string strQry, DataGridView dataGrid)
        {
            try
            {
                cnn = new SqlConnection(cnnStrg);
                OpenConnection();

                SqlDataAdapter dataAdapter = new SqlDataAdapter(strQry, cnn);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);

                // Add a row number column to the DataTable
                dt.Columns.Add("SN", typeof(int));

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i]["SN"] = i + 1;
                }

                // Reorder the columns to make "SN" the first column
                dt.Columns["SN"].SetOrdinal(0);

                dataGrid.DataSource = dt;
                dataAdapter.Dispose();
                CloseConnection();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static void LoadTreeView(TreeView treeView, string strQry)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cnnStrg))
                {
                    using (SqlCommand cmd = new SqlCommand(strQry, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        DataView view = new DataView(table);
                        DataTable distinctValues = view.ToTable(true, "AppComponent", "AppComponentId");
                        foreach (DataRow row in distinctValues.Rows)
                        {
                            TreeNode node = new TreeNode(row["AppComponent"].ToString());
                            node.Tag = row["AppComponentId"].ToString();

                            foreach (DataRow subRow in table.Select("AppComponent = '" + row["AppComponent"].ToString() + "'"))
                            {
                                TreeNode subNode = new TreeNode(subRow["Role"].ToString());
                                subNode.Tag = subRow["RoleId"].ToString();
                                node.Nodes.Add(subNode);
                            }
                            treeView.Nodes.Add(node);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Utilities.ControlledResponse(ex.Message, "An error occured", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static bool ExecuteQueryLvwArray(string TableName, int PKId, ListView listView)
        {
            try
            {
                //First empty the Table of any PKId records then recreate fresh PKId records
                if (ExecuteQuery("DELETE FROM " + TableName + " WHERE PrivilegeId = " + PKId))
                {
                    using (SqlConnection conn = new SqlConnection(cnnStrg))
                    {
                        conn.Open();
                        foreach (ListViewItem item in listView.Items)
                        {
                            // Extract data from the ListView item
                            int lvwRoleId = Convert.ToInt32(item.SubItems[0].Text);

                            // SQL statement for inserting a new record
                            string insertQuery = "INSERT INTO " + TableName + " (IsActive, PrivilegeId, RoleId) VALUES (@IsActive, @StaticValue, @ListViewValue)";

                            // Create a SqlCommand object
                            using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                            {
                                // Add parameters to the SqlCommand
                                cmd.Parameters.AddWithValue("@IsActive", 1);
                                cmd.Parameters.AddWithValue("@StaticValue", PKId);
                                cmd.Parameters.AddWithValue("@ListViewValue", lvwRoleId);

                                // Execute the insert operation
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Utilities.ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}

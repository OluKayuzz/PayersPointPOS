using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PayersPointPOS.BusinessLogic
{
    class Utilities
    {
        public static string ProductName = "PayersPoint POS";
        public static string ProductDef = "A payment and stock processing solution";

        public static string ClientName = "TUYIL Pharmacy";
        public static string ClientAddress = "24b Afriglobal road, Ilorin, Kwara State";

        public static int activityCnt = 0;
        public static string currentUser = null;
        public static string currentUserId = null;

        public static void ControlledResponse(string Msg, string MsgTitle, MessageBoxButtons MsgButton, MessageBoxIcon MsgIcon)
        {
            MessageBox.Show(Msg, MsgTitle, MsgButton,MsgIcon);
            MessageBox.Show(MsgTitle, "Please administrator attention is required.", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static string Encoder(string xString)
        {
            string OneChar = "";
            string newChar = "";
            string EncodeStr = "";
            for (int i = 1; i <= xString.Length; i++)
            {
                OneChar = Mid(xString, i, 1);
                EncodeStr = CodeConvert(System.Convert.ToChar(OneChar));
                //newChar = newChar + EncodeStr;
                newChar += EncodeStr;
            }
            return newChar;
        }

        public static string Mid(string s, int p, int l)
        {
            try
            {
                string temp = s.Substring(p - 1, l);
                return temp;
            }
            catch
            {
                return "";
            }
        }

        public static string CodeConvert(char OneChar)
        {
            int j = (int)OneChar;
            j = 255 - j;
            string Encodestr = System.Convert.ToString((char)j);
            return Encodestr;
        }

        public static string RemoveApostrophe(string str)
        {
            string tstr;
            tstr = Regex.Replace(str, "'", "  ");
            return tstr;
        }

        public static string ReturnApostrophe(string str)
        {
            string tstr;
            tstr= Regex.Replace(str, "  ", "'");
            return str;
        }

        public static bool ValidString(string cltContent, string ctlName, bool isRequired = false)
        {
            try
            {
                if (isRequired)
                {
                    if (!(cltContent.Trim() == string.Empty))
                    {
                        return true;
                    }
                    else
                    {
                        MessageBox.Show(ctlName + " is required.", "String value validation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool ValidInteger(string cltContent, string ctlName, bool isRequired = false)
        {
            try
            {
                if (isRequired)
                {
                    if (!(cltContent.Trim() == string.Empty))
                    {
                        long num;
                        if (long.TryParse(cltContent, out num))
                        {
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Invalid integer value in: " + ctlName, "Integer value validation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                    }
                    else
                    {
                        MessageBox.Show(ctlName + " is required.", "Integer value validation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                }
                else
                {
                    if (!(cltContent.Trim() == string.Empty))
                    {
                        long num;
                        if (long.TryParse(cltContent, out num))
                        {
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Invalid integer value in: " + ctlName, "Integer value validation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                    }
                    else
                    {
                    return true;
                    }
                }
            }
            catch (Exception ex)
            {
                ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool ValidDecimal(string cltContent, string ctlName, bool isRequired = false)
        {
            try
            {
                if (isRequired)
                {
                    if (!(cltContent.Trim() == string.Empty))
                    {
                        decimal num;
                        if (decimal.TryParse(cltContent, out num))
                        {
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Invalid decimal value for " + ctlName, "Decimal value validation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                    }
                    else
                    {
                        MessageBox.Show(ctlName + " is required.", "Decimal value validation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                }
                else
                {
                    if (!(cltContent.Trim() == string.Empty))
                    {
                        decimal num;
                        if (decimal.TryParse(cltContent, out num))
                        {
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Invalid decimal value for " + ctlName, "Decimal value validation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                    }
                    else
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool ValidCombo(ComboBox cltContent, string ctlName, bool isRequired = false)
        {
            try
            {
                if (isRequired)
                {
                    if (!(cltContent.SelectedValue == null))
                    {
                        return true;
                    }
                    else
                    {
                        MessageBox.Show(ctlName + " is required.", "String value validation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool ValidEmail(string cltContent)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(cltContent);
                if (addr.Address == cltContent)
                {
                    return true;
                }
                else
                {
                    MessageBox.Show("Invalid Email.", "Email value validation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            catch (Exception ex)
            {
                ControlledResponse(ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static string ToSQLDateFormat(DateTime xDate)//yyyy-mm-dd
        {
            string xDay = xDate.Day.ToString();
            if (xDay.Trim().Length < 2) xDay = "0" + xDay;
            string xMonth = xDate.Month.ToString();
            if (xMonth.Trim().Length < 2) xMonth = "0" + xMonth;
            string xYear = xDate.Year.ToString();
            string SQLDate = xYear + "-" + xMonth + "-" + xDay;
            return SQLDate;
        }

        public static string ToAppDateFormat(DateTime xDate)//dd/mm/yyyy
        {
            string xDay = xDate.Day.ToString();
            if (xDay.Trim().Length < 2) xDay = "0" + xDay;
            string xMonth = xDate.Month.ToString();
            if (xMonth.Trim().Length < 2) xMonth = "0" + xMonth;
            string xYear = xDate.Year.ToString();
            string SQLDate = xDay + "/" + xMonth + "/" + xYear;
            return SQLDate;
        }

        public static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                MessageBox.Show("Invalid Email.", "Email value validation", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }
    }
}

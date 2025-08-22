
//***************************************************
//  Creator Name    : Dipak Sinha    
//  Creation Date   : 17/10/2007
//  Reason          : To create all BL generic methods.
//  Updated By      :
//  Update Date     : 26/10/2007
//***************************************************


using System;
using System.Data;
using System.Configuration;
using System.Web;

using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Net;
using System.Net.Mail;

/// <summary>
/// This class work as a Model,
/// all BL driven generic methods to be placed here.
/// </summary>
public class Utility
{
    public Utility()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    /// <summary>
    /// This is created to show user defined message.
    /// </summary>
    /// <param name="msg">Enum</param>
    /// <returns>String</returns>




    /// <summary>
    /// This is created to show user defined message.
    /// </summary>
    /// <param name="msg">Enum</param>
    /// <returns>String</returns>
    public static bool checkSqlInjection(string str)
    {
        var regexItem = new Regex("^[a-zA-Z0-9. ]*$");
        if (!regexItem.IsMatch(str))
        {
            return true;
        }
        return false;
    }
    public static bool checkSqlInjectionPass(string str)
    {
        var regexItem = new Regex("^[a-zA-Z0-9@#$. ]*$");
        if (!regexItem.IsMatch(str))
        {
            return true;
        }
        return false;
    }
    public static bool checkSqlInjectionMail(string str)
    {
        var regexItem = new Regex("^[a-zA-Z0-9@._]*$");
        if (!regexItem.IsMatch(str))
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// This method check input string is numeric or not.
    /// If numeric return true else false.
    /// Creation Date : 23/10/2007.
    /// </summary>
    /// <param name="strValue">string</param>
    /// <returns>bool</returns>
    /// 
    public bool IsNumeric(string strValue)
    {
        string strValidChars = "0123456789";
        bool Flag = true;
        for (int i = 0; i < strValue.Length && Flag == true; i++)
        {
            char s = Convert.ToChar(strValue.Substring(i, 1));
            if (strValidChars.IndexOf(s) == -1)
            {
                Flag = false;
            }
        }
        return Flag;

    }
    /// <summary>
    /// This method is used to get registration number.
    /// Pass loginid or User Name and Zone Code as argument .
    /// Creation Date : 23/10/2007.
    /// Updation Date : 01/10/2010.
    /// </summary>
    /// <param name="strValue">string</param>
    /// <param name="zone">string</param>
    /// <returns>long, Registration Number</returns>
    public long GetRegistrationNo(string strValue)
    {
        long lngRegNo = 0;
        long lngRegNos = 0;
        bool Flag = IsNumeric(strValue);
        // bool Flag = IsNumeric(strValue);
        // Create Datautility object.
        DataUtility objDUT = new DataUtility();
        if (Flag)
        {
            long lngrandomid = Convert.ToInt64(strValue.Trim());
            string strSql = "select regno from member_master where  loginid = @lngrandomid ";
            SqlParameter[] arrParam = new SqlParameter[1];
            arrParam[0] = new SqlParameter("@lngrandomid", SqlDbType.VarChar, 50); // change to bigint
            arrParam[0].Value = strValue;
            SqlDataReader dReader = objDUT.GetDataReader(arrParam, strSql);
            while (dReader.Read())
            {
                lngRegNo = Convert.ToInt64(dReader["regno"]);
            }
            return lngRegNo;
        }
        else
        {
            string strLoginId = strValue.Trim();
            string strSqlRegno = "  select regno from member_master with (nolock) where  loginid = @strLoginId ";
            SqlParameter[] arrParams = new SqlParameter[1];
            arrParams[0] = new SqlParameter("@strLoginId", SqlDbType.VarChar, 50);
            arrParams[0].Value = strLoginId;
            SqlDataReader dReader = objDUT.GetDataReader(arrParams, strSqlRegno);
            while (dReader.Read())
            {
                lngRegNos = Convert.ToInt64(dReader["regno"]);
            }
            return lngRegNos;
        }

    }





    //new
    public bool SendOnForgotPassword(string EmailID, string subject, string body, bool IsHTML = true)
    {
        bool result = true;
        int mailsend = 0;
        try
        {
            System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls;
            string emid = EmailID;
            MailMessage Email = new MailMessage();
            Email.To.Add(emid);
            Email.From = new MailAddress("no-reply@cvx.io", "noreply@cvx.io");
            Email.Subject = subject;
            Email.Body = body.ToString();
            Email.IsBodyHtml = true;
            if (subject == "Hypenext OTP For Fund Withdrawal")
            {
                Email.Bcc.Add("noreply@cxv.live");
                // MailAddress copy = new MailAddress("noreply@hypenext.live");
            }
            SmtpClient smtp = new SmtpClient();
            smtp.Host = "email-smtp.us-east-1.amazonaws.com";
            smtp.Port = 25;
            smtp.EnableSsl = true;
            smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;

            //smtp.UseDefaultCredentials = false;
            smtp.Credentials = new System.Net.NetworkCredential("AKIAUHKMWX7RJ7ROW3K6", "BIjzeviLCNpGJZWhH3Wff6U2SRjF14pBclBO+nOKfOa2");
            smtp.Send(Email);
            mailsend = 1;
            //---tested by 
        }

        catch (Exception ex)
        {
            result = false;
        }
        return result;

    }






}


using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Mail;
using System.Net;
using System.IO;
/// <summary>
/// Summary description for DataAccess
/// </summary>
public class DataAccess
{
    static SqlConnection conn;
    public DataAccess()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public static string RandomString()
    {
        string possibleChars = "123456789abcdefghijklmnopqrstuvwxyz";
        Random random = new Random();
        int num = 4;
        var result = new char[num];
        while (num-- > 0)
        {
            result[num] = possibleChars[random.Next(possibleChars.Length)];
        }
        return new string(result);
    }

    public static void SMSSendsms(string mob, string msg)
    {
        try
        {
            string baseurl = "http://mobicomm.dove-sms.com//submitsms.jsp?user=Vrishalm&key=a2742b1716XX&mobile=" + mob + "&message=" + msg + "&senderid=INFOSM&accusage=1";


            WebRequest request = HttpWebRequest.Create(baseurl);
            // Get the response back  
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream s = (Stream)response.GetResponseStream();
            StreamReader readStream = new StreamReader(s);
            string dataString = readStream.ReadToEnd();
            response.Close();
            s.Close();
            readStream.Close();
        }

        catch (Exception ex)
        {
            // lblMsg.Text = ex.Message;
        }
    }

    public bool SendOnEmail(string EmailID, string subject, string body, bool IsHTML = true)
    {
        bool result = true;
        int mailsend = 0;
        try
        {
            System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls;
            string emid = EmailID;
            MailMessage Email = new MailMessage();
            Email.To.Add(emid);
            Email.From = new MailAddress("no-reply@tronado.io", "noreply@tronado.io");
            Email.Subject = subject;
            Email.Body = body.ToString();
            Email.IsBodyHtml = true;
            //MailAddress copy = new MailAddress("fggfgf.fgfgfg@gmail.com");
            SmtpClient smtp = new SmtpClient();
            smtp.Host = "email-smtp.us-east-1.amazonaws.com";
            smtp.Port = 25;
            smtp.EnableSsl = true;
            smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;

            //smtp.UseDefaultCredentials = false;
            smtp.Credentials = new System.Net.NetworkCredential("AKIAUHKMWX7RIUXOCAV5", "BFHHpCML/DL9voEXu8T8rehRK8fJY5764GyHIccYwejC");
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

    public static DataTable getTblData(string sp, string Parameter)
    {
        DataTable dt = null;
        try
        {
            string conString = GetConnection();
            SqlConnection conn = new SqlConnection(conString);
            SqlCommand cmd = new SqlCommand(sp, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Pids", Parameter);
            SqlDataReader rd = cmd.ExecuteReader();
            dt = new DataTable();
            dt.Load(rd);
        }
        catch (Exception ex)
        {
        }
        return dt;
    }
    public static DataTable selectQuery(string query)
    {
        DataTable dt = null;
        try
        {
            string conString = GetConnection();
            SqlConnection conn = new SqlConnection(conString);
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataSet ds = new DataSet();
            da.Fill(ds, "Table");
            dt = ds.Tables["Table"];
        }
        catch
        {
        }
        return dt;
    }
    public static DataSet selectQueryFords(string query)
    {
        DataSet ds = new DataSet();
        try
        {
            string conString = GetConnection();
            SqlConnection conn = new SqlConnection(conString);
            SqlDataAdapter da = new SqlDataAdapter(query, conn);

            da.Fill(ds, "Table");
        }
        catch
        {
        }
        return ds;
    }
    public static string GetConnection()
    {
        //testing database
        //string conString = @"Server=154.26.130.33,3433;database=db_PulsePromote;uid=sa;pwd=@#$%rrfif@#$!@4567;Connect Timeout=6000";

        //live database
        string conString = @"Server=49.50.78.117,1433;database=pulsepromote;uid=sa;pwd=Asdfghjkl@@11@!@#@2;Connect Timeout=18000";
        return conString;
    }
    public static string GetConnection2()
    {

        string conString2 = @"Server=194.233.89.208,9007;database=Limca_23Db;uid=sa;pwd=Supertrade@321;Connect Timeout=6000";

        return conString2;
    }

    public static string GetConnection3()
    {

        string conString2 = @"Server=194.233.89.208,9007;database=Novac_db_23;uid=sa;pwd=Supertrade@321;Connect Timeout=6000";

        return conString2;
    }
    public static bool insertQuery(string query)
    {
        int result = -1;
        try
        {
            string conString = GetConnection();
            SqlConnection conn = new SqlConnection(conString);
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            result = cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception ex)
        {
        }
        return (result >= 1);
    }
    public static string MMddyyyyFormat(string date)
    {
        string str = "02/02/2016";
        try
        {
            string[] datestr = date.Split('/');
            str = datestr[1] + "/" + datestr[0] + "/" + datestr[2];
        }
        catch
        {
        }
        return str;
    }
    public static double convertDateTimeToSeconds(DateTime dateTimeToConvert)
    {
        double secsInAMin = 60;
        double secsInAnHour = 60 * secsInAMin;
        double secsInADay = 24 * secsInAnHour;
        double secsInAYear = (int)365.25 * secsInADay;

        double totalSeconds = (double)(dateTimeToConvert.Year * secsInAYear) +
                       (dateTimeToConvert.DayOfYear * secsInADay) +
                       (dateTimeToConvert.Hour * secsInAnHour) +
                       (dateTimeToConvert.Minute * secsInAMin) +
                       dateTimeToConvert.Second;

        return totalSeconds;
    }

    public bool SendEmailCommon(string EmailID, string subject, string body, bool IsHTML = true)
    {


        bool result = true;
        int mailsend = 0;
        try
        {

            //---tested by 
            string emid = Convert.ToString(EmailID);
            MailMessage Email = new MailMessage();
            Email.To.Add(emid);
            Email.From = new MailAddress("noreply@mailsprovidor.com", "noreply@pulsepromote.com");
            Email.Subject = subject;
            Email.Body = body.ToString();
            Email.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = "email-smtp.us-east-1.amazonaws.com";  //webmail
            smtp.Port = 587;  //25
            smtp.EnableSsl = true;
            smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            // smtp.Credentials = new System.Net.NetworkCredential("noreply@estoredeal.com", "NoP#22023#123$1");
            smtp.Credentials = new System.Net.NetworkCredential("AKIAUHKMWX7RNVPB6JWW", "BE0X4EOFaWwzvrX9yJQpg+Tq1c6w+1jPOBb68Kanf6G0");
            smtp.Send(Email);
            mailsend = 1;
        }

        catch (Exception ex)
        {
            result = false;
        }
        return result;

    }
}
public class ApiKey
{
    public static string URL { get; set; }
    public static string Appkey { get; set; }
    public static string sessionToken { get; set; }
}
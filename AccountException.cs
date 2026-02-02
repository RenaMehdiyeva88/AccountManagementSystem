using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AccountManagementSystem
{
    public class AccountException : Exception
    {
        private string _oldStackTrace;

        public AccountException(string message, string stackTrace) : base(message)
        {
            _oldStackTrace = stackTrace;
            WriteLog();
        }
        public void WriteLog()
        {
            var filePath = "C:\\PB501Files\\Accounts\\Logs";
            var fileName = $"AccountExceptionLog_{DateTime.Now.ToString("yyyyMMdd")}.txt";
            var fullPath = Path.Combine(filePath, fileName);

            File.AppendAllLines(fullPath, new[]
            {
                $"Time: {DateTime.Now} Error: {this.Message}, Trace: {_oldStackTrace}"
            });
        }
    }
}


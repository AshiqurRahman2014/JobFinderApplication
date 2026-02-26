using System;
using System.Collections.Generic;
using System.Text;

namespace JobFinder.Common.Settings
{
    public class EmailSettings
    {
        #region Properties
        /// <summary>
        /// Gets or sets the SMTP server host name or IP address.
        /// </summary>
        public string Host { get; set; } = null!;

        /// <summary>
        /// Gets or sets the SMTP server port number.
        /// </summary>
        public int Port { get; set; }

        /// <summary>
        /// Gets or sets the username used for SMTP authentication.
        /// </summary>
        /// 
        public string Username { get; set; } = null!;

        /// <summary>
        /// Gets or sets the password used for SMTP authentication.
        /// </summary>
        public string Password { get; set; } = null!;

        /// <summary>
        /// Gets or sets the default sender email address.
        /// </summary>
        public string FromEmail { get; set; } = null!;
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaProject.BLL.Services.Interfaces
{
    public interface IEmailSender
    {
        public Task EmailSendAsync(string ToEmail, string Subject, string Message);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBZKModManager
{
    public static class Alert
    {

        public static void Show(string message, frmAlert.alertTypeEnum alertType)
        {
            frmAlert alert = new frmAlert();
            alert.TopMost = true;
            alert.setAlert(message, alertType);
        }

    }
}

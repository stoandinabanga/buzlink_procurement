using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buzlink.Procurement.UI
{
  public  class Msg 
    {
        public static void Inform(string message)
        {
            XtraMessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public  static void Critical(string msg)
        { 
            XtraMessageBox.Show(msg ,"Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public  static void Error (Exception ex)
        {
            if (ex is TaskCanceledException || ex is OperationCanceledException) return;
            XtraMessageBox.Show(ex.Message,"Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public static bool ContinueSaving(string what = "data")
        {
            return YesNo($"Are you sure you want to continue saving this {what}?");
        }

        public static bool  ContinueUpdating( string what="data")
        {
            return YesNo($"Are you sure you want to continue update this {what}?");
        }

        public static bool MessageWhat(string msg)
        {
            return YesNo(msg + "?");
        }
        public static  bool  ContinueCancelling ()
        {
            return YesNo("Are you sure to cancel this record?");
        }

        public static bool ContinueLocking()
        {
            return YesNo("Are you sure to cancel you want  to lock this record?");
        }
        public static bool ContinueActivating ()
        {
            return YesNo("Are you sure to activate this record?");
        }
        public static bool ContinueDeActivating()
        {
            return YesNo("Are you sure to deactivate this record?");
        }

        public static bool  ContinueDeleting()
        {
            return YesNo("Are you sure to delete this data?");
        }
        public static bool  ContinueApproving()
        {
            return YesNo($"Are you sure you want to approve this transaction?");
        }
        public static bool ContinueDeclining()
        {
            return YesNo("Are you sure you want to decline this transaction?");
        }

        public static bool XtraMessageBoxContinueUnApprove()
        {
            return  YesNo("Are you sure you want to un-approve this transaction?");
        }

         public static bool  YesNo(string msg )
        {
            XtraMessageBoxArgs args = new XtraMessageBoxArgs() 
            {
                Caption = "Confirmation",
                Text = msg,
                Buttons = new DialogResult[] { DialogResult.Yes, DialogResult.No },
            };
            //args.AutoCloseOptions.Delay = 10000;
            //args.DefaultButtonIndex = 1;
            //args.AutoCloseOptions.ShowTimerOnDefaultButton = true;
            DialogResult dialogResult = XtraMessageBox.Show(args);
            if (dialogResult == DialogResult.Yes)
                return true;
            return false;

            //DialogResult dialogResult = XtraMessageBox.Show(msg, "Permission", XtraMessageBoxButtons.YesNo);
            //if (dialogResult == DialogResult.Yes)
            //    return true;
            //    return false;
        }

        public static void Cancelled()
        {
            XtraMessageBox.Show("Successfully Cancelled", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
         public static void Deleted()
        {
            XtraMessageBox.Show("Successfully deleted", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
          public static void Approved()
        {
            XtraMessageBox.Show("Successfully approved", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public static void Saved()
        {
            XtraMessageBox.Show("Transaction completed successfully.", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

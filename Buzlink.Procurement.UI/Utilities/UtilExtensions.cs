using DevExpress.XtraGrid.Views.Grid;
using Microsoft.Win32;
using System;
using System.ComponentModel;
using System.Text;

namespace Buzlink.Procurement.UI
{
    public static class UtilExtensions
    {
        public static string ToMysqlDateTime(this DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd H:mm:ss");
        }

        public static string ToMysqlDate(this DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd");
        }
        public static string RSQ(this string str)
        {
            return str.ReplaceAll("'", "\\'");
        }
        public static string ToStringObject(this object value)
        {
            try
            {
                return value.ToString();
            }
            catch (Exception)
            {
                return ""; 
            }
        }

        public static string ReplaceAll(this string original, string toBeReplaced, string newValue)
        {
            StringBuilder builder = new StringBuilder(original);
            builder.Replace(toBeReplaced, newValue);
            return builder.ToString();
        }
        public static void EndEdit(this GridView view)
        {
            view.CloseEditor();
            view.UpdateCurrentRow();
        }

        public static void SaveGridLayout(this GridView view, string name)
        {
            view.SaveLayoutToRegistry($@"buzlink\Layout\{name}");
        }
        public static void RestoreGridLayout(this GridView view, string name)
        {
            view.RestoreLayoutFromRegistry($@"buzlink\Layout\{name}");
        }
        public static void RemoveRegistryDeleteSubKeyTree(this object str, string name)
            {
            try
            {
                string keyName = $@"buzlink\Layout";
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(keyName, true))
                {
                    if (key == null)
                    {
                        // Key doesn't exist. Do whatever you want to handle
                        // this case
                    }
                    else
                    {
                        key.DeleteSubKeyTree(name,false);
                    }
                }
            }
            catch (Exception ex)
            {
            }
          }

    }
}

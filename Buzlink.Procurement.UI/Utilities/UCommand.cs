 
using Buzlink.Procurement.UI;
using Buzlink.InfrastructureJDAO;

namespace Buzlink.Procurement.UI
{
    public class UCommand : UnitofWork
    {
        public UCommand(bool HideCommitMessage=false,bool transactional=true):base(new ProcurementContext(Properties.Settings.Default.AutoCreateEntities, transactional))
        {
            context.Database.FeedBack = FeedBack;
            context.Database.HideCommitMessage = HideCommitMessage;
        }   

        void FeedBack(bool isError, string message)
        {
            if (isError) Msg.Critical(message);
            else
            Msg.Inform(message);
        } 
    }
}

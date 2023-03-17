 
using Buzlink.InfrastructureJDAO;
using JDAO2;

namespace Buzlink.Procurement.Business
{
    public class UoW : UnitofWork
    {
        public UoW(MysqlContext context, bool HideCommitMessage = false) : base(context)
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

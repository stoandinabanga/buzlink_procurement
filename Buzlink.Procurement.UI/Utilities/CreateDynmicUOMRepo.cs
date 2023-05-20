using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.UI 
{
   public class  DynmicUOMRepoModel 
    {
        public string ItemId { get; set; }
        public RepositoryItemLookUpEdit RepoLookUp   { get; set; }
    }

    public class DynamicUoMRepoManager
    {
        private List<DynmicUOMRepoModel> UoMRepos ;
        public delegate void UoMSelectedItemChangedDelegate(PackingEntity packing, PackingEntity basePacking,  IEntity row);
        public event UoMSelectedItemChangedDelegate UoMSelectedItemChangedEvent;
        public DynamicUoMRepoManager()
        {
          UoMRepos = new List<DynmicUOMRepoModel>();
        }
       public RepositoryItemLookUpEdit FindRepo(string ItemId)
        {
            if (ItemId == null) return null;
            var record = UoMRepos.Find(x => x.ItemId == ItemId);
            if (record != null) return record.RepoLookUp;
            else return LoadPacking(ItemId);
        }
       private RepositoryItemLookUpEdit LoadPacking(string ItemId)
        {
            using (var command=new UCommand())
            {
                var controller = new PackingController(command);
                var ds = controller.FindDetail(ItemId);
                return CreateRepo(ItemId, ds);
            }
        }
        private RepositoryItemLookUpEdit CreateRepo(string ItemId,IList<PackingEntity> ds)
        { 
            var repo = new RepositoryItemLookUpEdit();
            repo.DisplayMember = "UoM";
            repo.ValueMember = "UoM"; 
            repo.NullText = "";
            repo.DataSource = ds;
            repo.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            repo.EditValueChanged += Repo_EditValueChanged;
            repo.SearchMode = SearchMode.AutoComplete;
            repo.BestFitMode = BestFitMode.BestFitResizePopup;
            var column = new LookUpColumnInfo("UoM");
            column.Caption = "Unit";
            repo.Columns.Add(column);
            AddComponent(ItemId, repo);
            
            return repo;
        }
        private void AddComponent(string ItemId, RepositoryItemLookUpEdit repo)
        {
            UoMRepos.Add(new DynmicUOMRepoModel() { ItemId = ItemId, RepoLookUp = repo });
        }

        private void Repo_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var repo = sender as LookUpEdit;
                GridView view = (repo.Parent as GridControl).MainView as GridView;
                var gridRow = view.GetRow(view.FocusedRowHandle) as IEntity;
                var selectedPacking = repo.GetSelectedDataRow() as PackingEntity;
                var ds = repo.Properties.DataSource as List<PackingEntity>;
                var basepacking = ds.Find(x => x.isBase == true);
                UoMSelectedItemChangedEvent?.Invoke(selectedPacking, basepacking, gridRow);
            }
            catch (Exception ex)
            {
            }
        }
    }
}

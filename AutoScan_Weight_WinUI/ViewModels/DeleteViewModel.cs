using AutoScan_Weight_WinUI.Models;
using AutoScan_Weight_WinUI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Media.AppBroadcasting;
using static AutoScan_Weight_WinUI.Services.PalletOptimizerService;


namespace AutoScan_Weight_WinUI.ViewModels
{
    public partial class DeleteViewModel : ObservableRecipient
    {
        private readonly QueryAll queryAll;
        private readonly QueryPallet queryPallet = new();
        private readonly ISerialPortService _serialService;

        private List<CancellableDocNoItem> cartons_pack = new();

        private List<PalletDetailModel> cartons_order = new();

        private List<PalletDetailModel> PalletDetails = new();
        private List<DataCarton> data_cartons = new();
        private List<DataCarton> data_delete = new();

        private List<PalletDetailModel> Show_Withdraw = new();

        [ObservableProperty]
        private ObservableCollection<string> packingList;

        [ObservableProperty]
        private string selectedPacking = string.Empty;

        [ObservableProperty]
        private ObservableCollection<string> order;

        [ObservableProperty]
        private string selectedOrder = string.Empty;
        [ObservableProperty]
        private ObservableCollection<string> pack;
        [ObservableProperty]
        private string selectedPack = string.Empty;
        [ObservableProperty]
        private ObservableCollection<string> finalDest;
        [ObservableProperty]
        private string selectedFinalDest = string.Empty;
        [ObservableProperty]
        private ObservableCollection<string> carton;
        [ObservableProperty]
        private string selectedCarton = string.Empty;

        [ObservableProperty]
        private string barcodeCarton = string.Empty;

        [ObservableProperty]
        private ObservableCollection<string> order_Delete;
        [ObservableProperty]
        private string selectedOrder_Delete = string.Empty;
        [ObservableProperty]
        private ObservableCollection<string> pack_Delete;
        [ObservableProperty]
        private string selectedPack_Delete = string.Empty;
        [ObservableProperty]
        private ObservableCollection<string> finalDest_Delete;
        [ObservableProperty]
        private string selectedFinalDest_Delete = string.Empty;

        [ObservableProperty]
        private ObservableCollection<PalletDetailModel> dataWeight = new();

        bool IsCheck_Combo = false;

        string BarCodeCarton = string.Empty;

        //public ObservableCollection<PalletDetailModel> Result_Select { get;} = new ();

        private List<PalletDetailModel> Result_Select = new();


        public DeleteViewModel(QueryAll queryAll , ISerialPortService serialService)
        { 
            this.queryAll = queryAll;
            this._serialService = serialService;

            from_Load();
        
        }

        public void from_Load()
        { 
        
            //cartons_order = queryAll.GetOrderNo();
            //PackingList = new ObservableCollection<string>(cartons_order
            //    .Select(x => x.OrderNo)
            //    .Where(s => s != null)
            //    .Distinct().ToList());

            var cancelService = new CartonCancelService();
            cartons_pack = cancelService.GetCancellableDocNos();

            PackingList = new ObservableCollection<string>(cartons_pack.Select(c => c.DocNo).ToList());



            // Withdraw and Delete Carton
            cartons_order = queryPallet.Orderwithdraw();

            Order = new ObservableCollection<string>(cartons_order
                .Select(x => x.OrderNo)
                .Where(s => s != null)
                .Distinct().ToList());

            Order_Delete = new ObservableCollection<string>(cartons_order
                .Select(x => x.OrderNo)
                .Where(s => s != null)
                .Distinct().ToList());


        }

        ///////////////////////////////////////////////////////
        // Delete Packinglist Function 
        ///////////////////////////////////////////////////////
        partial void OnSelectedPackingChanged(string value)
        {
            if(value == null)
                return;

            SelectedOrder = string.Empty;
            SelectedOrder_Delete = string.Empty;
            SelectedPack = string.Empty;
            SelectedPack_Delete = string.Empty;
            SelectedFinalDest = string.Empty;
            SelectedFinalDest_Delete = string.Empty;    

            var ShowPacking = new QueryPallet();

            PalletDetails = ShowPacking.ShowPalletDetails(SelectedPacking);

            DataWeight = new ObservableCollection<PalletDetailModel>(PalletDetails);


        }

        ///////////////////////////////////////////////////////
        // WithDraw Function 
        ///////////////////////////////////////////////////////

        partial void OnSelectedOrderChanged(string value)
        {
            if (value == null)
                return;
            SelectedPacking = string.Empty;
            SelectedOrder_Delete = string.Empty;
            SelectedPack = string.Empty;
            SelectedPack_Delete = string.Empty;
            SelectedFinalDest = string.Empty;
            SelectedFinalDest_Delete = string.Empty;

            Pack = new ObservableCollection<string>(cartons_order
                .Where(x => x.OrderNo  == SelectedOrder )
                .Select(x => x.DocNo)
                .Where(s => s != null)
                .Distinct().ToList());


        }

        partial void OnSelectedPackChanged(string value)
        {
            if (value == null)
                return;

            
            SelectedFinalDest = string.Empty;
            SelectedFinalDest_Delete = string.Empty;

            FinalDest = new ObservableCollection<string>(cartons_order
                .Where(x => x.OrderNo == SelectedOrder && x.DocNo == SelectedPack  )
                .Select(x => x.FinalDest)
                .Where(s => s != null)
                .Distinct().ToList());
        }

        partial void OnSelectedFinalDestChanged(string value)
        {
            if (value == null)
                return;

            Carton = new ObservableCollection<string>(cartons_order
                .Where(x => x.OrderNo == SelectedOrder && x.DocNo == SelectedPack && x.FinalDest == SelectedFinalDest)
                .Select(x => x.Scancarton)
                .Where(s => s != null)               
                .Distinct()
                .OrderBy(s => s)
                .ToList());

            Show_Withdraw = cartons_order
                .Where(x => x.OrderNo == SelectedOrder && x.DocNo == SelectedPack && x.FinalDest == SelectedFinalDest)
                .ToList();

            DataWeight = new ObservableCollection<PalletDetailModel>(Show_Withdraw);
        }

        ///////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////
        // Delete Carton Function 
        ///////////////////////////////////////////////////////

        partial void OnSelectedOrder_DeleteChanged(string value)
        {
            if (value == null)
                return;
            SelectedPacking = string.Empty;
            SelectedOrder = string.Empty;
            SelectedPack = string.Empty;
            SelectedPack_Delete = string.Empty;
            SelectedFinalDest = string.Empty;
            SelectedFinalDest_Delete = string.Empty;

            Pack_Delete = new ObservableCollection<string>(cartons_order
                .Where(x => x.OrderNo == SelectedOrder_Delete)
                .Select(x => x.DocNo)
                .Where(s => s != null)
                .Distinct().ToList());
        }

        partial void OnSelectedPack_DeleteChanged(string value)
        {
            if (value == null)
                return;

            SelectedFinalDest = string.Empty;
            SelectedFinalDest_Delete = string.Empty;

            FinalDest_Delete = new ObservableCollection<string>(cartons_order
                .Where(x => x.OrderNo == SelectedOrder_Delete && x.DocNo == SelectedPack_Delete)
                .Select(x => x.FinalDest)
                .Where(s => s != null)
                .Distinct().ToList());
        }

        partial void OnSelectedFinalDest_DeleteChanged(string value)
        {
            if (value == null)
                return;

            Carton = new ObservableCollection<string>(cartons_order
                .Where(x => x.OrderNo == SelectedOrder_Delete && x.DocNo == SelectedPack_Delete && x.FinalDest == SelectedFinalDest_Delete)
                .Select(x => x.Scancarton)
                .Where(s => s != null)
                .Distinct()
                .OrderBy(s => s)
                .ToList());

            Show_Withdraw = cartons_order
                .Where(x => x.OrderNo == SelectedOrder_Delete && x.DocNo == SelectedPack_Delete && x.FinalDest == SelectedFinalDest_Delete)
                .ToList();

            DataWeight = new ObservableCollection<PalletDetailModel>(Show_Withdraw);
        }

        public void Products_SelectionChanged(List<PalletDetailModel> selectedProducts)
        {
            Result_Select.Clear();
            foreach (var product in selectedProducts)
            {
                Result_Select.Add(product);
            }
        }

        // Buttom Delete Packinglist

        [RelayCommand]
        public async Task Delete()
        {
            if(string.IsNullOrEmpty(SelectedPacking))
            {
                App.DialogService.ShowMessageAsync("❌ Error", "กรุณาเลือก Packinlist ที่ต้องการลบ");
                return;
            }

            var cancelService = new CartonCancelService();

            var results = cancelService.CancelDocNo(SelectedPacking);

            App.DialogService.ShowMessageAsync("✅ Delete", "Delete Complete");

            var needPickup = results.Where(r => r.RequiresPhysicalPickup).ToList();
            if (needPickup.Count > 0)
            {
                // แจ้งเตือน: Carton เหล่านี้ยังวางอยู่บน Pallet จริง ต้องไปเก็บออก
            }

        }

        // Buttom Withdraw Carton

        [RelayCommand]
        public async Task WithdrawText()
        {
            if (string.IsNullOrEmpty(SelectedOrder) || string.IsNullOrEmpty(SelectedPack) || string.IsNullOrEmpty(SelectedFinalDest) )
            {
                App.DialogService.ShowMessageAsync("❌ Error", "กรุณาเลือกข้อมูลให้ครบ");
                return;
            }

            var withdrawService = new CartonWithdrawService();
            //var result = withdrawService.WithdrawCarton(BarCodeCarton);
            var barcode = Result_Select.Select(p => p.BarcodeCarton).ToList();

            if (Result_Select.Count == 0)
            {
                App.DialogService.ShowMessageAsync("❌ Error", "กรุณาเลือก Carton ที่ต้องการตัด");
                return;
            }

          for (int i = 0; i < Result_Select.Count; i++)
            {
                var barcodeCarton = Result_Select[i].BarcodeCarton;
                var result = await Task.Run(() => withdrawService.WithdrawCarton(barcodeCarton));
            }

            //var result = await Task.Run(() => withdrawService.WithdrawCarton(Result_Select.Select(p => p.BarcodeCarton).ToList().ToString()));

            App.DialogService.ShowMessageAsync("✅ Withdraw", "ตัด Carton เรียบร้อย");

        }

        // Buttom Delete Carton

        [RelayCommand]
        public async Task DeleteText()
        {

            if (string.IsNullOrEmpty(SelectedOrder_Delete) || string.IsNullOrEmpty(SelectedPack_Delete) || string.IsNullOrEmpty(SelectedFinalDest_Delete))
            {
                App.DialogService.ShowMessageAsync("❌ Error", "กรุณาเลือกข้อมูลให้ครบ");
                return;
            }

            var withdrawService = new CartonRemoveService();
            //var result = withdrawService.WithdrawCarton(BarCodeCarton);
            var barcode = Result_Select.Select(p => p.BarcodeCarton).ToList();

            if (barcode.Count == 0)
            {
                App.DialogService.ShowMessageAsync("❌ Error", "กรุณาเลือก Carton ที่ต้องการลบ");
                return;
            }

            var result = await Task.Run(() => withdrawService.RemoveCartons(barcode));

            App.DialogService.ShowMessageAsync("✅ Withdraw", "ตัด Carton เรียบร้อย");

        }
    }
}

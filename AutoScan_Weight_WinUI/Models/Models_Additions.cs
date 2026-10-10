using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoScan_Weight_WinUI.Models;

// =========================================================================
// WITHDRAW CARTON (เบิกงานชั่วคราว) - Models
// =========================================================================

//public class WithdrawCartonResult
//{
//    public string BarcodeCarton { get; set; }
//    public bool Success { get; set; }
//    public string Message { get; set; }
//    public string PalletNo { get; set; }
//}

// =========================================================================
// CANCEL DOCNO (Revise DocNo) - Models
// =========================================================================

/// <summary>
/// รายการสำหรับ ComboBox - DocNo ที่ยังยกเลิกได้ (ยังมี Carton ค้างอยู่ใน
/// Warehouse ที่ยัง Active จริง)
/// </summary>
//public class CancellableDocNoItem
//{
//    public string DocNo { get; set; }
//    public int CartonCount { get; set; }
//}

//public class CancelCartonResult
//{
//    public string BarcodeCarton { get; set; }
//    public bool Success { get; set; }
//    public string Message { get; set; }
//    public string PalletNo { get; set; }

//    /// <summary>
//    /// true ถ้า Carton นี้มี PlaceStatus = PLACED ตอนที่ถูกยกเลิก - ของยังอยู่
//    /// จริงบน Pallet ในโกดัง ต้องแจ้งหน้างานให้ไปเก็บออกด้วย
//    /// </summary>
//    public bool RequiresPhysicalPickup { get; set; }

//    /// <summary>
//    /// true ถ้าการยกเลิกครั้งนี้ทำให้ Pallet ที่ Carton สังกัดอยู่ว่างสนิท
//    /// และถูก Close + คืน Warehouse Area กลับเป็น Ready ไปด้วย
//    /// </summary>
//    public bool PalletClosed { get; set; }
//}

/// <summary>
/// รายการ Carton ที่ยัง Active ในโกดัง (ใช้ใน Grid เลือกหลายใบ - เบิก/ลบ Carton)
/// </summary>
public class ActiveCartonItem
{
    public string BarcodeCarton { get; set; }
    public string DocNo { get; set; }
    public string PalletNo { get; set; }
    public string PlaceStatus { get; set; }
}

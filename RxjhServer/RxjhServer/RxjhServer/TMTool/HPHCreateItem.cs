using Newtonsoft.Json.Linq;
using Properties;
using xxjhServer;
using xxjhServer.DbClss;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Timers;
using System.Windows.Forms;

namespace ToolGM
{
    public partial class HPHaddITEM : Form
    {
        private bool Mo_khoa_xeload;

        private int Mo_Trang_bi_SO = 0;

        public readonly Dictionary<int, string> _listCuonghoa = new Dictionary<int, string>();

        private static readonly List<BangPILL> ListPILL = new List<BangPILL>();

        public List<int> DanhSachPill = new List<int>();

        public class BangPILL
        {
            public int ID_PILL { get; set; }
            //public string ItemID
            //{
            //    get
            //    {
            //        return "8" + ID.ToString("D3") + "00";
            //    }
            //}
            public string Name_PILL { get; set; }

            public string TIME_PILL { get; set; }

            //public string ClassName { get; set; }

            public BangPILL(int id, string NamePILL, string TIME)
            {
                this.ID_PILL = id;
                this.Name_PILL = NamePILL;
                this.TIME_PILL = TIME;
            }
        }
        public class ItemOp
        {
            public int IdOp { get; set; }
            public string NameOp { get; set; }
        }

        /// <summary>
        /// 【CreateListType】— Bảng loại item tool hỗ trợ tạo (combobox cbType).
        /// Chức năng: trả về danh sách ItemOp (IdOp, tên tiếng Việt): Vũ khí cường hóa (100000), Trang bị cường hóa (200000),
        /// trang bị như DB (1), máu/sâm siêu thị (2), ngọc KC/HNT (3), NHT (4), kỳ ngọc thạch (5), cường hóa trang sức (6),
        /// PET Heaven (7), Áo Choàng (8).
        /// Liên quan: ItemOp, CbType_SelectedIndexChanged (xử lý khi chọn loại).
        /// </summary>
        private List<ItemOp> CreateListType()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "NONE" },
                new ItemOp() { IdOp = 100000, NameOp = "Vũ khí cường hóa" },
                new ItemOp() { IdOp = 200000, NameOp = "Trang bị cường hóa" },
                new ItemOp() { IdOp = 1, NameOp = "Trang bị như trong database" },
                new ItemOp() { IdOp = 2, NameOp = "Máu/sâm siêu thị" },
                new ItemOp() { IdOp = 3, NameOp = "Ngọc KC, HNT" },
                new ItemOp() { IdOp = 4, NameOp = "Võ công Nhiệt Huyết Thạch" },
                new ItemOp() { IdOp = 5, NameOp = "Kỳ ngọc thạch" },
                new ItemOp() { IdOp = 6, NameOp = "Cường hóa trang sức" },
                new ItemOp() { IdOp = 7, NameOp = "Cường hóa PET Heaven" },
                new ItemOp() { IdOp = 8, NameOp = "Cường hóa Áo Choàng" }
            };
            return ListOp;
        }

        /// <summary>
        /// 【CreateListOp】— Bảng loại tùy chọn (option) chính của item (cbOption1-4).
        /// Chức năng: trả về danh sách ItemOp mã option: Công lực 10000, Phòng ngự 20000, PN võ công 110000, CL võ công 70000,
        /// Khí công 80000, May mắn 90000, Sinh mạng 30000, Nội công 40000, Chính xác 50000, Né tránh 60000, đả kích 100000,
        /// tiền 120000, giảm mất Exp 130000.
        /// Liên quan: ItemOp, SendItems (ghép option + giá trị thành magic1-4).
        /// </summary>
        private List<ItemOp> CreateListOp()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "No Options" },
                new ItemOp() { IdOp = 10000, NameOp = "Công lực" },
                new ItemOp() { IdOp = 20000, NameOp = "Lực Phòng Ngự" },
                new ItemOp() { IdOp = 110000, NameOp = "Phòng Ngự võ công" },
                new ItemOp() { IdOp = 70000, NameOp = "Công Lực Võ Công" },
                new ItemOp() { IdOp = 80000, NameOp = "Khí Công" },
                new ItemOp() { IdOp = 90000, NameOp = "May mắn" },
                new ItemOp() { IdOp = 30000, NameOp = "Sinh mệnh" },
                new ItemOp() { IdOp = 40000, NameOp = "Nội Công" },
                new ItemOp() { IdOp = 50000, NameOp = "Chính Xác" },
                new ItemOp() { IdOp = 60000, NameOp = "Né Tránh" },
                new ItemOp() { IdOp = 100000, NameOp = "Thêm điểm đả kích" },
                new ItemOp() { IdOp = 120000, NameOp = "Tiền" },
                new ItemOp() { IdOp = 130000, NameOp = "Giảm tổn Thất Exp" }
            };
            return ListOp;
        }

        /// <summary>
        /// 【CreateListSoulMedium】— Bảng kỳ ngọc thạch trung cấp (soul medium).
        /// Chức năng: trả về 4 ItemOp: Hạ/trung/cao/siêu cấp kỳ ngọc thạch (ID 800000046-49).
        /// Liên quan: ItemOp, SendItems (thuộc tính soul).
        /// </summary>
        private List<ItemOp> CreateListSoulMedium()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 800000046, NameOp = "Hạ cấp kỳ ngọc thạch" },
                new ItemOp() { IdOp = 800000047, NameOp = "Trung cấp kỳ ngọc thạch" },
                new ItemOp() { IdOp = 800000048, NameOp = "Cao cấp kỳ ngọc thạch" },
                new ItemOp() { IdOp = 800000049, NameOp = "Siêu cấp kỳ ngọc thạch" }
            };
            return ListOp;
        }

        /// <summary>
        /// 【CreateListJewelry】— Bảng tùy chọn cường hóa trang sức (jewelry).
        /// Chức năng: trả về danh sách ItemOp các thuộc tính đặc trưng trang sức (tỉ lệ %, hiệu ứng...).
        /// Liên quan: ItemOp, nhóm cường hóa trang sức trong CbType.
        /// </summary>
        private List<ItemOp> CreateListJewelry()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "No Options" },
                new ItemOp() { IdOp = 100000, NameOp = "Công lực" },
                new ItemOp() { IdOp = 700000, NameOp = "Công Lực Võ Công" },
                new ItemOp() { IdOp = 200000, NameOp = "Lực Phòng Ngự" },
                new ItemOp() { IdOp = 800000, NameOp = "Khí Công" },
                new ItemOp() { IdOp = 900000, NameOp = "May mắn" },
                new ItemOp() { IdOp = 300000, NameOp = "Sinh mệnh" },
                new ItemOp() { IdOp = 400000, NameOp = "Nội Công" },
                new ItemOp() { IdOp = 500000, NameOp = "Chính Xác" },
                new ItemOp() { IdOp = 600000, NameOp = "Né Tránh" },
                new ItemOp() { IdOp = 1100000, NameOp = "Phòng Ngự võ công" },
                new ItemOp() { IdOp = 1000000, NameOp = "Thêm điểm đả kích" },
                new ItemOp() { IdOp = 1200000, NameOp = "Tiền" },
                new ItemOp() { IdOp = 1300000, NameOp = "Giảm tổn Thất Exp" }
            };
            return ListOp;
        }

        /// <summary>
        /// 【CreateListTT】— Bảng thuộc tính (TT) của item.
        /// Chức năng: trả về danh sách ItemOp thuộc tính đặc biệt cho nhóm item tương ứng.
        /// Liên quan: ItemOp, cbThuocTinh, SendItems.
        /// </summary>
        private List<ItemOp> CreateListTT()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "No Options" },
                new ItemOp() { IdOp = 1, NameOp = "Hỏa Công" },
                new ItemOp() { IdOp = 2, NameOp = "Thủy Công" },
                new ItemOp() { IdOp = 3, NameOp = "Phong Công" },
                new ItemOp() { IdOp = 4, NameOp = "Nội Công" },
                new ItemOp() { IdOp = 5, NameOp = "Ngoại Công" },
                new ItemOp() { IdOp = 6, NameOp = "Độc Công" }
            };
            return ListOp;
        }

        /// <summary>
        /// 【CreateTypeTrangSuc】— Bảng loại trang sức.
        /// Chức năng: trả về danh sách ItemOp các loại trang sức để chọn khi tạo item.
        /// Liên quan: ItemOp.
        /// </summary>
        private List<ItemOp> CreateTypeTrangSuc()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "NONE" },
                new ItemOp() { IdOp = 100000, NameOp = "Nhẫn" },
                new ItemOp() { IdOp = 200000, NameOp = "Dây chuyền" },
                new ItemOp() { IdOp = 300000, NameOp = "Khuyên" }
            };
            return ListOp;
        }

        /// <summary>
        /// 【CreateTHPet】— Bảng thuộc tính PET (thú nuôi).
        /// Chức năng: trả về danh sách ItemOp thuộc tính cường hóa thú.
        /// Liên quan: ItemOp, nhóm cường hóa PET Heaven.
        /// </summary>
        private List<ItemOp> CreateTHPet()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 220000000, NameOp = "Cấp độ 1" },
                new ItemOp() { IdOp = 220000001, NameOp = "Cấp độ 2" },
                new ItemOp() { IdOp = 220000002, NameOp = "Cấp độ 3" },
                new ItemOp() { IdOp = 220000003, NameOp = "Cấp độ 4" }
            };
            return ListOp;
        }

        /// <summary>
        /// 【CreateListTTSoulTrung】— Bảng thuộc tính soul trung cấp (TTSoulTrung).
        /// Chức năng: trả về danh sách ItemOp: Phục cừu/Hấp hồn/Kỳ duyên/Phẫn nộ % vũ khí, Di tinh/Hộ thể/Hỗn Nguyên % áo giáp,
        /// Tâm/Khí/Thể 5%, Hồn 1%, Tỉnh ngộ +1/+2 — gán cho cbTTSoulTrung.
        /// Liên quan: ItemOp, SendItems (souldTrung), GetMinMaxValueOfSould (kiểm tra giá trị hợp lệ).
        /// </summary>
        private List<ItemOp> CreateListTTSoulTrung()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "List kỳ ngọc thạch" },
                new ItemOp() { IdOp = 27, NameOp = "Phục cừu 5% Vũ khí" },
                new ItemOp() { IdOp = 30, NameOp = "Hấp hồn 3% Vũ khí" },
                new ItemOp() { IdOp = 33, NameOp = "Kỳ duyên 3% Vũ khí" },
                new ItemOp() { IdOp = 36, NameOp = "Phẫn nộ 3% Vũ khí" },
                new ItemOp() { IdOp = 41, NameOp = "Di tinh 5% Áo giáp" },
                new ItemOp() { IdOp = 46, NameOp = "Hộ thể 5% Áo giáp" },
                new ItemOp() { IdOp = 51, NameOp = "Hỗn Nguyên 5% Áo giáp" },
                new ItemOp() { IdOp = 5, NameOp = "Tâm 5%" },
                new ItemOp() { IdOp = 10, NameOp = "Khí 5%" },
                new ItemOp() { IdOp = 15, NameOp = "Thể 5%" },
                new ItemOp() { IdOp = 21, NameOp = "Hồn 1%" },
                new ItemOp() { IdOp = 22, NameOp = "Tỉnh ngộ cấp +1" },
                new ItemOp() { IdOp = 23, NameOp = "Tỉnh ngộ cấp +2" }
            };
            return ListOp;
        }

        /// <summary>
        /// 【CreateEditClass】— Bảng nghề (class) để lọc item theo nghề.
        /// Chức năng: trả về 14 ItemOp: Đao/Kiếm/Thương/Cung/Đ.Phu/Ninja/C.Sư/HBQ/ĐHL/QS/MLC/T.Hào/T.Nữ (ID 1-13).
        /// Liên quan: ItemOp, combobox nghề trong form.
        /// </summary>
        private List<ItemOp> CreateEditClass()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "NONE" },
                new ItemOp() { IdOp = 1, NameOp = "Đao" },
                new ItemOp() { IdOp = 2, NameOp = "Kiếm" },
                new ItemOp() { IdOp = 3, NameOp = "Thương" },
                new ItemOp() { IdOp = 4, NameOp = "Cung" },
                new ItemOp() { IdOp = 5, NameOp = "Đ.Phu" },
                new ItemOp() { IdOp = 6, NameOp = "Ninja" },
                new ItemOp() { IdOp = 7, NameOp = "C.Sư" },
                new ItemOp() { IdOp = 8, NameOp = "HBQ" },
                new ItemOp() { IdOp = 9, NameOp = "ĐHL" },
                new ItemOp() { IdOp = 10, NameOp = "QS" },
                new ItemOp() { IdOp = 11, NameOp = "MLC" },
                new ItemOp() { IdOp = 12, NameOp = "T.Hào" },
                new ItemOp() { IdOp = 13, NameOp = "T.Nữ" }
            };
            return ListOp;
        }

        /// <summary>
        /// 【CreateTheLuc】— Bảng thể lực/chính tà (0 Chưa, 1 Chính, 2 Tà).
        /// Chức năng: trả về 3 ItemOp dùng cho combobox thể lực.
        /// Liên quan: ItemOp.
        /// </summary>
        private List<ItemOp> CreateTheLuc()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "Chưa" },
                new ItemOp() { IdOp = 1, NameOp = "Chính" },
                new ItemOp() { IdOp = 2, NameOp = "Tà" }
            };
            return ListOp;
        }

        /// <summary>
        /// 【CreateSEX】— Bảng giới tính (0 NONE, 1 Nam, 2 Nữ).
        /// Chức năng: trả về 3 ItemOp dùng cho combobox giới tính khi tạo item giới hạn giới.
        /// Liên quan: ItemOp.
        /// </summary>
        private List<ItemOp> CreateSEX()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "NONE" },
                new ItemOp() { IdOp = 1, NameOp = "Nam" },
                new ItemOp() { IdOp = 2, NameOp = "Nữ" }
            };
            return ListOp;
        }

        private static Players HKplayer = null;
        //Players HKplayer;

        /// <summary>
        /// 【HPHaddITEM()】(hàm dựng form) — Khởi tạo form tạo item của TMTool.
        /// Chức năng: gọi InitializeComponent dựng giao diện.
        /// Liên quan: InitializeComponent, các CreateList* (nạp combobox).
        /// </summary>
        public HPHaddITEM()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 【CbType_SelectedIndexChanged】— Chọn loại item → bật/tắt nhóm control tương ứng.
        /// Chức năng: theo cbType.SelectedIndex (từ CreateListType): enable/disable grpNgoc, grbTTCH, grbMauSt, grbNHT,
        /// gtbSoulTrung, tbIDItem, grbCHTrangSuc, cbTinhNgo/PhamChat/TuLinh... để form chỉ nhận đầu vào phù hợp loại đang chọn.
        /// Liên quan: CreateListType, SendItems (đọc theo loại).
        /// </summary>
        private void CbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbType.SelectedIndex)
            {
                case 1:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = true;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = true;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    cbTinhNgo.Enabled = true;
                    cbPhamChat.Enabled = true;
                    cbTuLinh.Enabled = true;
                    groupHeaven.Enabled = false;
                    break;
                case 2:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = true;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = true;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    cbTinhNgo.Enabled = true;
                    cbPhamChat.Enabled = true;
                    cbTuLinh.Enabled = true;
                    groupHeaven.Enabled = false;
                    break;
                case 4:
                    grbTTCH.Enabled = false;
                    grpNgoc.Enabled = false;
                    grbMauSt.Enabled = true;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupHeaven.Enabled = false;
                    break;
                case 5:
                    grpNgoc.Enabled = true;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupHeaven.Enabled = false;
                    break;
                case 6:
                    grpNgoc.Enabled = true;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = true;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupHeaven.Enabled = false;
                    break;
                case 7:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = true;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupHeaven.Enabled = false;
                    break;
                case 8:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = true;
                    groupHeaven.Enabled = false;
                    break;
                case 9:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupHeaven.Enabled = true;
                    break;
                case 10:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = true;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = true;
                    tbIDItem.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    cbTinhNgo.Enabled = true;
                    cbPhamChat.Enabled = true;
                    cbTuLinh.Enabled = true;
                    groupHeaven.Enabled = false;
                    break;
                default:
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grpNgoc.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    tbIDItem.Enabled = false;
                    grbCHTrangSuc.Enabled = false;
                    groupHeaven.Enabled = false;
                    groupAddLevel.Enabled = false;
                    break;
            }
        }

        /// <summary>
        /// 【CbNameNpc_SelectedIndexChanged】— Chọn NPC/người chơi trong danh sách → nạp thông tin.
        /// Chức năng: theo mục chọn ở cbNameNpc, nạp dữ liệu người chơi tương ứng vào form (LoadUserInfo/reload kho túi).
        /// Liên quan: xeload_Gui, HKplayer (người chơi đang thao tác).
        /// </summary>
        private void CbNameNpc_SelectedIndexChanged(object sender, EventArgs e)
        {
            //foreach (var item in World.allConnectedChars.Values)
            //{
            //    if (item.UserName.Equals(cbNameNpc.SelectedValue))
            //    {
            //        HKplayer = item;
            //        break;
            //    }
            //}
        }

        private void FrmCreateItem_Load(object sender, EventArgs e)
        {
            try
            {
                cbNameNpc.AutoCompleteMode = AutoCompleteMode.Suggest;
                cbNameNpc.AutoCompleteSource = AutoCompleteSource.ListItems;
                this.cbNameNpc.DataSource = World.allConnectedChars.Values;
                this.cbNameNpc.DisplayMember = "UserName";
                this.cbNameNpc.ValueMember = "UserName";
                if (World.allConnectedChars.Values.Count > 0)
                {
                    HKplayer = World.allConnectedChars.Values.First();
                }
                //
                grbTTCH.Enabled = false;
                grbOnline.Enabled = false;
                groupBox_Chuyen_Class.Enabled = false;

                this.cbOption1.DataSource = CreateListOp();
                this.cbOption1.DisplayMember = "NameOp";
                this.cbOption1.ValueMember = "IdOp";
                this.cbOption1.SelectedIndex = 0;

                this.cbOption2.DataSource = CreateListOp();
                this.cbOption2.DisplayMember = "NameOp";
                this.cbOption2.ValueMember = "IdOp";
                this.cbOption2.SelectedIndex = 0;

                this.cbOption3.DataSource = CreateListOp();
                this.cbOption3.DisplayMember = "NameOp";
                this.cbOption3.ValueMember = "IdOp";
                this.cbOption3.SelectedIndex = 0;


                this.cbOption4.DataSource = CreateListOp();
                this.cbOption4.DisplayMember = "NameOp";
                this.cbOption4.ValueMember = "IdOp";
                this.cbOption4.SelectedIndex = 0;


                this.cbThuocTinh.DataSource = CreateListTT();
                this.cbThuocTinh.DisplayMember = "NameOp";
                this.cbThuocTinh.ValueMember = "IdOp";
                this.cbThuocTinh.SelectedIndex = 0;

                this.cbType.DataSource = CreateListType();
                this.cbType.DisplayMember = "NameOp";
                this.cbType.ValueMember = "IdOp";
                this.cbType.SelectedIndex = 0;

                this.cboJewelry.DataSource = CreateListJewelry();
                this.cboJewelry.DisplayMember = "NameOp";
                this.cboJewelry.ValueMember = "IdOp";
                this.cboJewelry.SelectedIndex = 0;

                this.cboSoulTrung.DataSource = CreateListSoulMedium();
                this.cboSoulTrung.DisplayMember = "NameOp";
                this.cboSoulTrung.ValueMember = "IdOp";
                this.cboSoulTrung.SelectedIndex = 0;

                this.cbxCHTrangSuc.DataSource = CreateTypeTrangSuc();
                this.cbxCHTrangSuc.DisplayMember = "NameOp";
                this.cbxCHTrangSuc.ValueMember = "IdOp";
                this.cbxCHTrangSuc.SelectedIndex = 0;

                this.cbxCHHeaven.DataSource = CreateTHPet();
                this.cbxCHHeaven.DisplayMember = "NameOp";
                this.cbxCHHeaven.ValueMember = "IdOp";
                this.cbxCHHeaven.SelectedIndex = 0;

                this.cbxChuyenClass.DataSource = CreateEditClass();
                this.cbxChuyenClass.DisplayMember = "NameOp";
                this.cbxChuyenClass.ValueMember = "IdOp";
                this.cbxChuyenClass.SelectedIndex = 0;

                this.cbxTheLuc.DataSource = CreateTheLuc();
                this.cbxTheLuc.DisplayMember = "NameOp";
                this.cbxTheLuc.ValueMember = "IdOp";
                this.cbxTheLuc.SelectedIndex = 0;

                this.cbxSEX.DataSource = CreateSEX();
                this.cbxSEX.DisplayMember = "NameOp";
                this.cbxSEX.ValueMember = "IdOp";
                this.cbxSEX.SelectedIndex = 0;

                this.cbTTSoulTrung.DataSource = CreateListTTSoulTrung();
                this.cbTTSoulTrung.DisplayMember = "NameOp";
                this.cbTTSoulTrung.ValueMember = "IdOp";
                this.cbTTSoulTrung.SelectedIndex = 0;

            }
            catch (Exception)
            {
                Form1.WriteLine(1, "FrmCreateItem_Load; erro:");
                throw;
            }
        }

        /// <summary>
        /// 【ValidateText】— Kiểm tra tính hợp lệ của các trường nhập trước khi tạo item.
        /// Chức năng: kiểm tra ID item, cường hóa, thuộc tính, options 1-4, số lượng... có parse được và nằm khoảng hợp lệ;
        /// hiện MessageBox lỗi cụ thể và trả false nếu sai.
        /// Liên quan: BtAdd_Click (gọi trước khi SendItems), GetMinMaxValueOfSould (khoảng giá trị soul).
        /// </summary>
        private bool ValidateText()
        {
            if (cbType.SelectedIndex != 1 && cbType.SelectedIndex != 3)
            {
                if (cbNameNpc.Text == "")
                {
                    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (string.IsNullOrEmpty(tbCuongHoa.Text))
                {
                    MessageBox.Show("Cường hóa không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbCuongHoa.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Cường hóa Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbThuocTinh.Text))
                {
                    MessageBox.Show("Thuộc tính không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbThuocTinh.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Thuộc tính Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbOption1.Text))
                {
                    MessageBox.Show("Option 1 không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbOption1.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Option 1 Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbOption2.Text))
                {
                    MessageBox.Show("Option 2 không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbOption2.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Option 2 Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbOption3.Text))
                {
                    MessageBox.Show("Option 3 không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbOption3.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Option 3 Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbOption4.Text))
                {
                    MessageBox.Show("Option 4 không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbOption4.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Option 4 Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }

            }
            else if (cbType.SelectedIndex == 5)
            {
                if (string.IsNullOrEmpty(txtSLJew.Text))
                {
                    MessageBox.Show("Thuộc tính của Ngọc không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(txtSLJew.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Thuộc tính của Ngọc Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
            }
            else if (cbType.SelectedIndex == 7)
            {
                if (string.IsNullOrEmpty(cbTTSoulTrung.SelectedValue.ToString()/*txtTTSoulTrung.Text*/))
                {
                    MessageBox.Show("Thuộc tính của Ngọc không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        var inns = int.Parse(cbTTSoulTrung.SelectedValue.ToString()/*txtTTSoulTrung.Text*/);
                        GetMinMaxValueOfSould(inns, cboSoulTrung.SelectedIndex);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Thuộc tính của Ngọc Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
            }
            else if (cbType.SelectedIndex == 8)
            {
                if (string.IsNullOrEmpty(txtTSUpgrade.Text))
                {
                    MessageBox.Show("Cấp độ cường hóa trang sức không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        var inns = int.Parse(txtTSUpgrade.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Cấp độ cường hóa trang sức Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
            }

            if (string.IsNullOrEmpty(txtHeavenCuongHoa.Text))
            {
                MessageBox.Show("Cấp độ cường hóa Heaven không đc để trống");
                return false;
            }
            else
            {
                try
                {
                    var ints = int.Parse(txtHeavenCuongHoa.Text);
                    if (ints > 99)
                    {
                        MessageBox.Show("Số lượng cường hóa Không đc lớn hơn 99");
                        return false;
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Cấp độ cường hóa Heaven Không hợp lệ. Vui lòng thiết lập lại");
                    return false;
                }
            }



            if (string.IsNullOrEmpty(txtSL.Text))
            {
                MessageBox.Show("Số lượng không đc để trống");
                return false;
            }
            else
            {
                try
                {
                    var ints = int.Parse(txtSL.Text);
                    if (ints <= 0)
                    {
                        MessageBox.Show("Số lượng Không đc nhỏ hơn 1");
                        return false;
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Số lượng Không hợp lệ. Vui lòng thiết lập lại");
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 【GetMinMaxValueOfSould】— Kiểm tra giá trị thuộc tính soul có nằm trong khoảng cho phép theo cấp.
        /// Chức năng: theo type (0 hạ cấp 1-22, 1 trung 23-51, 2 cao 52-80, 3 siêu 81-99): ngoài khoảng thì MessageBox lỗi
        /// và trả false. (Bản cũ đọc World.百宝阁*奇玉石 — đã hardcode.)
        /// Liên quan: CreateListTTSoulTrung, ValidateText.
        /// </summary>
        private bool GetMinMaxValueOfSould(int value, int type)
        {
            //var arr = ("0,0").Split(new char[] { ';' });
            //switch (type)
            //{
            //    case 0:
            //        arr = World.百宝阁初级奇玉石.Split(new char[] { ';' });
            //        break;
            //    case 1:
            //        arr = World.百宝阁中级奇玉石.Split(new char[] { ';' });
            //        break;
            //    case 2:
            //        arr = World.百宝阁高级奇玉石.Split(new char[] { ';' });
            //        break;
            //    case 3:
            //        arr = ("81,99").Split(new char[] { ';' });
            //        break;
            //}

            //if (value <= int.Parse(arr[0]) || value >= int.Parse(arr[1]))
            //{
            //    MessageBox.Show(string.Format("Thuộc tính Không hợp lệ [{0} - {1}]. Vui lòng thiết lập lại", arr[0], arr[1]));
            //    return false;
            //}
            //return true;
            var arr = ("0,0").Split(new char[] { ';' });
            switch (type)
            {
                case 0:
                    arr = ("1,22").Split(new char[] { ';' });
                    break;
                case 1:
                    arr = ("23,51").Split(new char[] { ';' });
                    break;
                case 2:
                    arr = ("52,80").Split(new char[] { ';' });
                    break;
                case 3:
                    arr = ("81,99").Split(new char[] { ';' });
                    break;
            }

            if (value <= int.Parse(arr[0]) || value >= int.Parse(arr[1]))
            {
                MessageBox.Show(string.Format("thuộc tính không hộp lệ [{0} - {1}]. Vui lòng thiếp lập lại!", arr[0], arr[1]));
                return false;
            }
            return true;
        }


        /// <summary>
        /// 【ClearAttribute】— xeset phần thuộc tính về mặc định.
        /// Chức năng: txtSL = "1", bỏ tick chkSendAll.
        /// Liên quan: BtAdd_Click (sau khi gửi xong).
        /// </summary>
        private void ClearAttribute()
        {
            txtSL.Text = "1";
            chkSendAll.Checked = false;

        }

        /// <summary>
        /// 【SendItems】— Tạo và gửi item đã cấu hình trên form vào túi người chơi.
        /// Chức năng: tìm ô trống (Find_Package_Empty); đọc tbIDItem/tbCuongHoa/tbThuocTinh/tbOption1-4/TinhNgo/PhamChat/
        /// TuLinh/souldTrung/soluong/Khoa; ghép magic1-4 = mã option (cbOption*) + giá trị 3 chữ số; theo loại chọn ở cbType
        /// gọi AddItemWithAttributes/các hàm add tương ứng của Players để add item (tùy nhánh vũ khí/trang bị/ngọc/NHT/
        /// trang sức/PET Heaven/áo choàng).
        /// Liên quan: Players.Find_Package_Empty/AddItemWithAttributes, CbType_SelectedIndexChanged, ValidateText.
        /// </summary>
        private void SendItems(Players player)
        {
            int num = player.Find_Package_Empty(player);
            //if (num < 0)
            //{
            //    return;
            //}

            var IdItem = this.tbIDItem.Enabled == true ? int.Parse(this.tbIDItem.Text.Trim()) : 0;
            var Valuesch = int.Parse(this.tbCuongHoa.Text);
            var Valuestt = int.Parse(this.tbThuocTinh.Text);
            var Values1 = int.Parse(this.tbOption1.Text);
            var Values2 = int.Parse(this.tbOption2.Text);
            var Values3 = int.Parse(this.tbOption3.Text);
            var Values4 = int.Parse(this.tbOption4.Text);
            int TinhNgo = cbTinhNgo.SelectedIndex + 1;
            int PhamChat = cbPhamChat.SelectedIndex;
            int TuLinh = cbTuLinh.SelectedIndex;
            var souldTrung = int.Parse(cbTTSoulTrung.SelectedValue.ToString()/*txtTTSoulTrung.Text*/);//cbTTSoulTrung
            var soluong = int.Parse(this.txtSL.Text);
            int cuonghoa = 0;

            int vintLock = chkKhoa.Checked ? 1 : 0;

            int magic1 = ((cbOption1.SelectedIndex >= 1) ? int.Parse(cbOption1.SelectedValue.ToString() + Values1.ToString("D3")) : 0);
            int magic2 = ((cbOption2.SelectedIndex >= 1) ? int.Parse(cbOption2.SelectedValue.ToString() + Values2.ToString("D3")) : 0);
            int magic3 = ((cbOption3.SelectedIndex >= 1) ? int.Parse(cbOption3.SelectedValue.ToString() + Values3.ToString("D3")) : 0);
            int magic4 = ((cbOption4.SelectedIndex >= 1) ? int.Parse(cbOption4.SelectedValue.ToString() + Values4.ToString("D3")) : 0);
            int thuoctinh = ((cbThuocTinh.SelectedIndex >= 1) ? int.Parse(cbThuocTinh.SelectedValue.ToString()) : 0);

            if (this.cbTinhNgo.SelectedIndex < 1)
            {
                TinhNgo = 0;
            }
            else
            {
                TinhNgo = int.Parse(this.cbTinhNgo.SelectedIndex.ToString());
            }

            if (this.cbPhamChat.SelectedIndex < 1)
            {
                PhamChat = 0;
            }
            else
            {
                PhamChat = int.Parse(this.cbPhamChat.SelectedIndex.ToString());
            }

            if (this.cbTuLinh.SelectedIndex < 1)
            {
                TuLinh = 0;
            }
            else
            {
                TuLinh = int.Parse(this.cbTuLinh.SelectedIndex.ToString());
            }

            string strChTT = "0";
            if (thuoctinh > 0)
            {
                strChTT = "100000" + thuoctinh + (int.Parse(tbThuocTinh.Text) - 1) + "00";
            }
            var strch = int.Parse(tbCuongHoa.Text).ToString("D2");
            switch (this.cbType.SelectedIndex)
            {
                case 0:
                    {
                        cuonghoa = 0;
                        magic1 = 0;
                        magic2 = 0;
                        magic3 = 0;
                        magic4 = 0;
                        break;
                    }
                case 1:
                    {
                        cuonghoa = int.Parse("100000" + strch);
                        break;
                    }
                case 2:
                    {
                        cuonghoa = int.Parse("200000" + strch);
                        break;
                    }
                case 3:
                    {
                        cuonghoa = 1;
                        break;
                    }
                case 4:
                    {
                        break;
                    }
                case 9:
                    {
                        cuonghoa = int.Parse("1900000" + int.Parse(txtHeavenCuongHoa.Text).ToString("D2"));
                        magic1 = int.Parse(cbxCHHeaven.SelectedValue.ToString());
                        break;
                    }
                case 10:
                    {
                        cuonghoa = int.Parse("400000" + strch);
                        break;
                    }
            }
            var hsd = int.Parse(txtHSD.Text) > 0 ? int.Parse(txtHSD.Text) : -1;
            if (cbType.SelectedIndex == 0)//do trang
            {
                if (soluong > 1)//do khong gop
                {
                    for (int i = 0; i < soluong; i++)
                    {
                        player.制造物品(num, BitConverter.GetBytes(IdItem), 0);
                    }
                }
                else if (soluong == 1)
                {
                    player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), 1, cuonghoa, magic1, magic2, magic3, magic4, 0, 0, 0, vintLock, hsd, TuLinh);
                }
                xxjhClass.BachBaoCacxecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "xE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
            }
            else if (cbType.SelectedIndex == 3)//do trong shop
            {
                ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                if (Items != null)
                {
                    //var itemamount = Items.FLD_WEIGHT;
                    var testmagic1 = Items.FLD_MAGIC1;
                    var testmagic2 = Items.FLD_MAGIC2;
                    var testmagic3 = Items.FLD_MAGIC3;
                    var testmagic4 = Items.FLD_MAGIC4;
                    if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                    {
                        for (int i = 0; i < soluong; i++)
                        {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), 1, Items.FLD_MAGIC0, testmagic1, testmagic2, testmagic3, testmagic4, 0, 0, 0, vintLock, hsd, TuLinh);
                        }
                    }
                    else
                    {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), soluong, Items.FLD_MAGIC0, testmagic1, testmagic2, testmagic3, testmagic4, 0, 0, 0, vintLock, hsd, TuLinh);//IncreaseItemWithAttributes
                    }
                    xxjhClass.BachBaoCacxecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "xE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
                }
            }
            else if (cbType.SelectedIndex == 4)
            {//Máu sâm siêu thị
                ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                if (Items != null)
                {
                    var testmagic1 = 1110000000;
                    int a = 0;
                    if (int.TryParse(txtSLMau.Text, out a))
                    {
                        testmagic1 += a;
                    }
                    //var itemamount = Items.FLD_WEIGHT;
                    if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                    {
                        for (int i = 0; i < soluong; i++)
                        {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), 1, Items.FLD_MAGIC0, testmagic1, 0, 0, 0, 0, 0, 0, vintLock, hsd);
                        }
                    }
                    else
                    {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), soluong, Items.FLD_MAGIC0, testmagic1, 0, 0, 0, 0, 0, 0, vintLock, hsd, TuLinh);
                    }
                    xxjhClass.BachBaoCacxecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "xE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
                }
            }
            else if (cbType.SelectedIndex == 5)
            {//Han ngoc thach, Kim cuong thach
                ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                if (Items != null)
                {
                    var testmagic1 = int.Parse(cboJewelry.SelectedValue.ToString());
                    int a = 0;
                    if (int.TryParse(txtSLJew.Text, out a))
                    {
                        testmagic1 += a;
                    }
                    else
                    {
                        return;
                    }
                    if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                    {
                        for (int i = 0; i < soluong; i++)
                        {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), 1, testmagic1, 0, 0, 0, 0, 0, 0, 0, vintLock, hsd, TuLinh);
                        }
                    }
                    else
                    {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), soluong, testmagic1, 0, 0, 0, 0, 0, 0, 0, vintLock, hsd, TuLinh);
                    }
                    xxjhClass.BachBaoCacxecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "xE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
                }
            }
            else if (cbType.SelectedIndex == 6)
            {//Nhiet huyet thach Vo cong
                var magic0NHT = int.Parse(txtIDVCNHT.Text);
                int a = 0;
                if (int.TryParse(txtSoKC.Text, out a))
                {
                    magic0NHT += a;
                }
                else
                {
                    return;
                }
                for (int i = 0; i < soluong; i++)
                {
                    player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), 1, magic0NHT, 0, 0, 0, 0, 0, 0, 0, vintLock, hsd, TuLinh);
                }
                xxjhClass.BachBaoCacxecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "xE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
            }
            else if (cbType.SelectedIndex == 7)
            {//Ky ngoc thach
             //var souldTrung = int.Parse(cbTTSoulTrung.SelectedValue.ToString()/*txtTTSoulTrung.Text*/);
                for (int i = 0; i < soluong; i++)
                {
                    player.AddItemWithAttributes(int.Parse(cboSoulTrung.SelectedValue.ToString()), player.DUOC_KIEN_HANG_xONG_VI_TxI(), 1, souldTrung, 0, 0, 0, 0, 0, 0, 0, vintLock, hsd, TuLinh);
                }
                xxjhClass.BachBaoCacxecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "xE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
            }
            else if (cbType.SelectedIndex == 8)
            {//Trang suc cuong hoa
                var strTSUpgrade = cbxCHTrangSuc.SelectedValue.ToString() + (int.Parse(txtTSUpgrade.Text)).ToString("D2");
                ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                if (Items != null)
                {
                    //var itemamount = Items.FLD_WEIGHT;
                    var testmagic1 = Items.FLD_MAGIC1;
                    var testmagic2 = Items.FLD_MAGIC2;
                    var testmagic3 = Items.FLD_MAGIC3;
                    var testmagic4 = Items.FLD_MAGIC4;
                    if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                    {
                        for (int i = 0; i < soluong; i++)
                        {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), 1, int.Parse(strTSUpgrade), testmagic1, testmagic2, testmagic3, testmagic4, 0, 0, 0, vintLock, hsd, TuLinh);
                        }
                    }
                    else
                    {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), soluong, int.Parse(strTSUpgrade), testmagic1, testmagic2, testmagic3, testmagic4, 0, 0, 0, vintLock, hsd, TuLinh);
                    }
                    xxjhClass.BachBaoCacxecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "xE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
                }

            }
            else if (cbType.SelectedIndex == 9)//pet heaven cuong hoa
            {
                //var CuonghoaHeaven = cbxCHHeaven.SelectedValue.ToString() + (int.Parse(txtHeavenCuongHoa.Text)).ToString("D2");
                ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                if (Items != null)
                {
                    if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                    {
                        for (int i = 0; i < soluong; i++)
                        {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), 1, cuonghoa, magic1, 0, 0, 0, 0, 0, 0, 0, 0, TuLinh);
                        }
                    }
                    else
                    {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), soluong, cuonghoa, magic1, 0, 0, 0, 0, 0, 0, 0, 0);
                    }
                    xxjhClass.BachBaoCacxecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "xE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
                }
            }
            else if (cbType.SelectedIndex == 10)// cuong hoa ao choang
            {
                //cuonghoa = cuonghoa + int.Parse(strChTT);
                if (strch.Equals("00"))
                {
                    cuonghoa = 0;
                }
                if (soluong > 1)//do khong gop
                {
                    for (int i = 0; i < soluong; i++)
                    {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), 1, cuonghoa, magic1, magic2, magic3, magic4, TinhNgo, 0, 0, vintLock, hsd);
                    }
                }
                else if (soluong == 1)
                {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), 1, cuonghoa, magic1, magic2, magic3, magic4, TinhNgo, souldTrung, PhamChat, vintLock, hsd, TuLinh);
                }
                xxjhClass.BachBaoCacxecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "xE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
            }
            else
            {
                //var magic_op0 = thuoctinh + cuonghoa + (Valuestt >= 10 ? Valuestt = 9 : Valuestt) * 100;
                cuonghoa += int.Parse(strChTT);
                if (strch.Equals("00"))
                {
                    cuonghoa = 0;
                }
                if (soluong > 1)//do khong gop
                {
                    for (int i = 0; i < soluong; i++)
                    {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), 1, cuonghoa, magic1, magic2, magic3, magic4, TinhNgo, 0, 0, vintLock, hsd, TuLinh);
                    }
                }
                else if (soluong == 1)
                {
                            player.AddItemWithAttributes(IdItem, player.DUOC_KIEN_HANG_xONG_VI_TxI(), 1, cuonghoa, magic1, magic2, magic3, magic4, TinhNgo, souldTrung, PhamChat, vintLock, hsd, TuLinh);
                }
                xxjhClass.BachBaoCacxecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "xE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
                //string textlog = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
                //textlog = textlog + ' ' + string.Format(@"Send User {0}, Itemid {1}, So luong {2}, cuong hoa {3}, option 1 {4},
                //option 2 {5}, option3 {6}, option4 {7}, TinhNgo {8}, souldTrung {9}, Lock {10}, hsd {11}",
                //player.UserName, IdItem, soluong, cuonghoa, magic1, magic2, magic3, magic4, TinhNgo, souldTrung, vintLock, hsd);
                //logo.gmtools(textlog, player.GM模式);
            }
        }


        //private bool ValidateBoiCanh()
        //{
        //    if (string.IsNullOrEmpty(txtBoiCanh.Text.Trim()))
        //    {
        //        MessageBox.Show("Bối cảnh nick name không đc để trống!");
        //        return false;
        //    }
        //    if (int.Parse(txtBoiCanh.Text.Trim()) == 0)
        //    {
        //        MessageBox.Show("Bối cảnh nickname không hợp lệ!");
        //        return false;
        //    }
        //    if (!CheckNumber(txtColor1x.Text))
        //    {
        //        MessageBox.Show("Màu 1xed không hơp lệ!");
        //        return false;
        //    }
        //    if (!CheckNumber(txtColor1G.Text))
        //    {
        //        MessageBox.Show("Màu 1Green không hơp lệ!");
        //        return false;
        //    }
        //    if (!CheckNumber(txtColor1B.Text))
        //    {
        //        MessageBox.Show("Màu 1Blue không hơp lệ!");
        //        return false;
        //    }
        //    if (!CheckNumber(txtColor2x.Text))
        //    {
        //        MessageBox.Show("Màu 2xed không hơp lệ!");
        //        return false;
        //    }
        //    if (!CheckNumber(txtColor2G.Text))
        //    {
        //        MessageBox.Show("Màu 2Green không hơp lệ!");
        //        return false;
        //    }
        //    if (!CheckNumber(txtColor2B.Text))
        //    {
        //        MessageBox.Show("Màu 2Blue không hơp lệ!");
        //        return false;
        //    }
        //    return true;
        //}

        //private bool CheckNumber(string text)
        //{
        //    if (string.IsNullOrEmpty(text.Trim()))
        //    {
        //        return false;
        //    }
        //    try
        //    {
        //        if (int.Parse(text.Trim()) >= 0)
        //        {
        //            return true;
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        Form1.WriteLine(1, "CheckNumber Erro");
        //        return false;
        //    }
        //    return false;
        //}

        //public void ZodiacSetVipName(Players p_Player, int type, int value, byte[] color1, byte[] color2)
        //{
        //    try
        //    {
        //        int days = int.Parse(txtHieuLuc.Text);
        //        if (days <= 0)
        //        {
        //            MessageBox.Show("Ngày hiệu lực phải lớn hơn 0!");
        //            return;
        //        }

        //        p_Player.SaveDataCharProcedure();
        //        BoiCanhDAO dao = new BoiCanhDAO();
        //        var record = dao.SaveDataBoiCanh(p_Player, days, value, color1, color2);
        //        if (record > 0)
        //        {
        //            MessageBox.Show("Thực hiện thay đổi Bối cảnh NickName User thành Công!");
        //        }
        //    }
        //    catch (Exception exception)
        //    {
        //        MessageBox.Show("Đã có lỗi xảy ra: !" + Environment.NewLine + exception.Message);
        //        return;
        //    }
        //}

        private void BtnVipDelete_Click(object sender, EventArgs e)
        {
            //BoiCanhDAO dao = new BoiCanhDAO();
            HKplayer.ThongBaoHeThong("Bôìi caÒnh NickName của bạn đã hêìt hạn!", 10, DateTime.Now.ToString("HH:mm"));
            //ZodiacSetVipName(HKplayer, 2, 0, BitConverter.GetBytes(-1), BitConverter.GetBytes(-1));
            //dao.DeleteBoiCanh(HKplayer);
        }

        private void TbIDItem_TextChanged(object sender, EventArgs e)
        {
            if (tbIDItem.Text.Trim().Length > 0)
            {
                try
                {
                    ptbItem.Image = Image.FromFile(Application.StartupPath + "\\items\\" + tbIDItem.Text.Trim() + ".jpg");
                }
                catch
                {
                    ptbItem.Image = Image.FromFile(Application.StartupPath + "\\items\\" + 0 + ".jpg");
                }
            }
        }

        /// <summary>
        /// 【ChkSendAll_CheckedChanged】— Bật/tắt chế độ "gửi cho tất cả người chơi online".
        /// Chức năng: tick chkSendAll → SendItems sẽ gửi cho toàn bộ allConnectedChars thay vì 1 người.
        /// Liên quan: BtAdd_Click, SendItems.
        /// </summary>
        private void ChkSendAll_CheckedChanged(object sender, EventArgs e)
        {
            grbOnline.Enabled = chkSendAll.Checked;
            rdbAll.Checked = true;
            tbIDItem.Enabled = true;
        }

        /// <summary>
        /// 【BtAdd_Click】— Nút "Thêm": xác nhận và gửi item.
        /// Chức năng: gọi ValidateText; hợp lệ thì theo chkSendAll gửi 1 người (SendItems(HKplayer)) hoặc duyệt
        /// World.allConnectedChars gửi tất cả; xong gọi ClearAttribute.
        /// Liên quan: SendItems, ValidateText, ClearAttribute, ChkSendAll_CheckedChanged.
        /// </summary>
        private void BtAdd_Click(object sender, EventArgs e)
        {
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players != null)
            {
                if (ValidateText())
                {
                    try
                    {
                        if (chkSendAll.Checked)
                        {
                            if (rdbAll.Checked)
                            {
                                if (MessageBox.Show("Bạn có muốn tặng quà cho TOÀN BỘ NGƯỜI CHƠI HAY KHÔNG?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                                {
                                    foreach (var item in World.allConnectedChars.Values)
                                    {
                                        SendItems(item);
                                        item.ThongBaoHeThong("bạn nhận đc món quá bất ngờ từ Gm hãy kiểm tra trong túi đồ!", 10, "Hệ Thống");
                                    }
                                    MessageBox.Show("Gửi quà cho Tất cả người chơi đang online thành Công!");
                                }
                            }
                            else if (rdbAllChinh.Checked)
                            {
                                if (MessageBox.Show("Bạn có muốn tặng quà cho TOÀN BỘ CHÍNH PHÁI KHÔNG?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                                {
                                    foreach (var playeri in World.allConnectedChars.Values)
                                    {
                                        if (playeri.Player_Zx == 1)
                                        {
                                            SendItems(playeri);
                                            playeri.ThongBaoHeThong("bạn nhận đc món quá bất ngờ từ Gm hãy kiểm tra trong túi đồ!", 10, "Hệ Thống");
                                        }
                                    }

                                    MessageBox.Show("Gửi quà cho Tất cả người chơi chính phái đang online thành Công!");
                                }
                            }
                            else if (rdbAllTa.Checked)
                            {
                                if (MessageBox.Show("Bạn có muốn tặng quà cho TOÀN BỘ TÀ PHÁI KHÔNG?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                                {
                                    foreach (var playeri in World.allConnectedChars.Values)
                                    {
                                        if (playeri.Player_Zx == 2)
                                        {
                                            SendItems(playeri);
                                            playeri.ThongBaoHeThong("bạn nhận đc món quá bất ngờ từ Gm hãy kiểm tra trong túi đồ!", 10, "Hệ Thống");
                                        }
                                    }
                                    MessageBox.Show("Gửi quà cho Tất cả người chơi tà phái đang online thành Công!");
                                }
                            }
                        }
                        else
                        {
                            if (MessageBox.Show(string.Format("Bạn có muốn tặng quà cho người chơi {0}?", HKplayer.UserName), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                            {
                                SendItems(HKplayer);
                                HKplayer.ThongBaoHeThong("bạn nhận đc món quá bất ngờ từ Gm hãy kiểm tra trong túi đồ!", 10, "Hệ Thống");
                            }
                        }
                        HKplayer.InitializeEquipmentBag();
                        HKplayer.初始化凝神珠包裹();
                        HKplayer.UpdateMoneyAndWeightCore();
                        ClearAttribute();
                        xeload_Gui();
                    }
                    catch /*(Exception ex)*/
                    {
                        Form1.WriteLine(1, "btAdd_Click Erro");
                        /*logo.BugTxtLog("Create Items Error: " + ex.ToString());*/
                    }
                }
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }


        //private void btnGetInfo_Click(object sender, EventArgs e)
        //{
        //    CreateInfoItem();
        //}

        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch ((sender as TabControl).SelectedIndex)
            {
                case 0:
                    // Do nothing here (let's suppose that TabPage index 0 is the address information which is already loaded.
                    break;
                case 1:
                    //BoiCanhDAO dao = new BoiCanhDAO();
                    dgvListVipName.AutoGenerateColumns = false;
                    //dgvListVipName.DataSource = dao.GetAllList();
                    LoadGrid();
                    break;
            }
        }

        /// <summary>
        /// 【LoadGrid】— Tải/làm mới lưới (grid) hiển thị dữ liệu trên form.
        /// Chức năng: nạp lại dữ liệu vào DataGridView/danh sách hiển thị của tool.
        /// Liên quan: xeload_Gui, các HamTao*/Get*Item.
        /// </summary>
        private void LoadGrid()
        {

            dgvListVipName.Columns[0].DataPropertyName = "ID";
            dgvListVipName.Columns[1].DataPropertyName = "FLD_PID";
            dgvListVipName.Columns[2].DataPropertyName = "FLD_NAME";
            dgvListVipName.Columns[3].DataPropertyName = "TYPE";
            dgvListVipName.Columns[4].DataPropertyName = "FromDate";
            dgvListVipName.Columns[5].DataPropertyName = "ToDate";
        }

        /// <summary>
        /// 【TxtBoiCanh_TextChanged】— Ô "bối cảnh" thay đổi → cập nhật hiển thị/đếm.
        /// Chức năng: xử lý dữ liệu nhập TxtBoiCanh (đếm ký tự/khoảng cách hiển thị qua LblShowKC).
        /// Liên quan: LblShowKC_LinkClicked.
        /// </summary>
        private void TxtBoiCanh_TextChanged(object sender, EventArgs e)
        {
            if (txtBoiCanh.Text.Trim().Length > 0)
            {
                try
                {
                    ptbBoiCanh.Image = Image.FromFile(Application.StartupPath + "\\items\\BC_" + txtBoiCanh.Text.Trim() + ".png");
                }
                catch (Exception)
                {
                    Form1.WriteLine(1, "txtBoiCanh_TextChanged Erro");
                }

            }
        }

        /// <summary>
        /// 【LblShowKC_LinkClicked】— Bấm link "khoảng cách" (KC) → hiện thông tin khoảng cách ký tự.
        /// Chức năng: hiển thị popup/thông tin liên quan độ dài text bối cảnh.
        /// Liên quan: TxtBoiCanh_TextChanged.
        /// </summary>
        private void LblShowKC_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //frmShowKC frm = new frmShowKC();
            //frm.Show();
        }

        private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            StringBuilder strShow = new StringBuilder();
            strShow.AppendLine("========Thuộc tính Trung cấp kỳ ngọc thạch=============");
            strShow.AppendLine("27    Phục cừu 5% Vũ khí - Xác suất giảm 1/3 HP (chỉ tác dụng trên quái)");
            strShow.AppendLine("30    Hấp hồn 3% Vũ khí - Xác suất tăng gấp đôi tỉ lệ hút hồn");
            strShow.AppendLine("33    Kỳ duyên 3% Vũ khí - Xác suất tăng x2 kinh nghiệm");
            strShow.AppendLine("36    Phẫn nộ 3% Vũ khí - Xác suất xuất hiện 20% sát thương");
            strShow.AppendLine("41    Di tinh 5% Áo giáp - Xác suất giảm 1/2 sát thương võ công khi bị tấn công");
            strShow.AppendLine("46    Hộ thể 5% Áo giáp - Khi bị quái tấn công có xác suất nhận được trạng thái bất tử trong 3s.");
            strShow.AppendLine("51    Hỗn Nguyên 5% Áo giáp - Khi bị quái tấn công có xác suất chuyển sát thương nhận vào thành năng lượng (MP)");
            strShow.AppendLine("==========Thuộc tính Hạ cấp kỳ ngọc thạch=========");
            strShow.AppendLine("5    Tâm 5% - tăng lượng mana và ulpt (1~5% )");
            strShow.AppendLine("10   Khí 5% - tăng sức tấn công (1~5% )");
            strShow.AppendLine("15     Thể 5% - tăng lượng máu và def (1~5% )");
            strShow.AppendLine("21     Hồn 1% - tăng né tránh và chính xác (1~5% )");
            strShow.AppendLine("22     Tỉnh ngộ cấp +1");
            strShow.AppendLine("23     Tỉnh ngộ cấp +2");

            // Hiển thị thông tin trong MessageBox với nút OK
            MessageBox.Show(strShow.ToString(), "Thông tin kỳ ngọc thạch", MessageBoxButtons.OK);
        }

        //private void FormInventory_Load(object sender, EventArgs e)
        //{
        //    xeload.Stop();
        //}

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Mở")
            {
                if (cbNameNpc.Text == "")
                {
                    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else if (HKplayer == null)
                {
                    MessageBox.Show("Chưa có nhân vật nào online!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    Players players2 = World.FindPlayerByName(cbNameNpc.Text.Trim());
                    if (players2 != null)
                    {
                        if (players2.UserName == cbNameNpc.Text.Trim())
                        {
                            cbNameNpc.Enabled = false;

                            HKplayer = players2;

                            btnSubmit.Text = "Mở khóa";

                            LoadUserInfo();
                            LoadCharInfo();
                            xeload.Start();

                            HamTaoClick();
                            if (Mo_Trang_bi_SO == 6)
                            {
                                HamTaoTuiDoNhiemVu();
                            }
                            else
                            {
                                HamTaoTuiDoChinh();
                                HamTaoTuiDoPhu();
                                HamTaoKhoxieng();//
                                HamTaoKhoChung();//
                                HamTaoKhoHeaven();

                                HamTaoDanhItemTuiPet();//

                                //LoadData();//
                                //HamTaoDanhSachPill();//
                            }
                            tbIDItem.Enabled = true;
                            Mo_khoa_xeload = true;
                            groupBox_Chuyen_Class.Enabled = true;
                        }
                        else
                        {
                            MessageBox.Show("Tên nhân vật không đúng hoặc nhân vật không online!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            else if (btnSubmit.Text == "Mở khóa")
            {
                btnSubmit.Text = "Mở";
                xeload.Stop();
                KhoaHet();

            }
        }

        /// <summary>
        /// 【xeload_Tick_item】— Tick timer reload: làm mới dữ liệu hiển thị định kỳ.
        /// Chức năng: sự kiện timer xeload — gọi xeload_Gui để đồng bộ trạng thái người chơi (túi/kho) theo chu kỳ.
        /// Liên quan: xeload_Gui, KhoaHet (dừng timer).
        /// </summary>
        private void xeload_Tick_item(object sender, EventArgs e)
        {
            if (Mo_khoa_xeload)
            {
                int checknum = 1;
                try
                {
                    checknum = 2;
            Players players = World.FindPlayerByName(HKplayer.UserName);
                    checknum = 3;
                    if (players != null)
                    {
                        checknum = 4;
                        LoadUserInfo();
                        checknum = 5;
                        if (Mo_Trang_bi_SO != 6)
                        {
                            checknum = 6;
                            GetTuiDoChinhItem();
                            checknum = 7;
                            GetTuiDoPhuItem();
                            checknum = 8;
                            GetKhoxiengItem();
                            checknum = 9;
                            GetKhoChungItem();
                            checknum = 10;
                            GetKhoHeavenItem();
                        }
                        else
                        {
                            checknum = 11;
                            GetTuiDoItemNhiemVu();
                            checknum = 12;
                            GetTuiDoPhuItem();
                            checknum = 13;
                            GetKhoxiengItem();
                            checknum = 14;
                            GetKhoChungItem();
                            checknum = 15;
                            GetKhoHeavenItem();
                        }
                        checknum = 17;
                    }
                    else
                    {
                        checknum = 18;
                        Mo_khoa_xeload = false;
                        checknum = 19;
                        xeload.Stop();
                        KhoaHet();
                        checknum = 20;
                        //MessageBox.Show("Nhân vật đã thoát game rồi!");
                        //checknum = 21;
                    }
                    checknum = 22;
                }
                catch
                {
                    Mo_khoa_xeload = false;
                    xeload.Stop();
                    Form1.WriteLine(1, "xeload_Tick_item Erro checknum: " + checknum);
                }
            }
        }

        /// <summary>
        /// 【xeload_Gui】— Làm mới toàn bộ giao diện theo trạng thái người chơi hiện tại.
        /// Chức năng: nếu Mo_khoa_xeload: LoadUserInfo; theo Mo_Trang_bi_SO == 6 (túi thân/nhiệm vụ) gọi bộ
        /// GetTuiDoChinhItem/GetTuiDoItemNhiemVu, GetTuiDoPhuItem, GetKhoxiengItem, GetKhoChungItem, GetKhoHeavenItem.
        /// Liên quan: LoadUserInfo, các Get*Item, xeload_Tick_item.
        /// </summary>
        private void xeload_Gui()
        {
            if (Mo_khoa_xeload)
            {
                LoadUserInfo();
                if (Mo_Trang_bi_SO != 6)
                {
                    GetTuiDoChinhItem();
                    GetTuiDoPhuItem();
                    GetKhoxiengItem();
                    GetKhoChungItem();
                    GetKhoHeavenItem();
                }
                else
                {
                    GetTuiDoItemNhiemVu();
                    GetTuiDoPhuItem();
                    GetKhoxiengItem();
                    GetKhoChungItem();
                    GetKhoHeavenItem();
                }
            }
        }

        PictureBox ViTriTuiDo;
        List<PictureBox> TuiDoChinh;
        List<PictureBox> TuiDoPhu;

        PictureBox ViTriTuiNhiemVu;
        List<PictureBox> TuiDoNhiemVu;


        PictureBox ViTriKhoDo;
        List<PictureBox> Khoxieng;
        List<PictureBox> KhoChung;

        PictureBox ViTriKhoHeaven;
        List<PictureBox> KhoHeaven;

        PictureBox ViTri_Tui_Pet;
        List<PictureBox> ITEM_Tui_Pet;


        PictureBox ViTriPILL;
        List<PictureBox> Pill_List;

        /// <summary>
        /// 【KhoaHet】— Khóa toàn bộ form khi đăng xuất/thoát phiên.
        /// Chức năng: dừng timer xeload, mở cbNameNpc, xóa các ô thông tin (ID/PASS/Mail/Trade/IP/Level/Hệ phái/Thể lực/JobLv...).
        /// Liên quan: xeload_Tick_item, các HienThiInfo*.
        /// </summary>
        private void KhoaHet()
        {
            xeload.Stop();
            xeload.Enabled = false;
            cbNameNpc.Enabled = true;
            textID.Clear();
            textPASS.Clear();
            text_Mail.Clear();
            text_Trade.Clear();
            text_IP.Clear();
            //txtName.Clear();
            //txtLevel.Clear();
            textBoxAddLevel.Clear();
            txtHePhai.Clear();
            txtTheLuc.Clear();
            txtJobLv.Clear();
            txtMoney.Clear();
            txtVoHuan.Clear();
            txtSEX.Clear();
            txtMoney_kho_rieng.Clear();
            txtMoney_kho_chung.Clear();
            textBoxAddDonate.Clear();
            textBox_addCash.Clear();
            textBox_addCashX.Clear();
            textBox_addCoin.Clear();
            textBox_add_ATK.Clear();
            textBox_add_DEF.Clear();
            textBox_add_HP.Clear();
            textBox_add_MP.Clear();
            textBox_add_VH.Clear();
            //txtCash.Clear();
            cbxChuyenClass.Text = "NONE";
            cbxTheLuc.Text = "NONE";
            cbxSEX.Text = "NONE";
            textOnAndOFF.Clear();
            cbTinhNgo.Enabled = false;
            groupAddLevel.Enabled = false;
            checkBox_Dung_Loading.Checked = false;

            tbIDItem.Enabled = false;
            groupBox_Chuyen_Class.Enabled = false;
            //
            ListPILL.Clear();
            DanhSachPill.Clear();
            grvData.DataSource = null;
            for (int i = 0; i <= 16; i++)
            {
                HideInventor(i);
            }
            for (int ntc = 0; ntc < 6; ntc++)
            {
                HideInventor_NTC(ntc);
            }
            HideInventor_Khoa();
        }

        /// <summary>
        /// 【HideInventor_Khoa】— Ẩn toàn bộ khung invent (khi khóa phiên).
        /// Chức năng: ẩn các PictureBox/ViTri của túi chính, túi phụ, nhiệm vụ, kho riêng/chung/heaven, túi pet, pill.
        /// Liên quan: HideInventor/HideInventor_NTC, KhoaHet.
        /// </summary>
        private void HideInventor_Khoa()
        {
            if (TuiDoChinh != null && TuiDoChinh.Count > 0)
            {
                foreach (PictureBox ViTri in TuiDoChinh)
                {
                    ViTri.Visible = false;
                }
            }
            if (Mo_Trang_bi_SO == 6)
            {
                if (TuiDoNhiemVu != null && TuiDoNhiemVu.Count > 0)
                {
                    foreach (PictureBox ViTri in TuiDoNhiemVu)
                    {
                        ViTri.Visible = false;
                    }
                }
            }
            if (TuiDoPhu != null && TuiDoPhu.Count > 0)
            {
                foreach (PictureBox ViTri in TuiDoPhu)
                {
                    ViTri.Visible = false;
                }
            }
            if (KhoChung != null && KhoChung.Count > 0)
            {
                foreach (PictureBox ViTri in KhoChung)
                {
                    ViTri.Visible = false;
                }
            }
            if (Khoxieng != null && Khoxieng.Count > 0)
            {
                foreach (PictureBox ViTri in Khoxieng)
                {
                    ViTri.Visible = false;
                }
            }
            if (KhoHeaven != null && KhoHeaven.Count > 0)
            {
                foreach (PictureBox ViTri in KhoHeaven)
                {
                    ViTri.Visible = false;
                }
            }
            if (ITEM_Tui_Pet != null && ITEM_Tui_Pet.Count > 0)
            {
                foreach (PictureBox ViTri in ITEM_Tui_Pet)
                {
                    ViTri.Visible = false;
                }
            }
            if (Pill_List != null && Pill_List.Count > 0)
            {
                foreach (PictureBox ViTri in Pill_List)
                {
                    ViTri.Visible = false;
                }
            }
            Mo_khoa_xeload = false;
        }

        /// <summary>
        /// 【HideInventor(index)】— Ẩn/hiện khung invent theo tab đang xem (index).
        /// Chức năng: chuyển đổi hiển thị các nhóm PictureBox theo index khung (túi chính/phụ/kho...).
        /// Liên quan: HideInventor_NTC, các PictureBox list (TuiDoChinh, Khoxieng...).
        /// </summary>
        private void HideInventor(int index)
        {
            switch (index)
            {
                case 0:
                    picAo.Visible = false;
                    break;
                case 1:
                    picTayTrai.Visible = false;
                    break;
                case 2:
                    picTayPhai.Visible = false;
                    break;
                case 3:
                    picVuKhi.Visible = false;
                    break;
                case 4:
                    picGiay.Visible = false;
                    break;
                case 5:
                    picGiap.Visible = false;
                    break;
                case 6:
                    picDayChuyen.Visible = false;
                    break;
                case 7:
                    picBongTaiTrai.Visible = false;
                    break;
                case 8:
                    picBongTaiPhai.Visible = false;
                    break;
                case 9:
                    picNhanTrai.Visible = false;
                    break;
                case 10:
                    picNhanPhai.Visible = false;
                    break;

                case 11:
                    picAoChoang.Visible = false;
                    break;
                case 12:
                    picPhuKien.Visible = false;
                    break;
                case 13:
                    picAoGuild.Visible = false;
                    break;
                case 14:
                    picPet.Visible = false;
                    break;
                case 15:
                    picPET2.Visible = false;
                    break;
                case 16:
                    pic_Ha_Ngoc.Visible = false;
                    break;
            }
        }

        /// <summary>
        /// 【HideInventor_NTC(index)】— Ẩn/hiện khung invent biến thể NTC (nhóm khác của HideInventor).
        /// Chức năng: như HideInventor nhưng cho layout/khung khác (NTC).
        /// Liên quan: HideInventor.
        /// </summary>
        private void HideInventor_NTC(int index)
        {
            switch (index)
            {
                case 0:
                    picture_NTC1.Visible = false;
                    break;
                case 1:
                    picture_NTC2.Visible = false;
                    break;
                case 2:
                    picture_NTC3.Visible = false;
                    break;
                case 3:
                    picture_NTC4.Visible = false;
                    break;
                case 4:
                    picture_NTC5.Visible = false;
                    break;
                case 5:
                    picture_NTC6.Visible = false;
                    break;
            }
        }

        /// <summary>
        /// 【HamTaoKhoxieng】— Dựng lưới PictureBox cho kho riêng (kho lưu riêng).
        /// Chức năng: tạo các PictureBox ô đồ của Khoxieng gắn sự kiện HienThiInfo_kho.
        /// Liên quan: GetKhoxiengItem, HienThiInfo_kho.
        /// </summary>
        private void HamTaoKhoxieng()
        {
            Khoxieng = new List<PictureBox>();
            for (int i = 0; i < 60; i++)
            {
                var name = string.Format("KhoxiengViTri{0}", i);
                ViTriKhoDo = new PictureBox
                {
                    Tag = i,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                int Vitri = i % 6;
                int SoDong = i / 6;
                int X = 918 + 33 * Vitri;
                int Y = 113 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriKhoDo.Location = point;
                this.Controls.Add(ViTriKhoDo);
                Khoxieng.Add(ViTriKhoDo);
                ViTriKhoDo.BringToFront();
                ViTriKhoDo.Click += HienThiInfo_kho;
                ViTriKhoDo.Name = name;
            }
            GetKhoxiengItem();
        }
        /// <summary>
        /// 【GetKhoxiengItem】— Nạp hình ảnh/tooltip item trong kho riêng lên lưới.
        /// Chức năng: duyệt HKplayer.KhoLuuxieng gán ảnh/tooltip từng ô PictureBox của kho riêng.
        /// Liên quan: HamTaoKhoxieng, GetItem* (đọc thuộc tính từng ô).
        /// </summary>
        private void GetKhoxiengItem()
        {
            try
            {
                for (int i = 0; i < 60; i++)
                {
                    int ItemID = BitConverter.ToInt32(HKplayer.KhoLuuxieng[i].物品ID, 0);//库 - > kho rieng
                    var name = string.Format("KhoxiengViTri{0}", i);
                    foreach (PictureBox ViTri in Khoxieng)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetKhoxiengItem Erro");
            }
        }
        /// <summary>
        /// 【HamTaoKhoChung】— Dựng lưới PictureBox cho kho chung (综合仓库).
        /// Chức năng: tạo các PictureBox ô đồ của KhoChung gắn sự kiện HienThiInfo_kho.
        /// Liên quan: GetKhoChungItem.
        /// </summary>
        private void HamTaoKhoChung()
        {
            KhoChung = new List<PictureBox>();
            for (int i = 0; i < 60; i++)
            {
                var name = string.Format("KhoChungViTri{0}", i);
                ViTriKhoDo = new PictureBox
                {
                    Tag = i + 100,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                int Vitri = i % 6;
                int SoDong = i / 6;
                int X = 1202 + 33 * Vitri;
                int Y = 113 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriKhoDo.Location = point;
                this.Controls.Add(ViTriKhoDo);
                KhoChung.Add(ViTriKhoDo);
                ViTriKhoDo.BringToFront();
                ViTriKhoDo.Click += HienThiInfo_kho;
                ViTriKhoDo.Name = name;
            }
            GetKhoChungItem();
        }

        /// <summary>
        /// 【GetKhoChungItem】— Nạp item kho chung lên lưới.
        /// Chức năng: duyệt HKplayer.KhoLuuChung gán ảnh/tooltip từng ô kho chung.
        /// Liên quan: HamTaoKhoChung, GetItem*.
        /// </summary>
        private void GetKhoChungItem()
        {
            try
            {
                for (int i = 0; i < 60; i++)
                {
                    int ItemID = BitConverter.ToInt32(HKplayer.KhoLuuChung[i].物品ID, 0);// KHO CHUNG
                    var name = string.Format("KhoChungViTri{0}", i);
                    foreach (PictureBox ViTri in KhoChung)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetKhoChungItem Erro");
            }
        }

        /// <summary>
        /// 【HamTaoKhoHeaven】— Dựng lưới PictureBox cho kho Heaven (kho thiên/cash).
        /// Chức năng: tạo các PictureBox ô đồ KhoHeaven gắn sự kiện HienThiInfo_kho_Heaven.
        /// Liên quan: GetKhoHeavenItem, GetItemHeaven.
        /// </summary>
        private void HamTaoKhoHeaven()
        {
            KhoHeaven = new List<PictureBox>();
            for (int i = 0; i < 20; i++)
            {
                var name = string.Format("KhoHeavenViTri{0}", i);
                ViTriKhoHeaven = new PictureBox
                {
                    Tag = i,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                int Vitri = i % 4;
                int SoDong = i / 4;
                int X = 1484 + 33 * Vitri;
                int Y = 368 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriKhoHeaven.Location = point;
                this.Controls.Add(ViTriKhoHeaven);
                KhoHeaven.Add(ViTriKhoHeaven);
                ViTriKhoHeaven.BringToFront();
                ViTriKhoHeaven.Click += HienThiInfo_kho_Heaven;
                ViTriKhoHeaven.Name = name;
            }
            GetKhoHeavenItem();
        }

        /// <summary>
        /// 【GetKhoHeavenItem】— Nạp item kho Heaven lên lưới.
        /// Chức năng: duyệt dữ liệu kho Heaven gán ảnh/tooltip từng ô.
        /// Liên quan: HamTaoKhoHeaven, GetItemHeaven.
        /// </summary>
        private void GetKhoHeavenItem()
        {
            try
            {
                for (int i = 0; i < 20; i++)
                {
                    int ItemID = BitConverter.ToInt32(HKplayer.灵宠仓库[i].物品ID, 0);// KHO CHUNG
                    var name = string.Format("KhoHeavenViTri{0}", i);
                    foreach (PictureBox ViTri in KhoHeaven)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetKhoChungItem Erro");
            }
        }

        /// <summary>
        /// 【HamTaoTuiDoPhu】— Dựng lưới PictureBox cho túi đồ phụ (hành trang phụ).
        /// Chức năng: tạo các PictureBox ô đồ TuiDoPhu.
        /// Liên quan: GetTuiDoPhuItem.
        /// </summary>
        private void HamTaoTuiDoPhu()
        {
            TuiDoPhu = new List<PictureBox>();
            for (int i = 36; i < 96; i++)
            {
                var name = string.Format("Vitri{0}", i);
                ViTriTuiDo = new PictureBox
                {
                    Tag = i + 100,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                //ViTriTuiDo = new PictureBox();
                //ViTriTuiDo.Tag = i + 100;
                //ViTriTuiDo.BackColor = Color.Black;
                //ViTriTuiDo.Size = new Size(32, 32);
                //ViTriTuiDo.Visible = false;
                int Vitri = (i - 36) % 6;
                int SoDong = (i - 36) / 6;
                int X = 36 + 33 * Vitri;
                int Y = 306 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriTuiDo.Location = point;
                this.Controls.Add(ViTriTuiDo);
                TuiDoPhu.Add(ViTriTuiDo);
                ViTriTuiDo.BringToFront();
                ViTriTuiDo.Click += HienThiInfo;
                ViTriTuiDo.Name = name;
            }
            GetTuiDoPhuItem();
        }
        /// <summary>
        /// 【GetTuiDoPhuItem】— Nạp item túi phụ lên lưới.
        /// Chức năng: duyệt túi phụ gán ảnh/tooltip từng ô.
        /// Liên quan: HamTaoTuiDoPhu.
        /// </summary>
        private void GetTuiDoPhuItem()
        {
            try
            {
                HKplayer.初始化凝神珠包裹();
                for (int i = 36; i < 96; i++)
                {
                    int ItemID = (int)HKplayer.TuiOTrangBi[i].Get物品ID;
                    var name = string.Format("Vitri{0}", i);
                    foreach (PictureBox ViTri in TuiDoPhu)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetTuiDoPhuItem Erro");
            }
        }

        /// <summary>
        /// 【HamTaoDanhItemTuiPet】— Dựng lưới PictureBox cho túi pet.
        /// Chức năng: tạo các PictureBox ô túi pet (ITEM_Tui_Pet).
        /// Liên quan: GetHamTaoDanhTuiPet, HienThiInfo_Tui_Pet.
        /// </summary>
        private void HamTaoDanhItemTuiPet()
        {
            if (HKplayer.人物灵兽 != null)
            {
                ITEM_Tui_Pet = new List<PictureBox>();
                for (int i = 0; i < 16; i++)
                {
                    var name = string.Format("ViTriTuiPet{0}", i);
                    ViTri_Tui_Pet = new PictureBox
                    {
                        Tag = i,
                        BackColor = Color.Black,
                        Size = new Size(32, 32),
                        Visible = false
                    };
                    int Vitri = i % 4;
                    int SoDong = i / 4;
                    int X = 1465 + 33 * Vitri;
                    int Y = 91 + 35 * SoDong;
                    Point point = new Point(X, Y);
                    ViTri_Tui_Pet.Location = point;
                    this.Controls.Add(ViTri_Tui_Pet);
                    ITEM_Tui_Pet.Add(ViTri_Tui_Pet);
                    ViTri_Tui_Pet.BringToFront();
                    ViTri_Tui_Pet.Click += HienThiInfo_Tui_Pet;
                    ViTri_Tui_Pet.Name = name;
                }
                GetHamTaoDanhTuiPet();
            }
        }

        /// <summary>
        /// 【GetHamTaoDanhTuiPet】— Nạp item túi pet lên lưới.
        /// Chức năng: duyệt túi pet gán ảnh/tooltip từng ô.
        /// Liên quan: HamTaoDanhItemTuiPet, HienThiInfo_Tui_Pet.
        /// </summary>
        private void GetHamTaoDanhTuiPet()
        {
            try
            {
                for (int i = 0; i < 16; i++)
                {
                    int ItemID = (int)HKplayer.人物灵兽.宠物装备栏[i].Get物品ID;
                    var name = string.Format("ViTriTuiPet{0}", i);
                    foreach (PictureBox ViTri in ITEM_Tui_Pet)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetHamTaoDanhTuiPet Erro");
            }
        }

        //

        /// <summary>
        /// 【HamTaoDanhSachPill】— Dựng lưới PictureBox cho danh sách pill (viên thuốc/điểm buff).
        /// Chức năng: tạo các PictureBox Pill_List gắn sự kiện HienThiInfo_Pill.
        /// Liên quan: GetHamTaoDanhSachPill, HienThiInfo_Pill, class BangPILL.
        /// </summary>
        private void HamTaoDanhSachPill()
        {
            Pill_List = new List<PictureBox>();
            for (int i = 0; i < 50; i++)
            {
                var name = string.Format("PILLViTri{0}", i);
                ViTriPILL = new PictureBox
                {
                    Tag = i,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                int Vitri = i % 8;
                int SoDong = i / 8;
                int X = 1160 + 33 * Vitri;
                int Y = 516 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriPILL.Location = point;
                this.Controls.Add(ViTriPILL);
                Pill_List.Add(ViTriPILL);
                ViTriPILL.BringToFront();
                ViTriPILL.Click += HienThiInfo_Pill;
                ViTriPILL.Name = name;
            }
            GetHamTaoDanhSachPill();
        }

        /// <summary>
        /// 【GetHamTaoDanhSachPill】— Nạp item pill lên lưới (lỗi ghi log "GetHamTaoDanhSachPill Erro").
        /// Chức năng: duyệt danh sách pill gán ảnh/tooltip từng ô.
        /// Liên quan: HamTaoDanhSachPill, HienThiInfo_Pill.
        /// </summary>
        private void GetHamTaoDanhSachPill()
        {
            try
            {
                for (int i = 0; i < DanhSachPill.Count; i++)//DanhSachPill
                {
                    int ItemID = DanhSachPill[i];
                    var name = string.Format("PILLViTri{0}", i);
                    foreach (PictureBox ViTri in Pill_List)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetHamTaoDanhSachPill Erro");
            }
        }

        /// <summary>
        /// 【HienThiInfo】— Click ô túi chính/phụ → mở dialog ItemInfo chi tiết item.
        /// Chức năng: đọc index từ Tag PictureBox (≥100 là túi phụ); nếu GetItemID != 0 thì dựng ItemInfo với
        /// đủ thuộc tính (phẩm chất, cường hóa, level, thể lực, option1-4, thuộc tính, tỉnh ngộ, trung cấp, khóa) và ShowDialog.
        /// Liên quan: ItemInfo, GetItem* + GetThuocTinh/GetTinhNgo/GetTrungCap/GetKhoa.
        /// </summary>
        private void HienThiInfo(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);

            if (index < 100)
            {
                if (GetItemID(index, 0) != 0)
                {
                    ItemInfo Info = new ItemInfo(GetItemID(index, 0), GetItemID(index, 0).ToString(), GetItemPhamChat(index, 0), GetItemCuongHoa(index, 0), GetItemLevel(index, 0), GetItemTheLuc(index, 0), GetItemOptionType(index, 1, 0), GetItemOptionLevel(index, 1, 0), GetItemOptionType(index, 2, 0), GetItemOptionLevel(index, 2, 0), GetItemOptionType(index, 3, 0), GetItemOptionLevel(index, 3, 0), GetItemOptionType(index, 4, 0), GetItemOptionLevel(index, 4, 0), GetThuocTinh(index, 0), GetThuocTinhLevel(index, 0), GetTinhNgo(index, 0), GetTrungCap(index, 0), GetKhoa(index, 0), 0, index, HKplayer);
                    Info.ShowDialog();
                }
            }
            else
            {
                index -= 100;
                if (GetItemID(index, 1) != 0)
                {
                    ItemInfo Info = new ItemInfo(GetItemID(index, 1), GetItemID(index, 1).ToString(), GetItemPhamChat(index, 1), GetItemCuongHoa(index, 1), GetItemLevel(index, 1), GetItemTheLuc(index, 1), GetItemOptionType(index, 1, 1), GetItemOptionLevel(index, 1, 1), GetItemOptionType(index, 2, 1), GetItemOptionLevel(index, 2, 1), GetItemOptionType(index, 3, 1), GetItemOptionLevel(index, 3, 1), GetItemOptionType(index, 4, 1), GetItemOptionLevel(index, 4, 1), GetThuocTinh(index, 1), GetThuocTinhLevel(index, 1), GetTinhNgo(index, 1), GetTrungCap(index, 1), GetKhoa(index, 1), 1, index, HKplayer);
                    Info.ShowDialog();
                }
            }
        }

        /// <summary>
        /// 【HienThiInfo_NhiemVu】— Click ô túi nhiệm vụ (type 6) → mở ItemInfo.
        /// Chức năng: khi Mo_Trang_bi_SO == 6, đọc item túi thân/nhiệm vụ theo index và mở ItemInfo.
        /// Liên quan: ItemInfo, HienThiInfo.
        /// </summary>
        private void HienThiInfo_NhiemVu(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);
            if (Mo_Trang_bi_SO == 6)
            {
                if (GetItemID(index, 6) != 0)// tui do than
                {
                    ItemInfo Info = new ItemInfo(GetItemID(index, 0), GetItemID(index, 0).ToString(), GetItemPhamChat(index, 0), GetItemCuongHoa(index, 0), GetItemLevel(index, 0), GetItemTheLuc(index, 0), GetItemOptionType(index, 1, 0), GetItemOptionLevel(index, 1, 0), GetItemOptionType(index, 2, 0), GetItemOptionLevel(index, 2, 0), GetItemOptionType(index, 3, 0), GetItemOptionLevel(index, 3, 0), GetItemOptionType(index, 4, 0), GetItemOptionLevel(index, 4, 0), GetThuocTinh(index, 0), GetThuocTinhLevel(index, 0), GetTinhNgo(index, 0), GetTrungCap(index, 0), GetKhoa(index, 0), 0, index, HKplayer);
                    Info.ShowDialog();
                }
            }
        }


        /// <summary>
        /// 【HienThiInfo_kho】— Click ô kho riêng/chung (type 4/5) → mở ItemInfo.
        /// Chức năng: theo index/loại kho, đọc GetItemID(type 4 hoặc 5) và mở ItemInfo chi tiết.
        /// Liên quan: ItemInfo, GetItemID, HamTaoKhoxieng/KhoChung.
        /// </summary>
        private void HienThiInfo_kho(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);
            if (index < 100)
            {
                if (GetItemID(index, 4) != 0)
                {
                    ItemInfo Info = new ItemInfo(GetItemID(index, 0), GetItemID(index, 0).ToString(), GetItemPhamChat(index, 0), GetItemCuongHoa(index, 0), GetItemLevel(index, 0), GetItemTheLuc(index, 0), GetItemOptionType(index, 1, 0), GetItemOptionLevel(index, 1, 0), GetItemOptionType(index, 2, 0), GetItemOptionLevel(index, 2, 0), GetItemOptionType(index, 3, 0), GetItemOptionLevel(index, 3, 0), GetItemOptionType(index, 4, 0), GetItemOptionLevel(index, 4, 0), GetThuocTinh(index, 0), GetThuocTinhLevel(index, 0), GetTinhNgo(index, 0), GetTrungCap(index, 0), GetKhoa(index, 0), 0, index, HKplayer);
                    Info.ShowDialog();
                }
            }
            else
            {
                index -= 100;
                if (GetItemID(index, 5) != 0)
                {
                    ItemInfo Info = new ItemInfo(GetItemID(index, 0), GetItemID(index, 0).ToString(), GetItemPhamChat(index, 0), GetItemCuongHoa(index, 0), GetItemLevel(index, 0), GetItemTheLuc(index, 0), GetItemOptionType(index, 1, 0), GetItemOptionLevel(index, 1, 0), GetItemOptionType(index, 2, 0), GetItemOptionLevel(index, 2, 0), GetItemOptionType(index, 3, 0), GetItemOptionLevel(index, 3, 0), GetItemOptionType(index, 4, 0), GetItemOptionLevel(index, 4, 0), GetThuocTinh(index, 0), GetThuocTinhLevel(index, 0), GetTinhNgo(index, 0), GetTrungCap(index, 0), GetKhoa(index, 0), 0, index, HKplayer);
                    Info.ShowDialog();
                }
            }
        }

        /// <summary>
        /// 【HienThiInfo_Pill】— Click ô pill → mở ItemInfo của pill.
        /// Chức năng: đọc pill theo index và mở ItemInfo.
        /// Liên quan: ItemInfo, HamTaoDanhSachPill.
        /// </summary>
        private void HienThiInfo_Pill(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);
            if (GetItemID(index, 7) != 0)
            {
                ItemInfo Info = new ItemInfo(GetItemID(index, 0), GetItemID(index, 0).ToString(), GetItemPhamChat(index, 0), GetItemCuongHoa(index, 0), GetItemLevel(index, 0), GetItemTheLuc(index, 0), GetItemOptionType(index, 1, 0), GetItemOptionLevel(index, 1, 0), GetItemOptionType(index, 2, 0), GetItemOptionLevel(index, 2, 0), GetItemOptionType(index, 3, 0), GetItemOptionLevel(index, 3, 0), GetItemOptionType(index, 4, 0), GetItemOptionLevel(index, 4, 0), GetThuocTinh(index, 0), GetThuocTinhLevel(index, 0), GetTinhNgo(index, 0), GetTrungCap(index, 0), GetKhoa(index, 0), 0, index, HKplayer);
                Info.ShowDialog();
            }

        }

        /// <summary>
        /// 【HienThiInfo_Tui_Pet】— Click ô túi pet (type 8) → mở ItemInfo.
        /// Chức năng: GetItemID(index, 8) != 0 thì mở ItemInfo chi tiết.
        /// Liên quan: ItemInfo, HamTaoDanhItemTuiPet.
        /// </summary>
        private void HienThiInfo_Tui_Pet(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);
            if (GetItemID(index, 8) != 0)
            {
                ItemInfo Info = new ItemInfo(GetItemID(index, 0), GetItemID(index, 0).ToString(), GetItemPhamChat(index, 0), GetItemCuongHoa(index, 0), GetItemLevel(index, 0), GetItemTheLuc(index, 0), GetItemOptionType(index, 1, 0), GetItemOptionLevel(index, 1, 0), GetItemOptionType(index, 2, 0), GetItemOptionLevel(index, 2, 0), GetItemOptionType(index, 3, 0), GetItemOptionLevel(index, 3, 0), GetItemOptionType(index, 4, 0), GetItemOptionLevel(index, 4, 0), GetThuocTinh(index, 0), GetThuocTinhLevel(index, 0), GetTinhNgo(index, 0), GetTrungCap(index, 0), GetKhoa(index, 0), 0, index, HKplayer);
                Info.ShowDialog();
            }
        }

        /// <summary>
        /// 【HienThiInfo_kho_Heaven】— Click ô kho Heaven (type 9) → mở ItemInfo.
        /// Chức năng: GetItemID(index, 9) != 0 thì mở ItemInfo chi tiết.
        /// Liên quan: ItemInfo, HamTaoKhoHeaven, GetItemHeaven.
        /// </summary>
        private void HienThiInfo_kho_Heaven(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);
            if (GetItemID(index, 9) != 0)
            {
                ItemInfo Info = new ItemInfo(GetItemID(index, 0), GetItemID(index, 0).ToString(), GetItemPhamChat(index, 0), GetItemCuongHoa(index, 0), GetItemLevel(index, 0), GetItemTheLuc(index, 0), GetItemOptionType(index, 1, 0), GetItemOptionLevel(index, 1, 0), GetItemOptionType(index, 2, 0), GetItemOptionLevel(index, 2, 0), GetItemOptionType(index, 3, 0), GetItemOptionLevel(index, 3, 0), GetItemOptionType(index, 4, 0), GetItemOptionLevel(index, 4, 0), GetThuocTinh(index, 0), GetThuocTinhLevel(index, 0), GetTinhNgo(index, 0), GetTrungCap(index, 0), GetKhoa(index, 0), 0, index, HKplayer);
                Info.ShowDialog();
            }
        }

        /// <summary>
        /// 【GetItemHeaven】— Đọc giá trị "Heaven" (属性1.属性数量 của item Heaven 1000001170-75) theo index/type.
        /// Chức năng: type 0 trang bị mặc, 1-2 hỗ trợ, 4 kho riêng, 5 kho chung... chỉ tính khi ID thuộc dải Heaven; ngược lại 0.
        /// Liên quan: PlayersBes.TrangBiDaMacTrongO/TrangBiOHoTro/KhoLuuxieng/KhoLuuChung, GetKhoHeavenItem.
        /// </summary>
        private long GetItemHeaven(int index, int type)
        {
            if (type == 0)
            {
                if (HKplayer.TrangBiDaMacTrongO[index].Get物品ID >= 1000001170 && HKplayer.TrangBiDaMacTrongO[index].Get物品ID <= 1000001175)
                {
                    return HKplayer.TrangBiDaMacTrongO[index].属性1.属性数量;
                }
                else
                {
                    return 0;
                }
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].属性1.属性数量;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].属性1.属性数量;
            }
            else if (type == 4)
            {
                if (HKplayer.KhoLuuxieng[index].Get物品ID >= 1000001170 && HKplayer.KhoLuuxieng[index].Get物品ID <= 1000001175)
                {
                    return HKplayer.KhoLuuxieng[index].属性1.属性数量;
                }
                else
                {
                    return 0;
                }
            }
            else if (type == 5)
            {
                if (HKplayer.KhoLuuChung[index].Get物品ID >= 1000001170 && HKplayer.KhoLuuChung[index].Get物品ID <= 1000001175)
                {
                    return HKplayer.KhoLuuChung[index].属性1.属性数量;
                }
                else
                {
                    return 0;
                }
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return 0;
            }
            else if (type == 9)
            {
                if (HKplayer.灵宠仓库[index].Get物品ID >= 1000001170 && HKplayer.灵宠仓库[index].Get物品ID <= 1000001175)
                {
                    return HKplayer.灵宠仓库[index].属性1.属性数量;
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                if (HKplayer.TuiOTrangBi[index].Get物品ID >= 1000001170 && HKplayer.TuiOTrangBi[index].Get物品ID <= 1000001175)
                {
                    return HKplayer.TuiOTrangBi[index].属性1.属性数量;
                }
                else
                {
                    return 0;
                }
            }
        }

        /// <summary>
        /// 【GetItemSeri】— Đọc globalID (serial) của item theo index/type.
        /// Chức năng: cùng bảng type như GetItemName: 0 mặc, 1-2 hỗ trợ, 4 kho riêng, 5 kho chung, 8 pet, 9 kho灵宠, mặc định túi chính.
        /// Liên quan: LoaiVatPham.Get物品全局ID, nhóm GetItem*.
        /// </summary>
        private long GetItemSeri(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].Get物品全局ID;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].Get物品全局ID;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].Get物品全局ID;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuxieng[index].Get物品全局ID;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].Get物品全局ID;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return 0;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].Get物品全局ID;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].Get物品全局ID;
            }
        }

        /// <summary>
        /// 【GetItemAmount】— Đọc số lượng (stack) của item theo index/type.
        /// Chức năng: bảng type như các GetItem*; trả về Get物品数量 của ô tương ứng.
        /// Liên quan: LoaiVatPham.Get物品数量, nhóm GetItem*.
        /// </summary>
        private int GetItemAmount(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].Get物品数量;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].Get物品数量;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].Get物品数量;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuxieng[index].Get物品数量;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].Get物品数量;
            }
            else if (type == 6)
            {
                return HKplayer.VatPhamNhiemVu[index].物品数量;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return 0;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].Get物品数量;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].Get物品数量;
            }
        }

        /// <summary>
        /// 【GetItemGender】— Đọc giới tính giới hạn của item theo index/type.
        /// Chức năng: bảng type như các GetItem*; trả về GetGender() của ô tương ứng.
        /// Liên quan: LoaiVatPham.GetGender, nhóm GetItem*.
        /// </summary>
        private int GetItemGender(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].GetGender();
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].GetGender();
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].GetGender();
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuxieng[index].GetGender();
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].GetGender();
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return HKplayer.人物灵兽.宠物装备栏[index].GetGender();
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].GetGender();
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].GetGender();
            }
        }

        /// <summary>
        /// 【GetItemName】— Đọc tên item theo index/type (bảng type: 0 mặc, 1-2 hỗ trợ, 4 kho riêng, 5 kho chung,
        /// 6 nhiệm vụ → "VatPham_NhiemVu", 7 pill → "VatPham_Pill", 8 túi pet → "Item_Tui_Pet", 9 kho灵宠, mặc định túi chính).
        /// Chức năng: trả về GetItemName() của ô tương ứng (hoặc chuỗi cố định với loại không đọc được tên).
        /// Liên quan: LoaiVatPham.GetItemName, nhóm GetItem*.
        /// </summary>
        private string GetItemName(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].GetItemName();
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].GetItemName();
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].GetItemName();
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuxieng[index].GetItemName();
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].GetItemName();
            }
            else if (type == 6)
            {
                return "VatPham_NhiemVu";
            }
            else if (type == 7)
            {
                return "VatPham_Pill";
            }
            else if (type == 8)
            {
                return "Item_Tui_Pet";
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].GetItemName();
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].GetItemName();
            }
        }

        /// <summary>
        /// 【GetItemPhamChat】— Đọc phẩm chất (FLD_FJ_进化) của item theo index/type.
        /// Chức năng: bảng type như các GetItem*; type 6/7 trả 0.
        /// Liên quan: LoaiVatPham.FLD_FJ_进化, nhóm GetItem*.
        /// </summary>
        private int GetItemPhamChat(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].FLD_FJ_进化;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_进化;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_进化;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuxieng[index].FLD_FJ_进化;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].FLD_FJ_进化;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return 0;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].FLD_FJ_进化;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].FLD_FJ_进化;
            }
        }

        /// <summary>
        /// 【GetItemCuongHoa】— Đọc điểm cường hóa của item theo index/type.
        /// Chức năng: bảng type như các GetItem*; trả về trường cường hóa của ô tương ứng.
        /// Liên quan: LoaiVatPham (trường cường hóa), nhóm GetItem*.
        /// </summary>
        private int GetItemCuongHoa(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].FLD_强化数量;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_强化数量;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_强化数量;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuxieng[index].FLD_强化数量;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].FLD_强化数量;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return 0;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].FLD_强化数量;
            }
            else
            {
                if (HKplayer.TuiOTrangBi[index].FLD_xESIDE2 == 16)
                {
                    return HKplayer.TuiOTrangBi[index].FLD_MAGIC0;

                }
                else
                {
                    return HKplayer.TuiOTrangBi[index].FLD_强化数量;
                }
            }
        }

        /// <summary>
        /// 【GetItemLevel】— Đọc level yêu cầu của item theo index/type.
        /// Chức năng: bảng type như các GetItem*.
        /// Liên quan: LoaiVatPham, nhóm GetItem*.
        /// </summary>
        private int GetItemLevel(int index, int type)
        {
            ItmeClass ITEM;
            if (type == 0)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 0));
            }
            else if (type == 1)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 1));
            }
            else if (type == 2)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 2));
            }
            else if (type == 4)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 4));
            }
            else if (type == 5)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 5));
            }
            else if (type == 6)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 6));
            }
            else if (type == 7)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 7));
            }
            else if (type == 8)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 8));
            }
            else if (type == 9)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 9));
            }
            else
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 3));
            }
            return ITEM.FLD_LEVEL;
        }

        /// <summary>
        /// 【GetItemID】— Đọc PID của item theo index/type.
        /// Chức năng: bảng type như các GetItem*; là getter dùng nhiều nhất (ktra ô rỗng khi GetItemID == 0).
        /// Liên quan: LoaiVatPham.Get物品ID, nhóm GetItem*, HienThiInfo*.
        /// </summary>
        private int GetItemID(int index, int type)
        {
            if (type == 0)
            {
                return Convert.ToInt32(HKplayer.TrangBiDaMacTrongO[index].Get物品ID);
            }
            else if (type == 1)
            {
                return Convert.ToInt32(HKplayer.TrangBiOHoTro[index].Get物品ID);
            }
            else if (type == 2)
            {
                return Convert.ToInt32(HKplayer.TrangBiOHoTro[index].Get物品ID);
            }
            else if (type == 4)
            {
                return Convert.ToInt32(HKplayer.KhoLuuxieng[index].Get物品ID);
            }
            else if (type == 5)
            {
                return Convert.ToInt32(HKplayer.KhoLuuChung[index].Get物品ID);
            }
            else if (type == 6)
            {
                return Convert.ToInt32(HKplayer.VatPhamNhiemVu[index].物品ID);
            }
            else if (type == 7)
            {
                return DanhSachPill[index];
            }
            else if (type == 8)
            {
                return 0;
            }
            else if (type == 9)
            {
                return Convert.ToInt32(HKplayer.灵宠仓库[index].Get物品ID);
            }
            else
            {
                return Convert.ToInt32(HKplayer.TuiOTrangBi[index].Get物品ID);
            }
        }

        //private int GetItemID_kho(int index, int type)
        //{
        //    if (type == 4)
        //    {
        //        return Convert.ToInt32(HKplayer.KhoLuuxieng[index].Get物品ID);
        //    }
        //    else
        //    {
        //        return Convert.ToInt32(HKplayer.KhoLuuChung[index].Get物品ID);
        //    }
        //}

        private int GetItemID_NhiemVu(int index, int type)
        {
            if (type == 6)
            {
                return Convert.ToInt32(HKplayer.VatPhamNhiemVu[index].物品ID);
            }
            else
            {
                return Convert.ToInt32(HKplayer.TuiOTrangBi[index].Get物品ID);
            }
        }

        /// <summary>
        /// 【GetItemTheLuc】— Đọc thể lực/chính tà (CreateTheLuc) của item theo index/type.
        /// Chức năng: bảng type như các GetItem*.
        /// Liên quan: LoaiVatPham, CreateTheLuc, nhóm GetItem*.
        /// </summary>
        private int GetItemTheLuc(int index, int type)
        {
            ItmeClass ITEM;
            if (type == 0)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 0));
            }
            else if (type == 1)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 1));
            }
            else if (type == 2)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 2));
            }
            else if (type == 4)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 4));
            }
            else if (type == 5)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 5));
            }
            else if (type == 6)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 6));
            }
            else if (type == 7)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 7));
            }
            else if (type == 8)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 8));
            }
            else if (type == 9)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 9));
            }
            else
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 3));
            }
            return ITEM.FLD_ZX;
        }
        private int GetItemOptionType(int index, int SoDong, int type)
        {
            int OptionType = 0;
            if (type == 0)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.TrangBiDaMacTrongO[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.TrangBiDaMacTrongO[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.TrangBiDaMacTrongO[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.TrangBiDaMacTrongO[index].属性4.属性类型;
                        break;
                }
            }
            else if (type == 1)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性4.属性类型;
                        break;
                }
            }
            else if (type == 2)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性4.属性类型;
                        break;
                }
            }
            else if (type == 4)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.KhoLuuxieng[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.KhoLuuxieng[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.KhoLuuxieng[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.KhoLuuxieng[index].属性4.属性类型;
                        break;
                }
            }
            else if (type == 5)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.KhoLuuChung[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.KhoLuuChung[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.KhoLuuChung[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.KhoLuuChung[index].属性4.属性类型;
                        break;
                }
            }
            else if (type == 6)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = 0;
                        break;
                    case 2:
                        OptionType = 0;
                        break;
                    case 3:
                        OptionType = 0;
                        break;
                    case 4:
                        OptionType = 0;
                        break;
                }
            }
            else if (type == 7)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = 0;
                        break;
                    case 2:
                        OptionType = 0;
                        break;
                    case 3:
                        OptionType = 0;
                        break;
                    case 4:
                        OptionType = 0;
                        break;
                }
            }
            else if (type == 8)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.人物灵兽.宠物装备栏[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.人物灵兽.宠物装备栏[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.人物灵兽.宠物装备栏[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.人物灵兽.宠物装备栏[index].属性4.属性类型;
                        break;
                }
            }
            else if (type == 9)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.灵宠仓库[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.灵宠仓库[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.灵宠仓库[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.灵宠仓库[index].属性4.属性类型;
                        break;
                }
            }
            else
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.TuiOTrangBi[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.TuiOTrangBi[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.TuiOTrangBi[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.TuiOTrangBi[index].属性4.属性类型;
                        break;
                }
            }
            return OptionType;
        }

        private int GetItemOptionLevel(int index, int SoDong, int type)
        {
            int OptionLevel = 0;
            if (type == 0)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.TrangBiDaMacTrongO[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.TrangBiDaMacTrongO[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.TrangBiDaMacTrongO[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.TrangBiDaMacTrongO[index].属性4.属性数量;
                        break;
                }
            }
            else if (type == 1)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性4.属性数量;
                        break;
                }
            }
            else if (type == 2)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性4.属性数量;
                        break;
                }
            }
            else if (type == 4)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.KhoLuuxieng[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.KhoLuuxieng[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.KhoLuuxieng[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.KhoLuuxieng[index].属性4.属性数量;
                        break;
                }
            }
            else if (type == 5)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.KhoLuuChung[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.KhoLuuChung[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.KhoLuuChung[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.KhoLuuChung[index].属性4.属性数量;
                        break;
                }
            }
            else if (type == 6)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = 0;
                        break;
                    case 2:
                        OptionLevel = 0;
                        break;
                    case 3:
                        OptionLevel = 0;
                        break;
                    case 4:
                        OptionLevel = 0;
                        break;
                }
            }
            else if (type == 7)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = 0;
                        break;
                    case 2:
                        OptionLevel = 0;
                        break;
                    case 3:
                        OptionLevel = 0;
                        break;
                    case 4:
                        OptionLevel = 0;
                        break;
                }
            }
            else if (type == 8)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.人物灵兽.宠物装备栏[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.人物灵兽.宠物装备栏[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.人物灵兽.宠物装备栏[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.人物灵兽.宠物装备栏[index].属性4.属性数量;
                        break;
                }
            }
            else if (type == 9)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.灵宠仓库[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.灵宠仓库[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.灵宠仓库[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.灵宠仓库[index].属性4.属性数量;
                        break;
                }
            }
            else
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.TuiOTrangBi[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.TuiOTrangBi[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.TuiOTrangBi[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.TuiOTrangBi[index].属性4.属性数量;
                        break;
                }
            }
            return OptionLevel;
        }

        private int GetThuocTinh(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].物品属性阶段类型;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].物品属性阶段类型;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].物品属性阶段类型;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuxieng[index].物品属性阶段类型;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].物品属性阶段类型;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return HKplayer.人物灵兽.宠物装备栏[index].物品属性阶段类型;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].物品属性阶段类型;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].物品属性阶段类型;
            }
        }
        private int GetThuocTinhLevel(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].物品属性阶段数;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].物品属性阶段数;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].物品属性阶段数;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuxieng[index].物品属性阶段数;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].物品属性阶段数;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return HKplayer.人物灵兽.宠物装备栏[index].物品属性阶段数;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].物品属性阶段数;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].物品属性阶段数;
            }
        }
        private int GetTinhNgo(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].FLD_FJ_觉醒;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_觉醒;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_觉醒;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuxieng[index].FLD_FJ_觉醒;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].FLD_FJ_觉醒;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return HKplayer.人物灵兽.宠物装备栏[index].FLD_FJ_觉醒;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].FLD_FJ_觉醒;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].FLD_FJ_觉醒;
            }
        }

        private int GetTrungCap(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].FLD_FJ_中级附魂;

            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_中级附魂;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_中级附魂;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuxieng[index].FLD_FJ_中级附魂;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].FLD_FJ_中级附魂;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return HKplayer.人物灵兽.宠物装备栏[index].FLD_FJ_中级附魂;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].FLD_FJ_中级附魂;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].FLD_FJ_中级附魂;
            }
        }

        private int GetTuLinh(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].FLD_FJ_四神之力;

            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_四神之力;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_四神之力;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuxieng[index].FLD_FJ_四神之力;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].FLD_FJ_四神之力;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return HKplayer.人物灵兽.宠物装备栏[index].FLD_FJ_四神之力;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].FLD_FJ_四神之力;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].FLD_FJ_四神之力;
            }
        }

        private int GetKhoa(int index, int type)
        {
            bool isKhoa;
            if (type == 0)
            {
                isKhoa = HKplayer.TrangBiDaMacTrongO[index].物品绑定;
            }
            else if (type == 1)
            {
                isKhoa = HKplayer.TrangBiOHoTro[index].物品绑定;
            }
            else if (type == 2)
            {
                isKhoa = HKplayer.TrangBiOHoTro[index].物品绑定;
            }
            else if (type == 3)
            {
                isKhoa = HKplayer.TuiOTrangBi[index].物品绑定;
            }
            else if (type == 4)
            {
                isKhoa = HKplayer.KhoLuuxieng[index].物品绑定;
            }
            else if (type == 5)
            {
                isKhoa = HKplayer.KhoLuuChung[index].物品绑定;
            }
            else if (type == 6)
            {
                isKhoa = HKplayer.灵宠仓库[index].物品绑定;
            }
            else if (type == 9)
            {
                isKhoa = HKplayer.灵宠仓库[index].物品绑定;
            }
            else
            {
                isKhoa = false;
            }
            int Khoa = 0;
            if (isKhoa)
                Khoa = 1;
            return Khoa;
        }

        private void HamTaoTuiDoChinh()
        {
            TuiDoChinh = new List<PictureBox>();
            for (int i = 0; i < 36; i++)
            {
                var name = string.Format("Vitri{0}", i);
                ViTriTuiDo = new PictureBox
                {
                    Tag = i + 100,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                int Vitri = i % 6;
                int SoDong = i / 6;
                int X = 291 + 33 * Vitri;
                int Y = 343 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriTuiDo.Location = point;
                this.Controls.Add(ViTriTuiDo);
                TuiDoChinh.Add(ViTriTuiDo);
                ViTriTuiDo.BringToFront();
                ViTriTuiDo.Click += HienThiInfo;
                ViTriTuiDo.Name = name;
            }
            GetTuiDoChinhItem();
        }
        private void GetTuiDoChinhItem()
        {
            try
            {
                for (int i = 0; i < 36; i++)
                {
                    int ItemID = (int)HKplayer.TuiOTrangBi[i].Get物品ID;
                    var name = string.Format("Vitri{0}", i);
                    foreach (PictureBox ViTri in TuiDoChinh)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetTuiDoChinhItem Erro");
            }
        }

        private void HamTaoTuiDoNhiemVu()
        {
            TuiDoNhiemVu = new List<PictureBox>();
            for (int i = 0; i < 36; i++)
            {
                var name = string.Format("Vitri{0}", i);
                ViTriTuiNhiemVu = new PictureBox
                {
                    Tag = i,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                int Vitri = i % 6;
                int SoDong = i / 6;
                int X = 290 + 33 * Vitri;
                int Y = 343 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriTuiNhiemVu.Location = point;
                this.Controls.Add(ViTriTuiNhiemVu);
                TuiDoNhiemVu.Add(ViTriTuiNhiemVu);
                ViTriTuiNhiemVu.BringToFront();
                ViTriTuiNhiemVu.Click += HienThiInfo_NhiemVu;
                ViTriTuiNhiemVu.Name = name;
            }
            GetTuiDoItemNhiemVu();
        }

        private void GetTuiDoItemNhiemVu()
        {
            try
            {
                for (int i = 0; i < 36; i++)
                {
                    int ItemID = (int)HKplayer.VatPhamNhiemVu[i].物品ID;
                    var name = string.Format("Vitri{0}", i);
                    foreach (PictureBox ViTri in TuiDoNhiemVu)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetTuiDoItemNhiemVu Erro");
            }
        }

        private void HamTaoClick()
        {
            this.picAo.Click += HienThiInfo;
            this.picTayTrai.Click += HienThiInfo;
            this.picTayPhai.Click += HienThiInfo;
            this.picVuKhi.Click += HienThiInfo;
            this.picGiay.Click += HienThiInfo;
            this.picGiap.Click += HienThiInfo;
            this.picDayChuyen.Click += HienThiInfo;
            this.picBongTaiTrai.Click += HienThiInfo;
            this.picBongTaiPhai.Click += HienThiInfo;
            this.picNhanTrai.Click += HienThiInfo;
            this.picNhanPhai.Click += HienThiInfo;
            this.picAoChoang.Click += HienThiInfo;
            this.picPhuKien.Click += HienThiInfo;
            this.picAoGuild.Click += HienThiInfo;
            this.picPet.Click += HienThiInfo;
            this.picPET2.Click += HienThiInfo;
            this.pic_Ha_Ngoc.Click += HienThiInfo;
        }
        void LoadUserInfo()
        {
            textID.Text = HKplayer.Userid;
            textPASS.Text = HKplayer.Password;
            //text_Mail.Text = HKplayer.User_Mail;
            text_IP.Text = HKplayer.lastloginip;
            //txtName.Text = HKplayer.UserName;
            //txtLevel.Text = HKplayer.Player_Level.ToString();
            textBoxAddLevel.Text = HKplayer.Player_Level.ToString();
            //textBoxAddDonate.Text = HKplayer.Player_Diem_Donate.ToString();
            textBox_addCash.Text = HKplayer.FLD_xXPIONT.ToString();
            textBox_addCashX.Text = HKplayer.FLD_xXPIONTX.ToString();
            textBox_addCoin.Text = HKplayer.FLD_Coin.ToString();
            //textBox_add_ATK.Text = HKplayer.Cong_kick_trung_sinh.ToString();
            //textBox_add_DEF.Text = HKplayer.Phong_thu_trung_sinh.ToString();
            //textBox_add_HP.Text = HKplayer.HP_trung_sinh.ToString();
            //textBox_add_MP.Text = HKplayer.MP_trung_sinh.ToString();
            textBox_add_VH.Text = HKplayer.Player_WuXun.ToString("n0");
            //txtJobLv.Text = HKplayer.Player_Job_level.ToString();
            txtJobLv.Text = "TC: " + HKplayer.Player_Job_leve.ToString() + "";
            txtMoney.Text = HKplayer.Player_Money.ToString("n0");//D3//N3
            txtVoHuan.Text = HKplayer.Player_WuXun.ToString("n0");//D3//N3
            //txtCash.Text = HKplayer.FLD_xXPIONT.ToString();
            //txtMoney_kho_rieng.Text = HKplayer.KhoLuuxiengMoney.ToString("n0");// kho rieng N3
            //txtMoney_kho_chung.Text = HKplayer.ComprehensiveWarehouseMoney.ToString("n0"); // kho chung
            LoadInventor();
            LoadInventor_NTC();
        }

        void LoadCharInfo()
        {
            string Job;
            switch (HKplayer.Player_Job)
            {
                case 1:
                    Job = "Đao";
                    break;
                case 2:
                    Job = "Kiếm";
                    break;
                case 3:
                    Job = "Thương";
                    break;
                case 4:
                    Job = "Cung";
                    break;
                case 5:
                    Job = "Đ.Phu";
                    break;
                case 6:
                    Job = "Ninja";
                    break;
                case 7:
                    Job = "C.Sư";
                    break;
                case 8:
                    Job = "HBQ";
                    break;
                case 9:
                    Job = "ĐHL";
                    break;
                case 10:
                    Job = "QS";
                    break;
                case 11:
                    Job = "MLC";
                    break;
                case 12:
                    Job = "T.Hào";
                    break;
                case 13:
                    Job = "T.Nữ";
                    break;
                default:
                    Job = "Không";
                    break;
            }

            string Zx;
            switch (HKplayer.Player_Zx)
            {
                case 1:
                    Zx = "Chính";
                    break;

                case 2:
                    Zx = "Tà";
                    break;

                default:
                    Zx = "Không";
                    break;
            }
            txtTheLuc.Text = Zx;//

            string SEX;
            switch (HKplayer.Player_Sex)
            {
                case 1:
                    SEX = "Nam";
                    break;

                case 2:
                    SEX = "Nữ";
                    break;

                default:
                    SEX = "Không";
                    break;
            }
            txtSEX.Text = SEX;
            string Trade_GD = "Không";
            if (HKplayer.GiaoDich != null && HKplayer.GiaoDich.DangGiaoDich)
            {
                Trade_GD = HKplayer.GiaoDich.交易人.UserName;
            }

            if (HKplayer.Client.IsCloudTraining)
            {
                textOnAndOFF.Text = "OFF";
            }
            else
            {
                textOnAndOFF.Text = "ON";
            }


            text_Trade.Text = Trade_GD;
            txtHePhai.Text = Job;


            //
            cbxChuyenClass.Text = Job;//
            cbxTheLuc.Text = Zx;//
            cbxSEX.Text = SEX;
        }
        private void LoadInventor_NTC()
        {
            for (int i = 0; i < 6; i++)
            {
                LoadItem_ngungthanchau(i);
            }
        }
        private void LoadItem_ngungthanchau(int index)
        {
            if (GetItemID_NTC(index, 0) > 0)
            {
                switch (index)
                {
                    case 0:
                        picture_NTC1.Visible = true;
                        picture_NTC1.Image = GetItemImage_NTC(index);
                        break;
                    case 1:
                        picture_NTC2.Visible = true;
                        picture_NTC2.Image = GetItemImage_NTC(index);
                        break;
                    case 2:
                        picture_NTC3.Visible = true;
                        picture_NTC3.Image = GetItemImage_NTC(index);
                        break;
                    case 3:
                        picture_NTC4.Visible = true;
                        picture_NTC4.Image = GetItemImage_NTC(index);
                        break;
                    case 4:
                        picture_NTC5.Visible = true;
                        picture_NTC5.Image = GetItemImage_NTC(index);
                        break;
                    case 5:
                        picture_NTC6.Visible = true;
                        picture_NTC6.Image = GetItemImage_NTC(index);
                        break;
                }
            }
            else
            {
                switch (index)
                {
                    case 0:
                        picture_NTC1.Visible = false;
                        break;
                    case 1:
                        picture_NTC2.Visible = false;
                        break;
                    case 2:
                        picture_NTC3.Visible = false;
                        break;
                    case 3:
                        picture_NTC4.Visible = false;
                        break;
                    case 4:
                        picture_NTC5.Visible = false;
                        break;
                    case 5:
                        picture_NTC6.Visible = false;
                        break;
                }
            }
        }
        private Image GetItemImage_NTC(int index)
        {
            int ItemID = GetItemID_NTC(index, 0);
            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)))
            {
                return Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
            }
            return null;
        }
        private int GetItemID_NTC(int index, int type)
        {
            if (type == 0)
            {
                return Convert.ToInt32(HKplayer.TrangBiONgoc[index].Get物品ID);
            }
            else
            {
                return BitConverter.ToInt32(HKplayer.TuiOTrangBi[index].物品ID, 0);
            }
        }

        private void LoadInventor()
        {
            if (Mo_Trang_bi_SO == 0)
            {
                for (int i = 0; i <= 16; i++)
                {
                    LoadItem(i, Mo_Trang_bi_SO);
                }
            }
            else if (Mo_Trang_bi_SO == 1)
            {
                for (int i = 0; i < 14; i++)
                {
                    LoadItem(i, Mo_Trang_bi_SO);
                }
                picPet.Visible = false;
                picPET2.Visible = false;
                pic_Ha_Ngoc.Visible = false;
            }
            else if (Mo_Trang_bi_SO == 2)
            {
                for (int i = 0; i < 6; i++)
                {
                    LoadItem(i, Mo_Trang_bi_SO);
                }
                picDayChuyen.Visible = false;
                picBongTaiTrai.Visible = false;
                picBongTaiPhai.Visible = false;
                picNhanTrai.Visible = false;
                picNhanPhai.Visible = false;
                picAoChoang.Visible = false;
                picPhuKien.Visible = false;
                picAoGuild.Visible = false;
                picPet.Visible = false;
                picPET2.Visible = false;
                pic_Ha_Ngoc.Visible = false;
            }
        }

        private void LoadItem(int index, int type)
        {
            if (GetItemID(index, type) > 0)
            {
                switch (index)
                {
                    case 0:
                        picAo.Visible = true;
                        picAo.Image = GetItemImage(index, type);
                        break;
                    case 1:
                        picTayTrai.Visible = true;
                        picTayTrai.Image = GetItemImage(index, type);
                        break;
                    case 2:
                        picTayPhai.Visible = true;
                        picTayPhai.Image = GetItemImage(index, type);
                        break;
                    case 3:
                        picVuKhi.Visible = true;
                        picVuKhi.Image = GetItemImage(index, type);
                        break;
                    case 4:
                        picGiay.Visible = true;
                        picGiay.Image = GetItemImage(index, type);
                        break;
                    case 5:
                        picGiap.Visible = true;
                        picGiap.Image = GetItemImage(index, type);
                        break;
                    case 6:
                        picDayChuyen.Visible = true;
                        picDayChuyen.Image = GetItemImage(index, type);
                        break;
                    case 7:
                        picBongTaiTrai.Visible = true;
                        picBongTaiTrai.Image = GetItemImage(index, type);
                        break;
                    case 8:
                        picBongTaiPhai.Visible = true;
                        picBongTaiPhai.Image = GetItemImage(index, type);
                        break;
                    case 9:
                        picNhanTrai.Visible = true;
                        picNhanTrai.Image = GetItemImage(index, type);
                        break;
                    case 10:
                        picNhanPhai.Visible = true;
                        picNhanPhai.Image = GetItemImage(index, type);
                        break;
                    case 11:
                        picAoChoang.Visible = true;
                        picAoChoang.Image = GetItemImage(index, type);
                        break;
                    case 12:
                        picPhuKien.Visible = true;
                        picPhuKien.Image = GetItemImage(index, type);
                        break;
                    case 13:
                        picAoGuild.Visible = true;
                        picAoGuild.Image = GetItemImage(index, type);
                        break;
                    case 14:
                        picPet.Visible = true;
                        picPet.Image = GetItemImage(index, type);
                        break;
                    case 15:
                        picPET2.Visible = true;
                        picPET2.Image = GetItemImage(index, type);
                        break;
                    case 16:
                        pic_Ha_Ngoc.Visible = true;
                        pic_Ha_Ngoc.Image = GetItemImage(index, type);
                        break;
                }
            }
            else
            {
                switch (index)
                {
                    case 0:
                        picAo.Visible = false;
                        break;
                    case 1:
                        picTayTrai.Visible = false;
                        break;
                    case 2:
                        picTayPhai.Visible = false;
                        break;
                    case 3:
                        picVuKhi.Visible = false;
                        break;
                    case 4:
                        picGiay.Visible = false;
                        break;
                    case 5:
                        picGiap.Visible = false;
                        break;
                    case 6:
                        picDayChuyen.Visible = false;
                        break;
                    case 7:
                        picBongTaiTrai.Visible = false;
                        break;
                    case 8:
                        picBongTaiPhai.Visible = false;
                        break;
                    case 9:
                        picNhanTrai.Visible = false;
                        break;
                    case 10:
                        picNhanPhai.Visible = false;
                        break;
                    case 11:
                        picAoChoang.Visible = false;
                        break;
                    case 12:
                        picPhuKien.Visible = false;
                        break;
                    case 13:
                        picAoGuild.Visible = false;
                        break;
                    case 14:
                        picPet.Visible = false;
                        break;
                    case 15:
                        picPET2.Visible = false;
                        break;
                    case 16:
                        pic_Ha_Ngoc.Visible = false;
                        break;
                }
            }
        }

        private Image GetItemImage(int index, int type)
        {
            int ItemID = GetItemID(index, type);
            string sub = "";
            //MessageBox.Show("Bạn phải nhập "+ HKplayer.TuiOTrangBi[index].FLD_xESIDE2 + "", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (ItemID >= 1000001170 && ItemID <= 1000001175)
            {
                if (HKplayer.TrangBiDaMacTrongO[index].FLD_MAGIC1 == 220000000 || HKplayer.TuiOTrangBi[index].FLD_MAGIC1 == 220000000)
                {
                    sub = "";
                }
                else if (HKplayer.TrangBiDaMacTrongO[index].FLD_MAGIC1 == 220000001 || HKplayer.TuiOTrangBi[index].FLD_MAGIC1 == 220000001)
                {
                    sub = "_e";
                }
                else if (HKplayer.TrangBiDaMacTrongO[index].FLD_MAGIC1 == 220000002 || HKplayer.TuiOTrangBi[index].FLD_MAGIC1 == 220000002)
                {
                    sub = "_h";
                }
                else if (HKplayer.TrangBiDaMacTrongO[index].FLD_MAGIC1 == 220000003 || HKplayer.TuiOTrangBi[index].FLD_MAGIC1 == 220000003)
                {
                    sub = "_i";
                }
            }
            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID + sub)))
            {
                return Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID + sub));
            }
            return null;
        }

        private void xeload_Tick()
        {
            if (Mo_khoa_xeload)
            {
                LoadUserInfo();
                if (Mo_Trang_bi_SO == 6)
                {
                    GetTuiDoItemNhiemVu();
                }
                else
                {
                    GetTuiDoChinhItem();
                    GetTuiDoPhuItem();
                }
            }
        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void BtnGetInfo_Click(object sender, EventArgs e)
        {

        }

        private void TxtSL_TextChanged(object sender, EventArgs e)
        {

        }


        private void Button1_Click_1(object sender, EventArgs e)
        {
            this.xeload_Tick();
            this.xeload_Tick_kho();
        }

        private void CboSoulTrung_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TabOne_Click(object sender, EventArgs e)
        {

        }

        private void GrbCHTrangSuc_Enter(object sender, EventArgs e)
        {

        }

        private void CbTinhNgo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CbPhamChat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TxtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void GroupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void TbCuongHoa_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button2_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players.Client != null)
            {
                players.Client.Dispose();
                if (players.CheDoOfflineAutoDanhQuai == 1)
                {
                    players.Client.DisposeOfflineSession();
                }
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players.Client != null || players.CheDoOfflineAutoDanhQuai == 1)
            {
                DBA.ExeSqlCommand(string.Format("UPDATE TBL_ACCOUNT SET FLD_ZT=9999999 WHERE FLD_ID='{0}'", players.Userid), "rxjhaccount");
                DBA.ExeSqlCommand(string.Format("UPDATE TBL_KyGuiVatPham SET FLD_STATUS=1 WHERE FLD_ID='{0}'", players.Userid), "GameServer");
                players.Client.Dispose();
                if (players.CheDoOfflineAutoDanhQuai == 1)
                {
                    players.Client.DisposeOfflineSession();
                }
            }
            else
            {
                MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void xeload_Tick_kho()
        {
            LoadUserInfo();
            GetKhoxiengItem();
            GetKhoChungItem();
            GetKhoHeavenItem();
        }

        private void TxtCash_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtMoney_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtJobLv_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtTheLuc_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtHePhai_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtSEX_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label34_Click(object sender, EventArgs e)
        {

        }

        private void PictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void Label13_Click(object sender, EventArgs e)
        {

        }

        private void CboJewelry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TxtIDVCNHT_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button5_Click(object sender, EventArgs e)
        {
            //new FormWareHouse().ShowDialog();
        }

        private void PicPhuKien_Click(object sender, EventArgs e)
        {

        }

        private void PicTayTrai_Click(object sender, EventArgs e)
        {

        }

        private void Picture_NTC1_Click(object sender, EventArgs e)
        {

        }

        private void TextBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void TextPASS_TextChanged(object sender, EventArgs e)
        {

        }

        private void CbxCHHeaven_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CbxCHTrangSuc_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TxtHeavenCuongHoaUpgrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtTSUpgrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtTTSoulTrung_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtHeavenCuongHoaBienHoa_TextChanged(object sender, EventArgs e)
        {

        }

        private void PicSubBag_Click(object sender, EventArgs e)
        {

        }

        private void TextBox_add_level_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtHSD_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button6_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players != null)
            {
                players.Player_Level = int.Parse(textBoxAddLevel.Text);
                players.KinhNghiemNhanVat = int.Parse(textBoxAddLevel.Text);
                players.CalculateCharacterBaseDataCore();
                players.InitializeEquipmentBag();
                players.更新HP_MP_SP();
                players.UpdateExperienceAndTrainingCore();
                players.InitializeEquipmentBag();
                players.UpdatePlayerData(players);
                players.UpgradeLevelPrompt(1);
                players.LuuDuLieuNhanVat();
                MessageBox.Show("SET nhân vật " + players.UserName + "LV:[" + players.Player_Level + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void TxtLevel_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button7_Click(object sender, EventArgs e)
        {
            KhoaHet();
            Close();
        }

        private void CheckBox_Dung_Loading_CheckedChanged(object sender, EventArgs e)
        {
            if (this.xeload.Enabled == true)
            {
                groupAddLevel.Enabled = true;
                xeload.Stop();
                this.xeload.Enabled = false;
                //MessageBox.Show("Dừng loading nhân vật!");
            }
            else
            {
                groupAddLevel.Enabled = false;
                xeload.Start();
                this.xeload.Enabled = true;
                //MessageBox.Show("Mở loading nhân vật!");
            }
        }

        private void Button9_Click(object sender, EventArgs e)
        {

        }

        private void TrangBi_Click(object sender, EventArgs e)
        {
            //picInventor.BackgroundImage = Resources.window_inventory_bag;
            Mo_Trang_bi_SO = 0;
            xeload_Tick();
        }

        private void TrangBiPhu_Click(object sender, EventArgs e)
        {
            //picInventor.BackgroundImage = Resources.window_inventory_bag02;
            Mo_Trang_bi_SO = 1;
            xeload_Tick();
        }

        private void TrangBiDoThan_Click(object sender, EventArgs e)
        {
            //picInventor.BackgroundImage = Resources.window_inventory_bag03;
            Mo_Trang_bi_SO = 2;
            xeload_Tick();
        }

        private void Button_NhiemVu_Click(object sender, EventArgs e)
        {
            foreach (PictureBox ViTri in TuiDoChinh)
            {
                ViTri.Visible = false;
            }
            foreach (PictureBox ViTri in TuiDoPhu)
            {
                ViTri.Visible = false;
            }
            Mo_Trang_bi_SO = 6;
            HamTaoTuiDoNhiemVu();
            xeload_Tick();

        }

        private void Button4_Click(object sender, EventArgs e)
        {
            Mo_Trang_bi_SO = 0;
            HamTaoTuiDoChinh();
            HamTaoTuiDoPhu();
            xeload_Tick();
        }

        private void xdbAllChinh_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Label33_Click(object sender, EventArgs e)
        {

        }

        private void Button_Tai_Lai_Name_User_Click(object sender, EventArgs e)
        {
            cbNameNpc.AutoCompleteMode = AutoCompleteMode.Suggest;
            cbNameNpc.AutoCompleteSource = AutoCompleteSource.ListItems;
            this.cbNameNpc.DataSource = World.allConnectedChars.Values;
            this.cbNameNpc.DisplayMember = "UserName";
            this.cbNameNpc.ValueMember = "UserName";
            if (World.allConnectedChars.Values.Count > 0)
            {
                HKplayer = World.allConnectedChars.Values.First();
            }
        }

        private void TextBox_add_Donate_TextChanged(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players != null)
            {
                players.NapTichLuy = int.Parse(textBoxAddDonate.Text);
                players.InitializeEquipmentBag();
                players.UpdatePlayerData(players);
                MessageBox.Show("SET nhân vật " + players.UserName + " điểm Donate:[" + players.NapTichLuy + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void LinkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            if (ListPILL != null || DanhSachPill != null)
            {
                ListPILL.Clear();
                DanhSachPill.Clear();
            }
            LoadData();
            grvData.DataSource = ListPILL.OrderBy(m => m.ID_PILL).ToList();
            HamTaoDanhSachPill();//
        }

        private void Button8_Click_1(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players != null)
            {
                players.FLD_xXPIONT = int.Parse(textBox_addCash.Text);
                //players.KiemSoatCash_SoLuong(int.Parse(textBox_addCash.Text), 1);
                players.LuuDuLieuCash();
                players.ThongBaoHeThong("bạn đang sở hữu: " + players.FLD_xXPIONT + " @CASH", 7, DateTime.Now.ToString("HH:mm"));
                MessageBox.Show("SET tài khoản " + players.Userid + " số cash :[" + int.Parse(textBox_addCash.Text.Trim()) + "]@ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                players.InitializeEquipmentBag();
                players.UpdatePlayerData(players);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void LoadData()
        {
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players != null)
            {
                if (HKplayer.DanhSachTrangThaiThem != null)
                {
                    foreach (LoaiTrangThaiThem PILL_THUONG in HKplayer.DanhSachTrangThaiThem.Values)//Itme.ItmeNAME
                    {
                        if (HKplayer.DanhSachTrangThaiThem != null)
                        {
                            DateTime thoigian_1 = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(PILL_THUONG.FLD_sj);
                            ListPILL.Add(new BangPILL(PILL_THUONG.FLD_PID, ItmeClass.GetItemName((int)PILL_THUONG.FLD_PID), "" + thoigian_1 + ""));
                            DanhSachPill.Add(PILL_THUONG.FLD_PID);
                        }
                    }
                }
                if (HKplayer.符列表 != null)
                {
                    foreach (LoaiThuocCongCong PILL_DAY_2 in HKplayer.符列表.Values)
                    {
                        if (HKplayer.符列表 != null)
                        {
                            DateTime thoigian_2 = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(PILL_DAY_2.时间);
                            ListPILL.Add(new BangPILL(PILL_DAY_2.药品ID, ItmeClass.GetItemName((int)PILL_DAY_2.药品ID), "" + thoigian_2 + ""));
                            DanhSachPill.Add(PILL_DAY_2.药品ID);
                        }
                    }
                }
                if (HKplayer.ThuocDanhHieu != null)
                {

                    foreach (LoaiThuocDanhHieu PILL_DAY_3 in HKplayer.ThuocDanhHieu.Values)
                    {
                        if (HKplayer.ThuocDanhHieu != null)
                        {
                            DateTime thoigian_3 = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(PILL_DAY_3.时间);
                            ListPILL.Add(new BangPILL(PILL_DAY_3.药品ID, ItmeClass.GetItemName((int)PILL_DAY_3.药品ID), "" + thoigian_3 + ""));
                            DanhSachPill.Add(PILL_DAY_3.药品ID);
                        }
                    }
                }
                if (HKplayer.ThuocTheoThoiGian != null)
                {
                    foreach (LoaiThuocTheoThoiGian PILL_DAY_4 in HKplayer.ThuocTheoThoiGian.Values)
                    {
                        if (HKplayer.ThuocTheoThoiGian != null)
                        {
                            DateTime thoigian_4 = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(PILL_DAY_4.ThoiGian);
                            ListPILL.Add(new BangPILL(PILL_DAY_4.IDThuoc, ItmeClass.GetItemName((int)PILL_DAY_4.IDThuoc), "" + thoigian_4 + ""));
                            DanhSachPill.Add(PILL_DAY_4.IDThuoc);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void Label15_Click(object sender, EventArgs e)
        {

        }

        private void Button_CONG_DAME_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players != null)
            {
                players.NapTichLuyThemTanCong = int.Parse(textBox_add_ATK.Text);
                players.InitializeEquipmentBag();
                players.UpdatePlayerData(players);
                MessageBox.Show("SET nhân vật " + players.UserName + " điểm Dame:[" + players.NapTichLuyThemTanCong + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void Button_CONG_DEF_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players != null)
            {
                players.NapTichLuyThemPhongThu = int.Parse(textBox_add_DEF.Text);
                players.InitializeEquipmentBag();
                players.UpdatePlayerData(players);
                MessageBox.Show("SET nhân vật " + players.UserName + " điểm DEF:[" + players.NapTichLuyThemPhongThu + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void Button_CONG_HP_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players != null)
            {
                players.TichLuyNapTienThemHP = int.Parse(textBox_add_HP.Text);
                players.InitializeEquipmentBag();
                players.UpdatePlayerData(players);
                MessageBox.Show("SET nhân vật " + players.UserName + " điểm HP:[" + players.TichLuyNapTienThemHP + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void Button_CONG_MP_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            //Players players = World.检查玩家name(HKplayer.UserName);
            //if (players != null)
            //{
            //    players.MP_trung_sinh = int.Parse(textBox_add_MP.Text);
            //    players.InitializeEquipmentBag();
            //    players.UpdatePlayerData(players);
            //    MessageBox.Show("SET nhân vật " + players.UserName + " điểm MP:[" + players.MP_trung_sinh + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            //else
            //{
            //    MessageBox.Show("Nhân vật đã thoát game!");
            //}
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players != null)
            {
                players.FLD_xXPIONTX = int.Parse(textBox_addCashX.Text);
                //players.KiemSoatCash_SoLuongX(int.Parse(textBox_addCashX.Text), 1);
                players.LuuDuLieuCash();
                players.ThongBaoHeThong("bạn đang sở hữu: " + players.FLD_xXPIONTX + " @CASHX", 7, DateTime.Now.ToString("HH:mm"));
                MessageBox.Show("SET tài khoản " + players.Userid + " số cashX :[" + int.Parse(textBox_addCashX.Text.Trim()) + "]@X thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                players.InitializeEquipmentBag();
                players.UpdatePlayerData(players);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void pictureBox_goi_pet_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            //Players players = World.检查玩家name(HKplayer.UserName);
            //if (players != null)
            //{
            //    long ID_PET = BitConverter.ToInt64(players.TrangBiDaMacTrongO[14].物品ID, 0);
            //    if (players.人物灵兽 == null)
            //    {
            //        players.人物灵兽(ID_PET, players);
            //        if (players.人物灵兽 != null && players.人物灵兽.ZrName == players.UserName)
            //        {
            //            players.人物灵兽.Playe = players;
            //        }
            //        HamTaoDanhItemTuiPet();//
            //        pictureBox_goi_pet.Image = Resources.pet_recall_already;
            //    }
            //    else
            //    {
            //        pictureBox_goi_pet.Image = Resources.pet_recall_already;
            //        MessageBox.Show("Đã gọi PET ra rồi!");
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Nhân vật đã thoát game!");
            //}
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players != null)
            {
            if (players.Client.IsCloudTraining || players.Client.IsOfflineTraining)
                {
                    MessageBox.Show("Nhân vật đang treo Offauto không thể chuyển đổi!");
                    return;
                }
                //if (players.TrangBiDaMacTrongO[0].Get物品ID != 0)
                //{
                //    MessageBox.Show("Nhân vật còn đang trang bị áo!");
                //    players.ThongBaoHeThong("Bạn phải tháo áo đang mặc!", 7);
                //    return;
                //}
                //if (players.TrangBiDaMacTrongO[3].Get物品ID != 0)
                //{
                //    MessageBox.Show("Nhân vật còn đang vũ khí!");
                //    players.ThongBaoHeThong("Bạn phải tháo vũ khí đang mặc!", 7);
                //    return;
                //}
                int Class = int.Parse(cbxChuyenClass.SelectedValue.ToString());
                int TheLuc = int.Parse(cbxTheLuc.SelectedValue.ToString());
                int SEX = int.Parse(cbxSEX.SelectedValue.ToString());
                if (Class == 0)
                {
                    MessageBox.Show("Vui lòng chọn hệ phái cho nhân vật!");
                    return;
                }
                if (TheLuc == 0)
                {
                    MessageBox.Show("Vui lòng chọn Thể Lực cho nhân vật!");
                    return;
                }
                if (SEX == 0)
                {
                    MessageBox.Show("Vui lòng chọn giới tính cho nhân vật!");
                    return;
                }
                switch (Class)
                {
                    case 12:
                        if (players.Player_Sex != 1)
                        {
                            players.New人物模版.性别 = 1;
                            players.Player_Sex = 1;
                        }
                        break;
                    case 13:
                        if (players.Player_Sex != 2)
                        {
                            players.New人物模版.性别 = 2;
                            players.Player_Sex = 1;
                        }
                        break;
                }
                players.Player_Zx = TheLuc;
                players.Player_Job = Class;
                if (SEX == 1)
                {
                    players.New人物模版.性别 = 1;
                    players.Player_Sex = 1;
                }
                else if (SEX == 2)
                {
                    players.New人物模版.性别 = 2;
                    players.Player_Sex = 2;
                }
                // reset khi cong
                int num30 = 0;
                for (int num31 = 0; num31 < 15; num31++)
                {
                    if (players.KhiCong[num31].气功量 != 255)
                    {
                        num30 += players.KhiCong[num31].气功量;
                        players.KhiCong[num31].气功量 = 0;
                    }
                }
                foreach (LoaiNangCapKhiCongThangThien value30 in players.NangCapKhiCongThangThien.Values)
                {
                    num30 += value30.气功量;
                    value30.气功量 = 0;
                }

                players.Player_Qigong_point += num30;
                //players.ThayDoiVatPhamTheoJob();
                players.ThongBaoHeThong("Chuyển char thành công!", 7);
                players.SaveCharacterDataStoredProcedure();
                players.RecalculateQiGongStatsCanonical();
                players.CharacterRelog(null, 0);
                MessageBox.Show("Đổi char thành công!");
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void button8_Click_2(object sender, EventArgs e)
        {
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players != null)
            {
                players.FLD_Coin = int.Parse(textBox_addCoin.Text);
                //players.CheckTheDataOfHuaXiaCoin(int.Parse(textBox_addCoin.Text), 1);
                players.LuuDuLieuCash();
                players.ThongBaoHeThong("bạn đang sở hữu: " + players.FLD_Coin + " @Coin", 7, DateTime.Now.ToString("HH:mm"));
                MessageBox.Show("SET tài khoản " + players.Userid + " số Coin :[" + int.Parse(textBox_addCoin.Text.Trim()) + "] Coin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                players.InitializeEquipmentBag();
                players.UpdatePlayerData(players);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void button_CONG_VH_Click(object sender, EventArgs e)
        {
            Players players = World.FindPlayerByName(HKplayer.UserName);
            if (players != null)
            {
                players.Player_WuXun = int.Parse(textBox_add_VH.Text.Replace(",", ""));
                players.InitializeEquipmentBag();
                players.UpdatePlayerData(players);
                MessageBox.Show("SET nhân vật " + players.UserName + " điểm Võ Huân:[" + players.Player_WuXun + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }
    }
}

import {
  Component,
  OnInit,
  ViewChild,
  AfterViewInit,
  ElementRef,
} from "@angular/core";
import { Subscription } from "rxjs";
import { SystemConstants } from "../../../core/common/system.constants";
import { DataService } from "../../../core/services/data.service";
import { NotificationService } from "../../../core/services/notification.service";
import { UtilityService } from "../../../core/services/utility.service";
import { AuthenService } from "../../../core/services/authen.service";
import { UploadService } from "../../../core/services/upload.service";
import { ModalDirective } from "ngx-bootstrap";
import { NgForm } from "@angular/forms";
import { isNumber } from "util";
import { CommonFunc } from "../../../core/common/CommonFunc";
import { ELoaiDeXuat } from "../../../core/enum/ELoaiDeXuat";
declare var context: any;
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";

import * as htmlToPdfmake from "html-to-pdfmake";
import { MessageContstants } from "../../../core/common/message.constants";

@Component({
  selector: "app-de-xuat",
  templateUrl: "./de-xuat.component.html",
  styleUrls: ["./de-xuat.component.css"],
})
export class DeXuatComponent implements OnInit, AfterViewInit {
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("modalImport") public modalImport: ModalDirective;
  lstDeXuat = [];
  dinhMuc;
  // idLoaiDinhMuc = 0;
  idTrangThaiDinhMuc = 0;
  entityDinhMuc;
  datepickerNgay = this._utilityService.datepickerOpts;
  NgayThangVanBan: Date;
  HieuLuc: Date;
  flagView = false;
  lstCongViec = [];
  idLoaiDeXuat: ELoaiDeXuat;
  title = "";

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService,
    private elementRef: ElementRef,
    private _uploadService: UploadService
  ) {}
  ngAfterViewInit(): void {
    var s = document.createElement("script");
    s.type = "text/javascript";
    s.src = "assets/js/contextmenu/context.js"; //external script
    // s.async = true;
    this.elementRef.nativeElement.appendChild(s);

    const link = document.createElement("link");
    link.rel = "stylesheet";
    link.type = "text/css";
    link.href = "assets/js/contextmenu/context.standalone.css"; //external style
    this.elementRef.nativeElement.appendChild(link);
  }

  initMenuContextCongViec() {
    const me = this;
    setTimeout(() => {
      context.init({ preventDoubleContext: false });

      context.attach("#tblCongViec", [
        { header: "Chỉnh sửa" },
        {
          text: "Thêm hàng phía trên",
          href: "javascript:void(0)",
          action: function (e) {
            me.addRowAbove();
          },
        },
        {
          text: "Thêm hàng phía dưới",
          href: "javascript:void(0)",
          action: function (e) {
            me.addRowBelow();
          },
        },
        {
          text: "Xóa hàng",
          href: "javascript:void(0)",
          action: function (e) {
            me.deleteRow();
          },
        },
      ]);

      context.settings({ compress: true });

      $(document).on("mouseover", ".me-codesta", function () {
        $(".finale h1:first").css({ opacity: 0 });
        $(".finale h1:last").css({ opacity: 1 });
      });

      $(document).on("mouseout", ".me-codesta", function () {
        $(".finale h1:last").css({ opacity: 0 });
        $(".finale h1:first").css({ opacity: 1 });
      });
    }, 300);
  }

  addNewItem() {
    const obj = {};
    for (let index = 0; index < this.lstKeyCongViec.length; index++) {
      const key = this.lstKeyCongViec[index];
      const type = this.lstTypeCongViec[index];
      if (type == "number") {
        obj[key] = 0;
      } else {
        obj[key] = "";
      }
    }
    this.lstCongViec.push(obj);
  }

  addRowAbove() {
    if (this.itemCongViecRightClick) {
      const index = this.lstCongViec.indexOf(this.itemCongViecRightClick);
      if (index != null && index > -1) {
        const newCV = JSON.parse(JSON.stringify(this.itemCongViecRightClick));
        newCV.Id = 0;
        this.lstCongViec.splice(index, 0, newCV);
      }
    }
    if (this.lstCongViec.length == 0) this.addNewItem();
  }

  addRowBelow() {
    if (this.itemCongViecRightClick) {
      const index = this.lstCongViec.indexOf(this.itemCongViecRightClick);
      if (index != null && index > -1) {
        const newCV = JSON.parse(JSON.stringify(this.itemCongViecRightClick));
        newCV.Id = 0;
        this.lstCongViec.splice(index + 1, 0, newCV);
      }
    }
    if (this.lstCongViec.length == 0) this.addNewItem();
  }

  deleteRow() {
    if (this.itemCongViecRightClick) {
      const index = this.lstCongViec.indexOf(this.itemCongViecRightClick);
      if (index != null && index > -1) {
        this.lstCongViec.splice(index, 1);
      }
    }
    if (this.lstCongViec.length === 0) this.itemCongViecRightClick = null;
  }

  onCtrlEnter(e) {
    if ((e.keyCode == 10 || e.keyCode == 13) && e.ctrlKey) {
      this.addRowBelow();
    }
  }

  itemCongViecRightClick;
  onMouseDownItem(item) {
    this.itemCongViecRightClick = item;
  }

  ngOnInit() {
    const url = window.location.href.split("/").pop();
    this.setTitle(url);
    this.loadDeXuat();
    this.loadAllTrangThai();
    this.loadAllHieuLuc();
    this.loadAllCoQuan();
    this.getAllCoQuanBanHanh();
    this.loadKieuPdf();
  }

  setTitle(url: string) {
    switch (url) {
      case "dg":
        this.title = "Đơn giá";
        this.idLoaiDeXuat = ELoaiDeXuat.DonGia;
        break;
      case "gvl":
        this.title = "Vật liệu";
        this.idLoaiDeXuat = ELoaiDeXuat.GiaVatLieu;
        break;
      case "csg":
        this.title = "Chỉ số giá";
        this.idLoaiDeXuat = ELoaiDeXuat.ChiSoGia;
        break;
      case "gcm":
        this.title = "Giá ca máy và thiết bị thi công";
        this.idLoaiDeXuat = ELoaiDeXuat.GiaCaMayVaThietBiThiCong;
        break;
      case "gnc":
        this.title = "Nhân công";
        this.idLoaiDeXuat = ELoaiDeXuat.GiaNhanCong;
        break;
      case "svdt":
        this.title = "Suất vốn đầu tư";
        this.idLoaiDeXuat = ELoaiDeXuat.SuatVonDauTu;
        break;
      default:
        this.title = "Hợp đồng xây dựng";
        this.idLoaiDeXuat = ELoaiDeXuat.QuanLyHopDongXayDung;
        break;
    }
  }

  public lstDeXuatFilter: any[] = [];
  loadDeXuat(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        `/api/DeXuatApi/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThaiDinhMuc=${this.idTrangThaiDinhMuc}&filter=${this.filter}&idLoaiDeXuat=${this.idLoaiDeXuat}`
      )
      .subscribe(
        (response: any) => {
          this.lstDeXuat = response.Items;
          this.totalRow = response.TotalItems;
          this.lstDeXuat.forEach((item) => {
            if (item.DuongDanFile)
              item.ListDuongDanFile = item.DuongDanFile.split(";").filter((x) =>
                x.endsWith(".xlsx")
              );
          });
          if (this.lstDeXuat.length > 0) {
            this.lstDeXuat[0].Checked = true;
            this.dinhMuc = this.lstDeXuat[0];
          } else {
            this.dinhMuc = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public lstCoQuanBanHanh: any[] = [];
  getAllCoQuanBanHanh() {
    this._dataService
      .get("/api/DeXuatApi/getallcoquanbanhanh")
      .subscribe((response: any) => {
        this.lstCoQuanBanHanh = response;
      });
  }

  getNameCoQuan(idCoQuan) {
    let name;
    this.lstCoQuanBanHanh.forEach((x) => {
      if (x.IDTinh == idCoQuan) {
        name = x.Ten;
      }
    });
    return name;
  }

  lstTrangThai = [];
  loadAllTrangThai() {
    this.lstTrangThai = [];
    this._dataService.get("/api/DeXuatApi/GetAllTrangThai").subscribe(
      (res) => {
        if (res) {
          this.lstTrangThai.push({ id: 0, text: "Chọn trạng thái" });
          res.forEach((item) => {
            this.lstTrangThai.push({ id: item.Id, text: item.TenTrangThai });
          });
        }
      },
      (error) => this._dataService.handleError(error)
    );
  }

  loadAllCoQuan() {
    this.lstCoQuanBanHanh = [];
    this._dataService.get(`/api/CongBoCSDLApi/GetCoquanbanhanh`).subscribe(
      (response: any) => {
        response.Items.forEach((element) => {
          this.lstCoQuanBanHanh.push({ id: element.IDTinh, text: element.Ten });
        });
      },
      (error) => this._dataService.handleError(error)
    );
  }

  lstHieuLuc = [];
  loadAllHieuLuc() {
    this.lstHieuLuc = [];
    this._dataService.get("/api/DeXuatApi/GetAllHieuLuc").subscribe(
      (res) => {
        if (res) {
          this.lstHieuLuc.push({ id: 0, text: "Chọn hiệu lực" });
          res.forEach((item) => {
            this.lstHieuLuc.push({ id: item.Id, text: item.TenHieuLuc });
          });
        }
      },
      (error) => this._dataService.handleError(error)
    );
  }

  lstColumnCongViec = [];
  columnNameCongViec = {
    MaHieu: "Mã hiệu",
    LoaiCongTrinh: "Loại công trình",
    NhomCongTrinh: "Nhóm công trình",
    HangMucBoPhanKetCau: "Hạng mục, bộ phận kết cấu công trình",
    CongTacXayDung: "Công tác xây dựng",
    CongNghe: "Công nghệ",
    ThongSoKyThuat: "Thông số kỹ thuật",
    DonViTinh: "Đơn vị tính",
    VatLieuXayDung: "Vật liệu sử dụng",
    DonVi: "Đơn vị",
    KhoiLuong: "Khối lượng",
    ChiPhiXayDungVaThietBi:
      "Chi phí xây dựng và thiết bị (chưa có thuế GTGT) (tỷ đồng)",
    DinhMucChiPhi: "Định mức chi phí (%)",
    HeSoDieuChinh: "Hệ số điều chỉnh",
    CapCongTrinh: "Cấp công trình",
    DinhMucChiPhiTheoCPXD: "Định mức chi phí (%) theo chi phí xây dựng",
    DinhMucChiPhiTheoCPTB: "Chi phí xây dựng (chưa có thuế GTGT) (tỷ đồng)",
    GiaTriTuyetDoi: "Giá trị tuyệt đối",
    HeSoDieuChinh1: "Hệ số điều chỉnh Hệ số thứ 1",
    HeSoDieuChinh2: "Hệ số điều chỉnh Hệ số thứ 2",
    HeSoDieuChinhThuN: "Hệ số điều chỉnh Hệ số thứ n",
    TenCongTac: "Tên công tác",
    ThanhPhanHaoPhi: "Thành phần hao phí",
    NhanCong: "Nhân công",
    MayThiBiThiCongSuDung: "Máy/thiết bị thi công sử dụng",
    ChiPhiXayDung1: "Định mức chi phí (%) theo chi phí xây dựng",
    TenDinhMuc: "Tên định mức",
    //'Order':'Số thứ tự',
    Nhom: "Nhóm",
    LoaiCongViec: "Loại công việc",
    CapBac: "Cấp bậc",
    TrinhDo: "Trình độ",
    DieuKienLamViec: "Điều kiện làm việc",
    DonGia: "Đơn giá",
    ThuongHieu: "Thương hiệu",
    QuyCach: "Quy cách",
    XuatXu: "Xuất xứ",
    Huyen: "Huyện",
    ChiSoGiaSoVoiNamGoc: "Chỉ số giá so với năm gốc",
    ChiSoGiaSoVoiCungKyNamTruoc: "Chỉ số giá so với cùng kỳ năm trước",
    ChiSoGiaSoVoiQuyTruoc: "Chỉ số giá so với quý trước",
    ChiPhiXayDung: "Chi phí xây dựng",
    ChiPhiThietBi: "Chi phí thiết bị",
    HinhThucLuaChonNhaThau: "Hình thức lựa chọn nhà thầu",
    GiaTriHopDong: "Giá trị hợp đồng",
    NgayKyHopDong: "Ngày ký hợp đồng",
    GiaTriQuyetToan: "Giá trị quyết toán",
    GiaTrungThau: "Giá trúng thầu",
    GiaGoiThau: "Giá gói thầu",
    TongMucDauTu: "Tổng mục đầu tư",
    DiaDiem: "Đỉa điểm",
    DuAn: "Dự án",
    GoiThau: "Gói thầu",
    SuatVonDauTu: "Suất vốn đầu tư",
    Vung: "Vùng",
    KhuVuc: "Khu vực",
    May: "Máy (đồng)",
    VatLieu: "Vật liệu (đồng)",
    CongTac: "Công tác",
    MayVaThietBiThiCong: "Máy và thiết bị thi công",
    KhauHao: "Định mức chi phí gián tiếp (%) Khấu hao",
    SuaChua: "Định mức chi phí gián tiếp (%) Sửa chữa",
    ChiPhiKhac: "Định mức chi phí gián tiếp (%) Chi phí khác",
    TieuHaoNhienLieuNangLuong:
      "Định mức chi phí trực tiếp Tiêu hao nhiên liệu, năng lượng",
    NhanCongDkMay: "Định mức chi phí trực tiếp Nhân công điều khiển máy",
    CPNhienLieuNangLuong: "Giá ca máy (đồng) Chi phí nhiên liệu, năng lượng",
    ChiPhiTienLuong: "Giá ca máy (đồng) Chi phí tiền lương",
    TongSo: "Giá ca máy (đồng) Tổng số",
    NhomVatLieu: "Nhóm vật liệu",
    TenVatLieu: "Tên vật liệu",
    ChiTieuKyThuat: "Chỉ tiêu kĩ thuật",
    DieuKienThuongMai: "Điều kiện thương mại",
    VanChuyen: "Vận chuyển",
    CongTrinh: "Công trình",
    GiaChuaVAT: "Giá (chưa VAT)",
    GiaVAT: "Giá (có VAT)",
    Gia: "Giá",
  };
  columnIgnore = ["Id", "ParentId", "IdDinhMuc", "Order"];
  lstKeyCongViec = [];
  lstTypeCongViec = [];
  showEditDinhMuc(isView = false) {
    this.flagView = isView;
    this.busy = this._dataService
      .get(
        `/api/DeXuatApi/GetById?id=${this.dinhMuc.Id}&idLoai=${this.idLoaiDeXuat}`
      )
      .subscribe((res) => {
        if (res) {
          this.entityDinhMuc = res.DeXuat;
          this.setDuongDanFile(this.entityDinhMuc.DuongDanFile);
          if (this.idLoaiDeXuat == ELoaiDeXuat.DonGia) {
            this.lstCongViec = res.DeXuat.CongViecDonGias;
          } else if (this.idLoaiDeXuat == ELoaiDeXuat.GiaVatLieu) {
            this.lstCongViec = res.DeXuat.CongViecVatLieus;
          } else if (this.idLoaiDeXuat == ELoaiDeXuat.GiaNhanCong) {
            this.lstCongViec = res.DeXuat.CongViecs;
          } else if (
            this.idLoaiDeXuat == ELoaiDeXuat.GiaCaMayVaThietBiThiCong
          ) {
            this.lstCongViec = res.DeXuat.CongViecCaMays;
          } else if (this.idLoaiDeXuat == ELoaiDeXuat.ChiSoGia) {
            this.lstCongViec = res.DeXuat.CongViecChiSoGias;
          } else if (this.idLoaiDeXuat == ELoaiDeXuat.SuatVonDauTu) {
            this.lstCongViec = res.DeXuat.CongViecSuatVons;
          } else if (this.idLoaiDeXuat == ELoaiDeXuat.QuanLyHopDongXayDung) {
            this.lstCongViec = res.DeXuat.CongViecHopDongs;
          }
          if (this.entityDinhMuc.NgayThangVanBan != null) {
            this.NgayThangVanBan = new Date(this.entityDinhMuc.NgayThangVanBan);
          }
          if (this.entityDinhMuc.HieuLuc != null) {
            this.HieuLuc = new Date(this.entityDinhMuc.HieuLuc);
          }
          this.loadListKeyCongViec();
          if (!this.lstCongViec) this.lstCongViec = [];
          if (this.lstCongViec.length == 0) this.addNewItem();
          this.modalAddEdit.show();
        }
      });
    this.initMenuContextCongViec();
  }

  lstDuongDanFile = [];
  private setDuongDanFile(duongDanFile: string) {
    this.lstDuongDanFile = [];
    if (duongDanFile) {
      const arr = duongDanFile.split(";");
      this.lstDuongDanFile = arr;
    }
  }

  deleteDinhMuc() {
    if (this.dinhMuc && this.dinhMuc.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => {
          this._dataService
            .deleteByUrl(
              `/api/DeXuatApi/delete?id=${this.dinhMuc.Id}&idLoai=${this.idLoaiDeXuat}`
            )
            .subscribe((res) => {
              if (res) {
                this._notificationService.printSuccessMessage(
                  MessageContstants.DELETED_OK_MSG
                );
                this.loadDeXuat();
              }
            });
        }
      );
    }
  }

  ClickRow(event) {
    this.lstDeXuat.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.dinhMuc = event;
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadDeXuat();
  }

  saveChange(form: NgForm) {
    if (!isNumber(this.entityDinhMuc.IdCoQuanBanHanh))
      this.entityDinhMuc.IdCoQuanBanHanh = parseInt(
        this.entityDinhMuc.IdCoQuanBanHanh
      );
    if (!isNumber(this.entityDinhMuc.IdHieuLucDinhMuc))
      this.entityDinhMuc.IdHieuLucDinhMuc = parseInt(
        this.entityDinhMuc.IdHieuLucDinhMuc
      );
    if (!isNumber(this.entityDinhMuc.IdLoaiDinhMuc))
      this.entityDinhMuc.IdLoaiDinhMuc = parseInt(
        this.entityDinhMuc.IdLoaiDinhMuc
      );
    if (!isNumber(this.entityDinhMuc.IdTrangThaiDinhMuc))
      this.entityDinhMuc.IdTrangThaiDinhMuc = parseInt(
        this.entityDinhMuc.IdTrangThaiDinhMuc
      );
    if (this.NgayThangVanBan != null) {
      this.entityDinhMuc.NgayThangVanBan = moment(this.NgayThangVanBan).format(
        "DD/MM/YYYY"
      );
    } else {
      this.entityDinhMuc.NgayThangVanBan = null;
    }
    if (this.HieuLuc != null) {
      this.entityDinhMuc.HieuLuc = moment(this.HieuLuc).format("DD/MM/YYYY");
    } else {
      this.entityDinhMuc.HieuLuc = null;
    }
    if (this.dinhMuc && this.dinhMuc.Id) {
      const entity = this.entityDinhMuc;
      const congViecs = this.lstCongViec.filter(
        (x) => !CommonFunc.isEmptyCongViec(x)
      );
      if (this.idLoaiDeXuat == ELoaiDeXuat.DonGia) {
        entity.CongViecDonGias = congViecs;
      } else if (this.idLoaiDeXuat == ELoaiDeXuat.GiaVatLieu) {
        entity.CongViecVatLieus = congViecs;
      } else if (this.idLoaiDeXuat == ELoaiDeXuat.GiaNhanCong) {
        entity.CongViecs = congViecs;
      } else if (this.idLoaiDeXuat == ELoaiDeXuat.GiaCaMayVaThietBiThiCong) {
        entity.CongViecCaMays = congViecs;
      } else if (this.idLoaiDeXuat == ELoaiDeXuat.ChiSoGia) {
        entity.CongViecChiSoGias = congViecs;
      } else if (this.idLoaiDeXuat == ELoaiDeXuat.SuatVonDauTu) {
        entity.CongViecSuatVons = congViecs;
      } else if (this.idLoaiDeXuat == ELoaiDeXuat.QuanLyHopDongXayDung) {
        entity.CongViecHopDongs = congViecs;
      }
      this._dataService
        .post(`/api/DeXuatApi/update?idLoai=${this.idLoaiDeXuat}`, entity)
        .subscribe((res) => {
          this._notificationService.printSuccessMessage(
            "Cập nhật đề xuất thành công"
          );
          this.loadDeXuat();
        });
    }
  }

  // onChangeLoai(event) {
  //   this.idLoaiDinhMuc = event.value;
  //   this.pageIndex = 1;
  //   this.loadDeXuat();
  // }

  onChangeTrangThai(event) {
    this.idTrangThaiDinhMuc = event.value;
    this.pageIndex = 1;
    this.loadDeXuat();
  }

  ImportExcel(item) {
    const entity = {
      IdDeXuat: this.dinhMucImport.Id,
      Portal_FileDeXuat: item,
    };
    this._dataService
      .post(`/api/DeXuatApi/ImportExcel?idLoai=${this.idLoaiDeXuat}`, entity)
      .subscribe((res) => {
        if (res == "Ok") {
          this.dinhMuc.DaImportFile = true;
          this._notificationService.printSuccessMessage(
            "Import dữ liệu thành công"
          );
          const index = this.dinhMucImport.ListFile.indexOf(item);
          if (index > -1) {
            this.dinhMucImport.ListFile[index].DaImport = true;
          }
          this.modalImport.hide();
        } else {
          this._notificationService.printSuccessMessage(
            "Đã có lỗi xảy ra khi import dữ liệu"
          );
        }
      });
  }

  getFileName(filePath) {
    if (!filePath) return "";
    return filePath.split("\\").pop();
  }

  onUpload(event) {
    const file = event.currentTarget.files;
    this._uploadService
      .postWithFile(
        `/api/DeXuatApi/UploadFile/${this.entityDinhMuc.Id}?idLoai=${this.idLoaiDeXuat}`,
        null,
        file
      )
      .then((res) => {
        if (res["success"]) {
          this.entityDinhMuc.ListFile.push(...res["ListFile"]);
          this._notificationService.printSuccessMessage(
            "Upload file thành công"
          );
        } else {
          this._notificationService.printErrorMessage(res.toString());
        }
      });
  }

  deleteFile(item, dinhMuc) {
    this._dataService
      .deleteByUrl(
        `/api/DeXuatApi/DeleteFile?idDeXuat=${this.entityDinhMuc.Id}&id=${item.Id}&idLoai=${this.idLoaiDeXuat}`
      )
      .subscribe((res) => {
        if (res != "Ok") {
          this._notificationService.printErrorMessage(res);
        } else {
          this.entityDinhMuc.ListFile.splice(
            this.entityDinhMuc.ListFile.indexOf(item),
            1
          );
          this._notificationService.printSuccessMessage(
            "Xóa tệp tin thành công"
          );
        }
      });
  }

  dinhMucImport;
  showImportFile(item) {
    this.dinhMucImport = item;
  }

  loadListKeyCongViec() {
    $("#idTapTin").empty();
    var temp = "<tr>";
    if (this.idLoaiDeXuat == ELoaiDeXuat.DonGia) {
      this.lstKeyCongViec = [
        "MaHieu",
        "CongTac",
        "DonVi",
        "VatLieu",
        "NhanCong",
        "May",
        "DonGia",
      ];
      this.lstTypeCongViec = [
        "text",
        "text",
        "text",
        "number",
        "number",
        "number",
        "number",
      ];
    } else if (this.idLoaiDeXuat == ELoaiDeXuat.GiaVatLieu) {
      this.lstKeyCongViec = [
        "MaHieu",
        "Huyen",
        "NhomVatLieu",
        "TenVatLieu",
        "DonViTinh",
        "ChiTieuKyThuat",
        "QuyCach",
        "ThuongHieu",
        "XuatXu",
        "DieuKienThuongMai",
        "VanChuyen",
        "GiaChuaVAT",
        "GiaVAT",
      ];
      this.lstTypeCongViec = [
        "text",
        "text",
        "text",
        "text",
        "text",
        "text",
        "text",
        "text",
        "text",
        "text",
        "text",
        "number",
        "number",
      ];
    } else if (this.idLoaiDeXuat == ELoaiDeXuat.GiaNhanCong) {
      this.lstKeyCongViec = [
        "MaHieu",
        "Vung",
        "KhuVuc",
        "Huyen",
        "Nhom",
        "LoaiCongViec",
        "CapBac",
        "TrinhDo",
        "DieuKienLamViec",
        "DonVi",
        "DonGia",
      ];
      this.lstTypeCongViec = [
        "text",
        "text",
        "text",
        "text",
        "text",
        "text",
        "text",
        "text",
        "text",
        "text",
        "number",
      ];
    } else if (this.idLoaiDeXuat == ELoaiDeXuat.GiaCaMayVaThietBiThiCong) {
      this.lstKeyCongViec = [
        "MaHieu",
        "MayVaThietBiThiCong",
        "KhauHao",
        "SuaChua",
        "ChiPhiKhac",
        "TieuHaoNhienLieuNangLuong",
        "NhanCongDkMay",
        "CPNhienLieuNangLuong",
        "ChiPhiTienLuong",
        "TongSo",
      ];
      this.lstTypeCongViec = [
        "text",
        "text",
        "number",
        "number",
        "number",
        "number",
        "number",
        "number",
        "number",
        "number",
      ];
    } else if (this.idLoaiDeXuat == ELoaiDeXuat.ChiSoGia) {
      this.lstKeyCongViec = [
        "MaHieu",
        "LoaiCongTrinh",
        "ChiSoGiaSoVoiNamGoc",
        "ChiSoGiaSoVoiCungKyNamTruoc",
        "ChiSoGiaSoVoiQuyTruoc",
      ];
      this.lstTypeCongViec = [
        "text",
        "text",
        "text",
        "number",
        "number",
        "number",
      ];
    } else if (this.idLoaiDeXuat == ELoaiDeXuat.SuatVonDauTu) {
      this.lstKeyCongViec = [
        "MaHieu",
        "LoaiCongTrinh",
        "NhomCongTrinh",
        "CongTrinh",
        "DonVi",
        "SuatVonDauTu",
        "ChiPhiXayDung",
        "ChiPhiThietBi",
      ];
      this.lstTypeCongViec = [
        "text",
        "text",
        "text",
        "text",
        "text",
        "text",
        "number",
        "number",
      ];
    } else {
      this.lstKeyCongViec = [
        "GoiThau",
        "DuAn",
        "DiaDiem",
        "TongMucDauTu",
        "GiaGoiThau",
        "GiaTrungThau",
        "HinhThucLuaChonNhaThau",
        "GiaTriHopDong",
        "NgayKyHopDong",
        "GiaTriQuyetToan",
      ];
      this.lstTypeCongViec = [
        "text",
        "text",
        "text",
        "text",
        "number",
        "number",
        "text",
        "number",
        "text",
        "text",
      ];
    }

    this.lstColumnCongViec = [];
    for (const item of this.lstKeyCongViec) {
      this.lstColumnCongViec.push(this.columnNameCongViec[item]);
    }
  }

  pushPublic() {
    this._notificationService.printConfirmationDialog(
      "Bạn có muốn public lên cổng không?",
      () => this.pushPublicConfirm()
    );
  }

  pushPublicConfirm() {
    this.busy = this._dataService
      .post("/api/DeXuatApi/pushpublicvatlieu", JSON.stringify(this.dinhMuc))
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage("Public thành công");
      });
  }

  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  showModalPdf() {
    this.pageIndex = 1;
    this._dataService
      .get(
        `/api/DeXuatApi/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThaiDinhMuc=${this.idTrangThaiDinhMuc}&filter=${this.filter}&idLoaiDeXuat=${this.idLoaiDeXuat}`
      )
      .subscribe(
        (response: any) => {
          this.lstDeXuatFilter = response.ItemsFilter;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public baseFolder = SystemConstants.BASE_API;
  exportExcel() {
    this.busy = this._dataService
      .get(
        `/api/DeXuatApi/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThaiDinhMuc=${this.idTrangThaiDinhMuc}&filter=${this.filter}&idLoaiDeXuat=${this.idLoaiDeXuat}`
      )
      .subscribe(
        (response: any) => {
          this.lstDeXuatFilter = response.ItemsFilter;
          this._dataService
            .postFile(
              "/api/DeXuatApi/exportexceldexuat?title=" +
                this.title.replace(/ /g, "+").trim(),
              this.lstDeXuatFilter
            )
            .subscribe((response: any) => {
              var a = document.createElement("a");
              a.href = this.baseFolder + response;
              a.click();
              this._notificationService.printSuccessMessage(
                MessageContstants.XUATEXCEL_SUCCESS
              );
            });
        },
        (error) => this._dataService.handleError(error)
      );
  }

  @ViewChild("content") public content: ElementRef;
  exportPDF() {
    pdfMake.vfs = pdfFonts.pdfMake.vfs;
    const doc = new jsPDF();
    const pdfTable = this.content.nativeElement;
    var html = htmlToPdfmake(pdfTable.innerHTML);
    const documentDefinition = {
      content: html,
      widths: ["*"],
      pageOrientation: this.kieuPdf,
    };
    pdfMake.createPdf(documentDefinition).download(this.title + ".pdf");
  }
  public idKieuPdf: number = 1;
  public lstKieuPdf: any[] = [];
  loadKieuPdf() {
    this.lstKieuPdf.push({ id: 1, text: "Ngang" }, { id: 2, text: "Dọc" });
  }
  public kieuPdf: string = "landscape";
  selectKieuExport(event) {
    this.idKieuPdf = event.value;
    if (this.idKieuPdf == 1) {
      this.kieuPdf = "landscape";
    } else {
      this.kieuPdf = "portrait";
    }
  }
}

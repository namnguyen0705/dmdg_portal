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
declare var context: any;
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";
import { saveAs } from "file-saver";
import * as htmlToPdfmake from "html-to-pdfmake";
import { MessageContstants } from "../../../core/common/message.constants";

@Component({
  selector: "app-gia-nhan-cong",
  templateUrl: "./gia-nhan-cong.component.html",
  styleUrls: ["./gia-nhan-cong.component.css"],
})
export class GiaNhanCongComponent implements OnInit {
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("modalImport") public modalImport: ModalDirective;
  lstGiaNhanCong = [];
  giaNhanCong;
  idLoaiDinhMuc = 0;
  idTrangThaiGiaNhanCong = 0;
  entityGiaNhanCong;
  datepickerNgay = this._utilityService.datepickerOpts;
  NgayBanHanh: Date;
  HieuLuc: Date;
  flagView = false;
  lstCongViec = [];
  public datepickerTuNgay = this._utilityService.datepickerOptsTuNgay;
  public datepickerDenNgay = this._utilityService.datepickerOptsDenNgay;
  public TuNgay: Date = null;
  public DenNgay: Date = null;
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
    if (localStorage.getItem("congbo") != null) {
      this.idTrangThaiGiaNhanCong = 2;
    }
    localStorage.removeItem("congbo");
    this.loadGiaNhanCong();
    this.loadAllLoai();
    this.loadAllTrangThai();
    this.loadNamThangQuy();
    this.loadAllCoQuan();
    this.loadDonViBanHanh();
    this.loadKieuPdf();
  }

  lstNam = [];
  lstThangQuy = [];
  loadNamThangQuy() {
    for (var i = 1; i < 17; i++) {
      var text = "Tháng ";
      if (i > 12) {
        text = "Quý ";
      }
      this.lstThangQuy.push({ id: i, text: text + this.getQuy(i) });
    }
    var yearNow = new Date().getFullYear();
    for (var i = 1; i <= 41; i++) {
      this.lstNam.push({ id: 2000 + i, text: 2000 + i });
    }
  }
  getQuy(quy: any) {
    var reQuy = quy;
    switch (quy) {
      case 13: {
        reQuy = "I";
        break;
      }
      case 14: {
        reQuy = "II";
        break;
      }
      case 15: {
        reQuy = "III";
        break;
      }
      case 16: {
        reQuy = "V";
        break;
      }
      default: {
        break;
      }
    }
    return reQuy;
  }

  public lstDinhMucFilter: any[] = [];
  loadGiaNhanCong(num?: number) {
    let tuNgay = null;
    if (this.TuNgay != null) tuNgay = moment(this.TuNgay).format("DD/MM/YYYY");
    let denNgay = null;
    if (this.DenNgay != null)
      denNgay = moment(this.DenNgay).format("DD/MM/YYYY");
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        `/api/portaldxgianhancong/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiGiaNhanCong}&filter=${this.filter}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}`
      )
      .subscribe(
        (response: any) => {
          this.lstGiaNhanCong = response.Items;
          this.totalRow = response.TotalItems;
          this.lstGiaNhanCong.forEach((item) => {
            if (item.DuongDanFile)
              item.ListDuongDanFile = item.DuongDanFile.split(";").filter((x) =>
                x.endsWith(".xlsx")
              );
          });
          if (this.lstGiaNhanCong.length > 0) {
            this.lstGiaNhanCong[0].Checked = true;
            this.giaNhanCong = this.lstGiaNhanCong[0];
          } else {
            this.giaNhanCong = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public lstDonViBanHanh: any[] = [];
  loadDonViBanHanh() {
    this._dataService
      .get("/api/portaldxgianhancong/getallcoquanbanhanh")
      .subscribe((response: any) => {
        this.lstDonViBanHanh = response;
      });
  }

  getNameCoQuan(idCoQuan): any {
    let name;
    this.lstDonViBanHanh.forEach((x) => {
      if (x.IDTinh == idCoQuan) {
        name = x.Ten;
      }
    });
    return name;
  }

  lstLoaiDinhMuc = [];
  loadAllLoai() {
    this.lstLoaiDinhMuc = [];
    this._dataService.get("/api/portaldxgianhancong/GetAllLoai").subscribe(
      (res) => {
        if (res) {
          this.lstLoaiDinhMuc.push({ id: 0, text: "Chọn loại định mức" });
          res.forEach((item) => {
            this.lstLoaiDinhMuc.push({
              id: item.Id,
              text: item.TenLoaiDinhMuc,
            });
          });
        }
      },
      (error) => this._dataService.handleError(error)
    );
  }

  lstTrangThai = [];
  loadAllTrangThai() {
    this.lstTrangThai = [];
    this._dataService.get("/api/portaldxgianhancong/GetAllTrangThai").subscribe(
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

  lstCoQuanBanHanh = [];
  loadAllCoQuan() {
    this.lstCoQuanBanHanh = [];
    // this._dataService.get("/api/portaldxgianhancong/GetAllCoQuan").subscribe(
    //   (res) => {
    //     if (res) {
    //       this.lstCoQuanBanHanh.push({ id: 0, text: "Chọn cơ quan ban hành" });
    //       res.forEach((item) => {
    //         this.lstCoQuanBanHanh.push({ id: item.Id, text: item.TenCoQuan });
    //       });
    //     }
    //   },
    //   (error) => this._dataService.handleError(error)
    // );
    this._dataService.get(`/api/CongBoCSDLApi/GetCoquanbanhanh`).subscribe(
      (response: any) => {
        response.Items.forEach((element) => {
          this.lstCoQuanBanHanh.push({ id: element.IDTinh, text: element.Ten });
        });
        this.lstCoQuanBanHanh.unshift({ id: 0, text: "Chọn tỉnh/thành phố" });
      },
      (error) => this._dataService.handleError(error)
    );
  }
  clickDownload(url: any, filename: any) {
    saveAs(SystemConstants.BASE_API_CUC + url, filename);
  }
  lstHieuLuc = [];
  loadAllHieuLuc() {
    this.lstHieuLuc = [];
    this._dataService.get("/api/portaldxgianhancong/GetAllHieuLuc").subscribe(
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
    ChiPhiXayDung: "Chi phí xây dựng (chưa có thuế GTGT) (tỷ đồng)",
    ChiPhiThietBi: "Chi phí thiết bị (chưa có thuế GTGT) (tỷ đồng)",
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
  };
  columnIgnore = ["Id", "ParentId", "IdDinhMuc", "Order"];
  lstKeyCongViec = [];
  lstTypeCongViec = [];
  showEditDinhMuc(isView = false) {
    this.flagView = isView;
    this.busy = this._dataService
      .get("/api/portaldxgianhancong/getbyid/" + this.giaNhanCong.Id)
      .subscribe((res) => {
        if (res) {
          this.entityGiaNhanCong = res.DinhMuc;
          if (
            this.entityGiaNhanCong.DuongDanFile != null &&
            this.entityGiaNhanCong.DuongDanFile != ""
          ) {
            this.entityGiaNhanCong.TenTapTin =
              this.entityGiaNhanCong.DuongDanFile.split("\\")
                .pop()
                .split("/")
                .pop();
            this.setDuongDanFile(this.entityGiaNhanCong.DuongDanFile);
          }
          this.lstCongViec = res.CongViecs;
          if (this.entityGiaNhanCong.NgayBanHanh != null) {
            this.NgayBanHanh = new Date(this.entityGiaNhanCong.NgayBanHanh);
          }
          if (this.entityGiaNhanCong.HieuLuc != null) {
            this.HieuLuc = new Date(this.entityGiaNhanCong.HieuLuc);
          }
          // this.idTrangThaiGiaNhanCong = this.entityGiaNhanCong.IdTrangThai;
          // if (this.lstCongViec.length > 0) {
          //   const keys = Object.keys(this.lstCongViec[0]).filter(x => !this.columnIgnore.includes(x));
          //   this.lstColumnCongViec = [];
          //   this.lstKeyCongViec = [];
          //   for (const key of keys) {
          //     this.lstColumnCongViec.push(this.columnNameCongViec[key]);
          //     this.lstKeyCongViec.push(key);
          //   }
          // }
          this.loadListKeyCongViec(this.entityGiaNhanCong.IdLoaiDinhMuc);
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
    if (this.giaNhanCong && this.giaNhanCong.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => {
          this._dataService
            .delete(
              "/api/portaldxgianhancong/delete",
              "id",
              this.giaNhanCong.Id
            )
            .subscribe((res) => {
              if (res) {
                this._notificationService.printSuccessMessage(
                  MessageContstants.DELETED_OK_MSG
                );
                this.loadGiaNhanCong();
              }
            });
        }
      );
    }
  }

  ClickRow(event) {
    this.lstGiaNhanCong.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.giaNhanCong = event;
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadGiaNhanCong();
  }

  saveChange(form: NgForm) {
    if (!isNumber(this.entityGiaNhanCong.IdCoQuanBanHanh))
      this.entityGiaNhanCong.IdCoQuanBanHanh = parseInt(
        this.entityGiaNhanCong.IdCoQuanBanHanh
      );
    if (this.NgayBanHanh != null) {
      this.entityGiaNhanCong.NgayBanHanh = moment(this.NgayBanHanh).format(
        "DD/MM/YYYY"
      );
    } else {
      this.entityGiaNhanCong.NgayBanHanh = null;
    }
    if (this.HieuLuc != null) {
      this.entityGiaNhanCong.HieuLuc = moment(this.HieuLuc).format(
        "DD/MM/YYYY"
      );
    } else {
      this.entityGiaNhanCong.HieuLuc = null;
    }
    if (this.giaNhanCong && this.giaNhanCong.Id) {
      const entity = this.entityGiaNhanCong;
      entity.CongViecDinhMucs = this.lstCongViec.filter(
        (x) => !CommonFunc.isEmptyCongViec(x)
      );
      this._dataService
        .post("/api/portaldxgianhancong/update", entity)
        .subscribe((res) => {
          this._notificationService.printSuccessMessage(
            "Cập nhật định mức thành công"
          );
          this.loadGiaNhanCong();
        });
    }
  }

  DuaVaoThamKhao() {
    if (this.entityGiaNhanCong && this.entityGiaNhanCong.Id) {
      const entity = this.entityGiaNhanCong;
      this.busy = this._dataService
        .post("/api/portaldxgianhancong/thamkhao", JSON.stringify(entity))
        .subscribe((res) => {
          this._notificationService.printSuccessMessage(
            "Đưa vào dữ liệu tham khảo thành công"
          );
          this.loadGiaNhanCong();
          this.modalAddEdit.hide();
        });
    }
  }

  onChangeLoai(event) {
    this.idLoaiDinhMuc = event.value;
    this.pageIndex = 1;
    this.loadGiaNhanCong();
  }

  onChangeTrangThai(event) {
    this.idTrangThaiGiaNhanCong = event.value;
    this.pageIndex = 1;
    this.loadGiaNhanCong();
  }

  ImportExcel(item) {
    const entity = {
      IdDinhMuc: this.dinhMucImport.Id,
      Portal_FileDeXuat: item,
    };
    this._dataService
      .post(`/api/portaldxgianhancong/ImportExcel`, entity)
      .subscribe((res) => {
        if (res == "Ok") {
          this.giaNhanCong.DaImportFile = true;
          this._notificationService.printSuccessMessage(
            "Import dữ liệu thành công"
          );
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
        `/api/portaldxgianhancong/UploadFile/${this.entityGiaNhanCong.Id}`,
        null,
        file
      )
      .then((res) => {
        if (res["success"]) {
          this.entityGiaNhanCong.ListFile.push(...res["ListFile"]);
          this._notificationService.printSuccessMessage(
            "Upload file thành công"
          );
        } else {
          this._notificationService.printErrorMessage(res.toString());
        }
      });
  }

  deleteFile(item, giaNhanCong) {
    this._dataService
      .deleteByUrl(
        `/api/portaldxgianhancong/DeleteFile?idDinhMuc=${this.entityGiaNhanCong.Id}&id=${item.Id}`
      )
      .subscribe((res) => {
        if (res != "Ok") {
          this._notificationService.printErrorMessage(res);
        } else {
          this.entityGiaNhanCong.ListFile.splice(
            this.entityGiaNhanCong.ListFile.indexOf(item),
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

  loadListKeyCongViec(loaiDinhMuc) {
    $("#idTapTin").empty();
    var temp = "<tr>";
    if (loaiDinhMuc == 1) {
      this.lstKeyCongViec = [
        "MaHieu",
        "LoaiCongTrinh",
        "NhomCongTrinh",
        "HangMucBoPhanKetCau",
        "CongTacXayDung",
        "CongNghe",
        "ThongSoKyThuat",
        "DonViTinh",
        "VatLieuXayDung",
        "DonVi",
        "KhoiLuong",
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
    } else if (loaiDinhMuc == 2) {
      this.lstKeyCongViec = [
        "MaHieu",
        "LoaiCongTrinh",
        "NhomCongTrinh",
        "HangMucBoPhanKetCau",
        "CongTacXayDung",
        "CongNghe",
        "ThongSoKyThuat",
        "DonViTinh",
        "NhanCong",
        "DonVi",
        "KhoiLuong",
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
    } else if (loaiDinhMuc == 3) {
      this.lstKeyCongViec = [
        "MaHieu",
        "LoaiCongTrinh",
        "NhomCongTrinh",
        "HangMucBoPhanKetCau",
        "CongTacXayDung",
        "CongNghe",
        "ThongSoKyThuat",
        "DonViTinh",
        "MayThiBiThiCongSuDung",
        "DonVi",
        "KhoiLuong",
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
    } else if (loaiDinhMuc == 4) {
      this.lstKeyCongViec = [
        "MaHieu",
        "LoaiCongTrinh",
        "NhomCongTrinh",
        "HangMucBoPhanKetCau",
        "CongTacXayDung",
        "CongNghe",
        "ThongSoKyThuat",
        "DonViTinh",
        "ThanhPhanHaoPhi",
        "DonVi",
        "KhoiLuong",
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
    } else if (loaiDinhMuc == 5) {
      this.lstKeyCongViec = [
        "TenDinhMuc",
        "LoaiCongTrinh",
        "CapCongTrinh",
        "ChiPhiXayDung",
        "DinhMucChiPhiTheoCPXD",
        "ChiPhiXayDung1",
        "DinhMucChiPhiTheoCPTB",
        "GiaTriTuyetDoi",
        "HeSoThu1",
        "HeSoThu2",
        "HeSoThuN",
      ];
      this.lstTypeCongViec = [
        "text",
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
    } else if (loaiDinhMuc == 6) {
      this.lstKeyCongViec = [
        "TenDinhMuc",
        "LoaiCongTrinh",
        "ChiPhiXayDungVaThietBi",
        "ChiPhiXayDung",
        "ChiPhiThietBi",
        "DinhMucChiPhi",
        "HeSoDieuChinh",
      ];
      this.lstTypeCongViec = [
        "text",
        "text",
        "number",
        "number",
        "number",
        "number",
        "number",
      ];
    }

    this.lstColumnCongViec = [];
    for (const item of this.lstKeyCongViec) {
      this.lstColumnCongViec.push(this.columnNameCongViec[item]);
    }
  }
  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  showModalPdf() {
    this.pageIndex = 1;
    this._dataService
      .get(
        `/api/portaldxgianhancong/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiGiaNhanCong}&filter=${this.filter}`
      )
      .subscribe(
        (response: any) => {
          this.lstDinhMucFilter = response.ItemsFilter;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public baseFolder = SystemConstants.BASE_API;
  exportExcel() {
    this.busy = this._dataService
      .get(
        `/api/portaldxgianhancong/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiGiaNhanCong}&filter=${this.filter}`
      )
      .subscribe(
        (response: any) => {
          this.lstDinhMucFilter = response.ItemsFilter;
          this._dataService
            .postFile(
              "/api/portaldxgianhancong/exportexceldexuatdinhmuc",
              this.lstDinhMucFilter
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
    pdfMake.createPdf(documentDefinition).download("dinhmuc.pdf");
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
  getNameFile(name: string) {
    if (name != null && name != "") {
      let index = name.lastIndexOf("/");
      let newName = name.slice(index + 1, name.length);
      return newName;
    }
  }
  download(duongdan: string, ten: string) {
    let href = this.baseFolder + duongdan;
    saveAs(href, ten);
  }
}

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
  selector: "app-chi-so-gia",
  templateUrl: "./chi-so-gia.component.html",
  styleUrls: ["./chi-so-gia.component.css"],
})
export class ChiSoGiaComponent implements OnInit {
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("modalImport") public modalImport: ModalDirective;
  lstChiSoGia = [];
  chiSoGia;
  idLoaiDinhMuc = 0;
  idTrangThaiChiSoGia = 0;
  entityChiSoGia;
  datepickerNgay = this._utilityService.datepickerOpts;
  NgayBanHanh: Date;
  HieuLuc: Date;
  flagView = false;
  lstCongViec = [];
  public lstTrangThai: any[] = [];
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
      this.idTrangThaiChiSoGia = 2;
    }
    localStorage.removeItem("congbo");

    this.lstTrangThai.push({ id: 0, text: "Chọn trạng thái" });
    this.lstTrangThai.push({ id: 1, text: "Tham khảo" });
    this.lstTrangThai.push({ id: 2, text: "Đề xuất" });
    this.loadChiSoGia();
    this.loadAllHieuLuc();
    this.loadAllCoQuan();
    this.loadDonViBanHanh();
    this.loadKieuPdf();
  }

  public lstChiSoGiaFilter: any[] = [];
  loadChiSoGia(num?: number) {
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
        `/api/portaldxchisogia/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiChiSoGia}&filter=${this.filter}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}`
      )
      .subscribe(
        (response: any) => {
          this.lstChiSoGia = response.Items;
          this.totalRow = response.TotalItems;
          this.lstChiSoGia.forEach((item) => {
            if (item.DuongDanFile)
              item.ListDuongDanFile = item.DuongDanFile.split(";").filter((x) =>
                x.endsWith(".xlsx")
              );
          });
          if (this.lstChiSoGia.length > 0) {
            this.lstChiSoGia[0].Checked = true;
            this.chiSoGia = this.lstChiSoGia[0];
          } else {
            this.chiSoGia = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public lstDonViBanHanh: any[] = [];
  loadDonViBanHanh() {
    this._dataService
      .get("/api/portaldxchisogia/getallcoquanbanhanh")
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

  lstCoQuanBanHanh = [];
  loadAllCoQuan() {
    this.lstCoQuanBanHanh = [];
    this._dataService.get(`/api/CongBoCSDLApi/GetCoquanbanhanh`).subscribe(
      (response: any) => {
        console.log(response);
        response.Items.forEach((element) => {
          this.lstCoQuanBanHanh.push({ id: element.IDTinh, text: element.Ten });
        });
        this.lstCoQuanBanHanh.unshift({ id: 0, text: "Chọn tỉnh/thành phố" });
      },
      (error) => this._dataService.handleError(error)
    );
  }
  clickDownload(url: any, filename: any) {
    debugger;
    saveAs(SystemConstants.BASE_API_CUC + url, filename);
  }
  lstHieuLuc = [];
  loadAllHieuLuc() {
    this.lstHieuLuc = [];
    this._dataService.get("/api/portaldxchisogia/GetAllHieuLuc").subscribe(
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
      .get("/api/portaldxchisogia/getbyid/" + this.chiSoGia.Id)
      .subscribe((res) => {
        if (res) {
          this.entityChiSoGia = res.DinhMuc;
          if (
            this.entityChiSoGia.DuongDanFile != null &&
            this.entityChiSoGia.DuongDanFile != ""
          ) {
            this.entityChiSoGia.TenTapTin =
              this.entityChiSoGia.DuongDanFile.split("\\")
                .pop()
                .split("/")
                .pop();
            this.setDuongDanFile(this.entityChiSoGia.DuongDanFile);
          }
          this.lstCongViec = res.CongViecs;
          if (this.entityChiSoGia.NgayBanHanh != null) {
            this.NgayBanHanh = new Date(this.entityChiSoGia.NgayBanHanh);
          }
          if (this.entityChiSoGia.HieuLuc != null) {
            this.HieuLuc = new Date(this.entityChiSoGia.HieuLuc);
          }
          this.loadListKeyCongViec(this.entityChiSoGia.IdLoaiDinhMuc);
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
    if (this.chiSoGia && this.chiSoGia.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => {
          this._dataService
            .delete("/api/portaldxchisogia/delete", "id", this.chiSoGia.Id)
            .subscribe((res) => {
              if (res) {
                this._notificationService.printSuccessMessage(
                  MessageContstants.DELETED_OK_MSG
                );
                this.loadChiSoGia();
              }
            });
        }
      );
    }
  }

  ClickRow(event) {
    this.lstChiSoGia.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.chiSoGia = event;
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadChiSoGia();
  }

  saveChange(form: NgForm) {
    if (!isNumber(this.entityChiSoGia.IdCoQuanBanHanh))
      this.entityChiSoGia.IdCoQuanBanHanh = parseInt(
        this.entityChiSoGia.IdCoQuanBanHanh
      );
    if (this.NgayBanHanh != null) {
      this.entityChiSoGia.NgayBanHanh = moment(this.NgayBanHanh).format(
        "DD/MM/YYYY"
      );
    } else {
      this.entityChiSoGia.NgayBanHanh = null;
    }
    if (this.HieuLuc != null) {
      this.entityChiSoGia.HieuLuc = moment(this.HieuLuc).format("DD/MM/YYYY");
    } else {
      this.entityChiSoGia.HieuLuc = null;
    }
    if (this.chiSoGia && this.chiSoGia.Id) {
      const entity = this.entityChiSoGia;
      entity.CongViecDinhMucs = this.lstCongViec.filter(
        (x) => !CommonFunc.isEmptyCongViec(x)
      );
      this._dataService
        .post("/api/portaldxchisogia/update", entity)
        .subscribe((res) => {
          this._notificationService.printSuccessMessage(
            "Cập nhật định mức thành công"
          );
          this.loadChiSoGia();
          this.modalAddEdit.hide();
        });
    }
  }

  DuaVaoThamKhao() {
    if (this.entityChiSoGia && this.entityChiSoGia.Id) {
      const entity = this.entityChiSoGia;
      this.busy = this._dataService
        .post("/api/portaldxchisogia/thamkhao", JSON.stringify(entity))
        .subscribe((res) => {
          this._notificationService.printSuccessMessage(
            "Đưa vào dữ liệu tham khảo thành công"
          );
          this.loadChiSoGia();
          this.modalAddEdit.hide();
        });
    }
  }

  onChangeLoai(event) {
    this.idLoaiDinhMuc = event.value;
    this.pageIndex = 1;
    this.loadChiSoGia();
  }

  onChangeTrangThai(event) {
    this.idTrangThaiChiSoGia = event.value;
    this.pageIndex = 1;
    this.loadChiSoGia();
  }

  ImportExcel(item) {
    const entity = {
      IdDinhMuc: this.dinhMucImport.Id,
      Portal_FileDeXuat: item,
    };
    this._dataService
      .post(`/api/portaldxchisogia/ImportExcel`, entity)
      .subscribe((res) => {
        if (res == "Ok") {
          this.chiSoGia.DaImportFile = true;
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
        `/api/portaldxchisogia/UploadFile/${this.entityChiSoGia.Id}`,
        null,
        file
      )
      .then((res) => {
        if (res["success"]) {
          this.entityChiSoGia.ListFile.push(...res["ListFile"]);
          this._notificationService.printSuccessMessage(
            "Upload file thành công"
          );
        } else {
          this._notificationService.printErrorMessage(res.toString());
        }
      });
  }

  deleteFile(item, chiSoGia) {
    this._dataService
      .deleteByUrl(
        `/api/portaldxchisogia/DeleteFile?idDinhMuc=${this.entityChiSoGia.Id}&id=${item.Id}`
      )
      .subscribe((res) => {
        if (res != "Ok") {
          this._notificationService.printErrorMessage(res);
        } else {
          this.entityChiSoGia.ListFile.splice(
            this.entityChiSoGia.ListFile.indexOf(item),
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
        `/api/portaldxchisogia/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiChiSoGia}&filter=${this.filter}`
      )
      .subscribe(
        (response: any) => {
          this.lstChiSoGiaFilter = response.ItemsFilter;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public baseFolder = SystemConstants.BASE_API;
  exportExcel() {
    this.busy = this._dataService
      .get(
        `/api/portaldxchisogia/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiChiSoGia}&filter=${this.filter}`
      )
      .subscribe(
        (response: any) => {
          this.lstChiSoGiaFilter = response.ItemsFilter;
          this._dataService
            .postFile(
              "/api/portaldxchisogia/exportexceldexuatdinhmuc",
              this.lstChiSoGiaFilter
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

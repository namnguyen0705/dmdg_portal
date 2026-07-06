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
import { getFullYear } from "ngx-bootstrap/chronos/utils/date-getters";

@Component({
  selector: "app-gia-vat-lieu",
  templateUrl: "./gia-vat-lieu.component.html",
  styleUrls: ["./gia-vat-lieu.component.css"],
})
export class GiaVatLieuComponent implements OnInit {
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("modalImport") public modalImport: ModalDirective;
  lstGiaVatLieu = [];
  giaVatLieu;
  idLoaiDinhMuc = 0;
  idTrangThaiGiaVatLieu = 0;
  entityGiaVatLieu;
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
  ngAfterViewInit(): void {}

  ngOnInit() {
    if (localStorage.getItem("congbo") != null) {
      this.idTrangThaiGiaVatLieu = 2;
    }
    localStorage.removeItem("congbo");
    this.loadGiaVatLieu();
    this.loadNamThangQuy();
    this.loadAllTrangThai();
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

  public lstDinhMucFilter: any[] = [];
  loadGiaVatLieu(num?: number) {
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
        `/api/portaldxgiavatlieu/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiGiaVatLieu}&filter=${this.filter}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}`
      )
      .subscribe(
        (response: any) => {
          this.lstGiaVatLieu = response.Items;
          this.totalRow = response.TotalItems;
          this.lstGiaVatLieu.forEach((item) => {
            if (item.DuongDanFile)
              item.ListDuongDanFile = item.DuongDanFile.split(";").filter((x) =>
                x.endsWith(".xlsx")
              );
          });
          if (this.lstGiaVatLieu.length > 0) {
            this.lstGiaVatLieu[0].Checked = true;
            this.giaVatLieu = this.lstGiaVatLieu[0];
          } else {
            this.giaVatLieu = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public lstDonViBanHanh: any[] = [];
  loadDonViBanHanh() {
    this._dataService
      .get("/api/portaldxgiavatlieu/getallcoquanbanhanh")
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

  lstTrangThai = [];
  loadAllTrangThai() {
    this.lstTrangThai = [];
    this._dataService.get("/api/portaldxgiavatlieu/GetAllTrangThai").subscribe(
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
    this._dataService.get("/api/portaldxgiavatlieu/GetAllHieuLuc").subscribe(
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

  showEditDinhMuc(isView = false) {
    this.flagView = isView;
    this.busy = this._dataService
      .get("/api/portaldxgiavatlieu/getbyid/" + this.giaVatLieu.Id)
      .subscribe((res) => {
        console.log(res);
        if (res) {
          this.entityGiaVatLieu = res.DinhMuc;
          if (
            this.entityGiaVatLieu.DuongDanFile != null &&
            this.entityGiaVatLieu.DuongDanFile != ""
          ) {
            this.entityGiaVatLieu.TenTapTin =
              this.entityGiaVatLieu.DuongDanFile.split("\\")
                .pop()
                .split("/")
                .pop();
            this.setDuongDanFile(this.entityGiaVatLieu.DuongDanFile);
          }
          this.lstCongViec = res.CongViecs;
          if (this.entityGiaVatLieu.NgayBanHanh != null) {
            this.NgayBanHanh = new Date(this.entityGiaVatLieu.NgayBanHanh);
          }
          if (this.entityGiaVatLieu.HieuLuc != null) {
            this.HieuLuc = new Date(this.entityGiaVatLieu.HieuLuc);
          }
          this.modalAddEdit.show();
        }
      });
  }

  lstDuongDanFile = [];
  private setDuongDanFile(duongDanFile: string) {
    this.lstDuongDanFile = [];
    if (duongDanFile) {
      const arr = duongDanFile.split(";");
      this.lstDuongDanFile = arr;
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
  deleteDinhMuc() {
    if (this.giaVatLieu && this.giaVatLieu.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => {
          this._dataService
            .delete("/api/portaldxgiavatlieu/delete", "id", this.giaVatLieu.Id)
            .subscribe((res) => {
              if (res) {
                this._notificationService.printSuccessMessage(
                  MessageContstants.DELETED_OK_MSG
                );
                this.loadGiaVatLieu();
              }
            });
        }
      );
    }
  }

  ClickRow(event) {
    this.lstGiaVatLieu.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.giaVatLieu = event;
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadGiaVatLieu();
  }

  saveChange(form: NgForm) {
    if (!isNumber(this.entityGiaVatLieu.IdCoQuanBanHanh))
      this.entityGiaVatLieu.IdCoQuanBanHanh = parseInt(
        this.entityGiaVatLieu.IdCoQuanBanHanh
      );
    if (this.NgayBanHanh != null) {
      this.entityGiaVatLieu.NgayBanHanh = moment(this.NgayBanHanh).format(
        "DD/MM/YYYY"
      );
    } else {
      this.entityGiaVatLieu.NgayBanHanh = null;
    }
    if (this.HieuLuc != null) {
      this.entityGiaVatLieu.HieuLuc = moment(this.HieuLuc).format("DD/MM/YYYY");
    } else {
      this.entityGiaVatLieu.HieuLuc = null;
    }
    if (this.giaVatLieu && this.giaVatLieu.Id) {
      const entity = this.entityGiaVatLieu;
      entity.CongViecDinhMucs = this.lstCongViec.filter(
        (x) => !CommonFunc.isEmptyCongViec(x)
      );
      this._dataService
        .post("/api/portaldxgiavatlieu/update", entity)
        .subscribe((res) => {
          this._notificationService.printSuccessMessage(
            "Cập nhật định mức thành công"
          );
          this.loadGiaVatLieu();
          // this.modalAddEdit.hide();
        });
    }
  }

  DuaVaoThamKhao() {
    if (this.entityGiaVatLieu && this.entityGiaVatLieu.Id) {
      const entity = this.entityGiaVatLieu;
      this.busy = this._dataService
        .post("/api/portaldxgiavatlieu/thamkhao", JSON.stringify(entity))
        .subscribe((res) => {
          this._notificationService.printSuccessMessage(
            "Đưa vào dữ liệu tham khảo thành công"
          );
          this.loadGiaVatLieu();
          this.modalAddEdit.hide();
        });
    }
  }

  onChangeLoai(event) {
    this.idLoaiDinhMuc = event.value;
    this.pageIndex = 1;
    this.loadGiaVatLieu();
  }

  onChangeTrangThai(event) {
    this.idTrangThaiGiaVatLieu = event.value;
    this.pageIndex = 1;
    this.loadGiaVatLieu();
  }

  ImportExcel(item) {
    const entity = {
      IdDinhMuc: this.dinhMucImport.Id,
      Portal_FileDeXuat: item,
    };
    this._dataService
      .post(`/api/portaldxgiavatlieu/ImportExcel`, entity)
      .subscribe((res) => {
        if (res == "Ok") {
          this.giaVatLieu.DaImportFile = true;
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
        `/api/portaldxgiavatlieu/UploadFile/${this.entityGiaVatLieu.Id}`,
        null,
        file
      )
      .then((res) => {
        if (res["success"]) {
          this.entityGiaVatLieu.ListFile.push(...res["ListFile"]);
          this._notificationService.printSuccessMessage(
            "Upload file thành công"
          );
        } else {
          this._notificationService.printErrorMessage(res.toString());
        }
      });
  }

  deleteFile(item, giaVatLieu) {
    this._dataService
      .deleteByUrl(
        `/api/portaldxgiavatlieu/DeleteFile?idDinhMuc=${this.entityGiaVatLieu.Id}&id=${item.Id}`
      )
      .subscribe((res) => {
        if (res != "Ok") {
          this._notificationService.printErrorMessage(res);
        } else {
          this.entityGiaVatLieu.ListFile.splice(
            this.entityGiaVatLieu.ListFile.indexOf(item),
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

  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  showModalPdf() {
    this.pageIndex = 1;
    this._dataService
      .get(
        `/api/portaldxgiavatlieu/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiGiaVatLieu}&filter=${this.filter}`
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
        `/api/portaldxgiavatlieu/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiGiaVatLieu}&filter=${this.filter}`
      )
      .subscribe(
        (response: any) => {
          this.lstDinhMucFilter = response.ItemsFilter;
          this._dataService
            .postFile(
              "/api/portaldxgiavatlieu/exportexceldexuatdinhmuc",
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

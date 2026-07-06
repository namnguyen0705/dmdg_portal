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
  selector: "app-don-gia",
  templateUrl: "./don-gia.component.html",
  styleUrls: ["./don-gia.component.css"],
})
export class DonGiaComponent implements OnInit {
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("modalImport") public modalImport: ModalDirective;
  lstDonGia = [];
  donGia;
  idLoaiDonGia = 0;
  idTrangThaiDonGia = 0;
  entityDonGia;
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
    private _uploadService: UploadService
  ) {}
  ngAfterViewInit(): void {}
  ngOnInit() {
    if (localStorage.getItem("congbo") != null) {
      this.idTrangThaiDonGia = 2;
    }
    localStorage.removeItem("congbo");
    this.loaddonGia();
    this.loadAllTrangThai();
    this.loadAllHieuLuc();
    this.loadAllCoQuan();
    this.loadDonViBanHanh();
    this.loadKieuPdf();
  }

  public lstDinhMucFilter: any[] = [];
  loaddonGia(num?: number) {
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
        `/api/portaldxdongia/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiDonGia}&filter=${this.filter}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}`
      )
      .subscribe(
        (response: any) => {
          console.log(response);
          this.lstDonGia = response.Items;
          this.totalRow = response.TotalItems;
          this.lstDonGia.forEach((item) => {
            if (item.DuongDanFile)
              item.ListDuongDanFile = item.DuongDanFile.split(";").filter((x) =>
                x.endsWith(".xlsx")
              );
          });
          if (this.lstDonGia.length > 0) {
            this.lstDonGia[0].Checked = true;
            this.donGia = this.lstDonGia[0];
          } else {
            this.donGia = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public lstDonViBanHanh: any[] = [];
  loadDonViBanHanh() {
    this._dataService
      .get("/api/portaldxdongia/getallcoquanbanhanh")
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
    this._dataService.get("/api/portaldxdongia/GetAllTrangThai").subscribe(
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
    this._dataService.get("/api/portaldxdongia/GetAllHieuLuc").subscribe(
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
      .get("/api/portaldxdongia/getbyid/" + this.donGia.Id)
      .subscribe((res) => {
        if (res) {
          this.entityDonGia = res.DinhMuc;
          if (
            this.entityDonGia.DuongDanFile != null &&
            this.entityDonGia.DuongDanFile != ""
          ) {
            this.entityDonGia.TenTapTin = this.entityDonGia.DuongDanFile.split(
              "\\"
            )
              .pop()
              .split("/")
              .pop();
            this.setDuongDanFile(this.entityDonGia.DuongDanFile);
          }
          this.lstCongViec = res.CongViecs;
          if (this.entityDonGia.NgayBanHanh != null) {
            this.NgayBanHanh = new Date(this.entityDonGia.NgayBanHanh);
          }
          if (this.entityDonGia.HieuLuc != null) {
            this.HieuLuc = new Date(this.entityDonGia.HieuLuc);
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

  deleteDinhMuc() {
    if (this.donGia && this.donGia.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => {
          this._dataService
            .delete("/api/portaldxdongia/delete", "id", this.donGia.Id)
            .subscribe((res) => {
              if (res) {
                this._notificationService.printSuccessMessage(
                  MessageContstants.DELETED_OK_MSG
                );
                this.loaddonGia();
              }
            });
        }
      );
    }
  }

  ClickRow(event) {
    this.lstDonGia.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.donGia = event;
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loaddonGia();
  }

  saveChange(form: NgForm) {
    if (this.donGia && this.donGia.Id) {
      if (!isNumber(this.entityDonGia.IdCoQuanBanHanh)) {
        this.entityDonGia.IdCoQuanBanHanh = parseInt(
          this.entityDonGia.IdCoQuanBanHanh
        );
      }
      if (this.NgayBanHanh != null) {
        this.entityDonGia.NgayBanHanh = moment(this.NgayBanHanh).format(
          "DD/MM/YYYY"
        );
      }
      if (this.HieuLuc != null) {
        this.entityDonGia.HieuLuc = moment(this.HieuLuc).format("DD/MM/YYYY");
      }
      const entity = this.entityDonGia;
      this.busy = this._dataService
        .post("/api/portaldxdongia/update", JSON.stringify(entity))
        .subscribe((res) => {
          this._notificationService.printSuccessMessage(
            "Cập nhật đơn giá thành công"
          );
          this.loaddonGia();
          this.modalAddEdit.hide();
        });
    }
  }
  DuaVaoThamKhao() {
    if (this.donGia && this.donGia.Id) {
      const entity = this.entityDonGia;
      this.busy = this._dataService
        .post("/api/portaldxdongia/thamkhao", JSON.stringify(entity))
        .subscribe((res) => {
          this._notificationService.printSuccessMessage(
            "Đưa vào dữ liệu tham khảo thành công"
          );
          this.loaddonGia();
          this.modalAddEdit.hide();
        });
    }
  }

  onChangeLoai(event) {
    this.idLoaiDonGia = event.value;
    this.pageIndex = 1;
    this.loaddonGia();
  }

  onChangeTrangThai(event) {
    this.idTrangThaiDonGia = event.value;
    this.pageIndex = 1;
    this.loaddonGia();
  }

  ImportExcel(item) {
    const entity = {
      IdDinhMuc: this.dinhMucImport.Id,
      Portal_FileDeXuat: item,
    };
    this._dataService
      .post(`/api/portaldxdongia/ImportExcel`, entity)
      .subscribe((res) => {
        if (res == "Ok") {
          this.donGia.DaImportFile = true;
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
        `/api/portaldxdongia/UploadFile/${this.entityDonGia.Id}`,
        null,
        file
      )
      .then((res) => {
        if (res["success"]) {
          this.entityDonGia.ListFile.push(...res["ListFile"]);
          this._notificationService.printSuccessMessage(
            "Upload file thành công"
          );
        } else {
          this._notificationService.printErrorMessage(res.toString());
        }
      });
  }

  deleteFile(item, donGia) {
    this._dataService
      .deleteByUrl(
        `/api/portaldxdongia/DeleteFile?idDinhMuc=${this.entityDonGia.Id}&id=${item.Id}`
      )
      .subscribe((res) => {
        if (res != "Ok") {
          this._notificationService.printErrorMessage(res);
        } else {
          this.entityDonGia.ListFile.splice(
            this.entityDonGia.ListFile.indexOf(item),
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
    debugger;
    this.dinhMucImport = item;
  }

  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  showModalPdf() {
    this.pageIndex = 1;
    this._dataService
      .get(
        `/api/portaldxdongia/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiDonGia}&filter=${this.filter}`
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
        `/api/portaldxdongia/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiDonGia}&filter=${this.filter}`
      )
      .subscribe(
        (response: any) => {
          this.lstDinhMucFilter = response.ItemsFilter;
          this._dataService
            .postFile(
              "/api/portaldxdongia/exportexceldexuatdinhmuc",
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

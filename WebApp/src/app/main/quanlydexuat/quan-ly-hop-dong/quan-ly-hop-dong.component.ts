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
  selector: "app-quan-ly-hop-dong",
  templateUrl: "./quan-ly-hop-dong.component.html",
  styleUrls: ["./quan-ly-hop-dong.component.css"],
})
export class QuanLyHopDongComponent implements OnInit {
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("modalImport") public modalImport: ModalDirective;
  lstHopDongXayDung = [];
  hopDongXayDung;
  idLoaiDinhMuc = 0;
  idTrangThaiHopDongXayDung = 0;
  entityHopDongXayDung;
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

  ngOnInit() {
    if (localStorage.getItem("congbo") != null) {
      this.idTrangThaiHopDongXayDung = 2;
    }
    localStorage.removeItem("congbo");

    this.lstTrangThai.push({ id: 0, text: "Chọn trạng thái" });
    this.lstTrangThai.push({ id: 1, text: "Tham khảo" });
    this.lstTrangThai.push({ id: 2, text: "Đề xuất" });
    this.loadHopDongXayDung();
    this.loadAllHieuLuc();
    this.loadAllCoQuan();
    this.loadDonViBanHanh();
    this.loadKieuPdf();
  }

  public lstHopDongFilter: any[] = [];
  loadHopDongXayDung(num?: number) {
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
        `/api/portaldxhopdongxaydung/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiHopDongXayDung}&filter=${this.filter}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}`
      )
      .subscribe(
        (response: any) => {
          this.lstHopDongXayDung = response.Items;
          this.totalRow = response.TotalItems;
          this.lstHopDongXayDung.forEach((item) => {
            if (item.DuongDanFile)
              item.ListDuongDanFile = item.DuongDanFile.split(";").filter((x) =>
                x.endsWith(".xlsx")
              );
          });
          if (this.lstHopDongXayDung.length > 0) {
            this.lstHopDongXayDung[0].Checked = true;
            this.hopDongXayDung = this.lstHopDongXayDung[0];
          } else {
            this.hopDongXayDung = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public lstDonViBanHanh: any[] = [];
  loadDonViBanHanh() {
    this._dataService
      .get("/api/portaldxhopdongxaydung/getallcoquanbanhanh")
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
    saveAs(SystemConstants.BASE_API_CUC + url, filename);
  }
  lstHieuLuc = [];
  loadAllHieuLuc() {
    this.lstHieuLuc = [];
    this._dataService
      .get("/api/portaldxhopdongxaydung/GetAllHieuLuc")
      .subscribe(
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
      .get("/api/portaldxhopdongxaydung/getbyid/" + this.hopDongXayDung.Id)
      .subscribe((res) => {
        if (res) {
          this.entityHopDongXayDung = res.DinhMuc;
          if (
            this.entityHopDongXayDung.DuongDanFile != null &&
            this.entityHopDongXayDung.DuongDanFile != ""
          ) {
            this.entityHopDongXayDung.TenTapTin =
              this.entityHopDongXayDung.DuongDanFile.split("\\")
                .pop()
                .split("/")
                .pop();
            this.setDuongDanFile(this.entityHopDongXayDung.DuongDanFile);
          }
          this.lstCongViec = res.CongViecs;
          if (this.entityHopDongXayDung.NgayBanHanh != null) {
            this.NgayBanHanh = new Date(this.entityHopDongXayDung.NgayBanHanh);
          }
          if (this.entityHopDongXayDung.HieuLuc != null) {
            this.HieuLuc = new Date(this.entityHopDongXayDung.HieuLuc);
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
    if (this.hopDongXayDung && this.hopDongXayDung.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => {
          this._dataService
            .delete(
              "/api/portaldxhopdongxaydung/delete",
              "id",
              this.hopDongXayDung.Id
            )
            .subscribe((res) => {
              if (res) {
                this._notificationService.printSuccessMessage(
                  MessageContstants.DELETED_OK_MSG
                );
                this.loadHopDongXayDung();
              }
            });
        }
      );
    }
  }

  ClickRow(event) {
    this.lstHopDongXayDung.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.hopDongXayDung = event;
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadHopDongXayDung();
  }

  saveChange(form: NgForm) {
    if (!isNumber(this.entityHopDongXayDung.IdCoQuanBanHanh))
      this.entityHopDongXayDung.IdCoQuanBanHanh = parseInt(
        this.entityHopDongXayDung.IdCoQuanBanHanh
      );
    if (this.NgayBanHanh != null) {
      this.entityHopDongXayDung.NgayBanHanh = moment(this.NgayBanHanh).format(
        "DD/MM/YYYY"
      );
    } else {
      this.entityHopDongXayDung.NgayBanHanh = null;
    }
    if (this.HieuLuc != null) {
      this.entityHopDongXayDung.HieuLuc = moment(this.HieuLuc).format(
        "DD/MM/YYYY"
      );
    } else {
      this.entityHopDongXayDung.HieuLuc = null;
    }
    if (this.hopDongXayDung && this.hopDongXayDung.Id) {
      const entity = this.entityHopDongXayDung;
      entity.CongViecDinhMucs = this.lstCongViec.filter(
        (x) => !CommonFunc.isEmptyCongViec(x)
      );
      this._dataService
        .post("/api/portaldxhopdongxaydung/update", entity)
        .subscribe((res) => {
          this._notificationService.printSuccessMessage(
            "Cập nhật định mức thành công"
          );
          this.loadHopDongXayDung();
          this.modalAddEdit.hide();
        });
    }
  }

  DuaVaoThamKhao() {
    if (this.entityHopDongXayDung && this.entityHopDongXayDung.Id) {
      const entity = this.entityHopDongXayDung;
      this.busy = this._dataService
        .post("/api/portaldxhopdongxaydung/thamkhao", JSON.stringify(entity))
        .subscribe((res) => {
          this._notificationService.printSuccessMessage(
            "Đưa vào dữ liệu tham khảo thành công"
          );
          this.loadHopDongXayDung();
          this.modalAddEdit.hide();
        });
    }
  }

  onChangeLoai(event) {
    this.idLoaiDinhMuc = event.value;
    this.pageIndex = 1;
    this.loadHopDongXayDung();
  }

  onChangeTrangThai(event) {
    this.idTrangThaiHopDongXayDung = event.value;
    this.pageIndex = 1;
    this.loadHopDongXayDung();
  }

  ImportExcel(item) {
    const entity = {
      IdDinhMuc: this.dinhMucImport.Id,
      Portal_FileDeXuat: item,
    };
    this._dataService
      .post(`/api/portaldxhopdongxaydung/ImportExcel`, entity)
      .subscribe((res) => {
        if (res == "Ok") {
          this.hopDongXayDung.DaImportFile = true;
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
        `/api/portaldxhopdongxaydung/UploadFile/${this.entityHopDongXayDung.Id}`,
        null,
        file
      )
      .then((res) => {
        if (res["success"]) {
          this.entityHopDongXayDung.ListFile.push(...res["ListFile"]);
          this._notificationService.printSuccessMessage(
            "Upload file thành công"
          );
        } else {
          this._notificationService.printErrorMessage(res.toString());
        }
      });
  }

  deleteFile(item, hopDongXayDung) {
    this._dataService
      .deleteByUrl(
        `/api/portaldxhopdongxaydung/DeleteFile?idDinhMuc=${this.entityHopDongXayDung.Id}&id=${item.Id}`
      )
      .subscribe((res) => {
        if (res != "Ok") {
          this._notificationService.printErrorMessage(res);
        } else {
          this.entityHopDongXayDung.ListFile.splice(
            this.entityHopDongXayDung.ListFile.indexOf(item),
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
        `/api/portaldxhopdongxaydung/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiHopDongXayDung}&filter=${this.filter}`
      )
      .subscribe(
        (response: any) => {
          this.lstHopDongFilter = response.ItemsFilter;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public baseFolder = SystemConstants.BASE_API;
  exportExcel() {
    this.busy = this._dataService
      .get(
        `/api/portaldxhopdongxaydung/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&idTrangThai=${this.idTrangThaiHopDongXayDung}&filter=${this.filter}`
      )
      .subscribe(
        (response: any) => {
          this.lstHopDongFilter = response.ItemsFilter;
          this._dataService
            .postFile(
              "/api/portaldxhopdongxaydung/exportexceldexuatdinhmuc",
              this.lstHopDongFilter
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

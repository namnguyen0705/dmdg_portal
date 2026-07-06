import { saveAs } from "file-saver";
import { Subscription } from "rxjs";
import { Component, OnInit, ViewChild, ElementRef } from "@angular/core";
import { DataService } from "../../../core/services/data.service";
import { SystemConstants } from "../../../core/common/system.constants";
import { ModalDirective } from "ngx-bootstrap";
import { UploadService } from "../../../core/services/upload.service";
import { UtilityService } from "../../../core/services/utility.service";
import { moment } from "ngx-bootstrap/chronos/test/chain";
import { NotificationService } from "../../../core/services/notification.service";
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";
import { AuthenService } from "../../../core/services/authen.service";
import * as htmlToPdfmake from "html-to-pdfmake";
import { MessageContstants } from "../../../core/common/message.constants";
import { ActivatedRoute, Router } from "@angular/router";
@Component({
  selector: "app-gia-vat-lieu",
  templateUrl: "./gia-vat-lieu.component.html",
  styleUrls: ["./gia-vat-lieu.component.css"],
})
export class GiaVatLieuComponent implements OnInit {
  constructor(
    private _dataService: DataService,
    private _uploadService: UploadService,
    private _utilityService: UtilityService,
    public _authenService: AuthenService,
    private _notificationService: NotificationService,
    private route: ActivatedRoute,
    private router: Router
  ) {}
  public ckConfig: any = this._utilityService.ckConfig;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public flagEdit: boolean = true;
  public flagDelete: boolean = true;
  public conHieuLuc: boolean = false;
  public busy: Subscription;
  public datepickerTuNgay = this._utilityService.datepickerOptsTuNgay;
  public datepickerDenNgay = this._utilityService.datepickerOptsDenNgay;
  public TuNgay: Date = null;
  public DenNgay: Date = null;
  lsBangGiaVatLieu = [];
  filter = "";
  totalRow = 0;
  selectedid = 0;
  loaibanggias = [];
  idloaibanggia = 0;
  donvibanhanhs = [];
  tinhs = [];
  showpopup = false;
  ModelBangGia = {
    IDBangGia: 0,
    NgayBanHanh: "",
    NgayHieuLuc: "",
    SoQD: "",
    Ten: "",
    IDTinh: 0,
    IDLoaiBangGia: 0,
    TapTin: "",
    IsPublic: false,
    congbo: -1,
    MoTa: "",
    TrichYeu: "",
    NguoiKy: "",
    ConHieuLuc: 0,
    TenTapTin: "",
    DungLuongTapTin: 0,
    IdDonViBanHanh: 0,
    HieuLucNew: 1,
  };
  NgayBanHanh: Date;
  NgayHieuLuc: Date;
  datepickerNgay = this._utilityService.datepickerOpts;
  lsconbos = [
    { id: 0, text: "Chưa xuất bản" },
    { id: 1, text: "Xuất bản" },
  ];
  public listTinhTrangs: any[] = [
    { id: "", text: "Chọn hiệu lực..." },
    { id: 0, text: "Hết hiệu lực" },
    { id: 1, text: "Còn hiệu lực" },
    { id: 2, text: "Hết hiệu lực 1 phần" },
  ];
  public searchHieuLuc: any[] = [
    { id: "", text: "Tất cả hiệu lực" },
    { id: 0, text: "Hết hiệu lực" },
    { id: 1, text: "Còn hiệu lực" },
    { id: 2, text: "Hết hiệu lực 1 phần" },
  ];
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("inputFile") myInputVariable: ElementRef;
  ngOnInit() {
    this.route.queryParams.subscribe((params) => {
      this.filter = params["filter"] || "";
    });
    if (localStorage.getItem("congbo") != null) {
      this.idTrangThaiCongBo = localStorage.getItem("congbo");
    }
    localStorage.removeItem("congbo");
    this.loadDonViBanHanh();
    this.loadLoaiBangGia();
    this.loadBangGiaVatLieu();
    this.loadCoquanbanhanh();
    this.loadCongBo();
    this.loadKieuPdf();
    this.LoadFileSize();
    this.searchLoaiThoiGian = this._utilityService.LoaiThoiGian();
  }
  public idLoaThoiGian: string = "";
  public searchLoaiThoiGian: any[] = [];
  onChangeLoaiThoiGian(event) {
    this.idLoaThoiGian = event.value;
    this.loadBangGiaVatLieu();
  }
  public fileSize: any;
  LoadFileSize() {
    this.busy = this._dataService.get("/api/cauhinhsite/getbyid").subscribe(
      (response: any) => {
        this.fileSize = response.SizeFileUpload;
      },
      (error) => this._dataService.handleError(error)
    );
  }
  resetForm() {
    if (this.myInputVariable != undefined)
      this.myInputVariable.nativeElement.value = "";
  }
  loadCoquanbanhanh() {
    this._dataService.get(`/api/CongBoCSDLApi/GetCoquanbanhanh`).subscribe(
      (response: any) => {
        this.tinhs.push({ id: 0, text: "Chọn Tỉnh/Thành phố" });
        response.Items.forEach((element) => {
          this.tinhs.push({ id: element.IDTinh, text: element.Ten });
        });
      },
      (error) => this._dataService.handleError(error)
    );
  }
  public searchDonViBanHanh: any[] = [];
  loadDonViBanHanh() {
    this._dataService.get(`/api/CongBoCSDLApi/GetDonvibanhanh`).subscribe(
      (response: any) => {
        this.searchDonViBanHanh = [];
        this.donvibanhanhs.push({ id: "", text: "Chọn đơn vị ban hành" });
        this.searchDonViBanHanh.push({
          id: "",
          text: "Tất cả đơn vị ban hành",
        });
        response.Items.forEach((element) => {
          this.donvibanhanhs.push({ id: element.Id, text: element.Ten });
          this.searchDonViBanHanh.push({ id: element.Id, text: element.Ten });
        });
      },
      (error) => this._dataService.handleError(error)
    );
  }
  public idDonViBanHanh = "";
  onChangeDonViBanHanh(event) {
    this.idDonViBanHanh = event.value;
    this.loadBangGiaVatLieu();
  }

  idTinh = 0;
  onChangeTinh(event) {
    this.idTinh = event.value;
    this.loadBangGiaVatLieu();
  }

  public idHieuLuc = "";
  onChangeHieuLuc(event) {
    this.idHieuLuc = event.value;
    this.loadBangGiaVatLieu();
  }
  loadLoaiBangGia() {
    this._dataService.get(`/api/CongBoCSDLApi/GetLoaiBangGia`).subscribe(
      (response: any) => {
        this.loaibanggias.push({ id: 0, text: "Tất cả loại bảng giá" });
        response.Items.forEach((element) => {
          this.loaibanggias.push({
            id: element.IDLoaiBangGia,
            text: element.Ten,
          });
        });
      },
      (error) => this._dataService.handleError(error)
    );
  }

  public lstBangGiaVatLieuFilter: any[] = [];
  public taptins: { [key: number]: any } = {};
  loadBangGiaVatLieu(num?: number) {
    let tuNgay = null;
    if (this.TuNgay != null) tuNgay = moment(this.TuNgay).format("MM/DD/YYYY");
    let denNgay = null;
    if (this.DenNgay != null)
      denNgay = moment(this.DenNgay).format("MM/DD/YYYY");
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        `/api/CongBoCSDLApi/GetListPagingGiaVatLieu?page=${this.pageIndex}&pageSize=${this.pageSize}&idloaibanggia=${this.idloaibanggia}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}&tinh=${this.idTinh}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}
        &loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lsBangGiaVatLieu = response.Items;
          this.taptins = response.TapTins;
          this.totalRow = response.TotalItems;
          this.selectedid = 0;
        },
        (error) => this._dataService.handleError(error)
      );
  }

  onChangeLoai(event) {
    this.idloaibanggia = event.value;
    this.pageIndex = 1;
    this.loadBangGiaVatLieu();
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadBangGiaVatLieu();
  }
  CongBoBangGiaVatLieu(id) {
    var ids = this.lsBangGiaVatLieu
      .filter((x) => x.Checked)
      .map((x) => x.IDBangGia);
    this._dataService
      .post(`/api/CongBoCSDLApi/CongBoGiaVatLieus/`, JSON.stringify(ids))
      .subscribe((res) => {
        this.lsBangGiaVatLieu.forEach((m) => {
          if (ids.indexOf(m.IDBangGia) > -1) {
            m.IsPublic = true;
          }
        });
        this._notificationService.printSuccessMessage(
          MessageContstants.CONGBO_OK_MSG
        );
        this.loadBangGiaVatLieu();
      });
  }
  updateBangGiaVatLieu() {
    this._dataService
      .post(`/api/CongBoCSDLApi/UpdateGiaVatLieu/`, this.lsBangGiaVatLieu[1])
      .subscribe((res) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.UPDATED_OK_MSG
        );
      });
  }
  deleteBangGiaVatLieu(id) {
    var ids = this.lsBangGiaVatLieu
      .filter((x) => x.Checked)
      .map((x) => x.IDBangGia);
    this._notificationService.printConfirmationDialog(
      "Bạn có muốn xóa công trình đang chọn không?",
      () => {
        this._dataService
          .delete(
            `/api/CongBoCSDLApi/DeleteGiaVatLieus`,
            "ids",
            JSON.stringify(ids)
          )
          .subscribe((res) => {
            if (res) {
              this._notificationService.printSuccessMessage(
                MessageContstants.DELETED_OK_MSG
              );
              this.loadBangGiaVatLieu();
            } else {
            }
          });
      }
    );
  }
  public flagXem: boolean = false;
  showEditDinhMuc(isView = false) {
    this.showpopup = true;
    var a = this.lsBangGiaVatLieu.filter((x) => x.Checked)[0];
    this.entityFile = [];
    this.selectedFiles = [];
    this.busy = this._dataService
      .get(`/api/CongBoCSDLApi/GetTapTinTheoBangGia?idBG=${a.IDBangGia}`)
      .subscribe(
        (response: any) => {
          this.entityFile = response;
          this.NgayBanHanh = new Date(a.NgayBanHanh);
          this.NgayHieuLuc = new Date(a.NgayHieuLuc);
          this.ModelBangGia.IDBangGia = a.IDBangGia;
          this.ModelBangGia.Ten = a.Ten;
          this.ModelBangGia.IDTinh = a.IDTinh;
          this.ModelBangGia.SoQD = a.SoQD;
          this.ModelBangGia.IDLoaiBangGia = a.IDLoaiBangGia;
          this.ModelBangGia.congbo = a.IsPublic == true ? 1 : 0;
          this.ModelBangGia.MoTa = a.MoTa;
          this.ModelBangGia.TrichYeu = a.TrichYeu;
          this.ModelBangGia.NguoiKy = a.NguoiKy;
          this.ModelBangGia.TapTin = a.TapTin;
          this.ModelBangGia.TenTapTin = a.TenTapTin;
          this.ModelBangGia.DungLuongTapTin = a.DungLuongTapTin;
          this.ModelBangGia.IdDonViBanHanh = a.IdDonViBanHanh;
          this.ModelBangGia.HieuLucNew = a.HieuLucNew;
          this.flagXem = isView;
          this.conHieuLuc = a.ConHieuLuc;
          this.resetForm();

          this.modalAddEdit.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }
  saveChange() {
    debugger;
    if (this.NgayBanHanh != null) {
      this.ModelBangGia.NgayBanHanh = moment(this.NgayBanHanh).format(
        "MM/DD/YYYY"
      );
    } else {
      this.ModelBangGia.NgayBanHanh = "";
    }
    if (this.NgayHieuLuc != null) {
      this.ModelBangGia.NgayHieuLuc = moment(this.NgayHieuLuc).format(
        "MM/DD/YYYY"
      );
    } else {
      this.ModelBangGia.NgayHieuLuc = "";
    }
    if (this.ModelBangGia.congbo == 0) {
      this.ModelBangGia.IsPublic = false;
    } else {
      this.ModelBangGia.IsPublic = true;
    }
    if (this.conHieuLuc == false) {
      this.ModelBangGia.ConHieuLuc = 0;
    } else {
      this.ModelBangGia.ConHieuLuc = 1;
    }
    let formData: FormData = new FormData();
    if (this.selectedFiles != undefined) {
      for (let i = 0; i < this.selectedFiles.length; i++) {
        formData.append(
          "files[]",
          this.selectedFiles[i],
          this.selectedFiles[i].name
        );
      }
    }
    formData.append("model", JSON.stringify(this.ModelBangGia));
    this.busy = this._dataService
      .postFile(`/api/CongBoCSDLApi/UpdateGiaVatLieu/`, formData)
      .subscribe((res) => {
        this.modalAddEdit.hide();
        this.ModelBangGia = {
          IDBangGia: 0,
          NgayBanHanh: "",
          NgayHieuLuc: "",
          SoQD: "",
          Ten: "",
          IDTinh: 0,
          IDLoaiBangGia: 0,
          TapTin: "",
          IsPublic: false,
          congbo: -1,
          MoTa: "",
          TrichYeu: "",
          NguoiKy: "",
          ConHieuLuc: 0,
          TenTapTin: "",
          DungLuongTapTin: 0,
          IdDonViBanHanh: 0,
          HieuLucNew: 1,
        };
        this.loadBangGiaVatLieu();
        this._notificationService.printSuccessMessage(
          MessageContstants.UPDATED_OK_MSG
        );
      });
  }
  onUpload(event) {
    const file = event.currentTarget.files;
    this._uploadService
      .postWithFile(`/api/CongBoCSDLApi/UploadFile/`, null, file)
      .then((res) => {
        if (res["success"]) {
          this.ModelBangGia.TapTin = res["filepath"];
          this.ModelBangGia.TenTapTin = file["0"].name;
          this.ModelBangGia.DungLuongTapTin = file["0"].size;
        } else {
        }
      });
  }
  deleteFile(id) {
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_TEPTIN,
      () => {
        this._dataService
          .deleteByUrl(
            `/api/CongBoCSDLApi/DeleteFile?iddelete=${id}&tabletype=3`
          )
          .subscribe((res) => {
            if (res != id) {
              this._notificationService.printErrorMessage(res);
            } else {
              this._notificationService.printSuccessMessage(
                "Xóa tệp tin thành công"
              );
              this.ModelBangGia.TapTin = "";
              this.lsBangGiaVatLieu.forEach((element) => {
                if (element.IDBangGia == id) {
                  element.TapTin = "";
                }
              });
              this.resetForm();
            }
          });
      }
    );
  }

  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  showModalPdf() {
    this.pageIndex = 1;
    this._dataService
      .get(
        `/api/CongBoCSDLApi/GetListPagingGiaVatLieu?page=${this.pageIndex}&pageSize=${this.pageSize}&idloaibanggia=${this.idloaibanggia}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}&loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lstBangGiaVatLieuFilter = response.ItemsFilter;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public baseFolder = SystemConstants.BASE_API;
  exportExcel() {
    let tuNgay = null;
    if (this.TuNgay != null) tuNgay = moment(this.TuNgay).format("MM/DD/YYYY");
    let denNgay = null;
    if (this.DenNgay != null)
      denNgay = moment(this.DenNgay).format("MM/DD/YYYY");
    this.busy = this._dataService
      .get(
        `/api/CongBoCSDLApi/GetListPagingGiaVatLieu?page=${this.pageIndex}&pageSize=${this.pageSize}&idloaibanggia=${this.idloaibanggia}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}
        &loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lstBangGiaVatLieuFilter = response.ItemsFilter;
          this._dataService
            .postFile(
              "/api/CongBoCSDLApi/exportexcelgiavatlieu",
              this.lstBangGiaVatLieuFilter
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
    pdfMake.createPdf(documentDefinition).download("giavatlieu.pdf");
  }

  clickItem(item) {
    item.Checked = !item.Checked;
    let checks = this.lsBangGiaVatLieu.filter((x) => x.Checked);
    if (checks.length > 0) {
      if (checks.length == 1) {
        this.flagEdit = false;
        this.flagDelete = false;
      } else {
        this.flagEdit = true;
        this.flagDelete = false;
      }
    } else {
      this.flagEdit = true;
      this.flagDelete = true;
    }
  }

  clickRow(item) {
    this.selectedid = item.IDBangGia;
    var itemChecks = this.lsBangGiaVatLieu.filter((x) => x.Checked);
    if (event.target["localName"] == "td") {
      if (itemChecks.length != 0) {
        if (itemChecks.length != 1) {
          item.Checked = true;
        } else {
          if (itemChecks[0].IDBangGia == item.IDBangGia)
            item.Checked = !item.Checked;
          else item.Checked = true;
        }
        itemChecks = [];
      } else {
        item.Checked = true;
      }
      this.lsBangGiaVatLieu.forEach((dm) => {
        if (dm.Checked == true && dm.IDBangGia != item.IDBangGia) {
          dm.Checked = false;
        }
      });
      if (item.Checked) {
        this.flagEdit = false;
        this.flagDelete = false;
      } else {
        this.flagEdit = true;
        this.flagDelete = true;
      }
    }
  }

  checkAll(ev) {
    this.lsBangGiaVatLieu.forEach((x) => (x.Checked = ev.target.checked));
    let flag = this.lsBangGiaVatLieu.findIndex((x) => x.Checked);
    if (flag > -1) {
      this.flagDelete = false;
      this.flagEdit = true;
    } else {
      this.flagEdit = true;
      this.flagDelete = true;
    }
  }

  isAllChecked() {
    if (this.lsBangGiaVatLieu)
      return this.lsBangGiaVatLieu.every((_) => _.Checked);
  }

  getNameFile(name: string) {
    if (name != null && name != "") {
      let index = name.lastIndexOf("/");
      let newName = name.slice(index + 1, name.length);
      return newName;
    }
  }

  public idTrangThaiCongBo = "";
  public lstTrangThaiCongBo: any[] = [];
  loadCongBo() {
    this.lstTrangThaiCongBo.push(
      { id: "", text: "Tất cả trạng thái" },
      { id: 0, text: "Chưa xuất bản" },
      { id: 1, text: "Đã xuất bản" }
    );
  }
  onChangeTrangThaiCongBo(event) {
    this.idTrangThaiCongBo = event.value;
    this.loadBangGiaVatLieu();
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

  getIconTepTin(ten: string) {
    let icon: string = "";
    if (ten != "" && ten != null) {
      let indexDuoiFile = ten.lastIndexOf(".");
      let duoiFile = ten.substring(indexDuoiFile + 1, ten.length).toLowerCase();
      let arrDoc = ["doc", "docx"];
      let arrEx = ["xls", "xlsx"];
      let arrImg = [
        "jpg",
        "png",
        "gif",
        "jpeg",
        "bmp",
        "dib",
        "jpe",
        "tif",
        "tiff",
        "jfif",
        "heic",
      ];
      let arrPdf = ["pdf"];
      if (arrDoc.indexOf(duoiFile) > -1) {
        icon = "fa fa-file-word-o";
      }
      if (arrEx.indexOf(duoiFile) > -1) {
        icon = "fa fa-file-excel-o";
      }
      if (arrImg.indexOf(duoiFile) > -1) {
        icon = "fa fa-image";
      }
      if (arrPdf.indexOf(duoiFile) > -1) {
        icon = "fa fa-file-pdf-o";
      }
    }
    return icon;
  }

  getFile(tenfile: string) {
    let href = this.baseFolder + tenfile;
    saveAs(href, tenfile);
  }

  public entityFile: any[] = [];
  selectedFiles: File[];
  ChangedFile(event: any) {
    var files = event.currentTarget.files;
    if (files.length > 0) {
      for (let i = 0; i < files.length; i++) {
        let dotIndex = files[i].name.lastIndexOf(".");
        let nameCheck = files[i].name.substring(dotIndex + 1);
        if (nameCheck.includes("exe") || nameCheck.includes("bat")) {
          files.splice(i, 1);
          this._notificationService.printErrorMessage(
            MessageContstants.UPLOAD_FILE_FAILED
          );
        }
      }
      this.selectedFiles = files;
    }
  }
  public BASE_API = SystemConstants.BASE_API;
  XoaSelectedFile(i: number) {
    var newFileList = Array.from(this.selectedFiles);
    newFileList.splice(i, 1);
    this.selectedFiles = newFileList;
  }
  XoaTapTin(file: any) {
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_TEPTIN,
      () => {
        this.busy = this._dataService
          .deleteByUrl("/api/CongBoCSDLApi/DeleteTapTinBangGia?id=" + file.Id)
          .subscribe((response: any) => {
            this.entityFile.forEach((item, index) => {
              if (item === file) this.entityFile.splice(index, 1);
            });
            this._notificationService.printSuccessMessage(
              MessageContstants.DELETED_OK_MSG
            );
          });
      }
    );
  }

  download(duongdan: string, ten: string) {
    let href = this.baseFolder + duongdan;
    saveAs(href, ten);
  }

  changedHieuLuc(event) {
    this.ModelBangGia.HieuLucNew = event.value != "" ? event.value : null;
  }
}

import { saveAs } from "file-saver";
import { Component, OnInit, ViewChild, ElementRef } from "@angular/core";
import { DataService } from "../../../core/services/data.service";
import { SystemConstants } from "../../../core/common/system.constants";
import { DraggableItemService, ModalDirective } from "ngx-bootstrap";
import { UploadService } from "../../../core/services/upload.service";
import { UtilityService } from "../../../core/services/utility.service";
import { NotificationService } from "../../../core/services/notification.service";
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";
import { AuthenService } from "../../../core/services/authen.service";

import * as htmlToPdfmake from "html-to-pdfmake";
import { Observable, Subscription } from "rxjs";
import { MessageContstants } from "../../../core/common/message.constants";
import { DMKhuVucComponent } from "../../system/dmkhuvuc/dmkhuvuc.component";
import { ActivatedRoute, Router } from "@angular/router";

@Component({
  selector: "app-dinh-muc",
  templateUrl: "./dinh-muc.component.html",
  styleUrls: ["./dinh-muc.component.css"],
})
export class DinhMucComponent implements OnInit {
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
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public flagEdit: boolean = true;
  public flagDelete: boolean = true;
  public hieuLuc: boolean = false;
  public datepickerTuNgay = this._utilityService.datepickerOptsTuNgay;
  public datepickerDenNgay = this._utilityService.datepickerOptsDenNgay;
  public TuNgay: Date = null;
  public DenNgay: Date = null;
  lsDinhMuc = [];
  filter = "";
  totalRow = 0;
  selectedid = 0;
  loaidinhmucs = [];
  idnhomdinhmuc = 0;
  tinhs = [];
  public donvibanhanhs: any[] = [];
  public searchDonViBanHanh: any[] = [];
  showpopup = false;
  ModelDinhMuc = {
    IDDinhMuc: 0,
    Ten: "",
    IDTinh: 0,
    SoHieu: "",
    IDNhomDinhMuc: -1,
    TapTin: "",
    NgayBanHanh: "",
    NgayHieuLuc: "",
    IsPublic: false,
    congbo: -1,
    MoTa: "",
    TrichYeu: "",
    NguoiKy: "",
    HieuLuc: 1,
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
  public listThayThe: any[] = [
    { id: "1", text: "Thay thế một phần" },
    { id: "2", text: "Thay thế toàn bộ" },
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
    this.loadLoaiDinhMuc();
    this.loadCoquanbanhanh();
    this.loadCongBo();
    this.loadKieuPdf();
    this.LoadFileSize();
    this.LoadVanBanThayThe();
    this.loadCongBoDinhMuc();
    this.searchLoaiThoiGian = this._utilityService.LoaiThoiGian();
  }
  public idLoaThoiGian: string = "";
  public searchLoaiThoiGian: any[] = [];
  onChangeLoaiThoiGian(event) {
    this.idLoaThoiGian = event.value;
    this.loadCongBoDinhMuc();
  }

  public ckConfigFull: any = {};
  configCK() {
    this.ckConfig.toolbar_Basic = [
      ["Source", "-"],
      [
        "Bold",
        "Italic",
        "Underline",
        "Strike",
        "-",
        "Subscript",
        "Superscript",
      ],
      ["NumberedList", "BulletedList", "-", "Outdent", "Indent", "Blockquote"],
      ["JustifyLeft", "JustifyCenter", "JustifyRight", "JustifyBlock"],
      ["Link", "Unlink", "Anchor"],
      ["Table", "HorizontalRule", "Smiley", "SpecialChar", "PageBreak"],
      ["Styles", "Format", "Font", "FontSize"],
    ];
    this.ckConfig.toolbar = "Basic";
    this.ckConfig.height = "130px";
    this.ckConfig.removePlugins = "elementspath";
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
  loadLoaiDinhMuc() {
    this._dataService.get(`/api/CongBoCSDLApi/GetNhomDinhMuc`).subscribe(
      (response: any) => {
        this.loaidinhmucs.push({ id: 0, text: "Tất cả loại định mức" });
        response.Items.forEach((element) => {
          this.loaidinhmucs.push({
            id: element.IDNhomDinhMuc,
            text: element.Ten,
          });
        });
      },
      (error) => this._dataService.handleError(error)
    );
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
    this.loadCongBoDinhMuc();
  }

  public idDonViBanHanh = "";
  onChangeDonViBanHanh(event) {
    this.idDonViBanHanh = event.value;
    this.loadCongBoDinhMuc();
  }

  public idHieuLuc = "";
  onChangeHieuLuc(event) {
    this.idHieuLuc = event.value;
    this.loadCongBoDinhMuc();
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
  public taptins: { [key: number]: any } = {};
  loadCongBoDinhMuc(num?: number) {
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
        `/api/CongBoCSDLApi/getlistpagingdinhmuc?page=${this.pageIndex}&pageSize=${this.pageSize}&idLoaiDinhMuc=${this.idnhomdinhmuc}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}
        &loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lsDinhMuc = response.Items;
          this.taptins = response.TapTins;
          this.totalRow = response.TotalItems;
          this.selectedid = 0;
        },
        (error) => this._dataService.handleError(error)
      );
  }
  public allDinhMucFilter: any[] = [];
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadCongBoDinhMuc();
  }
  onChangeLoai(event) {
    this.idnhomdinhmuc = event.value;
    this.pageIndex = 1;
    this.loadCongBoDinhMuc();
    this.loadCoquanbanhanh();
  }

  CongBo(id) {
    var ids = this.lsDinhMuc.filter((x) => x.Checked).map((x) => x.IDDinhMuc);
    this._dataService
      .post(`/api/CongBoCSDLApi/CongBoDinhMucs/`, JSON.stringify(ids))
      .subscribe((res) => {
        this.lsDinhMuc.forEach((m) => {
          if (ids.indexOf(m.IDDinhMuc) > -1) {
            m.IsPublic = true;
          }
        });
        this._notificationService.printSuccessMessage(
          MessageContstants.CONGBO_OK_MSG
        );
      });
  }

  deleteDinhMuc(id) {
    var ids = this.lsDinhMuc.filter((x) => x.Checked).map((x) => x.IDDinhMuc);
    this._notificationService.printConfirmationDialog(
      "Bạn có muốn xóa công trình đang chọn không?",
      () => {
        this._dataService
          .delete(`/api/CongBoCSDLApi/deletes`, "ids", JSON.stringify(ids))
          .subscribe((res) => {
            if (res) {
              this.flagDelete = false;
              this.flagEdit = false;
              this.loadCongBoDinhMuc();
              this._notificationService.printSuccessMessage(
                MessageContstants.DELETED_OK_MSG
              );
            } else {
            }
          });
      }
    );
  }

  public TenThayTheDinhMuc: string = "";
  public flagXem: boolean = false;
  showEditDinhMuc(isView = false) {
    this.showpopup = true;
    var a = this.lsDinhMuc.filter((x) => x.Checked)[0];
    this.TenThayTheDinhMuc = "";
    this.entityFile = [];
    this.selectedFiles = [];
    this.busy = this._dataService
      .get("/api/dinhmucthaythe/getbyid?id=" + a.IDDinhMuc)
      .subscribe((res: any) => {
        this.lstMultiSelect = [];
        this.lstIdDaThayThe = [];
        if (res) {
          this.lstMultiSelect = res.data;
          this.lstIdDaThayThe = res.dathaythes;
        }
        this.lstIdDaThayThe.push(a.IDDinhMuc);
      });
    this.busy = this._dataService
      .get(`/api/CongBoCSDLApi/GetTapTinTheoDinhMuc?idDM=${a.IDDinhMuc}`)
      .subscribe(
        (response: any) => {
          this.entityFile = response;
          this.NgayBanHanh = new Date(a.NgayBanHanh);
          this.NgayHieuLuc = new Date(a.NgayHieuLuc);
          this.ModelDinhMuc.IDDinhMuc = a.IDDinhMuc;
          this.ModelDinhMuc.Ten = a.Ten;
          this.ModelDinhMuc.IDTinh = a.IDTinh;
          this.ModelDinhMuc.SoHieu = a.SoHieu;
          this.ModelDinhMuc.IDNhomDinhMuc = a.IDNhomDinhMuc;
          this.ModelDinhMuc.congbo = a.IsPublic == true ? 1 : 0;
          this.ModelDinhMuc.MoTa = a.MoTa;
          this.ModelDinhMuc.TrichYeu = a.TrichYeu;
          this.ModelDinhMuc.NguoiKy = a.NguoiKy;
          this.ModelDinhMuc.HieuLuc = a.HieuLuc;
          this.hieuLuc = a.HieuLuc;
          this.ModelDinhMuc.TapTin = a.TapTin;
          this.ModelDinhMuc.TenTapTin = a.TenTapTin;
          this.ModelDinhMuc.DungLuongTapTin = a.DungLuongTapTin;
          this.ModelDinhMuc.IdDonViBanHanh = a.IdDonViBanHanh;
          this.ModelDinhMuc.HieuLucNew = a.HieuLucNew;
          this.flagXem = isView;
          this.resetForm();
          this.modalAddEdit.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }
  onUpload(event) {
    const file = event.currentTarget.files;
    this._uploadService
      .postWithFile(`/api/CongBoCSDLApi/UploadFile/`, null, file)
      .then((res) => {
        if (res["success"]) {
          this.ModelDinhMuc.TapTin = res["filepath"];
          this.ModelDinhMuc.TenTapTin = file["0"].name;
          this.ModelDinhMuc.DungLuongTapTin = file["0"].size;
        } else {
        }
      });
  }
  saveChange() {
    if (this.NgayBanHanh != null) {
      this.ModelDinhMuc.NgayBanHanh = moment(this.NgayBanHanh).format(
        "MM/DD/YYYY"
      );
    } else {
      this.ModelDinhMuc.NgayBanHanh = "";
    }
    if (this.NgayHieuLuc != null) {
      this.ModelDinhMuc.NgayHieuLuc = moment(this.NgayHieuLuc).format(
        "MM/DD/YYYY"
      );
    } else {
      this.ModelDinhMuc.NgayHieuLuc = "";
    }
    if (this.ModelDinhMuc.congbo == 0) {
      this.ModelDinhMuc.IsPublic = false;
    } else {
      this.ModelDinhMuc.IsPublic = true;
    }
    if (this.hieuLuc == false) {
      this.ModelDinhMuc.HieuLuc = 0;
    } else {
      this.ModelDinhMuc.HieuLuc = 1;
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
    formData.append("model", JSON.stringify(this.ModelDinhMuc));

    this._dataService
      .postFile(`/api/CongBoCSDLApi/UpdateDinhMuc/`, formData)
      .subscribe((res) => {
        this._dataService
          .put(
            "/api/dinhmucthaythe/update?id=" + this.ModelDinhMuc.IDDinhMuc,
            this.lstMultiSelect
          )
          .subscribe((res: any) => {});
        this.ModelDinhMuc = {
          IDDinhMuc: 0,
          Ten: "",
          IDTinh: 0,
          SoHieu: "",
          IDNhomDinhMuc: -1,
          TapTin: "",
          NgayBanHanh: "",
          NgayHieuLuc: "",
          IsPublic: false,
          congbo: -1,
          MoTa: "",
          TrichYeu: "",
          NguoiKy: "",
          HieuLuc: 0,
          TenTapTin: "",
          DungLuongTapTin: 0,
          IdDonViBanHanh: 0,
          HieuLucNew: 1,
          // IdThayTheDinhMuc: 0,
        };
        this.modalAddEdit.hide();
        this.loadCongBoDinhMuc();
        this._notificationService.printSuccessMessage(
          MessageContstants.UPDATED_OK_MSG
        );
      });
    // }
  }
  deleteFile(id) {
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_TEPTIN,
      () => {
        this._dataService
          .deleteByUrl(
            `/api/CongBoCSDLApi/DeleteFile?iddelete=${id}&tabletype=1`
          )
          .subscribe((res) => {
            if (res != id) {
              this._notificationService.printErrorMessage(res);
            } else {
              this._notificationService.printSuccessMessage(
                "Xóa tệp tin thành công"
              );
              this.ModelDinhMuc.TapTin = "";
              this.lsDinhMuc.forEach((element) => {
                if (element.IDDonGia == id) {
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
        `/api/CongBoCSDLApi/getlistpagingdinhmuc?page=${this.pageIndex}&pageSize=${this.pageSize}&idLoaiDinhMuc=${this.idnhomdinhmuc}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}&loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.allDinhMucFilter = response.ItemsFilter;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public baseFolder = SystemConstants.BASE_API;
  public entity = {};
  exportExcel() {
    let tuNgay = null;
    if (this.TuNgay != null) tuNgay = moment(this.TuNgay).format("MM/DD/YYYY");
    let denNgay = null;
    if (this.DenNgay != null)
      denNgay = moment(this.DenNgay).format("MM/DD/YYYY");
    this.busy = this._dataService
      .get(
        `/api/CongBoCSDLApi/getlistpagingdinhmuc?page=${this.pageIndex}&pageSize=${this.pageSize}&idLoaiDinhMuc=${this.idnhomdinhmuc}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}
        &loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.allDinhMucFilter = response.ItemsFilter;
          this._dataService
            .postFile(
              "/api/CongBoCSDLApi/exportexceldinhmuc",
              this.allDinhMucFilter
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

  isChecked(item) {
    item.Checked = !item.Checked;
  }

  clickItem(item) {
    item.Checked = !item.Checked;
    let checks = this.lsDinhMuc.filter((x) => x.Checked);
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
    var itemChecks = this.lsDinhMuc.filter((x) => x.Checked);
    if (event.target["localName"] == "td") {
      if (itemChecks.length != 0) {
        if (itemChecks.length != 1) {
          item.Checked = true;
        } else {
          if (itemChecks[0].IDDinhMuc == item.IDDinhMuc)
            item.Checked = !item.Checked;
          else item.Checked = true;
        }
        itemChecks = [];
      } else {
        item.Checked = true;
      }
      this.lsDinhMuc.forEach((dm) => {
        if (dm.Checked == true && dm.IDDinhMuc != item.IDDinhMuc) {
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
    this.lsDinhMuc.forEach((x) => (x.Checked = ev.target.checked));
    let flag = this.lsDinhMuc.findIndex((x) => x.Checked);
    if (flag > -1) {
      this.flagDelete = false;
      this.flagEdit = true;
    } else {
      this.flagEdit = true;
      this.flagDelete = true;
    }
  }

  isAllChecked() {
    if (this.lsDinhMuc) return this.lsDinhMuc.every((_) => _.Checked);
  }

  getNameFile(name: string) {
    if (name != null && name != "") {
      let index = name.lastIndexOf("/");
      let newName = name.slice(index + 1, name.length);
      return newName;
    }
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
          .deleteByUrl("/api/CongBoCSDLApi/DeleteTapTinDinhMuc?id=" + file.Id)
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
    this.ModelDinhMuc.HieuLucNew = event.value;
  }

  public listVanBanThayThes: any[] = [];
  typeaheadOnSelect(event) {
    this.TenThayTheDinhMuc = "";
    let checkIdDaDuocThayThe = this.lstIdDaThayThe.filter(
      (x) => x == event.item.IDDinhMuc
    );
    let checks = this.lstMultiSelect.filter(
      (x) => x.IDDinhMuc == event.item.IDDinhMuc
    );

    if (checks.length > 0) {
      this._notificationService.printErrorMessage("Định mức đã được chọn");
    } else if (checkIdDaDuocThayThe.length > 0) {
      this._notificationService.printErrorMessage("Định mức đã được thay thế");
    } else if (event.item.IDDinhMuc == this.ModelDinhMuc.IDDinhMuc) {
      this._notificationService.printErrorMessage(
        "Không thể thay thế lại định mức"
      );
    } else {
      this.lstMultiSelect.push({
        Name: event.item.Ten,
        IdLoaiThayThe: "",
        IdDinhMucThayThe: event.item.IDDinhMuc,
      });
    }
  }

  LoadVanBanThayThe() {
    this._dataService
      .get("/api/CongBoCSDLApi/getvbthaythe")
      .subscribe((response: any) => {
        this.listVanBanThayThes = response;
      });
  }

  public lstMultiSelect: any[] = [];
  public lstIdDaThayThe: any[] = [];

  deleteVbThayThe(item, index) {
    if (item.Id == undefined) {
      this.lstMultiSelect.splice(index, 1);
    } else {
      if (item.Id) {
        this._notificationService.printConfirmationDialog(
          MessageContstants.CONFIRM_DELETE_MSG,
          () => {
            this.busy = this._dataService
              .delete("/api/dinhmucthaythe/deletebyid", "id", item.Id)
              .subscribe((response: Response) => {
                this._notificationService.printSuccessMessage(
                  MessageContstants.DELETED_OK_MSG
                );
                this.lstMultiSelect.splice(index, 1);
              });
          }
        );
      } else {
        this._notificationService.prinWarningMessage(MessageContstants.WARNING);
      }
    }
  }
}

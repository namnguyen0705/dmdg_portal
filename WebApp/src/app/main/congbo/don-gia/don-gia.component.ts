import { saveAs } from "file-saver";
import { Component, OnInit, ViewChild, ElementRef } from "@angular/core";
import { DataService } from "../../../core/services/data.service";
import { SystemConstants } from "../../../core/common/system.constants";
import { ModalDirective } from "ngx-bootstrap";
import { UploadService } from "../../../core/services/upload.service";
import { UtilityService } from "../../../core/services/utility.service";
import { NotificationService } from "../../../core/services/notification.service";
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";
import { AuthenService } from "../../../core/services/authen.service";

import * as htmlToPdfmake from "html-to-pdfmake";
import { Subscription } from "rxjs";
import { MessageContstants } from "../../../core/common/message.constants";
import { ActivatedRoute, Router } from "@angular/router";
@Component({
  selector: "app-don-gia",
  templateUrl: "./don-gia.component.html",
  styleUrls: ["./don-gia.component.css"],
})
export class DonGiaComponent implements OnInit {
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
  public hieuLuc: boolean = false;
  public busy: Subscription;
  public datepickerTuNgay = this._utilityService.datepickerOptsTuNgay;
  public datepickerDenNgay = this._utilityService.datepickerOptsDenNgay;
  public TuNgay: Date = null;
  public DenNgay: Date = null;
  filter = "";
  lsDonGia = [];
  totalRow = 0;
  selectedid = 0;
  donvibanhanhs = [];
  tinhs = [];
  idTinh = 0;
  showpopup = false;
  ModelDonGia = {
    IDDonGia: 0,
    Ten: "",
    IDTinh: 0,
    SoQuyetDinh: "",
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
    // IdThayTheDonGia: 0,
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
  @ViewChild("inputFile") public myInputVariable: ElementRef;

  ngOnInit() {
    this.route.queryParams.subscribe((params) => {
      this.filter = params["filter"] || "";
    });
    if (localStorage.getItem("congbo") != null) {
      this.idTrangThaiCongBo = localStorage.getItem("congbo");
    }
    localStorage.removeItem("congbo");
    this.loadCoquanbanhanh();
    this.loadDonViBanHanh();
    this.loadCongBoDonGia();
    this.loadCongBo();
    this.loadKieuPdf();
    this.LoadFileSize();
    this.LoadVanBanThayThe();
    this.searchLoaiThoiGian = this._utilityService.LoaiThoiGian();
  }
  public idLoaThoiGian: string = "";
  public searchLoaiThoiGian: any[] = [];
  onChangeLoaiThoiGian(event) {
    this.idLoaThoiGian = event.value;
    this.loadCongBoDonGia();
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
        this.tinhs.push({ id: 0, text: "Tất cả Tỉnh/Thành phố" });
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
    this.loadCongBoDonGia();
  }

  public idHieuLuc = "";
  onChangeHieuLuc(event) {
    this.idHieuLuc = event.value;
    this.loadCongBoDonGia();
  }

  onChangeLoai(event) {
    this.idTinh = event.value;
    this.pageIndex = 1;
    this.loadCongBoDonGia();
  }
  public allDonGiaFilter: any[] = [];
  public taptins: { [key: number]: any } = {};
  loadCongBoDonGia(num?: number) {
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
        `/api/CongBoCSDLApi/GetListPagingDonGia?page=${this.pageIndex}&pageSize=${this.pageSize}&idtinh=${this.idTinh}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}
        &loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lsDonGia = response.Items;
          this.taptins = response.TapTins;
          this.totalRow = response.TotalItems;
          this.selectedid = 0;
        },
        (error) => this._dataService.handleError(error)
      );
  }
  CongBo(selectid) {
    var ids = this.lsDonGia.filter((x) => x.Checked).map((x) => x.IDDonGia);
    this._dataService
      .post(`/api/CongBoCSDLApi/CongBoDonGias/`, JSON.stringify(ids))
      .subscribe((res) => {
        this.lsDonGia.forEach((m) => {
          if (ids.indexOf(m.IDDonGia) > -1) {
            m.IsPublic = true;
          }
        });
        this._notificationService.printSuccessMessage(
          MessageContstants.CONGBO_OK_MSG
        );
      });
  }
  updateDonGia() {
    this._dataService
      .post(`/api/CongBoCSDLApi/UpdateDonGia/`, this.lsDonGia[1])
      .subscribe((res) => {});
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadCongBoDonGia();
  }
  public flagXem: boolean = false;
  showEditDinhMuc(isView = false) {
    this.showpopup = true;
    var a = this.lsDonGia.filter((x) => x.Checked)[0];
    this.TenThayTheDonGia = "";
    this.lstMultiSelect = [];
    this.lstIdDaThayThe = [];
    this.entityFile = [];
    this.selectedFiles = [];
    this.busy = this._dataService
      .get("/api/dongiathaythe/getbyid?id=" + a.IDDonGia)
      .subscribe((res: any) => {
        this.lstMultiSelect = [];
        this.lstIdDaThayThe = [];
        if (res) {
          this.lstMultiSelect = res.data;
          this.lstIdDaThayThe = res.dathaythes;
        }
        this.lstIdDaThayThe.push(a.IDDonGia);
      });

    this.busy = this._dataService
      .get(`/api/CongBoCSDLApi/GetTapTinTheoDonGia?idDG=${a.IDDonGia}`)
      .subscribe(
        (response: any) => {
          this.entityFile = response;
          this.NgayBanHanh = new Date(a.NgayBanHanh);
          this.NgayHieuLuc = new Date(a.NgayHieuLuc);
          this.ModelDonGia.IDDonGia = a.IDDonGia;
          this.ModelDonGia.Ten = a.Ten;
          this.ModelDonGia.IDTinh = a.IDTinh;
          this.ModelDonGia.SoQuyetDinh = a.SoQuyetDinh;
          this.ModelDonGia.congbo = a.IsPublic ? 1 : 0;
          this.ModelDonGia.MoTa = a.MoTa;
          this.ModelDonGia.TrichYeu = a.TrichYeu;
          this.ModelDonGia.NguoiKy = a.NguoiKy;
          this.ModelDonGia.TapTin = a.TapTin;
          this.flagXem = isView;
          this.ModelDonGia.HieuLuc = a.HieuLuc;
          this.hieuLuc = a.HieuLuc;
          this.ModelDonGia.TenTapTin = a.TenTapTin;
          this.ModelDonGia.DungLuongTapTin = a.DungLuongTapTin;
          this.ModelDonGia.IdDonViBanHanh = a.IdDonViBanHanh;
          this.ModelDonGia.HieuLucNew = a.HieuLucNew;
          // this.ModelDonGia.IdThayTheDonGia = a.IdThayTheDonGia;
          this.resetForm();
          this.modalAddEdit.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }
  saveChange() {
    if (this.NgayBanHanh != null) {
      this.ModelDonGia.NgayBanHanh = moment(this.NgayBanHanh).format(
        "MM/DD/YYYY"
      );
    } else {
      this.ModelDonGia.NgayBanHanh = "";
    }
    if (this.NgayHieuLuc != null) {
      this.ModelDonGia.NgayHieuLuc = moment(this.NgayHieuLuc).format(
        "MM/DD/YYYY"
      );
    } else {
      this.ModelDonGia.NgayHieuLuc = "";
    }
    if (this.ModelDonGia.congbo == 0) {
      this.ModelDonGia.IsPublic = false;
    } else {
      this.ModelDonGia.IsPublic = true;
    }
    if (this.hieuLuc == false) {
      this.ModelDonGia.HieuLuc = 0;
    } else {
      this.ModelDonGia.HieuLuc = 1;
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
    formData.append("model", JSON.stringify(this.ModelDonGia));
    this._dataService
      .postFile(`/api/CongBoCSDLApi/UpdateDonGia/`, formData)
      .subscribe((res) => {
        this._dataService
          .put(
            "/api/dongiathaythe/update?id=" + this.ModelDonGia.IDDonGia,
            this.lstMultiSelect
          )
          .subscribe((res: any) => {});
        this.ModelDonGia = {
          IDDonGia: 0,
          Ten: "",
          IDTinh: 0,
          SoQuyetDinh: "",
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
          // IdThayTheDonGia: 0,
        };
        this.modalAddEdit.hide();
        this._notificationService.printSuccessMessage(
          MessageContstants.UPDATED_OK_MSG
        );
        this.loadCongBoDonGia();
      });
    // }
  }
  onUpload(event) {
    const file = event.currentTarget.files;
    this._uploadService
      .postWithFile(`/api/CongBoCSDLApi/UploadFile/`, null, file)
      .then((res) => {
        if (res["success"]) {
          this.ModelDonGia.TapTin = res["filepath"];
          this.ModelDonGia.TenTapTin = file["0"].name;
          this.ModelDonGia.DungLuongTapTin = file["0"].size;
        } else {
        }
      });
  }
  deleteDonGia(id) {
    var ids = this.lsDonGia.filter((x) => x.Checked).map((x) => x.IDDonGia);
    this._notificationService.printConfirmationDialog(
      "Bạn có muốn xóa công trình đang chọn không?",
      () => {
        this._dataService
          .delete(
            `/api/CongBoCSDLApi/DeleteDonGias`,
            "ids",
            JSON.stringify(ids)
          )
          .subscribe((res) => {
            if (res) {
              this.loadCongBoDonGia();
              this._notificationService.printSuccessMessage(
                MessageContstants.DELETED_OK_MSG
              );
              this.selectedid = 0;
            } else {
            }
          });
      }
    );
  }
  deleteFile(id) {
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_TEPTIN,
      () => {
        this._dataService
          .deleteByUrl(
            `/api/CongBoCSDLApi/DeleteFile?iddelete=${id}&tabletype=2`
          )
          .subscribe((res) => {
            if (res != id) {
              this._notificationService.printErrorMessage(res);
            } else {
              this._notificationService.printSuccessMessage(
                "Xóa tệp tin thành công"
              );
              this.ModelDonGia.TapTin = "";
              this.ModelDonGia.TenTapTin = "";
              this.lsDonGia.forEach((element) => {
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
        `/api/CongBoCSDLApi/GetListPagingDonGia?page=${this.pageIndex}&pageSize=${this.pageSize}&idtinh=${this.idTinh}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}&loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.allDonGiaFilter = response.ItemsFilter;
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
        `/api/CongBoCSDLApi/GetListPagingDonGia?page=${this.pageIndex}&pageSize=${this.pageSize}&idtinh=${this.idTinh}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}
        &loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.allDonGiaFilter = response.ItemsFilter;
          this._dataService
            .postFile(
              "/api/CongBoCSDLApi/exportexceldongia",
              this.allDonGiaFilter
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
    pdfMake.createPdf(documentDefinition).download("dongia.pdf");
  }

  clickItem(item) {
    item.Checked = !item.Checked;
    let checks = this.lsDonGia.filter((x) => x.Checked);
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
    var itemChecks = this.lsDonGia.filter((x) => x.Checked);
    if (event.target["localName"] == "td") {
      if (itemChecks.length != 0) {
        if (itemChecks.length != 1) {
          item.Checked = true;
        } else {
          if (itemChecks[0].IDDonGia == item.IDDonGia)
            item.Checked = !item.Checked;
          else item.Checked = true;
        }
        itemChecks = [];
      } else {
        item.Checked = true;
      }
      this.lsDonGia.forEach((dm) => {
        if (dm.Checked == true && dm.IDDonGia != item.IDDonGia) {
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
    this.lsDonGia.forEach((x) => (x.Checked = ev.target.checked));
    let flag = this.lsDonGia.findIndex((x) => x.Checked);
    if (flag > -1) {
      this.flagDelete = false;
      this.flagEdit = true;
    } else {
      this.flagEdit = true;
      this.flagDelete = true;
    }
  }

  isAllChecked() {
    if (this.lsDonGia) return this.lsDonGia.every((_) => _.Checked);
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
    this.loadCongBoDonGia();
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
          .deleteByUrl("/api/CongBoCSDLApi/DeleteTapTinDonGia?id=" + file.Id)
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
    this.ModelDonGia.HieuLucNew = event.value;
  }

  public listVanBanThayThes: any[] = [];
  LoadVanBanThayThe() {
    this._dataService
      .get("/api/CongBoCSDLApi/getvbthaythedongia")
      .subscribe((response: any) => {
        this.listVanBanThayThes = response;
      });
  }

  public TenThayTheDonGia: string = "";
  typeaheadOnSelect(event) {
    // this.ModelDonGia.IdThayTheDonGia = event.item.IDDonGia;
    console.log(event.item);

    this.TenThayTheDonGia = "";
    let checkIdDaDuocThayThe = this.lstIdDaThayThe.filter(
      (x) => x == event.item.IDDonGia
    );
    let checks = this.lstMultiSelect.filter(
      (x) => x.IDDonGia == event.item.IDDonGia
    );

    if (checks.length > 0) {
      this._notificationService.printErrorMessage("Văn bản đã được chọn");
    } else if (checkIdDaDuocThayThe.length > 0) {
      this._notificationService.printErrorMessage("Văn bản đã được thay thế");
    } else if (event.item.IDDonGia == this.ModelDonGia.IDDonGia) {
      this._notificationService.printErrorMessage(
        "Không thể thay thế lại văn bản"
      );
    } else {
      this.lstMultiSelect.push({
        Name: event.item.Ten,
        IdLoaiThayThe: "",
        IdDonGiaThayThe: event.item.IDDonGia,
      });
    }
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
              .delete("/api/dongiathaythe/deletebyid", "id", item.Id)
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

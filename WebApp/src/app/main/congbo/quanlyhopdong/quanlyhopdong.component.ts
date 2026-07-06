import { saveAs } from "file-saver";
import { Subscription } from "rxjs";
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
import { MessageContstants } from "../../../core/common/message.constants";
import { ActivatedRoute, Router } from "@angular/router";

@Component({
  selector: "app-quanlyhopdong",
  templateUrl: "./quanlyhopdong.component.html",
  styleUrls: ["./quanlyhopdong.component.css"],
})
export class QuanlyhopdongComponent implements OnInit {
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
  public numberMask: any = this._utilityService.numberMask;
  public flagView: boolean = false;
  public flagEdit: boolean = true;
  public flagDelete: boolean = true;
  public conHieuLuc: boolean = false;
  public datepickerTuNgay = this._utilityService.datepickerOptsTuNgay;
  public datepickerDenNgay = this._utilityService.datepickerOptsDenNgay;
  public TuNgay: Date = null;
  public DenNgay: Date = null;
  lsCongTrinhs = [];
  filter = "";
  totalRow = 0;
  selectedid = 0;
  loaibanggias = [];
  idloaibanggia = 0;
  coquanbanhanhs = [];
  showpopup = false;
  ModelBangGia = {
    IDCongTrinh: 0,
    TenCongTrinh: "",
    DiaDiem: "",
    ChuDauTu: "",
    TMDT: null,
    congbo: -1,
    IsPublic: false,
    TapTin: "",
    MoTa: "",
    HieuLuc: null,
    NguoiKy: "",
    TrichYeu: "",
    TenTapTin: "",
    ConHieuLuc: 0,
    DungLuongTapTin: 0,
    DonViCungCapThongTin: "",
    SoDienThoai: "",
    DiaChiDonVi: "",
    NgayCungCapThongTin: null,
    DiaChiChuDauTu: "",
    DiaDiemXayDung: "",
    HinhThucDauTu: "",
    IdNhomDuAn: null,
    IdCapCongTrinh: null,
    IdNhomCongTrinh: null,
    CongSuat: "",
    NangLuc: "",
    SoQuyetDinh: "",
    NgayQuyetDinh: null,
    TongMucDauTu_GhiChu: "",
    CPBoiThuongHoTroTaiDinhCu: null,
    CPBoiThuongHoTroTaiDinhCu_GhiChu: "",
    CPXayDung: null,
    CPXayDung_GhiChu: "",
    CPThietBi: null,
    CPThietBi_GhiChu: "",
    CPQuanLyDuAn: null,
    CPQuanLyDuAn_GhiChu: "",
    CPTuVanDauTuXayDung: null,
    CPTuVanDauTuXayDung_GhiChu: "",
    CPKhac: null,
    CPKhac_GhiChu: "",
    CPDuPhong: null,
    CPDuPhong_GhiChu: "",
  };
  NgayBanHanh: Date;
  HieuLuc: Date;
  datepickerNgay = this._utilityService.datepickerOpts;
  lsconbos = [
    { id: 0, text: "Chưa xuất bản" },
    { id: 1, text: "Xuất bản" },
  ];

  public NgayCungCapThongTin: Date;
  public NgayQuyetDinh: Date;

  public capCongTrinhs: any[];
  public nhomCongTrinhs: any[];
  public nhomDuAns: any = {};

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

    this.loadHopDong();
    this.loadCongBo();
    this.loadKieuPdf();
    this.LoadFileSize();
    this.loadDanhMucDungChung();
  }

  loadDanhMucDungChung() {
    this.busy = this._dataService
      .get("/api/hopdongxaydung/getallcapcongtrinh/")
      .subscribe(
        (response: any) => {
          this.capCongTrinhs = [];
          this.capCongTrinhs = response.map((x) => ({
            id: x.Id,
            text: x.Ten,
          }));
        },
        (error) => this._dataService.handleError(error)
      );
    this.busy = this._dataService
      .get("/api/hopdongxaydung/getallnhomduan/")
      .subscribe(
        (response: any) => {
          this.nhomDuAns = [];
          this.nhomDuAns = response.map((x) => ({
            id: x.Id,
            text: x.Ten,
          }));
        },
        (error) => this._dataService.handleError(error)
      );
    this.busy = this._dataService
      .get("/api/hopdongxaydung/getallnhomcongtrinh/")
      .subscribe(
        (response: any) => {
          this.nhomCongTrinhs = [];
          this.nhomCongTrinhs = response.map((x) => ({
            id: x.Id,
            text: x.Ten,
          }));
        },
        (error) => this._dataService.handleError(error)
      );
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
    this.myInputVariable.nativeElement.value = "";
  }

  public lstHopDongFilter: any[] = [];
  public taptins: { [key: number]: any } = {};
  loadHopDong(num?: number) {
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
        `/api/hopdongxaydung/getlistpaging?pageIndex=${this.pageIndex}&pageSize=${this.pageSize}&keyword=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}`
      )
      .subscribe(
        (response: any) => {
          this.lsCongTrinhs = response.Items;
          this.taptins = response.TapTins;
          this.totalRow = response.TotalRows;
          this.selectedid = 0;
        },
        (error) => this._dataService.handleError(error)
      );
  }
  onChangeLoai(event) {
    this.idloaibanggia = event.value;
    this.pageIndex = 1;
    this.loadHopDong();
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadHopDong();
  }
  CongBoHopDong(id) {
    this._notificationService.printConfirmationDialog(
      "Bạn có muốn công bố công trình đang chọn không?",
      () => {
        var ids = this.lsCongTrinhs
          .filter((x) => x.Checked)
          .map((x) => x.IDCongTrinh);
        this._dataService
          .post(`/api/hopdongxaydung/updatecongbos/`, JSON.stringify(ids))
          .subscribe((res) => {
            this.loadHopDong();
            this._notificationService.printSuccessMessage(
              MessageContstants.CONGBO_OK_MSG
            );
          });
      }
    );
  }
  deleteHopDong(id) {
    this._notificationService.printConfirmationDialog(
      "Bạn có muốn xóa công trình đang chọn không?",
      () => {
        var ids = this.lsCongTrinhs
          .filter((x) => x.Checked)
          .map((x) => x.IDCongTrinh);
        this._dataService
          .delete(`/api/hopdongxaydung/deletes`, "ids", JSON.stringify(ids))
          .subscribe((res) => {
            if (res) {
              this.loadHopDong();
              this._notificationService.printSuccessMessage(
                MessageContstants.DELETED_OK_MSG
              );
            } else {
            }
          });
      }
    );
  }
  showEditHopDong(isView = false) {
    if (this.selectedid > 0) {
      this.entityFile = [];
      this.selectedFiles = [];
      this.busy = this._dataService
        .get("/api/hopdongxaydung/detail/" + this.selectedid)
        .subscribe(
          (response: any) => {
            console.log(response);
            this.showpopup = true;
            this.ModelBangGia = response.result;
            this.entityFile = response.files;
            this.HieuLuc =
              response.HieuLuc == null ? null : new Date(response.HieuLuc);
            this.NgayCungCapThongTin =
              this.ModelBangGia.NgayCungCapThongTin == null
                ? null
                : new Date(this.ModelBangGia.NgayCungCapThongTin);
            this.NgayQuyetDinh =
              this.ModelBangGia.NgayQuyetDinh == null
                ? null
                : new Date(this.ModelBangGia.NgayQuyetDinh);
            this.conHieuLuc = this.ModelBangGia.ConHieuLuc == 1 ? true : false;
            this.ModelBangGia.congbo = response.result.IsPublic == true ? 1 : 0;
            this.flagView = isView;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }
  saveChange() {
    this.ModelBangGia.TMDT = this._utilityService.MaskTienTe(
      this.ModelBangGia.TMDT
    );
    this.ModelBangGia.CPBoiThuongHoTroTaiDinhCu =
      this._utilityService.MaskTienTe(
        this.ModelBangGia.CPBoiThuongHoTroTaiDinhCu
      );
    this.ModelBangGia.CPXayDung = this._utilityService.MaskTienTe(
      this.ModelBangGia.CPXayDung
    );
    this.ModelBangGia.CPThietBi = this._utilityService.MaskTienTe(
      this.ModelBangGia.CPThietBi
    );
    this.ModelBangGia.CPQuanLyDuAn = this._utilityService.MaskTienTe(
      this.ModelBangGia.CPQuanLyDuAn
    );
    this.ModelBangGia.CPTuVanDauTuXayDung = this._utilityService.MaskTienTe(
      this.ModelBangGia.CPTuVanDauTuXayDung
    );
    this.ModelBangGia.CPKhac = this._utilityService.MaskTienTe(
      this.ModelBangGia.CPKhac
    );
    this.ModelBangGia.CPDuPhong = this._utilityService.MaskTienTe(
      this.ModelBangGia.CPDuPhong
    );
    if (this.HieuLuc != null) {
      this.ModelBangGia.HieuLuc = moment(this.HieuLuc).format("DD/MM/YYYY");
    } else {
      this.ModelBangGia.HieuLuc = null;
    }
    if (this.NgayCungCapThongTin != null) {
      this.ModelBangGia.NgayCungCapThongTin = moment(
        this.NgayCungCapThongTin
      ).format("DD/MM/YYYY");
    } else {
      this.ModelBangGia.NgayCungCapThongTin = null;
    }
    if (this.NgayQuyetDinh != null) {
      this.ModelBangGia.NgayQuyetDinh = moment(this.NgayQuyetDinh).format(
        "DD/MM/YYYY"
      );
    } else {
      this.ModelBangGia.NgayQuyetDinh = null;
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
    this._dataService
      .postFile(`/api/hopdongxaydung/update/`, formData)
      .subscribe((res) => {
        this.modalAddEdit.hide();
        this.ModelBangGia = {
          IDCongTrinh: 0,
          TenCongTrinh: "",
          DiaDiem: "",
          ChuDauTu: "",
          TMDT: null,
          congbo: -1,
          IsPublic: false,
          TapTin: "",
          MoTa: "",
          HieuLuc: null,
          NguoiKy: "",
          TrichYeu: "",
          TenTapTin: "",
          ConHieuLuc: 0,
          DungLuongTapTin: 0,
          DonViCungCapThongTin: "",
          SoDienThoai: "",
          DiaChiDonVi: "",
          NgayCungCapThongTin: null,
          DiaChiChuDauTu: "",
          DiaDiemXayDung: "",
          HinhThucDauTu: "",
          IdNhomDuAn: null,
          IdCapCongTrinh: null,
          IdNhomCongTrinh: null,
          CongSuat: "",
          NangLuc: "",
          SoQuyetDinh: "",
          NgayQuyetDinh: null,
          TongMucDauTu_GhiChu: "",
          CPBoiThuongHoTroTaiDinhCu: null,
          CPBoiThuongHoTroTaiDinhCu_GhiChu: "",
          CPXayDung: null,
          CPXayDung_GhiChu: "",
          CPThietBi: null,
          CPThietBi_GhiChu: "",
          CPQuanLyDuAn: null,
          CPQuanLyDuAn_GhiChu: "",
          CPTuVanDauTuXayDung: null,
          CPTuVanDauTuXayDung_GhiChu: "",
          CPKhac: null,
          CPKhac_GhiChu: "",
          CPDuPhong: null,
          CPDuPhong_GhiChu: "",
        };
        this.loadHopDong();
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
            `/api/CongBoCSDLApi/DeleteFile?iddelete=${id}&tabletype=5`
          )
          .subscribe((res) => {
            if (res != id) {
              this._notificationService.printErrorMessage(res);
            } else {
              this._notificationService.printSuccessMessage(
                "Xóa tệp tin thành công"
              );
              this.ModelBangGia.TapTin = "";
              this.lsCongTrinhs.forEach((element) => {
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
        `/api/hopdongxaydung/getlistpaging?pageIndex=${this.pageIndex}&pageSize=${this.pageSize}&keyword=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}`
      )
      .subscribe(
        (response: any) => {
          this.lstHopDongFilter = response.FilterItems;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public baseFolder = SystemConstants.BASE_API;
  exportExcel() {
    this.busy = this._dataService
      .get(
        `/api/hopdongxaydung/getlistpaging?pageIndex=${this.pageIndex}&pageSize=${this.pageSize}&keyword=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}`
      )
      .subscribe(
        (response: any) => {
          this.lstHopDongFilter = response.FilterItems;
          this._dataService
            .postFile(
              "/api/hopdongxaydung/exportexcelhopdong",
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
    pdfMake.createPdf(documentDefinition).download("quanlyhopdong.pdf");
  }

  getNameFile(name: string) {
    if (name != null && name != "") {
      let index = name.lastIndexOf("/");
      let newName = name.slice(index + 1, name.length);
      return newName;
    }
  }
  clickItem(item) {
    item.Checked = !item.Checked;
    let checks = this.lsCongTrinhs.filter((x) => x.Checked);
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
    this.selectedid = item.IDCongTrinh;
    var itemChecks = this.lsCongTrinhs.filter((x) => x.Checked);
    if (event.target["localName"] == "td") {
      if (itemChecks.length != 0) {
        if (itemChecks.length != 1) {
          item.Checked = true;
        } else {
          if (itemChecks[0].IDCongTrinh == item.IDCongTrinh)
            item.Checked = !item.Checked;
          else item.Checked = true;
        }
        itemChecks = [];
      } else {
        item.Checked = true;
      }
      this.lsCongTrinhs.forEach((dm) => {
        if (dm.Checked == true && dm.IDCongTrinh != item.IDCongTrinh) {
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
    this.lsCongTrinhs.forEach((x) => (x.Checked = ev.target.checked));
    let flag = this.lsCongTrinhs.findIndex((x) => x.Checked);
    if (flag > -1) {
      this.flagDelete = false;
      this.flagEdit = true;
    } else {
      this.flagEdit = true;
      this.flagDelete = true;
    }
  }

  isAllChecked() {
    if (this.lsCongTrinhs) return this.lsCongTrinhs.every((_) => _.Checked);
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
    this.loadHopDong();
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
          .deleteByUrl("/api/hopdongxaydung/DeleteFile?iddelete=" + file.Id)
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
}

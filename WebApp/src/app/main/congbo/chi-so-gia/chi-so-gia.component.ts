import { saveAs } from "file-saver";
import { Subscription } from "rxjs";
import { Component, OnInit, ViewChild, ElementRef } from "@angular/core";
import { DataService } from "../../../core/services/data.service";
import { SystemConstants } from "../../../core/common/system.constants";
import { ModalDirective } from "ngx-bootstrap";
import { UploadService } from "../../../core/services/upload.service";
import { UtilityService } from "../../../core/services/utility.service";
import { NotificationService } from "../../../core/services/notification.service";
import * as XLSX from "xlsx";
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";
import { AuthenService } from "../../../core/services/authen.service";
import * as htmlToPdfmake from "html-to-pdfmake";
import { MessageContstants } from "../../../core/common/message.constants";
import { data } from "jquery";

@Component({
  selector: "app-chi-so-gia",
  templateUrl: "./chi-so-gia.component.html",
  styleUrls: ["./chi-so-gia.component.css"],
})
export class ChiSoGiaComponent implements OnInit {
  constructor(
    private _dataService: DataService,
    private _uploadService: UploadService,
    private _utilityService: UtilityService,
    public _authenService: AuthenService,
    private _notificationService: NotificationService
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
  lstChiSoGia = [];
  filter = "";
  namgocs = [];
  namcongbos = [];
  totalRow = 0;
  selectedid = 0;
  loaidinhmucs = [];
  idnhomdinhmuc = 0;
  tinhs = [];
  donvibanhanhs = [];
  showpopup = false;
  ModelCSG: any = {};
  idTinh = "";
  Quy = 0;
  NgayBanHanh: Date;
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
  @ViewChild("modalShowError") public modalShowError: ModalDirective;
  @ViewChild("inputFile") myInputVariable: ElementRef;

  ngOnInit() {
    if (localStorage.getItem("congbo") != null) {
      this.idTrangThaiCongBo = localStorage.getItem("congbo");
    }
    localStorage.removeItem("congbo");
    this.loadDonViBanHanh();
    this.loadNam();
    this.loadDSChiSoGia();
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
    this.loadDSChiSoGia();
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
  loadNam() {
    for (let n = 2000; n <= 2030; n++) {
      this.namgocs.push({ id: n, text: n });
      if (n > 2010) {
        this.namcongbos.push({ id: n, text: n });
      }
    }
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
  getTenCoQuan(idTinh) {
    if (idTinh > 0)
      if (this.tinhs.find((x) => x.id == idTinh) != undefined)
        return this.tinhs.find((x) => x.id == idTinh).text;
      else return "";
    else return "";
  }
  loadCoquanbanhanh() {
    this._dataService.get(`/api/CongBoCSDLApi/GetCoquanbanhanh`).subscribe(
      (response: any) => {
        this.tinhs.push({ id: "", text: "Tất cả Tỉnh/Thành phố" });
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
    this.loadDSChiSoGia();
  }

  onChangeTinh(event) {
    this.idTinh = event.value;
    this.loadDSChiSoGia();
  }

  public idHieuLuc = "";
  onChangeHieuLuc(event) {
    this.idHieuLuc = event.value;
    this.loadDSChiSoGia();
  }
  public lstChiSoGiaFilter: any[] = [];
  public taptins: { [key: number]: any } = {};
  loadDSChiSoGia(num?: number) {
    let tuNgay = null;
    if (this.TuNgay != null) tuNgay = moment(this.TuNgay).format("MM/DD/YYYY");
    let denNgay = null;
    if (this.DenNgay != null)
      denNgay = moment(this.DenNgay).format("MM/DD/YYYY");
    if (num) {
      this.pageIndex = num;
    }
    this.taptins = {};
    this.busy = this._dataService
      .get(
        `/api/chisogiaapi/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&IdTinh=${this.idTinh}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}&tinh=${this.idTinh}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}
        &loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lstChiSoGia = response.Items;
          this.taptins = response.TapTins;
          this.totalRow = response.TotalRows;
          this.selectedid = 0;
        },
        (error) => this._dataService.handleError(error)
      );
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadDSChiSoGia();
  }
  onChangeLoai(event) {
    this.idnhomdinhmuc = event.value;
    this.pageIndex = 1;
    this.loadDSChiSoGia();
  }

  deleteCSG(id) {
    var ids = this.lstChiSoGia
      .filter((x) => x.Checked)
      .map((x) => x.IDChiSoGia);
    this._notificationService.printConfirmationDialog(
      "Bạn có muốn xóa công trình đang chọn không?",
      () => {
        this._dataService
          .delete(`/api/chisogiaapi/deletes`, "ids", JSON.stringify(ids))
          .subscribe((res) => {
            if (res) {
              this.loadDSChiSoGia();
              this._notificationService.printSuccessMessage(
                MessageContstants.DELETED_OK_MSG
              );
            } else {
            }
          });
      }
    );
  }
  showAddLinkCSG() {
    this.ModelCSG = {};
    //this.fileExcell.nativeElement.value = "";
    this.entityFile = [];
    this.ModelCSG.NamGoc = 0;
    this.ModelCSG.NamCongBo = 0;
    this.ModelCSG.IDTinh = 0;
    this.ModelCSG.HieuLucNew = 1;
    this.Quy = 0;
    this.NgayThangVanBan = null;
    this.HieuLuc = null;
    this.selectedFiles = [];
    this.tenFileImport = undefined;
    this.modalAddEdit.show();
    this.showpopup = true;
  }
  public flagXem: boolean = false;
  showEditDinhMuc(isView: boolean) {
    this.ModelCSG = {};
    this.selectedFiles = [];
    this.ModelCSG.NamGoc = 0;
    this.ModelCSG.NamCongBo = 0;
    this.ModelCSG.NamApDung = 0;
    this.ModelCSG.IDTinh = 0;
    this.Quy = 0;
    this.errCheck = "";
    this.flagXem = isView;
    var csg = this.lstChiSoGia.filter((x) => x.Checked)[0];
    if (csg.IDChiSoGia != undefined) {
      this.entityFile = [];
      this.selectedFiles = [];
      var data = this._dataService
        .get(`/api/chisogiaapi/getbyid/` + csg.IDChiSoGia)
        .subscribe(
          (response: any) => {
            debugger;
            this.ModelCSG = response.result;
            console.log(this.ModelCSG);
            this.entityFile = response.files;
            this.ModelCSG.IsPublic = this.ModelCSG.IsPublic == true ? 1 : 0;
            this.modalAddEdit.show();
            this.showpopup = true;
            this.Quy = parseInt(this.ModelCSG.Quy);
            this.NgayThangVanBan =
              this.ModelCSG.NgayThangVanBan == null
                ? null
                : new Date(this.ModelCSG.NgayThangVanBan);
            this.HieuLuc =
              this.ModelCSG.HieuLuc == null
                ? null
                : new Date(this.ModelCSG.HieuLuc);
            this.conHieuLuc = this.ModelCSG.ConHieuLuc;
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }
  CloseModal(flagXem) {
    this.ModelCSG = {};
    this.ModelCSG.NamGoc = 0;
    this.ModelCSG.NamCongBo = 0;
    this.ModelCSG.NamApDung = 0;
    this.ModelCSG.IDTinh = 0;
    this.Quy = 0;
    if (!flagXem) this.fileExcell.nativeElement.value = "";
    this.modalAddEdit.hide();
  }
  public NgayThangVanBan: Date;
  public HieuLuc: Date;
  public errCheck: any = "Kiểm tra trước!";
  saveChange() {
    this.ModelCSG.Quy = this.Quy;
    this.Quy = parseInt(this.ModelCSG.Quy);
    this.ModelCSG.NgayThangVanBan =
      this.NgayThangVanBan == null
        ? null
        : moment(this.NgayThangVanBan).format("DD/MM/YYYY");
    this.ModelCSG.HieuLuc =
      this.HieuLuc == null ? null : moment(this.HieuLuc).format("DD/MM/YYYY");
    this.ModelCSG.IsPublic =
      this.ModelCSG.IsPublic != null ? parseInt(this.ModelCSG.IsPublic) : 0;
    if (this.conHieuLuc == false) {
      this.ModelCSG.ConHieuLuc = 0;
    } else {
      this.ModelCSG.ConHieuLuc = 1;
    }
    let formData: FormData = new FormData();
    if (this.selectedFiles != undefined) {
      for (let i = 0; i < this.selectedFiles.length; i++) {
        formData.append(
          "TapTinDinhKem[]",
          this.selectedFiles[i],
          this.selectedFiles[i].name
        );
      }
    }
    if (this.fileExcell.nativeElement.files[0] != undefined)
      formData.append(
        "FileImport",
        this.fileExcell.nativeElement.files[0],
        this.fileExcell.nativeElement.files[0].name
      );
    formData.append("model", JSON.stringify(this.ModelCSG));
    if (!this.ModelCSG.IDChiSoGia) {
      this._dataService
        .postFile(`/api/chisogiaapi/add`, formData)
        .subscribe((res) => {
          this.loadDSChiSoGia();
          if (this.fileExcell.nativeElement.files[0] != undefined) {
            this.AddDataChiTiet(res);
          }
          this.ModelCSG = {};
          this.modalAddEdit.hide();
          this._notificationService.printSuccessMessage(
            MessageContstants.CREATED_OK_MSG
          );
        });
    } else {
      this._dataService
        .postFile(`/api/chisogiaapi/update`, formData)
        .subscribe((res) => {
          this.modalAddEdit.hide();
          this.loadDSChiSoGia();
          if (this.fileExcell.nativeElement.files[0] != undefined) {
            this.AddDataChiTiet(res);
          }
          this._notificationService.printSuccessMessage(
            MessageContstants.UPDATED_OK_MSG
          );
          this.ModelCSG = {};
        });
    }
  }
  capnhap() {
    this._dataService
      .get(`/api/chisogiaapi/deletechitiet?id=` + this.ModelCSG.IDChiSoGia)
      .subscribe(
        (response: any) => {
          this.AddDataChiTiet(this.ModelCSG.IDChiSoGia);
          this.modalAddEdit.hide();
          this._notificationService.printSuccessMessage("Cập nhập thành công");
        },
        (error) => this._dataService.handleError(error)
      );
  }
  checkFile() {
    this.errCheck = "Đang kiểm tra file ...........";
    this.file = this.fileExcell.nativeElement.files[0];
    if (this.file != undefined) {
      let fileReader = new FileReader();
      fileReader.onload = (e) => {
        this.arrayBuffer = fileReader.result;
        var data = new Uint8Array(this.arrayBuffer);
        var arr = new Array();
        for (var i = 0; i != data.length; ++i)
          arr[i] = String.fromCharCode(data[i]);
        var workbook = XLSX.read(arr.join(""), { type: "binary" });
        // sheet 0
        var sheet0 = XLSX.utils.sheet_to_json(
          workbook.Sheets[workbook.SheetNames[0]],
          { raw: true, header: 1, blankrows: false, defval: null }
        );
        let soHieu = sheet0[7][2];
        let namCongBo = this.ModelCSG.NamApDung; // sheet0[8][2];
        let namGoc = sheet0[9][2];
        // sheet 1
        var sheet1 = XLSX.utils.sheet_to_json(
          workbook.Sheets[workbook.SheetNames[1]],
          { raw: true, header: 1, blankrows: false, defval: null }
        );
        sheet1.splice(0, 4); // xóa 4 dòng đầu
        sheet1.splice(sheet1.length - 6, 6); // xóa 5 dòng cuối
        let dataCheck = [];
        var indexSheet1 = 2;

        for (let i = 2; i < sheet1.length; i++) {
          let item = sheet1[i];
          for (let j = 4; j < 9; j++) {
            let thang = null;
            let thangSS = null;
            let quy = null;
            let quySS = null;
            if (j < 7) {
              thang = parseInt(sheet1[0][j].split("/", 1)[0]);
              thangSS =
                sheet1[0][j + 5] != null
                  ? parseInt(sheet1[0][j + 5].split("/", 1)[0])
                  : "";
            } else if (j == 7) {
              quy = parseInt(sheet1[0][j].split("/", 1)[0]);
              quySS =
                sheet1[0][j + 5] != null
                  ? parseInt(sheet1[0][j + 5].split("/", 1)[0])
                  : "";
            }

            dataCheck.push({
              Sheet: 1,
              Row: indexSheet1,
              KhuVuc: item[1],
              SoHieu: "",
              Thang: thang,
              Quy: quy,
              NamCongBo: namCongBo,
              ChiSoGia: this.ChuanHoaSo(item[j]),
              ThangSoSanh: thangSS,
              NamSoSanh: "",
              QuySoSanh: quySS,
              ChiSoGiaSoSanh: item[j + 5],
              VL: null,
              NC: null,
              MTC: null,
              SoSanhVL: null,
              SoSanhNC: null,
              SoSanhMTC: null,
            });
          }
          indexSheet1++;
        }
        // sheet 2
        let sheet2 = XLSX.utils.sheet_to_json(
          workbook.Sheets[workbook.SheetNames[2]],
          { raw: true, header: 1, blankrows: false, defval: null }
        );
        sheet2.splice(0, 4); // xóa 4 dòng đầu
        sheet2.splice(sheet2.length - 6, 6); // xóa 5 dòng cuối
        var indexSheet2 = 2;
        for (let i = 2; i < sheet2.length; i++) {
          let item = sheet2[i];
          for (let j = 4; j < 9; j++) {
            let thang = null;
            let thangSS = null;
            let quy = null;
            let quySS = null;
            if (j < 7) {
              thang = parseInt(sheet2[0][j].split("/", 1)[0]);
              thangSS =
                sheet2[0][j + 5] != null
                  ? parseInt(sheet2[0][j + 5].split("/", 1)[0])
                  : "";
            } else if (j == 7) {
              quy = parseInt(sheet2[0][j].split("/", 1)[0]);
              quySS =
                sheet2[0][j + 5] != null
                  ? parseInt(sheet2[0][j + 5].split("/", 1)[0])
                  : "";
            }

            dataCheck.push({
              Sheet: 2,
              Row: indexSheet2,
              KhuVuc: item[1],
              SoHieu: "",
              Thang: thang,
              Quy: quy,
              NamCongBo: namCongBo,
              ChiSoGia: this.ChuanHoaSo(item[j]),
              ThangSoSanh: thangSS,
              NamSoSanh: "",
              QuySoSanh: quySS,
              ChiSoGiaSoSanh: item[j + 5],
              VL: null,
              NC: null,
              MTC: null,
              SoSanhVL: null,
              SoSanhNC: null,
              SoSanhMTC: null,
            });
          }
          indexSheet2++;
        }
        // sheet 4
        let sheet3 = XLSX.utils.sheet_to_json(
          workbook.Sheets[workbook.SheetNames[3]],
          { raw: true, header: 1, blankrows: false, defval: null }
        );
        sheet3.splice(0, 4); // xóa 4 dòng đầu
        sheet3.splice(sheet3.length - 6, 6); // xóa 5 dòng cuối
        var indexSheet3 = 3;
        for (let i = 3; i < sheet3.length; i++) {
          let item = sheet3[i];
          for (let j = 4; j < 19; j = j + 3) {
            let thang = null;
            let quy = null;
            let thangSS = null;
            let quySS = null;
            if (j < 13) {
              thang = parseInt(sheet3[0][j].split("/", 1)[0]);
              thangSS =
                sheet3[0][j + 15] != null
                  ? parseInt(sheet3[0][j + 15].split("/", 1)[0])
                  : "";
            } else if (j == 13) {
              quy = parseInt(sheet3[0][j].split("/", 1)[0]);
              quySS =
                sheet3[0][j + 15] != null
                  ? parseInt(sheet3[0][j + 15].split("/", 1)[0])
                  : "";
            }
            dataCheck.push({
              Sheet: 3,
              Row: indexSheet3,
              KhuVuc: item[1],
              SoHieu: "",
              Thang: thang,
              Quy: quy,
              NamCongBo: namCongBo,
              ChiSoGia: 0,
              ThangSoSanh: thangSS,
              NamSoSanh: "",
              QuySoSanh: quySS,
              ChiSoGiaSoSanh: 0,
              VL: this.ChuanHoaSo(item[j]),
              NC: this.ChuanHoaSo(item[j + 1]),
              MTC: this.ChuanHoaSo(item[j + 2]),
              SoSanhVL: this.ChuanHoaSo(item[j + 15]),
              SoSanhNC: this.ChuanHoaSo(item[j + 16]),
              SoSanhMTC: this.ChuanHoaSo(item[j + 17]),
            });
          }
          indexSheet3++;
        }
        // sheet 5
        let sheet4 = XLSX.utils.sheet_to_json(
          workbook.Sheets[workbook.SheetNames[4]],
          { raw: true, header: 1, blankrows: false, defval: null }
        );
        sheet4.splice(0, 4); // xóa 4 dòng đầu
        sheet4.splice(sheet4.length - 6, 6); // xóa 5 dòng cuối
        var indexSheet4 = 2;
        for (let i = 2; i < sheet4.length; i++) {
          let item = sheet4[i];
          for (let j = 3; j < 8; j++) {
            let thang = null;
            let quy = null;
            let thangSS = null;
            let quySS = null;
            if (j < 6) {
              thang = parseInt(sheet4[0][j].split("/", 1)[0]);
              thangSS =
                sheet4[0][j + 5] != null
                  ? parseInt(sheet4[0][j + 5].split("/", 1)[0])
                  : "";
            } else if (j == 6) {
              quy = parseInt(sheet4[0][j].split("/", 1)[0]);
              quySS =
                sheet4[0][j + 5] != null
                  ? parseInt(sheet4[0][j + 5].split("/", 1)[0])
                  : "";
            }

            dataCheck.push({
              Sheet: 4,
              Row: indexSheet4,
              KhuVuc: item[1],
              SoHieu: "",
              Thang: thang,
              Quy: quy,
              NamCongBo: namCongBo,
              ChiSoGia: this.ChuanHoaSo(item[j]),
              ThangSoSanh: thangSS,
              NamSoSanh: "",
              QuySoSanh: quySS,
              ChiSoGiaSoSanh: item[j + 5],
              VL: null,
              NC: null,
              MTC: null,
              SoSanhVL: null,
              SoSanhNC: null,
              SoSanhMTC: null,
            });
          }
          indexSheet4++;
        }
        this._dataService
          .post("/api/chisogiaapi/checkfile", JSON.stringify(dataCheck))
          .subscribe(
            (response: any) => {
              this.errCheck = response;
              if (this.errCheck == "") {
                this.saveChange();
              } else {
                this.modalShowError.show();
              }
            },
            (error) => this._dataService.handleError(error)
          );
      };
      fileReader.readAsArrayBuffer(this.file);
    } else {
      this.saveChange();
    }
  }
  CongBoCSG(selectedid) {
    var ids = this.lstChiSoGia
      .filter((x) => x.Checked)
      .map((x) => x.IDChiSoGia);
    this._dataService
      .post(`/api/chisogiaapi/updatecongbos/`, JSON.stringify(ids))
      .subscribe((res) => {
        this.loadDSChiSoGia();
        this._notificationService.printSuccessMessage(
          MessageContstants.CONGBO_OK_MSG
        );
      });
  }
  file: File;
  fileTemp: any;
  @ViewChild("fileExcellUpload") fileExcell: ElementRef;
  arrayBuffer: any;
  public _lsXayDungCT: any[];
  public _lsPhanXD: any[];
  public _lsVLNCMTC: any[];
  public _lsVLCY: any[];
  AddDataChiTiet(idChiSoGia) {
    this.file = this.fileExcell.nativeElement.files[0];
    let fileReader = new FileReader();
    fileReader.onload = (e) => {
      this.arrayBuffer = fileReader.result;
      var data = new Uint8Array(this.arrayBuffer);
      var arr = new Array();
      for (var i = 0; i != data.length; ++i)
        arr[i] = String.fromCharCode(data[i]);
      var workbook = XLSX.read(arr.join(""), { type: "binary" });
      // sheet 0
      var sheet0 = XLSX.utils.sheet_to_json(
        workbook.Sheets[workbook.SheetNames[0]],
        { raw: true, header: 1, blankrows: false, defval: null }
      );
      let namCongBo = this.ModelCSG.NamApDung; // sheet0[8][2];
      // sheet 1
      this._lsXayDungCT = XLSX.utils.sheet_to_json(
        workbook.Sheets[workbook.SheetNames[1]],
        { raw: true, header: 1, blankrows: false, defval: null }
      );
      this.xuLyDaTaXDCT(this._lsXayDungCT, idChiSoGia, namCongBo);
      // sheet 2
      this._lsPhanXD = XLSX.utils.sheet_to_json(
        workbook.Sheets[workbook.SheetNames[2]],
        { raw: true, header: 1, blankrows: false, defval: null }
      );
      this.xuLyDaTaXD(this._lsPhanXD, idChiSoGia, namCongBo);
      // sheet 4
      this._lsVLNCMTC = XLSX.utils.sheet_to_json(
        workbook.Sheets[workbook.SheetNames[3]],
        { raw: true, header: 1, blankrows: false, defval: null }
      );
      this.xuLyDaTaVLNCMTC(this._lsVLNCMTC, idChiSoGia, namCongBo);
      // sheet 5
      this._lsVLCY = XLSX.utils.sheet_to_json(
        workbook.Sheets[workbook.SheetNames[4]],
        { raw: true, header: 1, blankrows: false, defval: null }
      );
      this.xuLyDaTaVLYC(this._lsVLCY, idChiSoGia, namCongBo);
    };
    fileReader.readAsArrayBuffer(this.file);
  }

  xuLyDaTaXDCT(lst, idChiSoGia, namCongBo) {
    let dataImport = [];
    lst.splice(0, 4); // xóa 4 dòng đầu
    for (let i = 2; i < lst.length; i++) {
      let item = lst[i];
      for (let j = 4; j < 9; j++) {
        let thang = null;
        let thangSS = null;
        let quy = null;
        let quySS = null;
        if (j < 7) {
          thang = parseInt(lst[0][j].split("/", 1)[0]);
          thangSS =
            lst[0][j + 5] != null
              ? parseInt(lst[0][j + 5].split("/", 1)[0])
              : "";
        } else if (j == 7) {
          quy = this.getQuyByText(lst[0][j].split("/", 1)[0]);
          if (lst[0][j + 5] != null)
            quySS = this.getQuyByText(lst[0][j + 5].split("/", 1)[0]);
        }

        dataImport.push({
          IDChiSoGia: idChiSoGia,
          KhuVuc: item[1],
          NamCongBo: namCongBo,
          TenCongTrinh: item[3],
          LoaiCongTrinh: item[2],
          ChiSoGia: this.ChuanHoaSo(item[j]),
          Thang: thang,
          Quy: quy,
          ThangSoSanh: thangSS,
          QuySoSanh: quySS,
          NamSoSanh: "",
          ChiSoGiaSoSanh: item[j + 5],
        });
      }
    }

    if (dataImport.length > 0) {
      this._dataService
        .post("/api/chisogiaapi/csg_xdct/addlist", JSON.stringify(dataImport))
        .subscribe(
          (response: any) => {},
          (error) => this._dataService.handleError(error)
        );
    }
  }

  getQuyByText(sQuy): number {
    let quySS;
    switch (sQuy) {
      case "I": {
        quySS = 1;
        break;
      }
      case "II": {
        quySS = 2;
        break;
      }
      case "III": {
        quySS = 3;
        break;
      }
      case "IV": {
        quySS = 4;
        break;
      }
    }
    return quySS;
  }

  xuLyDaTaXD(lst, idChiSoGia, namCongBo) {
    let dataImport = [];
    lst.splice(0, 4); // xóa 4 dòng đầu

    for (let i = 2; i < lst.length; i++) {
      let item = lst[i];
      for (let j = 4; j < 9; j++) {
        let thang = null;
        let thangSS = null;
        let quy = null;
        let quySS = null;
        if (j < 7) {
          thang = parseInt(lst[0][j].split("/", 1)[0]);
          thangSS =
            lst[0][j + 5] != null
              ? parseInt(lst[0][j + 5].split("/", 1)[0])
              : "";
        } else if (j == 7) {
          quy = this.getQuyByText(lst[0][j].split("/", 1)[0]);
          if (lst[0][j + 5] != null)
            quySS = this.getQuyByText(lst[0][j + 5].split("/", 1)[0]);
        }

        dataImport.push({
          IDChiSoGia: idChiSoGia,
          KhuVuc: item[1],
          NamCongBo: namCongBo,
          TenCongTrinh: item[3],
          LoaiCongTrinh: item[2],
          ChiSoGia: this.ChuanHoaSo(item[j]),
          Thang: thang,
          Quy: quy,
          ThangSoSanh: thangSS,
          QuySoSanh: quySS,
          NamSoSanh: "",
          ChiSoGiaSoSanh: item[j + 5],
        });
      }
    }

    if (dataImport.length > 0) {
      this._dataService
        .post("/api/chisogiaapi/csg_xd/addlist", JSON.stringify(dataImport))
        .subscribe(
          (response: any) => {},
          (error) => this._dataService.handleError(error)
        );
    }
  }

  xuLyDaTaVLNCMTC(lst, idChiSoGia, namCongBo) {
    let dataImport = [];
    lst.splice(0, 4); // xóa 4 dòng đầu

    for (let i = 3; i < lst.length; i++) {
      let item = lst[i];
      for (let j = 4; j < 19; j = j + 3) {
        let thang = null;
        let quy = null;
        let thangSS = null;
        let quySS = null;
        if (j < 13) {
          thang = parseInt(lst[0][j].split("/", 1)[0]);
          thangSS =
            lst[0][j + 15] != null
              ? parseInt(lst[0][j + 15].split("/", 1)[0])
              : "";
        } else if (j == 13) {
          quy = this.getQuyByText(lst[0][j].split("/", 1)[0]);
          if (lst[0][j + 15] != null)
            quySS = this.getQuyByText(lst[0][j + 15].split("/", 1)[0]);
        }
        dataImport.push({
          IDChiSoGia: idChiSoGia,
          KhuVuc: item[1],
          NamCongBo: namCongBo,
          TenCongTrinh: item[3],
          LoaiCongTrinh: item[2],
          VL: this.ChuanHoaSo(item[j]),
          NC: this.ChuanHoaSo(item[j + 1]),
          MTC: this.ChuanHoaSo(item[j + 2]),
          Thang: thang,
          Quy: quy,
          ThangSoSanh: thangSS,
          QuySoSanh: quySS,
          NamSoSanh: "",
          SoSanhVL: this.ChuanHoaSo(item[j + 15]),
          SoSanhNC: this.ChuanHoaSo(item[j + 16]),
          SoSanhMTC: this.ChuanHoaSo(item[j + 17]),
        });
      }
    }

    if (dataImport.length > 0) {
      this._dataService
        .post(
          "/api/chisogiaapi/csg_vlncmtc/addlist",
          JSON.stringify(dataImport)
        )
        .subscribe(
          (response: any) => {},
          (error) => this._dataService.handleError(error)
        );
    }
  }

  xuLyDaTaVLYC(lst, idChiSoGia, namCongBo) {
    let dataImport = [];
    lst.splice(0, 4); // xóa 4 dòng đầu

    for (let i = 2; i < lst.length; i++) {
      let item = lst[i];
      for (let j = 3; j < 8; j++) {
        let thang = null;
        let quy = null;
        let thangSS = null;
        let quySS = null;
        if (j < 6) {
          thang = parseInt(lst[0][j].split("/", 1)[0]);
          thangSS =
            lst[0][j + 5] != null
              ? parseInt(lst[0][j + 5].split("/", 1)[0])
              : "";
        } else if (j == 6) {
          quy = this.getQuyByText(lst[0][j].split("/", 1)[0]);
          if (lst[0][j + 5] != null)
            quySS = this.getQuyByText(lst[0][j + 5].split("/", 1)[0]);
        }
        dataImport.push({
          IDChiSoGia: idChiSoGia,
          KhuVuc: item[1],
          NamCongBo: namCongBo,
          TenCongTrinh: item[2],
          ChiSoGia: this.ChuanHoaSo(item[j]),
          Thang: thang,
          Quy: quy,
          ThangSoSanh: thangSS,
          QuySoSanh: quySS,
          NamSoSanh: "",
          ChiSoGiaSoSanh: item[j + 5],
        });
      }
    }

    if (dataImport.length > 0) {
      this._dataService
        .post("/api/chisogiaapi/csg_vlcy/addlist", JSON.stringify(dataImport))
        .subscribe(
          (response: any) => {},
          (error) => this._dataService.handleError(error)
        );
    }
  }

  onUpload(event) {
    const file = event.currentTarget.files;
    this._uploadService
      .postWithFile(`/api/chisogiaapi/UploadFile/`, null, file)
      .then((res) => {
        if (res["success"]) {
          this.ModelCSG.TapTin = res["filepath"];
          this.ModelCSG.TenTapTin = file["0"].name;
          this.ModelCSG.DungLuongTapTin = file["0"].size;
        } else {
        }
      });
  }
  ChuanHoaSo(soString: any): string {
    if (typeof soString == "string") {
      return soString.trim().replace(" ", "");
    } else if (typeof soString == "number") {
      return soString.toString();
    } else {
      return "0";
    }
  }
  deleteFile(id) {
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_TEPTIN,
      () => {
        this._dataService
          .deleteByUrl(`/api/chisogiaapi/DeleteFile?iddelete=${id}&tabletype=3`)
          .subscribe((res) => {
            if (res != id) {
              this._notificationService.printErrorMessage(res);
            } else {
              this._notificationService.printSuccessMessage(
                "Xóa tệp tin thành công"
              );
              this.ModelCSG.TapTin = "";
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
        `/api/chisogiaapi/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&IdTinh=${this.idTinh}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lstChiSoGiaFilter = response.FilterItems;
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
        `/api/chisogiaapi/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&IdTinh=${this.idTinh}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}
        &loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lstChiSoGiaFilter = response.FilterItems;
          this._dataService
            .postFile(
              "/api/chisogiaapi/exportexcelchisogia",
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
    pdfMake.createPdf(documentDefinition).download("chisogia.pdf");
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
    let checks = this.lstChiSoGia.filter((x) => x.Checked);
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
    var itemChecks = this.lstChiSoGia.filter((x) => x.Checked);
    if (event.target["localName"] == "td") {
      if (itemChecks.length != 0) {
        if (itemChecks.length != 1) {
          item.Checked = true;
        } else {
          if (itemChecks[0].IDChiSoGia == item.IDChiSoGia)
            item.Checked = !item.Checked;
          else item.Checked = true;
        }
        itemChecks = [];
      } else {
        item.Checked = true;
      }
      this.lstChiSoGia.forEach((dm) => {
        if (dm.Checked == true && dm.IDChiSoGia != item.IDChiSoGia) {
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
    this.lstChiSoGia.forEach((x) => (x.Checked = ev.target.checked));
    let flag = this.lstChiSoGia.findIndex((x) => x.Checked);
    if (flag > -1) {
      this.flagDelete = false;
      this.flagEdit = true;
    } else {
      this.flagEdit = true;
      this.flagDelete = true;
    }
  }

  isAllChecked() {
    if (this.lstChiSoGia) return this.lstChiSoGia.every((_) => _.Checked);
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
    this.loadDSChiSoGia();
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
  public tenFileImport: any;
  ChangedFileImport(event: any) {
    var file = event.currentTarget.files[0];
    this.tenFileImport = file.name;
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
          .deleteByUrl("/api/chisogiaapi/DeleteFile?iddelete=" + file.Id)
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
    debugger;
    let href = this.baseFolder + duongdan;
    saveAs(href, ten);
  }

  changedHieuLuc(event) {
    this.ModelCSG.HieuLucNew = event.value;
  }
}

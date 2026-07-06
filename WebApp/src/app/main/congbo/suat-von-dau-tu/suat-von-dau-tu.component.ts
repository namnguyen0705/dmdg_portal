import { saveAs } from "file-saver";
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
import { Subscription } from "rxjs";
import { MessageContstants } from "../../../core/common/message.constants";

@Component({
  selector: "app-suat-von-dau-tu",
  templateUrl: "./suat-von-dau-tu.component.html",
  styleUrls: ["./suat-von-dau-tu.component.css"],
})
export class SuatVonDauTuComponent implements OnInit {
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
  lstSuatVonDauTu = [];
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
  ModelSVDT: any = {};
  idTinh = 0;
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
  @ViewChild("inputFile") myInputVariable: ElementRef;
  @ViewChild("modalError") public modalError: ModalDirective;

  ngOnInit() {
    if (localStorage.getItem("congbo") != null) {
      this.idTrangThaiCongBo = localStorage.getItem("congbo");
    }
    localStorage.removeItem("congbo");
    //this.loadLoaiDinhMuc();
    this.loadDonViBanHanh();
    this.loadNam();
    this.loadDSSuatVonDauTu();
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
    this.loadDSSuatVonDauTu();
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
        this.loaidinhmucs.push({ id: 0, text: "Tất cả" });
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
  getTenCoQuan(id) {
    if (id > 0)
      if (this.donvibanhanhs.find((x) => x.id == id) != undefined)
        return this.donvibanhanhs.find((x) => x.id == id).text;
      else return "";
    else return "";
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
    this.loadDSSuatVonDauTu();
  }

  onChangeTinh(event) {
    this.idTinh = event.value;
    this.loadDSSuatVonDauTu();
  }

  public idHieuLuc = "";
  onChangeHieuLuc(event) {
    this.idHieuLuc = event.value;
    this.loadDSSuatVonDauTu();
  }
  public lstSuatVonDauTuFilter: any[] = [];
  public taptins: { [key: number]: any } = {};
  loadDSSuatVonDauTu(num?: number) {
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
        `/api/suatvondautuapi/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&IdTinh=${this.idTinh}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}&tinh=${this.idTinh}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}
        &loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lstSuatVonDauTu = response.Items;
          this.taptins = response.TapTins;
          this.totalRow = response.TotalRows;
          this.selectedid = 0;
        },
        (error) => this._dataService.handleError(error)
      );
  }
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadDSSuatVonDauTu();
  }
  onChangeLoai(event) {
    this.idnhomdinhmuc = event.value;
    this.pageIndex = 1;
    this.loadDSSuatVonDauTu();
  }

  deleteSVDT(id) {
    var ids = this.lstSuatVonDauTu
      .filter((x) => x.Checked)
      .map((x) => x.IDSuatVonDauTu);
    this._notificationService.printConfirmationDialog(
      "Bạn có muốn xóa công trình đang chọn không?",
      () => {
        this._dataService
          .delete(`/api/suatvondautuapi/deletes`, "ids", JSON.stringify(ids))
          .subscribe((res) => {
            if (res) {
              this.loadDSSuatVonDauTu();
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
    this.ModelSVDT = {};
    this.ModelSVDT.HieuLucNew = 1;
    this.NgayBanHanh = null;
    this.HieuLuc = null;
    this.selectedFiles = [];
    this.entityFile = [];
    this.modalAddEdit.show();
    this.showpopup = true;
  }

  public flagXem: boolean = false;
  showEditDinhMuc(isView: boolean) {
    this.ModelSVDT = {};
    this.selectedFiles = [];
    this.entityFile = [];
    var svdt = this.lstSuatVonDauTu.filter((x) => x.Checked)[0];
    if (svdt.IDSuatVonDauTu != undefined) {
      this.entityFile = [];
      this.selectedFiles = [];
      var data = this._dataService
        .get(`/api/suatvondautuapi/getbyid/` + svdt.IDSuatVonDauTu)
        .subscribe(
          (response: any) => {
            console.log(response);
            this.flagXem = isView;
            this.ModelSVDT = response.result;
            this.entityFile = response.files;
            this.ModelSVDT.IsPublic = this.ModelSVDT.IsPublic == true ? 1 : 0;
            this.modalAddEdit.show();
            this.showpopup = true;
            this.NgayBanHanh =
              this.ModelSVDT.NgayBanHanh == null
                ? null
                : new Date(this.ModelSVDT.NgayBanHanh);
            this.HieuLuc =
              this.ModelSVDT.HieuLuc == null
                ? null
                : new Date(this.ModelSVDT.HieuLuc);
            this.conHieuLuc = this.ModelSVDT.ConHieuLuc;
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  CloseModal(flagXem) {
    this.ModelSVDT = {};
    this.ModelSVDT.NamGoc = 0;
    this.ModelSVDT.NamCongBo = 0;
    this.ModelSVDT.IDTinh = 0;
    if (!flagXem) this.fileExcell.nativeElement.value = "";
    this.modalAddEdit.hide();
  }

  public errCheck: any = "";
  checkFile() {
    let formData: FormData = new FormData();
    if (this.fileExcell.nativeElement.files[0] != undefined) {
      formData.append(
        "FileImport",
        this.fileExcell.nativeElement.files[0],
        this.fileExcell.nativeElement.files[0].name
      );
      this._dataService
        .postFile("/api/suatvondautuapi/checkfile", formData)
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
    } else {
      this.saveChange();
    }
  }

  public HieuLuc: Date;
  saveChange() {
    this.ModelSVDT.NgayBanHanh =
      this.NgayBanHanh == null
        ? null
        : moment(this.NgayBanHanh).format("DD/MM/YYYY");
    this.ModelSVDT.HieuLuc =
      this.HieuLuc == null ? null : moment(this.HieuLuc).format("DD/MM/YYYY");
    this.ModelSVDT.IsPublic =
      this.ModelSVDT.IsPublic != null ? parseInt(this.ModelSVDT.IsPublic) : 0;
    if (this.conHieuLuc == false) {
      this.ModelSVDT.ConHieuLuc = 0;
    } else {
      this.ModelSVDT.ConHieuLuc = 1;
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
    formData.append("model", JSON.stringify(this.ModelSVDT));
    if (!this.ModelSVDT.IDSuatVonDauTu) {
      this._dataService
        .postFile(`/api/suatvondautuapi/add`, formData)
        .subscribe((res) => {
          this.modalAddEdit.hide();
          this._notificationService.printSuccessMessage(
            MessageContstants.CREATED_OK_MSG
          );
          this.loadDSSuatVonDauTu();
          this.AddDataChiTiet(res);
          this.ModelSVDT = {};
        });
    } else {
      this._dataService
        .postFile(`/api/suatvondautuapi/update`, formData)
        .subscribe((res) => {
          this.modalAddEdit.hide();
          this._notificationService.printSuccessMessage(
            MessageContstants.UPDATED_OK_MSG
          );
          this.loadDSSuatVonDauTu();
          this.AddDataChiTiet(res);
          this.ModelSVDT = {};
        });
    }
  }
  file: File;
  fileTemp: any;
  @ViewChild("fileExcellUpload") fileExcell;
  @ViewChild("modalShowError") public modalShowError: ModalDirective;
  arrayBuffer: any;
  public _lsSheet1: any[];
  public _lsSheet2: any[];
  public _lsSheet3: any[];
  errorFile = "";
  AddDataChiTiet(idSuatVonDauTu) {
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
        this._dataService
          .deleteByUrl(
            `/api/suatvondautuapi/suatvondautuchitietdelete?id=${idSuatVonDauTu}`
          )
          .subscribe((res) => {
            if (res) {
              // sheet 1
              this._lsSheet1 = XLSX.utils.sheet_to_json(
                workbook.Sheets[workbook.SheetNames[1]],
                { raw: true, header: 1, defval: null }
              );
              // sheet 2
              this._lsSheet2 = XLSX.utils.sheet_to_json(
                workbook.Sheets[workbook.SheetNames[2]],
                { raw: true, header: 1, defval: null }
              );
              // sheet 3
              this._lsSheet3 = XLSX.utils.sheet_to_json(
                workbook.Sheets[workbook.SheetNames[3]],
                { raw: true, header: 1, defval: null }
              );
              this.xuLyDaTa(
                this._lsSheet1,
                this._lsSheet2,
                this._lsSheet3,
                idSuatVonDauTu
              );
              this.luuDataChiTiet();
            }
          });
      };
      fileReader.readAsArrayBuffer(this.file);
    }
  }
  luuDataChiTiet() {
    if (this.dataImportCongTrinh != undefined) {
      this._dataService
        .post(
          "/api/suatvondautuapi/suatvondautu/addChiTiet",
          JSON.stringify(this.dataImportCongTrinh)
        )
        .subscribe(
          (response: any) => {},
          (error) => this._dataService.handleError(error)
        );
    }
  }
  dataImportCongTrinh: any = {};
  xuLyDaTa(lsSheet1, lsSheet2, lsSheet3, idSuatVonDauTu) {
    this.dataImportCongTrinh = {};

    this.dataImportCongTrinh.IdSuatVonDauTu = idSuatVonDauTu;
    let dataSheet1: any[] = [];
    let dataSheet2: any[] = [];
    let dataSheet3: any[] = [];
    for (let i = 4; i < lsSheet1.length; i++) {
      let item = lsSheet1[i];
      dataSheet1.push({
        MaHieu: item[0],
        LoaiCongTrinh: item[1],
        NoiDung: item[2],
        GhiChu: item[3],
        MaCapTren: item[4],
      });
    }

    for (let i = 4; i < lsSheet2.length; i++) {
      let item = lsSheet2[i];

      dataSheet2.push({
        MaCapTren: item[0],
        MaHieu: item[1],
        CongTrinh: item[2],
        DonVi: item[3],
        SuatVonDauTu: item[4],
        ChiPhiXayDung: item[5],
        ChiPhiThietBi: item[6],
      });
    }

    for (let i = 4; i < lsSheet3.length; i++) {
      let item = lsSheet3[i];

      dataSheet3.push({
        MaCapTren: item[0],
        MaHieu: item[1],
        BoPhanKetCau: item[2],
        DonVi: item[3],
        GiaBoPhanKetCau: item[4],
      });
    }
    this.dataImportCongTrinh.GC = dataSheet1;
    this.dataImportCongTrinh.SV = dataSheet2;
    this.dataImportCongTrinh.BPKC = dataSheet3;
  }

  onUpload(event) {
    const file = event.currentTarget.files;
    this._uploadService
      .postWithFile(`/api/suatvondautuapi/UploadFile/`, null, file)
      .then((res) => {
        if (res["success"]) {
          this.ModelSVDT.TapTin = res["filepath"];
          this.ModelSVDT.TenTapTin = file["0"].name;
          this.ModelSVDT.DungLuongTapTin = file["0"].size;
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
            `/api/suatvondautuapi/DeleteFile?iddelete=${id}&tabletype=3`
          )
          .subscribe((res) => {
            if (res != id) {
              this._notificationService.printErrorMessage(res);
            } else {
              this._notificationService.printSuccessMessage(
                "Xóa tệp tin thành công"
              );
              this.ModelSVDT.TapTin = "";
              this.lstSuatVonDauTu.forEach((element) => {
                if (element.IDSuatVonDauTu == id) {
                  element.TapTin = "";
                }
              });
              this.resetForm();
            }
          });
      }
    );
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
  CongBoSVDT(selectedid) {
    var ids = this.lstSuatVonDauTu
      .filter((x) => x.Checked)
      .map((x) => x.IDSuatVonDauTu);
    this._dataService
      .post(`/api/suatvondautuapi/updatecongbos/`, JSON.stringify(ids))
      .subscribe((res) => {
        this.loadDSSuatVonDauTu();
        this._notificationService.printSuccessMessage(
          MessageContstants.CONGBO_OK_MSG
        );
      });
  }
  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  showModalPdf() {
    this.pageIndex = 1;
    this._dataService
      .get(
        `/api/suatvondautuapi/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&IdTinh=${this.idTinh}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}&loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lstSuatVonDauTuFilter = response.FilterItems;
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
        `/api/suatvondautuapi/getlistpaging?page=${this.pageIndex}&pageSize=${this.pageSize}&IdTinh=${this.idTinh}&filter=${this.filter}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}
        &loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lstSuatVonDauTuFilter = response.FilterItems;
          this._dataService
            .postFile(
              "/api/suatvondautuapi/exportexcelchisogia",
              this.lstSuatVonDauTuFilter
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
    pdfMake.createPdf(documentDefinition).download("suatvondautu.pdf");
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
    let checks = this.lstSuatVonDauTu.filter((x) => x.Checked);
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
    var itemChecks = this.lstSuatVonDauTu.filter((x) => x.Checked);
    if (event.target["localName"] == "td") {
      if (itemChecks.length != 0) {
        if (itemChecks.length != 1) {
          item.Checked = true;
        } else {
          if (itemChecks[0].IDSuatVonDauTu == item.IDSuatVonDauTu)
            item.Checked = !item.Checked;
          else item.Checked = true;
        }
        itemChecks = [];
      } else {
        item.Checked = true;
      }
      this.lstSuatVonDauTu.forEach((dm) => {
        if (dm.Checked == true && dm.IDSuatVonDauTu != item.IDSuatVonDauTu) {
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
    this.lstSuatVonDauTu.forEach((x) => (x.Checked = ev.target.checked));
    let flag = this.lstSuatVonDauTu.findIndex((x) => x.Checked);
    if (flag > -1) {
      this.flagDelete = false;
      this.flagEdit = true;
    } else {
      this.flagEdit = true;
      this.flagDelete = true;
    }
  }

  isAllChecked() {
    if (this.lstSuatVonDauTu)
      return this.lstSuatVonDauTu.every((_) => _.Checked);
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
    this.loadDSSuatVonDauTu();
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
          .deleteByUrl("/api/suatvondautuapi/DeleteFile?iddelete=" + file.Id)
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
    this.ModelSVDT.HieuLucNew = event.value;
  }

  public tenFileImport: any;
  ChangedFileImport(event: any) {
    var file = event.currentTarget.files[0];
    this.tenFileImport = file.name;
  }
}

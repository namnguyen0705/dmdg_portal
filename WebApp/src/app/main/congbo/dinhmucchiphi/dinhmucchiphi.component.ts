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
  selector: "app-dinhmucchiphi",
  templateUrl: "./dinhmucchiphi.component.html",
  styleUrls: ["./dinhmucchiphi.component.css"],
})
export class DinhmucchiphiComponent implements OnInit {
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
  public HieuLucNew: number;
  public datepickerTuNgay = this._utilityService.datepickerOptsTuNgay;
  public datepickerDenNgay = this._utilityService.datepickerOptsDenNgay;
  public TuNgay: Date = null;
  public DenNgay: Date = null;
  lsDinhMucChiPhis = [];
  filter = "";
  totalRow = 0;
  selectedid = 0;
  tinhs = [];
  donvibanhanhs = [];
  loaibanggias: any[] = [
    { id: "", text: "Tất cả loại định mức" },
    { id: "1", text: "Định mức chi phí quản lý dự án" },
    { id: "2", text: "Định mức chi phí quy hoạch" },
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

  idloaibanggia: string = "";
  showpopup = false;
  ModelDinhMuc = {
    IDDinhMuc: 0,
    Ten: "",
    Ma: "",
    SoHieu: "",
    IDTinh: "",
    congbo: -1,
    NgayBanHanh: "",
    NgayHieuLuc: "",
    NguoiKy: "",
    TrichYeu: "",
    IsPublic: false,
    TapTin: "",
    MoTa: "",
    Loai: 0,
    HieuLuc: null,
    ConHieuLuc: 1,
    TenTapTin: "",
    DungLuongTapTin: 0,
    IdDonViBanHanh: 0,
    HieuLucNew: 1,
    // IdThayTheDinhMuc: 0,
    // IdLoaiThayThe: 0,
  };
  NgayBanHanh: Date;
  NgayHieuLuc: Date;
  HieuLuc: Date;
  datepickerNgay = this._utilityService.datepickerOpts;
  lsconbos = [
    { id: 0, text: "Chưa xuất bản" },
    { id: 1, text: "Xuất bản" },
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
    this.loadDinhMucChiPhi();
    this.loadCoquanbanhanh();
    this.loadCongBo();
    this.loadKieuPdf();
    this.LoadFileSize();
    this.LoadVanBanThayThe();
    // this.configCK();
    this.searchLoaiThoiGian = this._utilityService.LoaiThoiGian();
  }
  public idLoaThoiGian: string = "";
  public searchLoaiThoiGian: any[] = [];
  onChangeLoaiThoiGian(event) {
    this.idLoaThoiGian = event.value;
    this.loadDinhMucChiPhi();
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

  onChangeLoai(event) {
    this.idloaibanggia = event.value;
    this.loadDinhMucChiPhi();
  }

  loadCoquanbanhanh() {
    this._dataService.get(`/api/CongBoCSDLApi/GetCoquanbanhanh`).subscribe(
      (response: any) => {
        this.tinhs = [];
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
    this.loadDinhMucChiPhi();
  }

  public idHieuLuc = "";
  onChangeHieuLuc(event) {
    this.idHieuLuc = event.value;
    this.loadDinhMucChiPhi();
  }
  public taptins: { [key: string]: any } = {};
  public lstDinhMucChiPhisFilter: any[] = [];
  loadDinhMucChiPhi(num?: number) {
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
        `/api/dinhmucchiphi/getlistpaging?pageIndex=${this.pageIndex}&pageSize=${this.pageSize}&keyword=${this.filter}&idLoai=${this.idloaibanggia}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}
        &loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lsDinhMucChiPhis = response.Items;
          this.taptins = response.TapTins;
          this.totalRow = response.TotalRows;
          this.selectedid = 0;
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
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadDinhMucChiPhi();
  }
  congBoDinhMuc() {
    var dinhMucs = this.lsDinhMucChiPhis.filter((x) => x.Checked);
    this._notificationService.printConfirmationDialog(
      "Bạn có muốn công bố định mức đang chọn không?",
      () => {
        this._dataService
          .put(`/api/dinhmucchiphi/updatecongbos/`, JSON.stringify(dinhMucs))
          .subscribe((res) => {
            this._notificationService.printSuccessMessage(
              MessageContstants.CONGBO_OK_MSG
            );
            this.loadDinhMucChiPhi();
          });
      }
    );
  }
  deleteDinhMuc(id) {
    var idChecked = this.lsDinhMucChiPhis.filter((x) => x.Checked);
    var ids = [];
    idChecked.forEach((element) => {
      ids.push(element.IDDinhMuc + "-" + element.Loai);
    });
    this._notificationService.printConfirmationDialog(
      "Bạn có muốn xóa định mức đang chọn không?",
      () => {
        this._dataService
          .delete(`/api/dinhmucchiphi/deletes`, "ids", JSON.stringify(ids))
          .subscribe((res) => {
            if (res) {
              this._notificationService.printSuccessMessage(
                MessageContstants.DELETED_OK_MSG
              );

              this._dataService
                .delete("/api/dinhmucchiphi/delete", "ids", JSON.stringify(ids))
                .subscribe((response: any) => {});

              this.loadDinhMucChiPhi();
            } else {
            }
          });
      }
    );
  }
  public flagXem: boolean = false;
  showEdit(isView = false) {
    var dm = this.lsDinhMucChiPhis.filter((x) => x.Checked)[0];
    if (dm) {
      this.entityFile = [];
      this.selectedFiles = [];
      this.TenThayTheDinhMuc = "";
      this.lstMultiSelect = [];
      this.lstIdDaThayThe = [];
      this.busy = this._dataService
        .get(
          "/api/dinhmucchiphi/detail?id=" + dm.IDDinhMuc + "&loai=" + dm.Loai
        )
        .subscribe(
          (response: any) => {
            this.busy = this._dataService
              .get(
                "/api/dinhmucchiphithaythe/getbyid?id=" +
                  dm.IDDinhMuc +
                  "&loai=" +
                  dm.Loai
              )
              .subscribe((res: any) => {
                this.lstMultiSelect = [];
                this.lstIdDaThayThe = [];
                if (res) {
                  this.lstMultiSelect = res.data;
                  this.lstIdDaThayThe = res.dathaythes;
                }
                this.lstIdDaThayThe.push(dm.IDDinhMuc);
              });

            this.showpopup = true;
            this.ModelDinhMuc = response.result;
            this.entityFile = response.files;
            this.conHieuLuc = this.ModelDinhMuc.ConHieuLuc == 1 ? true : false;
            this.HieuLucNew = this.ModelDinhMuc.HieuLucNew;
            this.NgayBanHanh =
              this.ModelDinhMuc.NgayBanHanh == null
                ? null
                : new Date(this.ModelDinhMuc.NgayBanHanh);
            this.NgayHieuLuc =
              this.ModelDinhMuc.NgayHieuLuc == null
                ? null
                : new Date(this.ModelDinhMuc.NgayHieuLuc);
            this.HieuLuc =
              this.ModelDinhMuc.HieuLuc == null
                ? null
                : new Date(this.ModelDinhMuc.HieuLuc);
            this.ModelDinhMuc.congbo = this.ModelDinhMuc.IsPublic ? 1 : 0;
            this.ModelDinhMuc.IDTinh =
              this.ModelDinhMuc.IDTinh == null ? "" : this.ModelDinhMuc.IDTinh;
            this.ModelDinhMuc.IdDonViBanHanh =
              this.ModelDinhMuc.IdDonViBanHanh == null
                ? 0
                : this.ModelDinhMuc.IdDonViBanHanh;
            this.ModelDinhMuc.TapTin =
              this.ModelDinhMuc.TapTin == null ? "" : this.ModelDinhMuc.TapTin;
            this.flagView = isView;
            this.flagXem = isView;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }
  saveChange() {
    if (this.NgayBanHanh != null) {
      this.ModelDinhMuc.NgayBanHanh = moment(this.NgayBanHanh).format(
        "DD/MM/YYYY"
      );
    } else {
      this.ModelDinhMuc.NgayBanHanh = "";
    }
    if (this.NgayHieuLuc != null) {
      this.ModelDinhMuc.NgayHieuLuc = moment(this.NgayHieuLuc).format(
        "DD/MM/YYYY"
      );
    } else {
      this.ModelDinhMuc.NgayHieuLuc = "";
    }
    if (this.HieuLuc != null) {
      this.ModelDinhMuc.HieuLuc = moment(this.HieuLuc).format("DD/MM/YYYY");
    } else {
      this.ModelDinhMuc.HieuLuc = null;
    }
    if (this.ModelDinhMuc.congbo == 0) {
      this.ModelDinhMuc.IsPublic = false;
    } else {
      this.ModelDinhMuc.IsPublic = true;
    }
    this.ModelDinhMuc.ConHieuLuc = this.conHieuLuc ? 1 : 0;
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
      .postFile(`/api/dinhmucchiphi/update/`, formData)
      .subscribe((res) => {
        this._dataService
          .put(
            "/api/dinhmucchiphithaythe/update?id=" +
              this.ModelDinhMuc.IDDinhMuc +
              "&loai=" +
              this.ModelDinhMuc.Loai,
            this.lstMultiSelect
          )
          .subscribe((res: any) => {});

        this._notificationService.printSuccessMessage(
          MessageContstants.UPDATED_OK_MSG
        );
        this.modalAddEdit.hide();
        this.ModelDinhMuc = {
          IDDinhMuc: 0,
          Ten: "",
          SoHieu: "",
          Ma: "",
          IDTinh: "",
          congbo: -1,
          IsPublic: false,
          TapTin: "",
          MoTa: "",
          NgayBanHanh: "",
          NgayHieuLuc: "",
          NguoiKy: "",
          TrichYeu: "",
          Loai: 0,
          HieuLuc: null,
          ConHieuLuc: 1,
          TenTapTin: "",
          DungLuongTapTin: 0,
          IdDonViBanHanh: 0,
          HieuLucNew: 1,
        };
        this.loadDinhMucChiPhi();
      });
    // }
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
          this._notificationService.printSuccessMessage("Upload thành công");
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
            `/api/CongBoCSDLApi/DeleteFile?iddelete=${id}&tabletype=4`
          )
          .subscribe((res) => {
            if (res != id) {
              this._notificationService.printErrorMessage(res);
            } else {
              this._notificationService.printSuccessMessage(
                "Xóa tệp tin thành công"
              );
              this.ModelDinhMuc.TapTin = "";
              this.lsDinhMucChiPhis.forEach((element) => {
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
        `/api/dinhmucchiphi/getlistpaging?pageIndex=${this.pageIndex}&pageSize=${this.pageSize}&keyword=${this.filter}&idLoai=${this.idloaibanggia}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}&loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lstDinhMucChiPhisFilter = response.FilterItems;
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
        `/api/dinhmucchiphi/getlistpaging?pageIndex=${this.pageIndex}&pageSize=${this.pageSize}&keyword=${this.filter}&idLoai=${this.idloaibanggia}&trangthaicongbo=${this.idTrangThaiCongBo}&donvibanhanh=${this.idDonViBanHanh}&hieuluc=${this.idHieuLuc}
        &tuNgay=${tuNgay}
        &denNgay=${denNgay}
        &loaiThoiGian=${this.idLoaThoiGian}`
      )
      .subscribe(
        (response: any) => {
          this.lstDinhMucChiPhisFilter = response.FilterItems;
          this._dataService
            .postFile(
              "/api/dinhmucchiphi/exportexceldinhmucchiphi",
              this.lstDinhMucChiPhisFilter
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
    pdfMake.createPdf(documentDefinition).download("dinhmucchiphi.pdf");
  }

  clickItem(item, loai) {
    item.Checked = !item.Checked;
    let checks = this.lsDinhMucChiPhis.filter((x) => x.Checked);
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

  clickRow(item: any, Loai: any) {
    var itemChecks = this.lsDinhMucChiPhis.filter((x) => x.Checked);
    if (event.target["localName"] == "td") {
      if (itemChecks.length != 0) {
        if (itemChecks.length != 1) {
          item.Checked = true;
        } else {
          if (
            itemChecks[0].IDDinhMuc == item.IDDinhMuc &&
            itemChecks[0].Loai == item.Loai
          )
            item.Checked = !item.Checked;
          else item.Checked = true;
        }
        itemChecks = [];
      } else {
        item.Checked = true;
      }
      this.lsDinhMucChiPhis.forEach((dm) => {
        if (dm.Checked == true && dm.IDDinhMuc != item.IDDinhMuc) {
          dm.Checked = false;
        } else if (dm.Loai != item.Loai) {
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
    this.lsDinhMucChiPhis.forEach((x) => (x.Checked = ev.target.checked));
    let flag = this.lsDinhMucChiPhis.findIndex((x) => x.Checked);
    if (flag > -1) {
      this.flagDelete = false;
      this.flagEdit = true;
    } else {
      this.flagEdit = true;
      this.flagDelete = true;
    }
  }

  isAllChecked() {
    if (this.lsDinhMucChiPhis)
      return this.lsDinhMucChiPhis.every((_) => _.Checked);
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
      { id: "", text: "Tất cả" },
      { id: 0, text: "Chưa xuất bản" },
      { id: 1, text: "Đã xuất bản" }
    );
  }
  onChangeTrangThaiCongBo(event) {
    this.idTrangThaiCongBo = event.value;
    this.loadDinhMucChiPhi();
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
  XoaTapTin(file: any, loai: any) {
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_TEPTIN,
      () => {
        this.busy = this._dataService
          .deleteByUrl(
            "/api/dinhmucchiphi/DeleteFile?id=" + file.Id + "&loai=" + loai
          )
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

  public TenThayTheDinhMuc: string = "";
  public listVanBanThayThes: any[] = [];
  typeaheadOnSelect(event) {
    // this.ModelDinhMuc.IdThayTheDinhMuc = event.item.IDDinhMuc;
    // this.ModelDinhMuc.IdLoaiThayThe = event.item.Loai;
    this.TenThayTheDinhMuc = "";
    let checkIdDaDuocThayThe = this.lstIdDaThayThe.filter(
      (x) => x.IDDinhMuc == event.item.IDDinhMuc && x.Loai == event.item.Loai
    );
    let checks = this.lstMultiSelect.filter(
      (x) => x.IDDinhMuc == event.item.IDDinhMuc && x.Loai == event.item.Loai
    );

    if (checks.length > 0) {
      this._notificationService.printErrorMessage("Văn bản đã được chọn");
    } else if (checkIdDaDuocThayThe.length > 0) {
      this._notificationService.printErrorMessage("Văn bản đã được thay thế");
    } else if (
      event.item.IDDinhMuc == this.ModelDinhMuc.IDDinhMuc &&
      event.item.Loai == this.ModelDinhMuc.Loai
    ) {
      this._notificationService.printErrorMessage(
        "Không thể thay thế lại văn bản"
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
      .get("/api/dinhmucchiphi/getvbthaythe?loai=" + this.ModelDinhMuc.Loai)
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
              .deleteByUrl(
                "/api/dinhmucchiphithaythe/deletebyid?id=" +
                  item.Id +
                  "&loai=" +
                  this.ModelDinhMuc.Loai
              )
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

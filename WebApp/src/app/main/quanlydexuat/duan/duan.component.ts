import { saveAs } from "file-saver";
import { Component, OnInit, ViewChild, ViewChildren } from "@angular/core";
import { DataService } from "../../../core/services/data.service";
import { ModalDirective } from "ngx-bootstrap/modal";
import { NotificationService } from "../../../core/services/notification.service";
import { MessageContstants } from "../../../core/common/message.constants";
import { SystemConstants } from "../../../core/common/system.constants";
import { AuthenService } from "../../../core/services/authen.service";
import { UtilityService } from "../../../core/services/utility.service";
import { NgForm } from "@angular/forms";
import { FocusDirective } from "../../../core/common/focus";
import { Subscription } from "rxjs";
import { ModalimageComponent } from "../../../shared/modalimage/modalimage.component";
import { ChiPhiDuAn } from "../../../core/enum/ChiPhiDuAn";
import { UploadService } from "../../../core/services/upload.service";

@Component({
  selector: "app-duancongtrinh",
  templateUrl: "./duan.component.html",
  styleUrls: ["./duan.component.css"],
})
export class DuancongtrinhComponent implements OnInit {
  datepickerNgay = this._utilityService.datepickerOpts;
  datepickerTuNgay = this._utilityService.datepickerOptsTuNgay;
  datepickerDenNgay = this._utilityService.datepickerOptsDenNgay;
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild(ModalimageComponent) modalImage: ModalimageComponent;
  @ViewChild("addEditForm") form: NgForm;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public filterTenCongTrinh: string = "";
  public filterDiaDiem: string = "";
  public filterChuDauTu: string = "";
  public totalRow: number;
  public numberMask: any = this._utilityService.numberMask;
  // public datepickerNgay = this._utilityService.datepickerOpts;
  public entity: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public duancongtrinhs: any[];
  public nams: any[];
  public thangs: any[];
  public giaiDoanDuAns: any[];
  public loaiCongTrinhs: any[];
  public capCongTrinhs: any[];
  public nhomCongTrinhs: any[];
  public duancongtrinh: any = {};

  public cp1: any = {};
  public cp2: any = {};
  public cp3: any = {};
  public cp4: any = {};
  public cp5: any = {};
  public cp6: any = {};
  public cp7: any = {};
  public cp1Total: number;
  public cp2Total: number;
  public cp3Total: number;
  public cp4Total: number;
  public cp5Total: number;
  public cp6Total: number;
  public cp7Total: number;
  public cpBoiThuongs: any[];
  public cpXayDungs: any[];
  public cpThietBis: any[];
  public cpQLDAs: any[];
  public cpDTXDs: any[];
  public cpKhacs: any[];
  public cpDuPhongs: any[];

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService,
    private _uploadService: UploadService
  ) {}

  ngOnInit() {
    if (localStorage.getItem("congbo") != null) {
      this.idTrangThaiCongBo = localStorage.getItem("congbo");
    }
    localStorage.removeItem("congbo");
    this.thangs = [];
    for (var i = 1; i < 13; i++) {
      this.thangs.push({ id: i, text: "Tháng " + i });
    }
    this.thangs.unshift({ id: 0, text: "Chọn tháng" });

    this.nams = [];
    for (var i = 2010; i < 2041; i++) {
      this.nams.push({ id: i, text: "Năm " + i });
    }
    this.nams.unshift({ id: 0, text: "Chọn năm" });

    this.loadDataDungChung();
    this.loadData(0);
    this.loadCongBo();
    this.loadTinh();
    this.loadTenCongTrinh();
    this.loadTenCongTrinhFilter();
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  onShow() {
    this.FocusInput("name");
  }
  public idTrangThaiCongBo = "";
  public lstTrangThaiCongBo: any[] = [];
  loadCongBo() {
    this.lstTrangThaiCongBo.push(
      { id: "", text: "Trạng thái" },
      { id: 0, text: "Chưa xuất bản" },
      { id: 1, text: "Đã xuất bản" }
    );
  }

  public filterTinh: any[];
  public filterNhomDuAn: any[];
  public filterLoaiCongTrinh: any[];
  public filterCapCongTrinh: any[];
  public TuNgay: Date;
  public DenNgay: Date;
  public idTinh: any = "";
  public idNhomDuAn: any = "";
  public idCongTrinh: any = "";
  public idCapCongTrinh: any = "";
  public idCongTrinhFilter: any = "";

  loadDataDungChung() {
    this.busy = this._dataService
      .get("/api/duancongtrinh/getdungchung")
      .subscribe(
        (response: any) => {
          this.giaiDoanDuAns = [];
          this.loaiCongTrinhs = [];
          this.capCongTrinhs = [];
          this.nhomCongTrinhs = [];
          this.giaiDoanDuAns = response.giaiDoanDuAns.map((x) => ({
            id: x.Id,
            text: x.Ten,
          }));
          this.giaiDoanDuAns.unshift({ id: 0, text: "Chọn giai đoạn" });

          this.loaiCongTrinhs = response.loaiCongTrinhs.map((x) => ({
            id: x.Id,
            text: x.Ten,
          }));
          this.loaiCongTrinhs.unshift({ id: "", text: "Chọn loại công trình" });
          this.filterLoaiCongTrinh = this.loaiCongTrinhs;

          this.capCongTrinhs = response.capCongTrinhs.map((x) => ({
            id: x.Id,
            text: x.Ten,
          }));
          this.capCongTrinhs.unshift({ id: "", text: "Chọn cấp công trình" });
          this.filterCapCongTrinh = this.capCongTrinhs;

          this.nhomCongTrinhs = response.nhomCongTrinhs.map((x) => ({
            id: x.Id,
            text: x.Ten,
          }));
          this.nhomCongTrinhs.unshift({ id: "", text: "Chọn nhóm dự án" });
          this.filterNhomDuAn = this.nhomCongTrinhs;
        },
        (error) => this._dataService.handleError(error)
      );
  }
  public listTenCongTrinh: any[];
  public dataCongTrinh: any[];
  public idCongViec: any;
  loadTenCongTrinh() {
    this.busy = this._dataService
      .get(
        "/api/hangmuccongtrinh/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.listTenCongTrinh = response.Items;
          this.dataCongTrinh = this.listTenCongTrinh.map((x) => ({
            id: x.Id,
            text: x.TenHangMuc,
          }));
          this.dataCongTrinh.unshift({
            id: 0,
            text: "Chọn tên công trình",
          });
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public listTenCongTrinhFilter: any[];
  public dataTenCongTrinhFilter: any[];
  loadTenCongTrinhFilter() {
    this.busy = this._dataService
      .get(
        "/api/hangmuccongtrinh/getbyidloaicongtrinh?id=" + this.idLoaiCongTrinh
      )
      .subscribe(
        (response: any) => {
          this.listTenCongTrinhFilter = response;
          this.dataTenCongTrinhFilter = this.listTenCongTrinhFilter.map(
            (x) => ({
              id: x.Id,
              text: x.TenHangMuc,
            })
          );
          this.dataTenCongTrinhFilter.unshift({
            id: "",
            text: "Chọn tên công trình",
          });
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public idLoaiCongTrinh: any = "";
  loadByIdLoaiCongTrinh(event) {
    let id = event.value;
    this.busy = this._dataService
      .get("/api/hangmuccongtrinh/getbyidloaicongtrinh?id=" + id)
      .subscribe((response: any) => {
        this.dataCongTrinh = [];
        this.dataCongTrinh = response.map((x) => ({
          id: x.Id,
          text: x.TenHangMuc,
        }));
        this.dataCongTrinh.unshift({
          id: 0,
          text: "Chọn tên công trình",
        });
      });
  }
  getByIdLoaiCongTrinh(id) {
    this.busy = this._dataService
      .get("/api/hangmuccongtrinh/getbyidloaicongtrinh?id=" + id)
      .subscribe((response: any) => {
        this.dataCongTrinh = [];
        this.dataCongTrinh = response.map((x) => ({
          id: x.Id,
          text: x.TenHangMuc,
        }));
        this.dataCongTrinh.unshift({
          id: 0,
          text: "Chọn tên công trình",
        });
      });
  }
  public allData: any[];
  loadData(so: number) {
    if (so == 1) {
      this.pageIndex = 1;
    }
    let tuNgays: Date;
    let denNgays: Date;
    if (this.TuNgay != undefined) {
      tuNgays = moment(this.TuNgay).format("DD/MM/YYYY");
    } else {
      tuNgays = null;
    }
    if (this.DenNgay != undefined) {
      denNgays = moment(this.DenNgay).format("DD/MM/YYYY");
    } else {
      denNgays = null;
    }
    this.busy = this._dataService
      .get(
        "/api/duancongtrinh/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&tungay=" +
          tuNgays +
          "&denngay=" +
          denNgays +
          "&trangthaicongbo=" +
          this.idTrangThaiCongBo +
          "&filter=" +
          this.filter +
          "&idtinh=" +
          this.idTinh +
          "&idnhomduan=" +
          this.idNhomDuAn +
          "&idloaicongtrinh=" +
          this.idLoaiCongTrinh +
          "&idcapcongtrinh=" +
          this.idCapCongTrinh +
          "&idCongTrinh=" +
          this.idCongTrinhFilter
      )
      .subscribe(
        (response: any) => {
          this.duancongtrinhs = response.Items;
          this.allData = response.FilterItems;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.duancongtrinhs.length > 0) {
            this.duancongtrinhs[0].Checked = true;
            this.duancongtrinh = {};
            this.duancongtrinh = this.duancongtrinhs[0];
          } else {
            this.duancongtrinh = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  themchiphi(data: any, cp: ChiPhiDuAn) {
    let dataNew = {
      IDTemp: "n" + Math.random().toString().substring(2, 8),
      NoiDung: data.NoiDung,
      GiaTriTruocThue: data.GiaTriTruocThue,
      ThueGTGT: data.ThueGTGT,
      GiaTriSauThue: data.GiaTriSauThue,
      GiaTriLapDatTruocThue: data.GiaTriLapDatTruocThue,
      ThueLapDatGTGT: data.ThueLapDatGTGT,
      GiaTriLapDatSauThue: data.GiaTriLapDatSauThue,
      LoaiChiPhi: cp,
    };
    switch (cp) {
      case ChiPhiDuAn.BoiThuongHoTroTaiDinhCu: {
        this.cpBoiThuongs.push(dataNew);
        this.cp1Total = this.cpBoiThuongs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        this.cp1 = {};
        break;
      }
      case ChiPhiDuAn.XayDung: {
        this.cpXayDungs.push(dataNew);
        this.cp2Total = this.cpXayDungs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        this.cp2 = {};
        break;
      }
      case ChiPhiDuAn.ThietBi: {
        this.cpThietBis.push(dataNew);
        this.cp3Total =
          this.cpThietBis
            .map((x) => x.GiaTriSauThue)
            .reduce(
              (a, b) =>
                Number(a.toString().replace(/\./g, "")) +
                Number(b.toString().replace(/\./g, "")),
              0
            ) +
          this.cpThietBis
            .map((x) => x.GiaTriLapDatSauThue)
            .reduce(
              (a, b) =>
                (a != undefined ? Number(a.toString().replace(/\./g, "")) : 0) +
                (b != undefined ? Number(b.toString().replace(/\./g, "")) : 0),
              0
            );
        this.cp3 = {};
        break;
      }
      case ChiPhiDuAn.QLDA: {
        this.cpQLDAs.push(dataNew);
        this.cp4Total = this.cpQLDAs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        this.cp4 = {};
        break;
      }
      case ChiPhiDuAn.DTXD: {
        this.cpDTXDs.push(dataNew);
        this.cp5Total = this.cpDTXDs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        this.cp5 = {};
        break;
      }
      case ChiPhiDuAn.Khac: {
        this.cpKhacs.push(dataNew);
        this.cp6Total = this.cpKhacs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        this.cp6 = {};
        break;
      }
      case ChiPhiDuAn.DuPhong: {
        this.cpDuPhongs.push(dataNew);
        this.cp7Total = this.cpDuPhongs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        this.cp7 = {};
        break;
      }
    }
  }
  xoachiphi(data: any, cp: ChiPhiDuAn) {
    switch (cp) {
      case ChiPhiDuAn.BoiThuongHoTroTaiDinhCu: {
        this.cpBoiThuongs.splice(
          this.cpBoiThuongs.findIndex((x) => x.IDTemp == data.IDTemp),
          1
        );
        this.cp1Total = this.cpBoiThuongs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        break;
      }
      case ChiPhiDuAn.XayDung: {
        this.cpXayDungs.splice(
          this.cpXayDungs.findIndex((x) => x.IDTemp == data.IDTemp),
          1
        );
        this.cp2Total = this.cpXayDungs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        break;
      }
      case ChiPhiDuAn.ThietBi: {
        this.cpThietBis.splice(
          this.cpThietBis.findIndex((x) => x.IDTemp == data.IDTemp),
          1
        );
        this.cp3Total =
          this.cpThietBis
            .map((x) => x.GiaTriSauThue)
            .reduce(
              (a, b) =>
                Number(a.toString().replace(/\./g, "")) +
                Number(b.toString().replace(/\./g, "")),
              0
            ) +
          this.cpThietBis
            .map((x) => x.GiaTriLapDatSauThue)
            .reduce(
              (a, b) =>
                (a != undefined ? Number(a.toString().replace(/\./g, "")) : 0) +
                (b != undefined ? Number(b.toString().replace(/\./g, "")) : 0),
              0
            );
        break;
      }
      case ChiPhiDuAn.QLDA: {
        this.cpQLDAs.splice(
          this.cpQLDAs.findIndex((x) => x.IDTemp == data.IDTemp),
          1
        );
        this.cp4Total = this.cpQLDAs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        break;
      }
      case ChiPhiDuAn.DTXD: {
        this.cpDTXDs.splice(
          this.cpDTXDs.findIndex((x) => x.IDTemp == data.IDTemp),
          1
        );
        this.cp5Total = this.cpDTXDs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        break;
      }
      case ChiPhiDuAn.Khac: {
        this.cpKhacs.splice(
          this.cpKhacs.findIndex((x) => x.IDTemp == data.IDTemp),
          1
        );
        this.cp6Total = this.cpKhacs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        break;
      }
      case ChiPhiDuAn.DuPhong: {
        this.cpDuPhongs.splice(
          this.cpDuPhongs.findIndex((x) => x.IDTemp == data.IDTemp),
          1
        );
        this.cp7Total = this.cpDuPhongs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        break;
      }
    }
  }
  cpModelChanged(event: any, cp: ChiPhiDuAn) {
    switch (cp) {
      case ChiPhiDuAn.BoiThuongHoTroTaiDinhCu: {
        this.cp1Total = this.cpBoiThuongs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        break;
      }
      case ChiPhiDuAn.XayDung: {
        this.cp2Total = this.cpXayDungs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        break;
      }
      case ChiPhiDuAn.ThietBi: {
        this.cp3Total =
          this.cpThietBis
            .map((x) => x.GiaTriSauThue)
            .reduce(
              (a, b) =>
                Number(a.toString().replace(/\./g, "")) +
                Number(b.toString().replace(/\./g, "")),
              0
            ) +
          this.cpThietBis
            .map((x) => x.GiaTriLapDatSauThue)
            .reduce(
              (a, b) =>
                (a != undefined ? Number(a.toString().replace(/\./g, "")) : 0) +
                (b != undefined ? Number(b.toString().replace(/\./g, "")) : 0),
              0
            );
        break;
      }
      case ChiPhiDuAn.QLDA: {
        this.cp4Total = this.cpQLDAs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        break;
      }
      case ChiPhiDuAn.DTXD: {
        this.cp5Total = this.cpDTXDs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        break;
      }
      case ChiPhiDuAn.Khac: {
        this.cp6Total = this.cpKhacs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        break;
      }
      case ChiPhiDuAn.DuPhong: {
        this.cp7Total = this.cpDuPhongs
          .map((x) => x.GiaTriSauThue)
          .reduce(
            (a, b) =>
              Number(a.toString().replace(/\./g, "")) +
              Number(b.toString().replace(/\./g, "")),
            0
          );
        break;
      }
    }
  }

  initForm() {
    this.cp1 = { NoiDung: "", GiaTriSauThue: "" };
    this.cp1Total = 0;
    this.cpBoiThuongs = [];
    this.cp2 = { NoiDung: "", GiaTriSauThue: "" };
    this.cp2Total = 0;
    this.cpXayDungs = [];
    this.cp3 = { NoiDung: "", GiaTriSauThue: "", GiaTriLapDatSauThue: "" };
    this.cp3Total = 0;
    this.cpThietBis = [];
    this.cp4 = { NoiDung: "", GiaTriSauThue: "" };
    this.cp4Total = 0;
    this.cpQLDAs = [];
    this.cp5 = { NoiDung: "", GiaTriSauThue: "" };
    this.cp5Total = 0;
    this.cpDTXDs = [];
    this.cp6 = { NoiDung: "", GiaTriSauThue: "" };
    this.cp6Total = 0;
    this.cpKhacs = [];
    this.cp7 = { NoiDung: "", GiaTriSauThue: "" };
    this.cp7Total = 0;
    this.cpDuPhongs = [];
  }
  public tabActive: number = 1;
  showAddDuAnCongTrinh() {
    this.tabActive = 1;
    this.entity = {};
    this.entity.IdNhomCongTrinh = "";
    this.entity.IdCapCongTrinh = "";
    this.entity.IdLoaiCongTrinh = "";
    this.entity.IdCongTrinh = 0;
    this.entity.ListFile = [];
    this.entity.IdTinh = 0;
    this.entity.ParentId = "";
    this.entity.Image = "/assets/img/no_image-100x100.jpg";
    this.entity.Status = true;
    this.flagView = false;
    this.flagSave = false;
    this.initForm();
    this.modalAddEdit.show();
  }

  openImageExplorer() {
    this.modalImage.showImage();
  }

  ThoiDiemXayDung: Date;
  showEditDuAnCongTrinh(flag: boolean) {
    this.initForm();
    if (this.duancongtrinh.IdDuAn) {
      this.busy = this._dataService
        .get("/api/duancongtrinh/getbyid/" + this.duancongtrinh.IdDuAn)
        .subscribe(
          (response: any) => {
            this.entity = response;
            this.getByIdLoaiCongTrinh(this.entity.IdLoaiCongTrinh);
            this.entity.IdNhomCongTrinh =
              this.entity.IdNhomCongTrinh == null
                ? ""
                : this.entity.IdNhomCongTrinh;
            this.entity.IdCapCongTrinh =
              this.entity.IdCapCongTrinh == null
                ? ""
                : this.entity.IdCapCongTrinh;
            this.entity.IdLoaiCongTrinh =
              this.entity.IdLoaiCongTrinh == null
                ? ""
                : this.entity.IdLoaiCongTrinh;
            if (this.entity.ThoiDiemXayDung != null) {
              this.ThoiDiemXayDung = new Date(this.entity.ThoiDiemXayDung);
            }
            this.entity.TMDT = this._utilityService.MaskTienTe(
              this.entity.TMDT
            );
            this.entity.QuyMoCongSuatThietKeGiaTri =
              this._utilityService.MaskTienTe(
                this.entity.QuyMoCongSuatThietKeGiaTri
              );
            this.entity.SuatDauTuGiaTri = this._utilityService.MaskTienTe(
              this.entity.SuatDauTuGiaTri
            );
            response.DuAnCongTrinhChiPhis.forEach((cp) => {
              cp.IDTemp = cp.IDDuAn;
              let dataNew = {
                IDTemp: "n" + Math.random().toString().substring(2, 8),
                NoiDung: cp.NoiDung,
                GiaTriTruocThue: this._utilityService.MaskTienTe(
                  cp.GiaTriTruocThue
                ),
                ThueGTGT: cp.ThueGTGT,
                GiaTriSauThue: this._utilityService.MaskTienTe(
                  cp.GiaTriSauThue
                ),
                GiaTriLapDatTruocThue: this._utilityService.MaskTienTe(
                  cp.GiaTriLapDatTruocThue
                ),
                ThueLapDatGTGT: cp.ThueLapDatGTGT,
                GiaTriLapDatSauThue: this._utilityService.MaskTienTe(
                  cp.GiaTriLapDatSauThue
                ),
                LoaiChiPhi: cp.LoaiChiPhi,
              };
              switch (cp.LoaiChiPhi) {
                case ChiPhiDuAn.BoiThuongHoTroTaiDinhCu: {
                  this.cpBoiThuongs.push(dataNew);
                  this.cp1Total =
                    this.cp1Total +
                    Number(cp.GiaTriSauThue.toString().replace(/\./g, ""));
                  break;
                }
                case ChiPhiDuAn.XayDung: {
                  this.cpXayDungs.push(dataNew);
                  this.cp2Total =
                    this.cp2Total +
                    Number(cp.GiaTriSauThue.toString().replace(/\./g, ""));
                  break;
                }
                case ChiPhiDuAn.ThietBi: {
                  this.cpThietBis.push(dataNew);
                  this.cp3Total =
                    this.cp3Total +
                    Number(cp.GiaTriSauThue.toString().replace(/\./g, "")) +
                    (cp.GiaTriLapDatSauThue != null
                      ? Number(
                          cp.GiaTriLapDatSauThue.toString().replace(/\./g, "")
                        )
                      : 0);
                  break;
                }
                case ChiPhiDuAn.QLDA: {
                  this.cpQLDAs.push(dataNew);
                  this.cp4Total =
                    this.cp4Total +
                    Number(cp.GiaTriSauThue.toString().replace(/\./g, ""));
                  break;
                }
                case ChiPhiDuAn.DTXD: {
                  this.cpDTXDs.push(dataNew);
                  this.cp5Total =
                    this.cp5Total +
                    Number(cp.GiaTriSauThue.toString().replace(/\./g, ""));
                  break;
                }
                case ChiPhiDuAn.Khac: {
                  this.cpKhacs.push(dataNew);
                  this.cp6Total =
                    this.cp6Total +
                    Number(cp.GiaTriSauThue.toString().replace(/\./g, ""));
                  break;
                }
                case ChiPhiDuAn.DuPhong: {
                  this.cpDuPhongs.push(dataNew);
                  this.cp7Total =
                    this.cp7Total +
                    Number(cp.GiaTriSauThue.toString().replace(/\./g, ""));
                  break;
                }
              }
            });
            if (this.entity.ParentId == null) {
              this.entity.ParentId = "";
            }
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }
  public dataTinhs: any[];
  loadTinh() {
    this.busy = this._dataService
      .get(
        "/api/damhmuctinh/getlistpagingtinhduan?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.totalRow = response.TotalRows;
          this.dataTinhs = response.Items.map((x) => ({
            id: x.IDTinh,
            text: x.Ten,
          }));
          this.dataTinhs.unshift({ id: "", text: "Chọn tỉnh/thành phố" });
          this.filterTinh = this.dataTinhs;
        },
        (error) => this._dataService.handleError(error)
      );
  }
  closeModal() {
    this._notificationService.printConfirmationDialog(
      "Bạn có chắc thoát mà không lưu nội dung này không?",
      () => {
        this.modalAddEdit.hide();
      }
    );
  }
  delete() {
    if (this.duancongtrinh.IdDuAn) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.duancongtrinh.IdDuAn)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }
  saveChange(form: NgForm) {
    this.entity.DuAnCongTrinhChiPhis = [];
    this.entity.DuAnCongTrinhChiPhis = this.entity.DuAnCongTrinhChiPhis.concat(
      this.cpBoiThuongs
    );
    this.entity.DuAnCongTrinhChiPhis = this.entity.DuAnCongTrinhChiPhis.concat(
      this.cpXayDungs
    );
    this.entity.DuAnCongTrinhChiPhis = this.entity.DuAnCongTrinhChiPhis.concat(
      this.cpThietBis
    );
    this.entity.DuAnCongTrinhChiPhis = this.entity.DuAnCongTrinhChiPhis.concat(
      this.cpQLDAs
    );
    this.entity.DuAnCongTrinhChiPhis = this.entity.DuAnCongTrinhChiPhis.concat(
      this.cpDTXDs
    );
    this.entity.DuAnCongTrinhChiPhis = this.entity.DuAnCongTrinhChiPhis.concat(
      this.cpKhacs
    );
    this.entity.DuAnCongTrinhChiPhis = this.entity.DuAnCongTrinhChiPhis.concat(
      this.cpDuPhongs
    );
    // this.entity.TMDT = this.entity.DuAnCongTrinhChiPhis.map(
    //   (x) => x.GiaTriSauThue
    // ).reduce(
    //   (a, b) =>
    //     Number(a.toString().replace(/\./g, "")) +
    //     Number(b.toString().replace(/\./g, "")),
    //   0
    // );

    this.entity.DuAnCongTrinhChiPhis.forEach((element) => {
      element.GiaTriTruocThue = this._utilityService.UnMaskTienTe(
        element.GiaTriTruocThue
      );
      element.GiaTriSauThue = this._utilityService.UnMaskTienTe(
        element.GiaTriSauThue
      );
      element.GiaTriLapDatTruocThue = this._utilityService.UnMaskTienTe(
        element.GiaTriLapDatTruocThue
      );
      element.GiaTriLapDatSauThue = this._utilityService.UnMaskTienTe(
        element.GiaTriLapDatSauThue
      );
    });

    this.entity.ThoiDiemXayDung =
      this.ThoiDiemXayDung == null ? null : new Date(this.ThoiDiemXayDung);
    this.entity.TMDT = this._utilityService.UnMaskTienTe(this.entity.TMDT);
    this.entity.QuyMoCongSuatThietKeGiaTri = this._utilityService.UnMaskTienTe(
      this.entity.QuyMoCongSuatThietKeGiaTri
    );
    this.entity.SuatDauTuGiaTri = this._utilityService.UnMaskTienTe(
      this.entity.SuatDauTuGiaTri
    );
    if (form.valid) {
      if (this.entity.IdDuAn == undefined) {
        this.busy = this._dataService
          .post("/api/duancongtrinh/add", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadData(0);
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/duancongtrinh/update", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadData(0);
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      }
    }
  }

  // Confirm Ok
  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/duancongtrinh/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadData(0);
      });
  }

  ClickRow(duancongtrinh: any) {
    this.duancongtrinhs.forEach((item) => {
      item.Checked = false;
    });
    duancongtrinh.Checked = true;
    this.duancongtrinh = duancongtrinh;
  }

  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadData(0);
  }

  handler() {
    this.form.resetForm();
  }

  SaveCompolete(event: any) {
    this.entity.Image = event[0].Path + event[0].NameFullSize;
  }

  ChangeAlias() {
    this.entity.Alias = this._utilityService.MakeSeoTitle(this.entity.Name);
  }

  getFileName(filePath) {
    if (!filePath) return "";
    return filePath.split("\\").pop();
  }

  onUpload(event) {
    const file = event.currentTarget.files;
    this._uploadService
      .postWithFile(
        `/api/duancongtrinh/UploadFile/${
          this.entity.IdDuAn != undefined ? this.entity.IdDuAn : 0
        }`,
        null,
        file
      )
      .then((res) => {
        if (res["success"]) {
          this.entity.ListFile.push(...res["ListFile"]);
          this.entity.DuongDanFile = res["sFile"];
          this._notificationService.printSuccessMessage(
            "Upload file thành công"
          );
        } else {
          this._notificationService.printErrorMessage(res.toString());
        }
      });
  }
  deleteFile(item, dinhMuc) {
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_TEPTIN,
      () => {
        this._dataService
          .deleteByUrl(
            `/api/duancongtrinh/DeleteFile?idDA=${this.entity.IdDuAn}&id=${item.Id}`
          )
          .subscribe((res) => {
            if (res != "Ok") {
              this._notificationService.printErrorMessage(res);
            } else {
              this.entity.ListFile.splice(
                this.entity.ListFile.indexOf(item),
                1
              );
              this._notificationService.printSuccessMessage(
                "Xóa tệp tin thành công"
              );
            }
          });
      }
    );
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
    let name = tenfile.slice(tenfile.lastIndexOf("\\") + 1, tenfile.length);
    let href = this.baseFolder + "/UploadedFiles/" + name;
    saveAs(href, name);
  }
  onChangeTrangThaiCongBo(event) {
    this.idTrangThaiCongBo = event.value;
    this.loadData(1);
  }
  onChangeTinh(event) {
    this.idTinh = event.value;
    this.loadData(1);
  }
  onChangeNhomDuAn(event) {
    this.idNhomDuAn = event.value;
    this.loadData(1);
  }
  onChangeLoaiCongTrinh(event) {
    this.idLoaiCongTrinh = event.value;
    this.loadTenCongTrinhFilter();
    this.loadData(1);
  }
  onChangeCapCongTrinh(event) {
    this.idCapCongTrinh = event.value;
    this.loadData(1);
  }
  onChangeCongTrinh(event) {
    this.idCongTrinhFilter = event.value;
    this.loadData(1);
  }
  XuatExcel() {
    this.busy = this._dataService
      .postFile("/api/duancongtrinh/exportexcel", this.allData)
      .subscribe((response: any) => {
        var a = document.createElement("a");
        a.href = this.baseFolder + response;
        a.click();
        this._notificationService.printSuccessMessage(
          MessageContstants.XUATEXCEL_SUCCESS
        );
      });
  }
}

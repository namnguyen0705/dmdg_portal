import { Component, OnInit, ViewChild } from "@angular/core";
import { Subscription } from "rxjs";
import { DataService } from "../../../core/services/data.service";
import { AuthenService } from "../../../core/services/authen.service";
import { NotificationService } from "../../../core/services/notification.service";
import { UtilityService } from "../../../core/services/utility.service";
import { MessageContstants } from "../../../core/common/message.constants";
import { SystemConstants } from "../../../core/common/system.constants";
import { HttpClient, HttpResponse } from "@angular/common/http";
import { ModalDirective } from "ngx-bootstrap";

enum HanhDongs {
  "Thêm", //0
  "Sửa", //1
  "Xóa", //2
  "Import", //3
  "Xuất bản", //4
  "Cập nhập HP", //5
  "Không xuất bản", //6
  "Kích hoạt", //7
  "Hủy kích hoạt", //8
}

@Component({
  selector: "app-systemhistory",
  templateUrl: "./systemhistory.component.html",
  styleUrls: ["./systemhistory.component.css"],
})
export class SystemhistoryComponent implements OnInit {
  public busy: Subscription;
  public lstSystemHistorys: any[] = [];
  public idHanhDong: string = "";
  public listHanhDongs: any[] = [
    { id: "", text: "Tất cả hành động" },
    { id: "0", text: "Thêm" },
    { id: "1", text: "Sửa" },
    { id: "2", text: "Xóa" },
    { id: "4", text: "Xuất bản" },
    { id: "6", text: "Không xuất bản" },
    { id: "7", text: "Kích hoạt" },
    { id: "8", text: "Hủy kích hoạt" },
  ];
  public kieuSaoLuu: number = 1;
  public soNgayLuuHistory: number = 30;
  public tuNgay: Date = new Date();
  public denNgay: Date = new Date(moment().add(1, "day"));
  public soNgayThucHien: number = 30;
  public batdauNgay: Date = new Date();
  public datepickerNgay = this._utilityService.datepickerOpts;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = 30;
  public filter: string = "";
  public chucnang: string = "";
  public totalRow: number;
  public baseFolder: string = SystemConstants.BASE_API;
  public HanhDongs: typeof HanhDongs = HanhDongs;
  constructor(
    private http: HttpClient,
    private notificationService: NotificationService,
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}

  ngOnInit() {
    this.loadData();
  }
  clearChucNang() {
    this.chucnang = "";
    this.loadData();
  }
  clearFilter() {
    this.filter = "";
    this.loadData();
  }
  changedHanhDong(event: any) {
    this.idHanhDong = event.value;
    this.loadData();
  }
  loadData(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    let TuNgay = moment(this.tuNgay).format("MM/DD/YYYY");
    let DenNgay = moment(this.denNgay).format("MM/DD/YYYY");

    this.busy = this._dataService
      .get(
        "/api/database/history/getpaging?pageIndex=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&keyword=" +
          this.filter +
          "&chucnang=" +
          this.chucnang +
          "&tuNgay=" +
          TuNgay +
          "&denNgay=" +
          DenNgay +
          "&hanhDong=" +
          this.idHanhDong
      )
      .subscribe(
        (response: any) => {
          console.log(response.Items);
          this.lstSystemHistorys = [];
          this.lstSystemHistorys = response.Items;
          this.totalRow = response.TotalRows;
        },
        (error) => this._dataService.handleError(error)
      );
  }
  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadData();
  }

  exportExcel() {
    let TuNgay = moment(this.tuNgay).format("MM/DD/YYYY");
    let DenNgay = moment(this.denNgay).format("MM/DD/YYYY");

    this.busy = this._dataService
      .get(
        "/api/database/exportexcel?pageIndex=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&keyword=" +
          this.filter +
          "&chucnang=" +
          this.chucnang +
          "&tuNgay=" +
          TuNgay +
          "&denNgay=" +
          DenNgay
      )
      .subscribe(
        (response: any) => {
          var a = document.createElement("a");
          a.href = this.baseFolder + response;
          a.download;
          a.click();
        },
        (error) => this._dataService.handleError(error)
      );
  }
  public listfiles: any[] = [];
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  showAdd() {
    // setTimeout(() => {
    this.busy = this._dataService
      .get("/api/database/history/gettaptin")
      .subscribe(
        (response: any) => {
          this.listfiles = [];
          this.listfiles = response;
          this.modalAddEdit.show();
        },
        (error) => this._dataService.handleError(error)
      );
    // }, 50);
  }
  taitaptin(item: any) {
    this.http
      .get(SystemConstants.BASE_API_UPLOAD + "/NhatKyHeThongCong/" + item, {
        responseType: "text",
      })
      .subscribe((data) => {
        var blob = new Blob([data], { type: "txt" });
        var url = window.URL.createObjectURL(blob);
        saveAs(blob, item);
      });
  }

  onShow() {}
}

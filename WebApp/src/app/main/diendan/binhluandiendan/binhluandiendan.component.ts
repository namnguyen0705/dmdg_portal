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
import { saveAs } from "file-saver";

@Component({
  selector: "app-binhluandiendan",
  templateUrl: "./binhluandiendan.component.html",
  styleUrls: ["./binhluandiendan.component.css"],
})
export class BinhluandiendanComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageBLIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public filterBL: string = "";
  public totalRow: number;
  public totalBLRow: number;
  public entity: any;
  public baiViet: any = {};
  public baiViets: any[];
  public binhLuans: any[];
  public chuDes: any[] = [];
  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}

  ngOnInit() {
    this.loadChuDe();
    this.loadBaiViet();
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  onShow() {
    this.FocusInput("name");
  }
  clickDownload(url: any, filename: any) {
    saveAs(SystemConstants.BASE_API_CUC + url, filename);
  }

  deleteBL(id) {
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_MSG,
      () => this.deleteItemConfirm(id)
    );
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/diendanbinhluan/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadBaiViet();
      });
  }

  loadChuDe() {
    this.busy = this._dataService.get("/api/chude/getall").subscribe(
      (response: any[]) => {
        this.chuDes = [];
        this.chuDes.push({ id: "", text: "Chọn chủ đề" });
        response.forEach((item) => {
          this.chuDes.push({ id: item.Id, text: item.Ten });
        });
      },
      (error) => this._dataService.handleError(error)
    );
  }

  public idpheduyet: any;
  loadBaiViet(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/diendanbaiviet/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter +
          "&pheduyet=2"
      )
      .subscribe(
        (response: any) => {
          this.baiViets = [];
          this.baiViets = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.baiViets.length > 0) {
            this.baiViets[0].Checked = true;
            this.baiViet = this.baiViets[0];
            this.loadBinhLuan();
          } else {
            this.baiViet = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  ClickRow(bv: any) {
    this.baiViets.forEach((item) => {
      item.Checked = false;
    });
    bv.Checked = true;
    this.baiViet = bv;
    this.loadBinhLuan();
  }

  loadBinhLuan() {
    this.busy = this._dataService
      .get(
        "/api/diendanbinhluan/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&idbv=" +
          this.baiViet.Id +
          "&filter=" +
          this.filterBL
      )
      .subscribe(
        (response: any) => {
          this.binhLuans = [];
          this.binhLuans = response.Items;

          this.pageBLIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalBLRow = response.TotalRows;
        },
        (error) => this._dataService.handleError(error)
      );
  }
  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadBaiViet();
  }

  public lstCheckedTuNhayCam: any;
  @ViewChild("modalShowViPham") public modalShowViPham: ModalDirective;
  checkTuNhayCam() {
    this.busy = this._dataService
      .get("/api/diendanbinhluan/checktunhaycam")
      .subscribe((response: any) => {
        this.lstCheckedTuNhayCam = response;
        this.loadBaiViet();
        this.modalShowViPham.show();
      });
  }
}

import { DataService } from "./../../../../core/services/data.service";
import { Subscription } from "rxjs";
import { Component, OnInit, Output, EventEmitter, Input } from "@angular/core";
import { SystemConstants } from "../../../../core/common/system.constants";

@Component({
  selector: "app-listuser",
  templateUrl: "./listuser.component.html",
  styleUrls: ["./listuser.component.css"],
})
export class ListuserComponent implements OnInit {
  @Output() listUserSelect: EventEmitter<any> = new EventEmitter();
  @Output() mailCount: EventEmitter<any> = new EventEmitter();
  @Input() checkFalse: boolean;
  public listUser: any[] = [];
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public userSelectCount: number = 0;
  public idTinh: string = "";
  public idDonVi: string = "";
  public chucnangwebs: any[];
  public lstDonVi: any[] = [];
  public lstTinh: any[] = [];
  public listDDLChucnangwebs: any[];
  public listTrangThais: any[] = [
    { id: "", text: "Tất cả trạng thái" },
    { id: "true", text: "Kích hoạt" },
    { id: "false", text: "Khóa" },
  ];
  public disableSendMail: boolean = true;

  constructor(private _dataService: DataService) {}

  ngOnInit() {
    this.loadData();
    this.loadChucNangWeb();
    this.loadDonViBanHanhAndTinh();
  }

  loadData(num?: number) {
    if (num) {
      this.pageIndex = num;
      this.userSelectCount = 0;
    }
    this.busy = this._dataService
      .get(
        "/api/portalsendemailuser/getlistpaginguser?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&iddonvi=" +
          this.idDonVi +
          "&filter=" +
          this.filter +
          "&idtinh=" +
          this.idTinh
      )
      .subscribe((response: any) => {
        this.listUser = response.Items;
        this.pageIndex = response.PageIndex;
        this.pageSize = response.PageSize;
        this.totalRow = response.TotalRows;
        this.listUser.forEach((x) => (x.Checked = this.checkFalse));
      });
  }

  loadChucNangWeb() {
    this.chucnangwebs = [];
    this.busy = this._dataService
      .get("/api/appUser/getchucnangweb")
      .subscribe((response: any) => {
        this.chucnangwebs = [];
        this.listDDLChucnangwebs = [];
        this.listDDLChucnangwebs.push({ id: "", text: "Tất cả" });
        this.chucnangwebs.push({ id: "", text: "Tất cả" });
        for (let item of response) {
          this.chucnangwebs.push({ id: item.Id, text: item.Ten });
          this.listDDLChucnangwebs.push({ id: item.Id, text: item.Ten });
        }
      });
  }

  loadDonViBanHanhAndTinh() {
    this.busy = this._dataService
      .get("/api/portalsendemailuser/getdonvibanhanh")
      .subscribe(
        (response: any) => {
          this.lstDonVi = [];
          this.lstDonVi.push({ id: "", text: "Chọn đơn vị" });
          for (let item of response.resultDonVi) {
            this.lstDonVi.push({ id: item.Id, text: item.Ten });
          }

          this.lstTinh = [];
          this.lstTinh.push({ id: "", text: "Chọn Tỉnh" });
          for (let item of response.resultTinh) {
            this.lstTinh.push({ id: item.Id, text: item.Ten });
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  checkAll(ev) {
    this.listUser.forEach((x) => (x.Checked = ev.target.checked));
    this.listUserSelect.emit(this.listUser.filter((x) => x.Checked));
    this.userSelectCount = this.listUser.filter((x) => x.Checked).length;
    this.mailCount.emit(this.userSelectCount);
  }

  isAllChecked() {
    if (this.listUser) return this.listUser.every((_) => _.Checked);
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.userSelectCount = 0;
    this.loadData();
  }

  ClickRow(item) {
    item.Checked = !item.Checked;
    this.listUserSelect.emit(this.listUser.filter((x) => x.Checked));
    this.userSelectCount = this.listUser.filter((x) => x.Checked).length;
    this.mailCount.emit(this.userSelectCount);
  }

  changeTinh(event: any) {
    this.pageIndex = 1;
    this.idTinh = event.value;
    this.userSelectCount = 0;
    this.loadData();
  }

  changeDonVi(event: any) {
    this.pageIndex = 1;
    this.idDonVi = event.value;
    this.userSelectCount = 0;
    this.loadData();
    this.loadChucNangWeb();
  }
}

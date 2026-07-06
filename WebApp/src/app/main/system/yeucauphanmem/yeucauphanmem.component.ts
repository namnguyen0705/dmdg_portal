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

@Component({
  selector: "app-yeucauphanmem",
  templateUrl: "./yeucauphanmem.component.html",
  styleUrls: ["./yeucauphanmem.component.css"],
})
export class YeucauphanmemComponent implements OnInit {
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  public flagEdit: boolean = false;
  public flagDelete: boolean = false;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public entityYeuCauPhanMem: any;
  public flagXem: boolean = false;
  public listYeuCauPhanMems: any[];

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {
    if (_authenService.checkAccess("YEUCAUPHANMEM") == false) {
      _utilityService.navigateToError();
    }
  }

  ngOnInit() {
    this.loadYeuCauPhanMem();
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }
  onShow(event) {
    this.FocusInput("manhom");
  }

  ClickRow(item) {
    item.Checked = !item.Checked;
    this.Icheck();
  }

  showAddYeuCauPhanMem() {
    this.entityYeuCauPhanMem = {};
    this.entityYeuCauPhanMem.Status = true;
    this.modalAddEdit.show();
  }

  showEditYeuCauPhanMem() {
    let listcheck = this.listYeuCauPhanMems.filter((x) => x.Checked);
    if (listcheck.length > 0) {
      this.busy = this._dataService
        .get("/api/yeucau/getbyid/" + listcheck[0].Id)
        .subscribe(
          (response: any) => {
            this.entityYeuCauPhanMem = response;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  loadYeuCauPhanMem(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/yeucau/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.listYeuCauPhanMems = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          this.listYeuCauPhanMems.forEach((item) => {
            if (item.IdKhachSan != null) {
              item.MaNhom = item.Name.substring(36, item.Name.length);
            } else {
              item.MaNhom = item.Name;
            }
          });
          // console.log(this.listYeuCauPhanMems);
        },
        (error) => this._dataService.handleError(error)
      );
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      this.busy = this._dataService
        .put(
          "/api/yeucau/capnhatphanmem",
          JSON.stringify(this.entityYeuCauPhanMem)
        )
        .subscribe(
          (response: any) => {
            this.modalAddEdit.hide();
            form.resetForm();
            this._notificationService.printSuccessMessage(
              MessageContstants.UPDATED_OK_MSG
            );
            this.loadYeuCauPhanMem();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  checkAll(ev) {
    this.listYeuCauPhanMems.forEach((x) => (x.Checked = ev.target.checked));
    this.Icheck();
  }

  isAllChecked() {
    if (this.listYeuCauPhanMems)
      return this.listYeuCauPhanMems.every((_) => _.Checked);
  }
  Icheck() {
    let checks = this.listYeuCauPhanMems.filter((x) => x.Checked);
    if (checks.length == 1) {
      if (
        checks[0].IdKhachSan != null ||
        this._authenService.hasPermission("FUNCTION", "create")
      ) {
        this.flagDelete = true;
        this.flagEdit = true;
      }
    } else if (checks.length > 1) {
      if (
        checks[0].IdKhachSan != null ||
        this._authenService.hasPermission("FUNCTION", "create")
      ) {
        this.flagDelete = true;
      }
      this.flagEdit = false;
    } else {
      this.flagDelete = false;
      this.flagEdit = false;
    }
  }
  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadYeuCauPhanMem();
  }

  deleteYeuCauPhanMem() {
    let checks = this.listYeuCauPhanMems.filter((x) => x.Checked);
    if (checks.length > 0) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(checks[0].Id)
      );
    } else {
      checks;
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }
  deleteItemConfirm(Id: string) {
    this.busy = this._dataService
      .delete("/api/appRole/delete", "Id", Id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadYeuCauPhanMem();
      });
  }
}

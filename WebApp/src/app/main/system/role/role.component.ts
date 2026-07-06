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
  selector: "app-role",
  templateUrl: "./role.component.html",
  styleUrls: ["./role.component.css"],
})
export class RoleComponent implements OnInit {
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  public flagEdit: boolean = false;
  public flagDelete: boolean = false;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public entityNhomQuyen: any;
  public flagXem: boolean = false;
  public listNhomQuyens: any[];

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {
    if (_authenService.checkAccess("FUNCTION") == false) {
      _utilityService.navigateToError();
    }
  }

  ngOnInit() {
    this.loadNhomQuyen();
    this.loadAllRole();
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

  showAddNhomQuyen() {
    this.entityNhomQuyen = {};
    this.entityNhomQuyen.Status = true;
    this.modalAddEdit.show();
  }

  showEditNhomQuyen() {
    let listcheck = this.listNhomQuyens.filter((x) => x.Checked);
    if (listcheck.length > 0) {
      this.busy = this._dataService
        .get("/api/appRole/getbyid/" + listcheck[0].Id)
        .subscribe(
          (response: any) => {
            this.entityNhomQuyen = response;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  loadNhomQuyen(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/appRole/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.listNhomQuyens = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          this.listNhomQuyens.forEach((item) => {
            if (item.IdKhachSan != null) {
              item.MaNhom = item.Name.substring(36, item.Name.length);
            } else {
              item.MaNhom = item.Name;
            }
          });
          // console.log(this.listNhomQuyens);
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public allRoles: any[] = [];
  public lstUserInRoles: any[] = [];
  loadAllRole() {
    this.busy = this._dataService
      .get("/api/appRole/getalluserinrole")
      .subscribe((response: any) => {
        this.allRoles = response.lstRoleName;
        this.lstUserInRoles = response.newlstUserRole;
      });
  }

  UserRoleCount(item): any {
    var userRoleCount: number = 0;
    this.lstUserInRoles.forEach((x) => {
      let i = 0;
      if (x.Role.toString().includes(item)) {
        i += 1;
      }
      userRoleCount += i;
    });
    return userRoleCount;
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entityNhomQuyen.Id == undefined) {
        this.busy = this._dataService
          .post("/api/appRole/add", JSON.stringify(this.entityNhomQuyen))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              form.resetForm();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadNhomQuyen();
            },
            (error) => this._dataService.handleError(error)
          );
      } else {
        this.busy = this._dataService
          .put("/api/appRole/update", JSON.stringify(this.entityNhomQuyen))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              form.resetForm();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadNhomQuyen();
            },
            (error) => this._dataService.handleError(error)
          );
      }
    }
  }

  checkAll(ev) {
    this.listNhomQuyens.forEach((x) => (x.Checked = ev.target.checked));
    this.Icheck();
  }

  isAllChecked() {
    if (this.listNhomQuyens) return this.listNhomQuyens.every((_) => _.Checked);
  }
  Icheck() {
    let checks = this.listNhomQuyens.filter((x) => x.Checked);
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
    this.loadNhomQuyen();
  }

  deleteNhomQuyen() {
    let checks = this.listNhomQuyens.filter((x) => x.Checked);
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
        this.loadNhomQuyen();
      });
  }
}

import { Component, OnInit, ViewChild, ViewChildren } from "@angular/core";
import { NgForm } from "@angular/forms";
import { ModalDirective } from "ngx-bootstrap";
import { Subscription } from "rxjs";
import { FocusDirective } from "../../../core/common/focus";
import { MessageContstants } from "../../../core/common/message.constants";
import { SystemConstants } from "../../../core/common/system.constants";
import { AuthenService } from "../../../core/services/authen.service";
import { DataService } from "../../../core/services/data.service";
import { NotificationService } from "../../../core/services/notification.service";

@Component({
  selector: "app-giaidoanduan",
  templateUrl: "./giaidoanduan.component.html",
  styleUrls: ["./giaidoanduan.component.css"],
})
export class GiaidoanduanComponent implements OnInit {
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  public entity: any;
  public flagXem: boolean = false;
  public flagSave: boolean = false;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public listDMDAs: any[];
  public flagDelete: boolean = false;
  public flagEdit: boolean = false;

  public DMDAs: any[] = [];

  public DMDA_ADD: boolean = false;
  public DMDA_UPDATE: boolean = false;
  public DMDA_DEL: boolean = false;
  public viewModal: boolean = false;
  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService
  ) {}

  ngOnInit() {
    this.loadDMDA();
    this.LoadQuyen();
  }
  OnHidden() {}
  LoadQuyen() {
    this.DMDA_ADD = this._authenService.hasPermission(
      "DANHMUCKHUVUC",
      "create"
    );
    this.DMDA_UPDATE = this._authenService.hasPermission(
      "DANHMUCKHUVUC",
      "update"
    );
    this.DMDA_DEL = this._authenService.hasPermission(
      "DANHMUCKHUVUC",
      "delete"
    );
  }

  SaveSuccess() {
    this.loadDMDA();
  }

  onShow() {
    this.FocusInput("ten");
  }

  CloseModal() {
    this.viewModal = false;
  }

  loadDMDA(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get("/api/duancongtrinh/getdungchung")
      .subscribe(
        (response: any) => {
          this.listDMDAs = response.giaiDoanDuAns;
        },
        (error) => this._dataService.handleError(error)
      );
  }

  showAddDMDA() {
    this.viewModal = true;
    this.entity = {};
    this.entity.Status = true;
    this.flagXem = false;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditDMDA(flag: boolean) {
    let listcheck = this.listDMDAs.filter((x) => x.Checked);
    if (this.listDMDAs.length > 0) {
      this.viewModal = true;
      this.busy = this._dataService
        .get("/api/duancongtrinh/getgiaidoanduanbyid/" + listcheck[0].Id)
        .subscribe(
          (response: any) => {
            this.entity = response[0];
            this.flagXem = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  saveChange(form: NgForm, flagThemMoi: boolean) {
    if (form.valid) {
      this.flagSave = true;
      if (this.entity.Id == undefined) {
        this.busy = this._dataService
          .post("/api/duancongtrinh/addgiaidoan", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              form.resetForm();
              if (flagThemMoi) {
                this.FocusInput("ma");
              } else {
                this.loadDMDA();
                this.modalAddEdit.hide();
              }
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put(
            "/api/duancongtrinh/updategiaidoanduan",
            JSON.stringify(this.entity)
          )
          .subscribe(
            (response: any) => {
              form.resetForm();
              if (flagThemMoi) {
                this.FocusInput("ma");
              } else {
                this.loadDMDA();
                this.modalAddEdit.hide();
              }
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      }
    }
  }

  deleteDMDA() {
    let listcheck = this.listDMDAs.filter((x) => x.Checked);
    if (this.listDMDAs.length > 0) {
      let checkIds: string[] = [];
      for (let item of listcheck) {
        checkIds.push(item.Id);
      }
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(checkIds)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  // Confirm Ok
  deleteItemConfirm(list: string[]) {
    this.busy = this._dataService
      .delete(
        "/api/duancongtrinh/deletegiaidoan",
        "listid",
        JSON.stringify(list)
      )
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadDMDA();
      });
  }

  ClickRow(item: any) {
    item.Checked = !item.Checked;
    this.Icheck();
  }

  checkAll(ev) {
    this.listDMDAs.forEach((x) => (x.Checked = ev.target.checked));
    this.Icheck();
  }

  isAllChecked() {
    if (this.listDMDAs) return this.listDMDAs.every((_) => _.Checked);
  }

  Icheck() {
    let checks = this.listDMDAs.filter((x) => x.Checked);
    if (checks.length == 1) {
      this.flagDelete = true;
      this.flagEdit = true;
    } else if (checks.length > 1) {
      this.flagDelete = true;
      this.flagEdit = false;
    } else {
      this.flagDelete = false;
      this.flagEdit = false;
    }
  }

  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadDMDA();
  }
}

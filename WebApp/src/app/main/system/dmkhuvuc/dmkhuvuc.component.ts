import { Component, OnInit, ViewChild, ViewChildren } from "@angular/core";
import { SystemConstants } from "../../../core/common/system.constants";
import { DataService } from "../../../core/services/data.service";
import { AuthenService } from "../../../core/services/authen.service";
import { NotificationService } from "../../../core/services/notification.service";
import { Subscription } from "rxjs";
import { MessageContstants } from "../../../core/common/message.constants";
import { NgForm } from "@angular/forms";
import { ModalDirective } from "ngx-bootstrap";
import { FocusDirective } from "../../../core/common/focus";

@Component({
  selector: "app-dmkhuvuc",
  templateUrl: "./dmkhuvuc.component.html",
  styleUrls: ["./dmkhuvuc.component.css"],
})
export class DMKhuVucComponent implements OnInit {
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
  public listDMKhuVucs: any[];
  public flagDelete: boolean = false;
  public flagEdit: boolean = false;

  public dmkhuvucs: any[] = [];

  public DMKhuVuc_ADD: boolean = false;
  public DMKhuVuc_UPDATE: boolean = false;
  public DMKhuVuc_DEL: boolean = false;
  public viewModal: boolean = false;
  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService
  ) {}

  ngOnInit() {
    this.loadDMKhuVuc();
    this.LoadQuyen();
  }
  OnHidden() {}
  LoadQuyen() {
    this.DMKhuVuc_ADD = this._authenService.hasPermission(
      "DANHMUCKHUVUC",
      "create"
    );
    this.DMKhuVuc_UPDATE = this._authenService.hasPermission(
      "DANHMUCKHUVUC",
      "update"
    );
    this.DMKhuVuc_DEL = this._authenService.hasPermission(
      "DANHMUCKHUVUC",
      "delete"
    );
  }

  SaveSuccess() {
    this.loadDMKhuVuc();
  }

  onShow() {
    this.FocusInput("ten");
  }

  CloseModal() {
    this.viewModal = false;
  }

  loadDMKhuVuc(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/damhmuckhuvuc/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.listDMKhuVucs = response.Items;
          this.totalRow = response.TotalRows;
        },
        (error) => this._dataService.handleError(error)
      );
  }

  showAddDMKhuVuc() {
    this.viewModal = true;
    this.entity = {};
    this.entity.Status = true;
    this.flagXem = false;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditDMKhuVuc(flag: boolean) {
    let listcheck = this.listDMKhuVucs.filter((x) => x.Checked);
    if (this.listDMKhuVucs.length > 0) {
      this.viewModal = true;
      this.busy = this._dataService
        .get("/api/damhmuckhuvuc/getbyid/" + listcheck[0].ID)
        .subscribe(
          (response: any) => {
            this.entity = response;
            this.flagXem = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  loadKhuVuc() {
    this.busy = this._dataService.get("/api/damhmuckhuvuc/getall").subscribe(
      (response: any) => {
        this.dmkhuvucs = [];
        response.forEach((kv) => {
          this.dmkhuvucs.push({
            id: kv.IDDanhMucKhuVuc,
            text: kv.Ten,
          });
        });
      },
      (error) => this._dataService.handleError(error)
    );
  }

  saveChange(form: NgForm, flagThemMoi: boolean) {
    if (form.valid) {
      this.flagSave = true;
      if (this.entity.ID == undefined) {
        this.busy = this._dataService
          .post("/api/damhmuckhuvuc/add", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              form.resetForm();
              if (flagThemMoi) {
                this.FocusInput("ma");
              } else {
                this.loadDMKhuVuc();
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
          .put("/api/damhmuckhuvuc/update", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              form.resetForm();
              if (flagThemMoi) {
                this.FocusInput("ma");
              } else {
                this.loadDMKhuVuc();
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

  deleteDMKhuVuc() {
    let listcheck = this.listDMKhuVucs.filter((x) => x.Checked);
    if (this.listDMKhuVucs.length > 0) {
      let checkIds: string[] = [];
      for (let item of listcheck) {
        checkIds.push(item.ID);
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
      .delete("/api/damhmuckhuvuc/deletemulti", "listid", JSON.stringify(list))
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadDMKhuVuc();
      });
  }

  ClickRow(item: any) {
    item.Checked = !item.Checked;
    this.Icheck();
  }

  checkAll(ev) {
    this.listDMKhuVucs.forEach((x) => (x.Checked = ev.target.checked));
    this.Icheck();
  }

  isAllChecked() {
    if (this.listDMKhuVucs) return this.listDMKhuVucs.every((_) => _.Checked);
  }

  Icheck() {
    let checks = this.listDMKhuVucs.filter((x) => x.Checked);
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
    this.loadDMKhuVuc();
  }
}

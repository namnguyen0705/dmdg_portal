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
  selector: "app-dmtinh",
  templateUrl: "./dmtinh.component.html",
  styleUrls: ["./dmtinh.component.css"],
})
export class DMTinhComponent implements OnInit {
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
  public listDMTinhs: any[];
  public flagDelete: boolean = false;
  public flagEdit: boolean = false;

  public dmkhuvucs: any[] = [];

  public DMTinh_ADD: boolean = false;
  public DMTinh_UPDATE: boolean = false;
  public DMTinh_DEL: boolean = false;
  public viewModal: boolean = false;
  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService
  ) {}

  ngOnInit() {
    this.loadDMTinh();
    this.LoadQuyen();
  }
  OnHidden() {}
  LoadQuyen() {
    this.DMTinh_ADD = this._authenService.hasPermission(
      "DANHMUCTINH",
      "create"
    );
    this.DMTinh_UPDATE = this._authenService.hasPermission(
      "DANHMUCTINH",
      "update"
    );
    this.DMTinh_DEL = this._authenService.hasPermission(
      "DANHMUCTINH",
      "delete"
    );
  }

  SaveSuccess() {
    this.loadDMTinh();
  }

  onShow() {
    this.FocusInput("ten");
  }

  CloseModal() {
    this.viewModal = false;
  }

  loadDMTinh(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/damhmuctinh/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.listDMTinhs = response.Items;
          this.totalRow = response.TotalRows;
        },
        (error) => this._dataService.handleError(error)
      );
  }

  showAddDMTinh() {
    this.loadKhuVuc();
    this.viewModal = true;
    this.entity = {};
    this.entity.Status = true;
    this.flagXem = false;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditDMTinh(flag: boolean) {
    let listcheck = this.listDMTinhs.filter((x) => x.Checked);
    if (this.listDMTinhs.length > 0) {
      this.viewModal = true;
      this.loadKhuVuc();
      this.busy = this._dataService
        .get("/api/damhmuctinh/getbyid/" + listcheck[0].IDTinh)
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
            id: kv.ID,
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
      this.entity.IsTinh = 1;
      if (this.entity.IDTinh == undefined) {
        this.busy = this._dataService
          .post("/api/damhmuctinh/add", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              form.resetForm();
              if (flagThemMoi) {
                this.FocusInput("ma");
              } else {
                this.loadDMTinh();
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
          .put("/api/damhmuctinh/update", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              form.resetForm();
              if (flagThemMoi) {
                this.FocusInput("ma");
              } else {
                this.loadDMTinh();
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

  deleteDMTinh() {
    let listcheck = this.listDMTinhs.filter((x) => x.Checked);
    if (this.listDMTinhs.length > 0) {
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
      .delete("/api/damhmuctinh/delete", "listid", JSON.stringify(list))
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadDMTinh();
      });
  }

  ClickRow(item: any) {
    item.Checked = !item.Checked;
    this.Icheck();
  }

  checkAll(ev) {
    this.listDMTinhs.forEach((x) => (x.Checked = ev.target.checked));
    this.Icheck();
  }

  isAllChecked() {
    if (this.listDMTinhs) return this.listDMTinhs.every((_) => _.Checked);
  }

  Icheck() {
    let checks = this.listDMTinhs.filter((x) => x.Checked);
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
    this.loadDMTinh();
  }
}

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
  selector: "app-tunhaycam",
  templateUrl: "./tunhaycam.component.html",
  styleUrls: ["./tunhaycam.component.css"],
})
export class TunhaycamComponent implements OnInit {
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
  public listTuNhayCam: any[];
  public flagDelete: boolean = false;
  public flagEdit: boolean = false;

  public viewModal: boolean = false;
  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService
  ) {}

  ngOnInit() {
    this.loadTuNhayCam();
  }
  OnHidden() {}

  SaveSuccess() {
    this.loadTuNhayCam();
  }

  onShow() {
    this.FocusInput("ten");
  }

  CloseModal() {
    this.viewModal = false;
  }

  public loaiCongTrinhs: any[];
  public allDataLoaiCongTrinh: any[];

  loadTuNhayCam(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/tunhaycam/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.listTuNhayCam = response.Items;
          this.totalRow = response.TotalRows;
        },
        (error) => this._dataService.handleError(error)
      );
  }

  showAddTuNhayCam() {
    this.viewModal = true;
    this.entity = {};
    this.entity.Status = true;
    this.flagXem = false;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditTuNhayCam(flag: boolean) {
    let listcheck = this.listTuNhayCam.filter((x) => x.Checked);
    if (this.listTuNhayCam.length > 0) {
      this.viewModal = true;
      this.busy = this._dataService
        .get("/api/tunhaycam/getbyid/" + listcheck[0].Id)
        .subscribe(
          (response: any) => {
            this.entity = response;
            this.entity.Status = true;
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
      if (this.entity.Id == undefined) {
        this.busy = this._dataService
          .post("/api/tunhaycam/add", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              form.resetForm();
              if (flagThemMoi) {
                this.FocusInput("ma");
                this.loadTuNhayCam();
                this.flagSave = false;
              } else {
                this.loadTuNhayCam();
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
        //update
        this.busy = this._dataService
          .post("/api/tunhaycam/update", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              form.resetForm();
              if (flagThemMoi) {
                this.FocusInput("ma");
              } else {
                this.loadTuNhayCam();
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

  deleteCongViec() {
    let listcheck = this.listTuNhayCam.filter((x) => x.Checked);
    if (this.listTuNhayCam.length > 0) {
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
      .delete("/api/tunhaycam/delete", "lstid", JSON.stringify(list))
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadTuNhayCam();
      });
  }

  ClickRow(item: any) {
    item.Checked = !item.Checked;
    this.Icheck();
  }

  checkAll(ev) {
    this.listTuNhayCam.forEach((x) => (x.Checked = ev.target.checked));
    this.Icheck();
  }

  isAllChecked() {
    if (this.listTuNhayCam) return this.listTuNhayCam.every((_) => _.Checked);
  }

  Icheck() {
    let checks = this.listTuNhayCam.filter((x) => x.Checked);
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
    this.loadTuNhayCam();
  }
}

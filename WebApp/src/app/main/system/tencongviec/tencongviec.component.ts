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
  selector: "app-tencongviec",
  templateUrl: "./tencongviec.component.html",
  styleUrls: ["./tencongviec.component.css"],
})
export class TencongviecComponent implements OnInit {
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
  public listTenCongTrinh: any[];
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
    this.loadTenCongTrinh();
    this.loadLoaiCongTrinh();
  }
  OnHidden() {}

  SaveSuccess() {
    this.loadTenCongTrinh();
  }

  onShow() {
    this.FocusInput("ten");
  }

  CloseModal() {
    this.viewModal = false;
  }

  public loaiCongTrinhs: any[];
  public allDataLoaiCongTrinh: any[];
  loadLoaiCongTrinh() {
    this.busy = this._dataService
      .get("/api/duancongtrinh/getdungchung")
      .subscribe(
        (response: any) => {
          this.loaiCongTrinhs = [];
          this.allDataLoaiCongTrinh = response.loaiCongTrinhs;
          this.loaiCongTrinhs = response.loaiCongTrinhs.map((x) => ({
            id: x.Id,
            text: x.Ten,
          }));
          this.loaiCongTrinhs.unshift({
            id: 0,
            text: "Chọn loại công trình",
          });
        },
        (error) => this._dataService.handleError(error)
      );
  }

  getNameLoaiCongTrinh(id: number) {
    let name: string;
    if (id == 0 || null || undefined) {
      name = "";
    } else {
      this.loaiCongTrinhs.forEach((x) => {
        if (x.id == id) {
          name = x.text;
        }
      });
    }
    return name;
  }

  loadTenCongTrinh(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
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
          this.totalRow = response.TotalRows;
        },
        (error) => this._dataService.handleError(error)
      );
  }

  showAddCongViec() {
    this.loadLoaiCongTrinh();
    this.viewModal = true;
    this.entity = {};
    this.entity.Status = true;
    this.entity.IdLoaiCongTrinh = 0;
    this.flagXem = false;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditCongViec(flag: boolean) {
    let listcheck = this.listTenCongTrinh.filter((x) => x.Checked);
    if (this.listTenCongTrinh.length > 0) {
      this.viewModal = true;
      this.loadLoaiCongTrinh();
      this.busy = this._dataService
        .get("/api/hangmuccongtrinh/getbyid/" + listcheck[0].Id)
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
          .post("/api/hangmuccongtrinh/add", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              form.resetForm();
              if (flagThemMoi) {
                this.FocusInput("ma");
                this.loadTenCongTrinh();
                this.flagSave = false;
                this.entity.IdLoaiCongTrinh = 0;
              } else {
                this.loadTenCongTrinh();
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
          .post("/api/hangmuccongtrinh/update", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              form.resetForm();
              if (flagThemMoi) {
                this.FocusInput("ma");
              } else {
                this.loadTenCongTrinh();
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
    let listcheck = this.listTenCongTrinh.filter((x) => x.Checked);
    if (this.listTenCongTrinh.length > 0) {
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
      .delete("/api/hangmuccongtrinh/delete", "lstid", JSON.stringify(list))
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadTenCongTrinh();
      });
  }

  ClickRow(item: any) {
    console.log(item);
    item.Checked = !item.Checked;
    this.Icheck();
  }

  checkAll(ev) {
    this.listTenCongTrinh.forEach((x) => (x.Checked = ev.target.checked));
    this.Icheck();
  }

  isAllChecked() {
    if (this.listTenCongTrinh)
      return this.listTenCongTrinh.every((_) => _.Checked);
  }

  Icheck() {
    let checks = this.listTenCongTrinh.filter((x) => x.Checked);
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
    this.loadTenCongTrinh();
  }
}

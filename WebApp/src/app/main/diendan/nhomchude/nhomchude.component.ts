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
  selector: "app-nhomchude",
  templateUrl: "./nhomchude.component.html",
  styleUrls: ["./nhomchude.component.css"],
})
export class NhomchudeComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public entityNhomChuDe: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public NhomChuDe: any = {};
  public listNhomChuDe: any[];

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}

  ngOnInit() {
    this.loadNhomChuDe();
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  onShow() {
    this.FocusInput("name");
  }

  loadNhomChuDe(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/nhomchude/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.listNhomChuDe = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listNhomChuDe.length > 0) {
            this.listNhomChuDe[0].Checked = true;
            this.NhomChuDe = this.listNhomChuDe[0];
          } else {
            this.NhomChuDe = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  showAddNhomChuDe() {
    this.entityNhomChuDe = {};
    this.entityNhomChuDe.Status = true;
    this.flagView = false;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditNhomChuDe(flag: boolean) {
    if (this.NhomChuDe.Id) {
      this.busy = this._dataService
        .get("/api/nhomchude/getbyid/" + this.NhomChuDe.Id)
        .subscribe(
          (response: any) => {
            this.entityNhomChuDe = response;
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  delete() {
    if (this.NhomChuDe.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.NhomChuDe.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      this.entityNhomChuDe.NhomQuanTri = this.entityNhomChuDe.NhomQuanTri == false ? 0 : 1;
      if (this.entityNhomChuDe.Id == undefined) {
        this.busy = this._dataService
          .post("/api/nhomchude/add", JSON.stringify(this.entityNhomChuDe))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadNhomChuDe();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/nhomchude/update", JSON.stringify(this.entityNhomChuDe))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadNhomChuDe();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      }
    }
  }

  // Confirm Ok
  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/coquanbanhanh/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadNhomChuDe();
      });
  }

  ClickRow(coQuanBanHanh: any) {
    this.listNhomChuDe.forEach((item) => {
      item.Checked = false;
    });
    coQuanBanHanh.Checked = true;
    this.NhomChuDe = coQuanBanHanh;
  }

  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadNhomChuDe();
  }

  ChangeAlias() {
    this.entityNhomChuDe.Alias = this._utilityService.MakeSeoTitle(
      this.entityNhomChuDe.Name
    );
  }
}

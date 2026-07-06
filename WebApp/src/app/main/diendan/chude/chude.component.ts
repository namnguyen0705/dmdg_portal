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
  selector: "app-chude",
  templateUrl: "./chude.component.html",
  styleUrls: ["./chude.component.css"],
})
export class ChudeComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  // public datepickerNgay = this._utilityService.datepickerOpts;
  public entityChuDe: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public ChuDe: any = {};
  public listChuDe: any[];
  public listNhomChuDes: any[] = [];

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}

  ngOnInit() {
    this.loadChuDe();
    this.loadNhomChuDe();
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  onShow() {
    this.FocusInput("name");
  }

  loadNhomChuDe() {
    this.busy = this._dataService.get("/api/nhomchude/getall").subscribe(
      (response: any[]) => {
        this.listNhomChuDes = [];
        this.listNhomChuDes.push({ id: "", text: "Chọn nhóm chủ đề" });
        response.forEach((item) => {
          this.listNhomChuDes.push({ id: item.Id, text: item.Ten });
        });
      },
      (error) => this._dataService.handleError(error)
    );
  }

  loadChuDe(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/chude/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.listChuDe = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listChuDe.length > 0) {
            this.listChuDe[0].Checked = true;
            this.ChuDe = this.listChuDe[0];
          } else {
            this.ChuDe = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  showAddChuDe() {
    this.entityChuDe = {};
    this.entityChuDe.IdNhomChuDe = "";
    this.entityChuDe.Status = true;
    this.flagView = false;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditChuDe(flag: boolean) {
    if (this.ChuDe.Id) {
      this.busy = this._dataService
        .get("/api/chude/getbyid/" + this.ChuDe.Id)
        .subscribe(
          (response: any) => {
            this.entityChuDe = response;
            this.entityChuDe.IdNhomChuDe =
              this.entityChuDe.IdNhomChuDe == null
                ? ""
                : this.entityChuDe.IdNhomChuDe;
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  delete() {
    if (this.ChuDe.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.ChuDe.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entityChuDe.Id == undefined) {
        this.busy = this._dataService
          .post("/api/chude/add", JSON.stringify(this.entityChuDe))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadChuDe();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/chude/update", JSON.stringify(this.entityChuDe))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadChuDe();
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
      .delete("/api/chude/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadChuDe();
      });
  }

  ClickRow(coQuanBanHanh: any) {
    this.listChuDe.forEach((item) => {
      item.Checked = false;
    });
    coQuanBanHanh.Checked = true;
    this.ChuDe = coQuanBanHanh;
  }

  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadChuDe();
  }

  ChangeAlias() {
    this.entityChuDe.Alias = this._utilityService.MakeSeoTitle(
      this.entityChuDe.Ten
    );
  }
}

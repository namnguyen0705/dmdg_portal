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
import { LoggedInUser } from "../../../core/domain/loggedin.user";

@Component({
  selector: "app-coquanbanhanh",
  templateUrl: "./coquanbanhanh.component.html",
  styleUrls: ["./coquanbanhanh.component.css"],
})
export class CoquanbanhanhComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  // public datepickerNgay = this._utilityService.datepickerOpts;
  public entityCoQuanBanHanh: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public CoQuanBanHanh: any = {};
  public listCoQuanBanHanh: any[];
  public listLoaiVanBans: any[] = [];
  public options: Select2Options = {
    multiple: true,
  };

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}

  public user: LoggedInUser;
  public isQuanTri: boolean = false;
  ngOnInit() {
    this.user = this._authenService.getLoggedInUser();
    var roles: any[] = JSON.parse(this.user.roles);
    if (roles.findIndex((x) => x == "Admin" || x == "BIENTAP") != -1) {
      this.isQuanTri = true;
    }
    if (localStorage.getItem("trangthai") != null) {
      this.idTrangThaiKichHoat = localStorage.getItem("trangthai");
    }
    localStorage.removeItem("trangthai");
    this.loadCoQuanBanHanh();
    this.loadKichHoat();
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  onShow() {
    this.FocusInput("name");
  }

  loadLoaiVanBan() {
    this.busy = this._dataService.get("/api/documentcategory/getall").subscribe(
      (response: any[]) => {
        this.listLoaiVanBans = [];
        for (let item of response) {
          this.listLoaiVanBans.push({ id: item.Id, text: item.Name });
        }
      },
      (error) => this._dataService.handleError(error)
    );
  }

  loadCoQuanBanHanh(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/coquanbanhanh/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter +
          "&kichhoat=" +
          this.idTrangThaiKichHoat
      )
      .subscribe(
        (response: any) => {
          this.listCoQuanBanHanh = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listCoQuanBanHanh.length > 0) {
            this.listCoQuanBanHanh[0].Checked = true;
            this.CoQuanBanHanh = this.listCoQuanBanHanh[0];
          } else {
            this.CoQuanBanHanh = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  showAddCoQuanBanHanh() {
    this.loadLoaiVanBan();
    this.entityCoQuanBanHanh = {};
    this.listIdLoaiVanBan = [];
    this.entityCoQuanBanHanh.Status = true;
    this.flagView = false;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditCoQuanBanHanh(flag: boolean) {
    this.loadLoaiVanBan();
    if (this.CoQuanBanHanh.Id) {
      this.listIdLoaiVanBan = [];
      this.busy = this._dataService
        .get("/api/coquanbanhanh/getbyid/" + this.CoQuanBanHanh.Id)
        .subscribe(
          (response: any) => {
            this.entityCoQuanBanHanh = response;
            this.busy = this._dataService
              .get("/api/coquanloai/getbycoquan/" + response.Id)
              .subscribe((res: any) => {
                this.listIdLoaiVanBan = res.map((x) =>
                  x.IDPortalDocumentCategory.toString()
                );
              });
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  delete() {
    if (this.CoQuanBanHanh.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.CoQuanBanHanh.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entityCoQuanBanHanh.Id == undefined) {
        this.busy = this._dataService
          .post(
            "/api/coquanbanhanh/add?listId=" +
              JSON.stringify(this.listIdLoaiVanBan),
            JSON.stringify(this.entityCoQuanBanHanh)
          )
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadCoQuanBanHanh();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put(
            "/api/coquanbanhanh/update?listId=" +
              JSON.stringify(this.listIdLoaiVanBan),
            JSON.stringify(this.entityCoQuanBanHanh)
          )
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadCoQuanBanHanh();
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
        this.loadCoQuanBanHanh();
      });
  }

  ClickRow(coQuanBanHanh: any) {
    this.listCoQuanBanHanh.forEach((item) => {
      item.Checked = false;
    });
    coQuanBanHanh.Checked = true;
    this.CoQuanBanHanh = coQuanBanHanh;
  }

  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadCoQuanBanHanh();
  }

  ChangeAlias() {
    this.entityCoQuanBanHanh.Alias = this._utilityService.MakeSeoTitle(
      this.entityCoQuanBanHanh.Name
    );
  }

  public idTrangThaiKichHoat = "";
  public lstTrangThaiKichHoat: any[] = [];
  loadKichHoat() {
    this.lstTrangThaiKichHoat.push(
      { id: "", text: "Chọn trạng thái" },
      { id: 0, text: "Khóa" },
      { id: 1, text: "Kích hoạt" }
    );
  }
  onChangeTrangThaiKichHoat(event) {
    this.idTrangThaiKichHoat = event.value;
    this.loadCoQuanBanHanh();
  }

  public listIdLoaiVanBan: any[];
  changeLoaiVanBan(item) {
    if (item.value.length == this.listLoaiVanBans.length) {
      $("#idLoaiVanBan").prop("checked", true);
    } else {
      $("#idLoaiVanBan").prop("checked", false);
    }
    this.listIdLoaiVanBan = item.value;
  }

  selectAllLoaiVanBan() {
    this.listIdLoaiVanBan = [];
    if ($("#idLoaiVanBan:checkbox:checked").length > 0) {
      this.listIdLoaiVanBan = this.listLoaiVanBans.map((x) => x.id.toString());
    } else {
      this.listIdLoaiVanBan = [];
    }
  }
}

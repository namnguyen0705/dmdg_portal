import { Component, OnInit, ViewChild, ViewChildren } from "@angular/core";
import { NgForm } from "@angular/forms";
import { DataService } from "../../../core/services/data.service";
import { ModalDirective } from "ngx-bootstrap/modal";
import { NotificationService } from "../../../core/services/notification.service";
import { MessageContstants } from "../../../core/common/message.constants";
import { SystemConstants } from "../../../core/common/system.constants";
import { UploadService } from "../../../core/services/upload.service";
import { AuthenService } from "../../../core/services/authen.service";
import { UtilityService } from "../../../core/services/utility.service";
import { Subscription } from "rxjs";
import { FocusDirective } from "../../../core/common/focus";

@Component({
  selector: "app-taikhoan",
  templateUrl: "./taikhoan.component.html",
  styleUrls: ["./taikhoan.component.css"],
})
export class TaikhoanComponent implements OnInit {
  @ViewChild("modalEditPass") public modalEditPass: ModalDirective;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public options: Select2Options;
  public filter: string = "";
  public totalRow: number;
  public users: any[];
  public entity: any;
  public flagXem: boolean = false;
  public entityPassword: any = {};
  public myRoles: string[] = [];
  public baseFolder: string = SystemConstants.BASE_API;
  public datepickerNgay = this._utilityService.datepickerOpts;
  public allRoles: any[];
  public roles: any[];
  public busy: Subscription;
  public khachSans: any[];
  public isTrangThai: string = "";
  public listTrangThais: any[] = [
    { id: "", text: "Tất cả trạng thái" },
    { id: "true", text: "Kích hoạt" },
    { id: "false", text: "Khóa" },
  ];
  public listKieuTaiKhoans: any[] = [
    { id: "true", text: "Công ty" },
    { id: "false", text: "Cá nhân" },
  ];
  public listGioiTinhs: any[] = [
    { id: "", text: "Giới tính" },
    { id: "true", text: "Nam" },
    { id: "false", text: "Nữ" },
  ];
  public NgayCap: Date;
  public TuNgay: Date;
  public DenNgay: Date;
  public flagKichHoat: boolean = false;
  public flagKhoa: boolean = false;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    private _uploadService: UploadService,
    private _utilityService: UtilityService,
    public _authenService: AuthenService
  ) {
    if (_authenService.checkAccess("USER") == false) {
      _utilityService.navigateToError();
    }
  }

  changedTrangThai(event: any) {
    this.pageIndex = 1;
    this.isTrangThai = event.value;
    this.loadData();
    this.loadChucNangWeb();
  }

  ngOnInit() {
    this.options = {
      multiple: true,
      placeholder: "Chọn chức năng",
    };
    this.loadData();
    this.loadChucNangWeb();
  }

  changedCoSo(event) {
    this.entity.CoSoNhanViens = [];
    for (let item of event.value) {
      this.entity.CoSoNhanViens.push({ IdCoSo: item });
    }
  }

  deleteItem() {
    let checks = this.users.filter((x) => x.Checked).map((a) => a.Id);
    if (checks.length > 0) {
      var list = checks.join(",");
      if (checks.findIndex((x) => x.UserName == SystemConstants.ADMIN) == -1) {
        this._notificationService.printConfirmationDialog(
          MessageContstants.CONFIRM_DELETE_MSG,
          () => this.deleteItemConfirm(list)
        );
      } else {
        this._notificationService.printErrorMessage(
          "Bạn không xóa được tài khoản Admin!"
        );
      }
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }
  deleteItemConfirm(list: string) {
    this.busy = this._dataService
      .delete("/api/appUser/delete", "listId", list)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadData();
      });
  }
  userweb: any[];
  loadData(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.userweb = [];
    this.busy = this._dataService
      .get(
        "/api/appUser/GetListPagingPhanQuyen?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          // "&isSystem=true" +
          "&isTrangThai=" +
          this.isTrangThai +
          "&filter=" +
          this.filter +
          "&loaichucnang=" +
          this.loaiChucNang +
          "&role=" +
          this.role
      )
      .subscribe((response: any) => {
        this.userweb = response.lstChucNang;
        this.users = response.pagedSet.Items;
        this.users.forEach((u) => {
          if (this.userweb.filter((x) => x.Key == u.Id).length > 0) {
            u.TenPM = this.userweb.filter((x) => x.Key == u.Id)[0].PM;
          }
        });
        this.pageIndex = response.pagedSet.PageIndex;
        this.pageSize = response.pagedSet.PageSize;
        this.totalRow = response.pagedSet.TotalRows;

        //console.log(response);
        //this._notificationService.printSuccessMessage(MessageContstants.LOADD_DATA_OK_MSG);
      });
  }

  checkAll(ev) {
    this.users.forEach((x) => (x.Checked = ev.target.checked));
  }

  isAllChecked() {
    if (this.users) return this.users.every((_) => _.Checked);
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadData();
  }

  ClickRow(item) {
    item.Checked = !item.Checked;
  }

  KichHoatKhoa(flag: boolean) {
    let smg = flag
      ? "Bạn có muốn kích hoạt tài khoản không?"
      : "Bạn có muốn khóa tài khoản không?";

    this._notificationService.printConfirmationDialog(smg, () => {
      let checks = this.users.filter((x) => x.Checked);
      if (checks.length == 0) {
        return;
      }
      let entityKichHoat: any = {};
      entityKichHoat.Id = checks[0].Id;
      entityKichHoat.Status = flag;
      this.busy = this._dataService
        .put("/api/appUser/kichhoat", JSON.stringify(entityKichHoat))
        .subscribe(
          (response: any) => {
            this.loadData();
            this._notificationService.printSuccessMessage(
              MessageContstants.CREATED_OK_MSG
            );
          },
          (error) => this._dataService.handleError(error)
        );
    });
  }

  showEditPassModal() {
    let checks = this.users.filter((x) => x.Checked);
    if (checks.length > 0) {
      if (
        checks[0].UserName != this._authenService.getLoggedInUser().username
      ) {
        this.entityPassword = checks[0];
        this.modalEditPass.show();
      } else {
        this._notificationService.printErrorMessage(
          "Bạn không tự đặt lại mật khẩu của mình!"
        );
      }
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  saveChangePass(valid: boolean) {
    if (valid) {
      this.busy = this._dataService
        .put("/api/appUser/updatePassByUser", JSON.stringify(this.entity))
        .subscribe(
          (response: any) => {
            this.modalEditPass.hide();
            this._notificationService.printSuccessMessage(
              MessageContstants.CREATED_OK_MSG
            );
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  showAddModal() {
    this.entity = {};
    this.entity.IsToChucCaNhan = "false";
    this.entity.Gender = "";
    this.modalAddEdit.show();
  }

  showEditModal() {
    let list = this.users.filter((x) => x.Checked);
    if (list.length == 0) {
      return;
    }
    this.busy = this._dataService
      .get("/api/appUser/detail/" + list[0].Id)
      .subscribe((response: any) => {
        this.entity = response;
        this.entity.IsToChucCaNhan = this.entity.IsToChucCaNhan
          ? "true"
          : "false";
        if (this.entity.Gender == null) {
          this.entity.Gender = "";
        } else if (this.entity.Gender) {
          this.entity.Gender = "true";
        } else {
          this.entity.Gender = "false";
        }
        this.chucnangweb = [];
        this.entity.AppUserWebs.forEach((item) => {
          this.chucnangweb.push(item.IdChucNangWeb.toString());
        });
        if (this.entity.NgayCap != null) {
          this.NgayCap = new Date(this.entity.NgayCap);
        }
        if (this.entity.KhaiThacTuNgay != null) {
          this.TuNgay = new Date(this.entity.KhaiThacTuNgay);
        }
        if (this.entity.KhaiThacDenNgay != null) {
          this.DenNgay = new Date(this.entity.KhaiThacDenNgay);
        }
        this.modalAddEdit.show();
      });
  }

  protected saveChange(form: NgForm) {
    if (form.valid) {
      if (this.NgayCap != null) {
        this.entity.NgayCap = moment(this.NgayCap).format("DD/MM/YYYY");
      }
      if (this.TuNgay != null) {
        this.entity.KhaiThacTuNgay = moment(this.TuNgay).format("DD/MM/YYYY");
      }
      if (this.DenNgay != null) {
        this.entity.KhaiThacDenNgay = moment(this.DenNgay).format("DD/MM/YYYY");
      }
      if (this.entity.Id == undefined) {
        this.busy = this._dataService
          .post("/api/appUser/add", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              form.resetForm();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadData();
            },
            (error) => this._dataService.handleError(error)
          );
      } else {
        this.busy = this._dataService
          .put("/api/appUser/update", JSON.stringify(this.entity))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              form.resetForm();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadData();
            },
            (error) => this._dataService.handleError(error)
          );
      }
    }
  }
  public role: string;

  public chucnangweb: any[] = [];
  public chucnangwebs: any[];
  public listDDLChucnangwebs: any[];
  public loaiChucNang: string = "";
  loadChucNangWeb() {
    this.chucnangwebs = [];
    this.busy = this._dataService
      .get("/api/appUser/getchucnangweb")
      .subscribe((response: any) => {
        this.chucnangwebs = [];
        this.listDDLChucnangwebs = [];
        this.listDDLChucnangwebs.push({ id: "", text: "Tất cả" });
        this.chucnangwebs.push({ id: "", text: "Tất cả" });
        for (let item of response) {
          this.chucnangwebs.push({ id: item.Id, text: item.Ten });
          this.listDDLChucnangwebs.push({ id: item.Id, text: item.Ten });
        }
      });
  }
  changedChucNang(event) {
    this.entity.AppUserWebs = [];
    event.value.forEach((item) => {
      this.entity.AppUserWebs.push({
        IdChucNangWeb: item,
      });
    });
  }
  changedDDLChucNang(event: any) {
    this.pageIndex = 1;
    this.loaiChucNang = event.value;
    this.loadData();
  }
}

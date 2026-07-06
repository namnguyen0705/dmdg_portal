import {
  Component,
  ElementRef,
  OnInit,
  ViewChild,
  ViewChildren,
} from "@angular/core";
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
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";

import * as htmlToPdfmake from "html-to-pdfmake";

@Component({
  selector: "app-user",
  templateUrl: "./user.component.html",
  styleUrls: ["./user.component.css"],
})
export class UserComponent implements OnInit {
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("avatar") avatar;
  @ViewChild("modalEditPass") public modalEditPass: ModalDirective;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public users: any[];
  public entity: any;
  public entityPassWord: any = {};
  public myRoles: string[] = [];
  public baseFolder: string = SystemConstants.BASE_API;
  public allRoles: any[];
  public ddlRoles: any[];
  public role: string = "";
  public roles: any[];
  public busy: Subscription;
  public khachSans: any[];
  public isSystem: string = "";
  public listKieuTaiKhoans: any[] = [
    { id: "", text: "Tất cả" },
    { id: "true", text: "Hệ thống" },
    { id: "false", text: "Người dùng" },
  ];
  public isTrangThai: string = "";
  public listTrangThais: any[] = [
    { id: "", text: "Tất cả trạng thái" },
    { id: "true", text: "Kích hoạt" },
    { id: "false", text: "Khóa" },
  ];
  @ViewChildren(FocusDirective) inputs;
  public options: Select2Options;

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

  changedKieuTaiKhoan(event) {
    this.pageIndex = 1;
    this.isSystem = event.value;
    this.loadData();
  }

  changedTrangThai(event: any) {
    this.pageIndex = 1;
    this.isTrangThai = event.value;
    this.loadData();
  }

  ngOnInit() {
    this.options = {
      multiple: true,
      placeholder: "Chọn nhóm quyền",
    };
    this.loadRoles();
    this.loadData();
    this.loadAllRoles();
    this.loadKieuPdf();
    let roles: any[] = JSON.parse(this._authenService.getLoggedInUser().roles);
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  showAddModal() {
    this.entity = {};
    this.entity.IdKhachSan = "";
    this.entity.Roles = [];
    this.myRoles = [];
    this.loadRoles(true);
    this.entity.Status = true;
    this.modalAddEdit.show();
  }

  onShow(event) {
    if (this.entity.Id == undefined) {
      this.FocusInput("userName");
    } else {
      this.FocusInput("fullName");
    }
  }

  showEditModal() {
    let checks = this.users.filter((x) => x.Checked);
    if (checks.length > 0) {
      if (checks[0].UserName != SystemConstants.ADMIN) {
        this.loadUserDetail(checks[0].Id);
        this.modalAddEdit.show();
        this.loadRoles();
      } else {
        this._notificationService.printErrorMessage(
          "Bạn không sửa được tài khoản Admin!"
        );
      }
    }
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
  public loaiChucNang: string = "";
  public usersFilter: any[] = [];
  loadData(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/appUser/GetListPagingPhanQuyen?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&isSystem=true" +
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
        this.users = response.pagedSet.Items;
        this.usersFilter = response.pagedSet.FilterItems;
        console.log(response);
        this.users.forEach((u) => {
          if (response.lstRoleUser.filter((x) => x.Id == u.Id).length > 0) {
            u.Role = response.lstRoleUser.filter((x) => x.Id == u.Id)[0].Role;
          }
        });
        this.usersFilter.forEach((u) => {
          if (response.lstRoleUser.filter((x) => x.Id == u.Id).length > 0) {
            u.Role = response.lstRoleUser.filter((x) => x.Id == u.Id)[0].Role;
          }
        });
        this.pageIndex = response.pagedSet.PageIndex;
        this.pageSize = response.pagedSet.PageSize;
        this.totalRow = response.pagedSet.TotalRows;
        //console.log(response);
        //this._notificationService.printSuccessMessage(MessageContstants.LOADD_DATA_OK_MSG);
      });
  }

  public allUserRoles: any[] = [];
  loadAllRoles() {
    this.busy = this._dataService
      .get("/api/appUser/getallroles")
      .subscribe((response: any) => {
        this.allUserRoles = response;
        console.log(this.allUserRoles);
      });
  }

  loadUserDetail(id: any) {
    this.busy = this._dataService
      .get("/api/appUser/detail/" + id)
      .subscribe((response: any) => {
        this.entity = response;
        this.myRoles = [];
        for (let role of this.entity.Roles) {
          this.myRoles.push(role);
        }
        // console.log(this.entity);
      });
  }

  loadRoles(flagAddNew: boolean = false) {
    this.busy = this._dataService.get("/api/appRole/getlistall").subscribe(
      (response: any[]) => {
        this.allRoles = [];
        this.ddlRoles = [];
        for (let role of response) {
          this.allRoles.push({ id: role.Name, text: role.Description });
          this.ddlRoles.push({ id: role.Name, text: role.Description });
        }
        if (flagAddNew) {
          this.myRoles = this.allRoles[0].id;
          setTimeout(() => {
            this.myRoles = [];
          }, 200);
        }
      },
      (error) => this._dataService.handleError(error)
    );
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

  changedNhomQuyen(event) {
    //console.log(event);
    this.entity.Roles = event.value;
  }

  private saveData(form: NgForm) {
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

  saveChange(form: NgForm) {
    if (form.valid) {
      let fi = this.avatar.nativeElement;
      if (fi.files.length > 0) {
        this._uploadService
          .postWithFile("/api/upload/saveImage?type=avatar", null, fi.files)
          .then((imageUrl: string) => {
            this.entity.Avatar = imageUrl;
          })
          .then(() => {
            this.saveData(form);
          });
      } else {
        this.saveData(form);
      }
    }
  }

  showEditPassModal() {
    let checks = this.users.filter((x) => x.Checked);
    if (checks.length > 0) {
      if (
        checks[0].UserName != this._authenService.getLoggedInUser().username
      ) {
        this.entityPassWord = checks[0];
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
        .put(
          "/api/appUser/updatePassByUser",
          JSON.stringify(this.entityPassWord)
        )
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
            // this.modalEditPass.hide();
            this.loadData();
            this._notificationService.printSuccessMessage(
              MessageContstants.CREATED_OK_MSG
            );
          },
          (error) => this._dataService.handleError(error)
        );
    });
  }
  changedRole(event) {
    this.pageIndex = 1;
    this.role = event.value;
    this.loadData();
  }

  public toggleClass: boolean = false;
  togglePassword(id, el) {
    var x = document.getElementById(id);
    var y = x.getAttributeNode("type");
    if (y.value === "password") {
      y.value = "text";
      this.toggleClass = true;
    } else {
      y.value = "password";
      this.toggleClass = false;
    }
  }

  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  showModalPdf() {
    this.pageIndex = 1;
    this.modalShowPDF.show();
  }

  exportExcel() {
    this.busy = this._dataService
      .postFile("/api/appUser/exportexceltaikhoan", this.usersFilter)
      .subscribe((response: any) => {});
  }

  @ViewChild("content") public content: ElementRef;
  exportPDF() {
    pdfMake.vfs = pdfFonts.pdfMake.vfs;
    const doc = new jsPDF();
    const pdfTable = this.content.nativeElement;
    var html = htmlToPdfmake(pdfTable.innerHTML);
    const documentDefinition = {
      content: html,
      widths: ["*"],
      pageOrientation: this.kieuPdf,
    };
    pdfMake.createPdf(documentDefinition).download("taikhoan.pdf");
  }
  public idKieuPdf: number = 1;
  public lstKieuPdf: any[] = [];
  loadKieuPdf() {
    this.lstKieuPdf.push({ id: 1, text: "Ngang" }, { id: 2, text: "Dọc" });
  }
  public kieuPdf: string = "landscape";
  selectKieuExport(event) {
    this.idKieuPdf = event.value;
    if (this.idKieuPdf == 1) {
      this.kieuPdf = "landscape";
    } else {
      this.kieuPdf = "portrait";
    }
  }
}

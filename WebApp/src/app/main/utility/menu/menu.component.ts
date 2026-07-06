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
  selector: "app-menu",
  templateUrl: "./menu.component.html",
  styleUrls: ["./menu.component.css"],
})
export class MenuComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("addEditForm") form: NgForm;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public entityMenu: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public Menu: any = {};
  public listMenus: any[];
  public listMenuParents: any[];
  public listMenuOlds: any[];

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) { }

  public user: LoggedInUser;
  public isQuanTri: boolean = false;
  ngOnInit() {
    this.user = this._authenService.getLoggedInUser();
    var roles: any[] = JSON.parse(this.user.roles);
    if (roles.findIndex(x => x == "Admin" || x == "BIENTAP") != -1) {
      this.isQuanTri = true;
    }
    this.loadMenu();
    // this.loadKichHoat();
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  onShow() {
    this.FocusInput("name");
  }

  loadMenu() {
    this.busy = this._dataService.get("/api/menu/getall").subscribe(
      (response: any[]) => {
        this.totalRow = response.length;
        this.listMenuOlds = JSON.parse(JSON.stringify(response));
        this.listMenus = this.BuildTree(response);
        if (response.length > 0) {
          response[0].Checked = true;
          this.Menu = response[0];
        }
      },
      (error) => this._dataService.handleError(error)
    );
  }

  // loadMenu() {
  //   this.busy = this._dataService
  //     .get(
  //       "/api/menu/getnewlistpaging?page=" +
  //         this.pageIndex +
  //         "&pageSize=" +
  //         this.pageSize +
  //         "&filter=" +
  //         this.filter +
  //         "&kichhoat=" +
  //         this.idTrangThaiKichHoat
  //     )
  //     .subscribe(
  //       (response: any[]) => {
  //         this.totalRow = response.length;
  //         this.listMenuOlds = JSON.parse(JSON.stringify(response));
  //         this.listMenus = this.BuildTree(response);
  //         if (response.length > 0) {
  //           response[0].Checked = true;
  //           this.Menu = response[0];
  //         }
  //       },
  //       (error) => this._dataService.handleError(error)
  //     );
  // }

  showAddMenu() {
    this.entityMenu = {};
    this.entityMenu.ParentId = "";
    this.entityMenu.Status = true;
    this.listMenuParents = this.BuildTreeCategory("", this.listMenuOlds);
    this.flagView = false;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditMenu(flag: boolean) {
    if (this.Menu.Id) {
      this.busy = this._dataService
        .get("/api/menu/getbyid/" + this.Menu.Id)
        .subscribe(
          (response: any) => {
            this.entityMenu = response;
            this.listMenuParents = this.BuildTreeCategory(
              this.entityMenu.Id,
              this.listMenuOlds
            );
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  delete() {
    if (this.Menu.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.Menu.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entityMenu.Id == undefined) {
        this.busy = this._dataService
          .post("/api/menu/add", JSON.stringify(this.entityMenu))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadMenu();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/menu/update", JSON.stringify(this.entityMenu))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadMenu();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      }
    }
  }

  changeSelectValue(event) {
    this.entityMenu.ParentId = event.value;
  }

  // Confirm Ok
  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/menu/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadMenu();
      });
  }

  ClickRow(category: any) {
    this.listMenus.forEach((item) => {
      item.Checked = false;
    });
    category.Checked = true;
    this.Menu = category;
  }

  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadMenu();
  }

  handler() {
    this.form.resetForm();
  }

  BuildTree = (arr: any[]): any[] => {
    let roots: any[] = [];
    let parent = arr.filter((x) => x.ParentId == null);
    for (var i = 0; i < parent.length; i++) {
      parent[i].expanded = true;
      parent[i].level = 0;
      roots.push(parent[i]);
      this.Tree(arr, parent[i], parent[i].level, roots);
    }
    //console.log(roots);
    return roots;
  };

  Tree(arr: any[], list: any, level: number, roots: any[]) {
    let childs = arr.filter((x) => x.ParentId == list.Id);
    if (childs.length > 0) {
      list.children = true;
      list.parentExpanded = true;
      for (var i = 0; i < childs.length; i++) {
        childs[i].expanded = true;
        childs[i].level = level + 30;
        roots.push(childs[i]);
        this.Tree(arr, childs[i], childs[i].level, roots);
      }
    }
  }

  Expanded(item) {
    item.parentExpanded = !item.parentExpanded;
    this.ExpandedBotton(this.listMenus, item.Id, !item.parentExpanded);
  }

  ExpandedBotton(arr: any[], id: any, expanded: boolean) {
    let childs = arr.filter((x) => x.ParentId == id);
    for (let child of childs) {
      child.expanded = !expanded;
      child.parentExpanded = true;
      this.ExpandedBotton(arr, child.Id, expanded);
    }
  }

  //----------------------Dropdown tree -----------------------
  BuildTreeCategory = (idEdit: string, arr: any[]): any[] => {
    let roots: any[] = [];
    let parent = arr.filter((x) => x.ParentId == null);
    for (let item of parent) {
      if (item.Id != idEdit) {
        roots.push(item);
        this.TreeCategory(idEdit, arr, item);
      }
    }
    roots.unshift({ id: "", text: "Chọn danh mục cha..." });
    return roots;
  };

  TreeCategory(idEdit: string, arr: any[], list: any) {
    if (list.IdDuAn != idEdit) {
      let childs = arr.filter((x) => x.ParentId == list.Id && x.Id != idEdit);
      list.expanded = true;
      list.text = list.Name;
      list.id = list.Id;
      list.children = childs;
      // list.disable = true;
      for (var i = 0; i < childs.length; i++) {
        this.TreeCategory(idEdit, arr, childs[i]);
      }
    }
  }

  // public idTrangThaiKichHoat = "";
  // public lstTrangThaiKichHoat: any[] = [];
  // loadKichHoat() {
  //   this.lstTrangThaiKichHoat.push(
  //     { id: "", text: "Tất cả" },
  //     { id: 0, text: "Khóa" },
  //     { id: 1, text: "Kích hoạt" }
  //   );
  // }
  // onChangeTrangThaiKichHoat(event) {
  //   this.idTrangThaiKichHoat = event.value;
  //   this.loadMenu();
  // }
}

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
import { ModalimageComponent } from "../../../shared/modalimage/modalimage.component";
import { LoggedInUser } from "../../../core/domain/loggedin.user";

@Component({
  selector: "app-post-category",
  templateUrl: "./post-category.component.html",
  styleUrls: ["./post-category.component.css"],
})
export class PostCategoryComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild(ModalimageComponent) modalImage: ModalimageComponent;
  @ViewChild("addEditForm") form: NgForm;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  // public datepickerNgay = this._utilityService.datepickerOpts;
  public entityCategory: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public Category: any = {};
  public listCategory: any[];
  public listCateroryParent: any[];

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
    if (localStorage.getItem("trangthai") != null) {
      this.idTrangThaiKichHoat = localStorage.getItem("trangthai");
    }
    localStorage.removeItem("trangthai");
    this.loadCategory();
    this.loadKichHoat();
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  onShow() {
    this.FocusInput("name");
  }

  loadCategory(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        `/api/postCategory/getlistpaging?filter=${this.filter}&kichhoat=${this.idTrangThaiKichHoat}`
      )
      .subscribe(
        (response: any[]) => {
          this.totalRow = response.length;
          this.listCategory = this.BuildTree(response);
          this.listCateroryParent = [];
          this.listCateroryParent.push({ id: "", text: "Chọn danh mục cha" });
          response.forEach((item) => {
            if (item.ParentId == null) {
              this.listCateroryParent.push({ id: item.Id, text: item.Name });
            }
          });
          if (response.length > 0) {
            response[0].Checked = true;
            this.Category = response[0];
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  showAddCategory() {
    this.entityCategory = {};
    this.entityCategory.ParentId = "";
    this.entityCategory.Image = "/assets/img/no_image-100x100.jpg";
    this.entityCategory.Status = true;
    this.flagView = false;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditCategory(flag: boolean) {
    if (this.Category.Id) {
      this.busy = this._dataService
        .get("/api/postcategory/detail/" + this.Category.Id)
        .subscribe(
          (response: any) => {
            this.entityCategory = response;
            if (this.entityCategory.ParentId == null) {
              this.entityCategory.ParentId = "";
            }
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  delete() {
    if (this.Category.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.Category.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entityCategory.Id == undefined) {
        this.busy = this._dataService
          .post("/api/postcategory/add", JSON.stringify(this.entityCategory))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadCategory();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/postcategory/update", JSON.stringify(this.entityCategory))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadCategory();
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
      .delete("/api/postcategory/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadCategory();
      });
  }

  ClickRow(category: any) {
    this.listCategory.forEach((item) => {
      item.Checked = false;
    });
    category.Checked = true;
    this.Category = category;
  }

  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadCategory();
  }

  handler() {
    this.form.resetForm();
  }

  SaveCompolete(event: any) {
    this.entityCategory.Image = event.Path + event.NameFullSize;
  }

  ChangeAlias() {
    this.entityCategory.Alias = this._utilityService.MakeSeoTitle(
      this.entityCategory.Name
    );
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
    this.ExpandedBotton(this.listCategory, item.Id, !item.parentExpanded);
  }

  ExpandedBotton(arr: any[], id: any, expanded: boolean) {
    let childs = arr.filter((x) => x.ParentId == id);
    for (let child of childs) {
      child.expanded = !expanded;
      child.parentExpanded = true;
      this.ExpandedBotton(arr, child.Id, expanded);
    }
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
    this.loadCategory();
  }
}

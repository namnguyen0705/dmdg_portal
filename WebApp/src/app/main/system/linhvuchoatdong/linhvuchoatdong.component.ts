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

@Component({
  selector: "app-linhvuchoatdong",
  templateUrl: "./linhvuchoatdong.component.html",
  styleUrls: ["./linhvuchoatdong.component.css"],
})
export class LinhvuchoatdongComponent implements OnInit {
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
  public entityLinhVucHoatDong: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public LinhVucHoatDong: any = {};
  public listLinhVucHoatDong: any[];
  public listLinhVucHoatDongParent: any[];

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}

  ngOnInit() {
    this.loadLinhVucHoatDong();
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  onShow() {
    this.FocusInput("name");
  }

  loadLinhVucHoatDong() {
    this.busy = this._dataService.get("/api/linhvuchoatdong/getall").subscribe(
      (response: any[]) => {
        this.listLinhVucHoatDong = this.BuildTree(response);
        this.listLinhVucHoatDongParent = [];
        this.listLinhVucHoatDongParent.push({
          id: "",
          text: "Chọn danh mục cha",
        });
        response.forEach((item) => {
          if (item.ParentId == null) {
            this.listLinhVucHoatDongParent.push({
              id: item.Id,
              text: item.Ten,
            });
          }
        });
        if (response.length > 0) {
          response[0].Checked = true;
          this.LinhVucHoatDong = response[0];
        }
        this.totalRow = response.length;
      },
      (error) => this._dataService.handleError(error)
    );
  }

  showAddLinhVucHoatDong() {
    this.entityLinhVucHoatDong = {};
    this.entityLinhVucHoatDong.ParentId = "";
    this.entityLinhVucHoatDong.Status = true;
    this.flagView = false;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditLinhVucHoatDong(flag: boolean) {
    if (this.LinhVucHoatDong.Id) {
      this.busy = this._dataService
        .get("/api/linhvuchoatdong/detail/" + this.LinhVucHoatDong.Id)
        .subscribe(
          (response: any) => {
            this.entityLinhVucHoatDong = response;
            if (this.entityLinhVucHoatDong.ParentId == null) {
              this.entityLinhVucHoatDong.ParentId = "";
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
    if (this.LinhVucHoatDong.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.LinhVucHoatDong.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entityLinhVucHoatDong.Id == undefined) {
        this.busy = this._dataService
          .post(
            "/api/linhvuchoatdong/add",
            JSON.stringify(this.entityLinhVucHoatDong)
          )
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadLinhVucHoatDong();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put(
            "/api/linhvuchoatdong/update",
            JSON.stringify(this.entityLinhVucHoatDong)
          )
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadLinhVucHoatDong();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleErrorNew(error);
            }
          );
      }
    }
  }

  // Confirm Ok
  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/linhvuchoatdong/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadLinhVucHoatDong();
      });
  }

  ClickRow(category: any) {
    this.listLinhVucHoatDong.forEach((item) => {
      item.Checked = false;
    });
    category.Checked = true;
    this.LinhVucHoatDong = category;
  }

  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadLinhVucHoatDong();
  }

  handler() {
    this.form.resetForm();
  }

  ChangeAlias() {
    this.entityLinhVucHoatDong.Alias = this._utilityService.MakeSeoTitle(
      this.entityLinhVucHoatDong.Ten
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
    this.ExpandedBotton(
      this.listLinhVucHoatDong,
      item.Id,
      !item.parentExpanded
    );
  }

  ExpandedBotton(arr: any[], id: any, expanded: boolean) {
    let childs = arr.filter((x) => x.ParentId == id);
    for (let child of childs) {
      child.expanded = !expanded;
      child.parentExpanded = true;
      this.ExpandedBotton(arr, child.Id, expanded);
    }
  }
}

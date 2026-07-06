import { ModalPhanMemComponent } from "./../../../shared/system/modal-phan-mem/modal-phan-mem.component";
import { Component, OnInit, ViewChild } from "@angular/core";
import { SystemConstants } from "../../../core/common/system.constants";
import { DataService } from "../../../core/services/data.service";
import { AuthenService } from "../../../core/services/authen.service";
import { NotificationService } from "../../../core/services/notification.service";
import { Subscription } from "rxjs";
import { MessageContstants } from "../../../core/common/message.constants";

@Component({
  selector: "app-phanmem",
  templateUrl: "./phanmem.component.html",
  styleUrls: ["./phanmem.component.css"],
})
export class PhanmemComponent implements OnInit {
  @ViewChild(ModalPhanMemComponent) public modalAddEdit: ModalPhanMemComponent;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public listPhanMems: any[];
  public flagDelete: boolean = false;
  public flagEdit: boolean = false;

  public PHANMEM_ADD: boolean = false;
  public PHANMEM_UPDATE: boolean = false;
  public PHANMEM_DEL: boolean = false;
  public viewModal: boolean = false;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService
  ) {}

  ngOnInit() {
    this.loadPhanMem();
    this.LoadQuyen();
  }

  LoadQuyen() {
    this.PHANMEM_ADD = this._authenService.hasPermission("PHANMEM", "create");
    this.PHANMEM_UPDATE = this._authenService.hasPermission(
      "PHANMEM",
      "update"
    );
    this.PHANMEM_DEL = this._authenService.hasPermission("PHANMEM", "delete");
  }

  SaveSuccess() {
    this.loadPhanMem();
  }

  CloseModal() {
    this.viewModal = false;
  }

  loadPhanMem(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/phanmem/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.listPhanMems = response.Items;
          this.totalRow = response.TotalRows;
        },
        (error) => this._dataService.handleError(error)
      );
  }

  showAddPhanMem() {
    this.viewModal = true;
    setTimeout(() => {
      this.modalAddEdit.AddPhanMem();
    }, 50);
  }

  showEditPhanMem(flag: boolean) {
    let listcheck = this.listPhanMems.filter((x) => x.Checked);
    if (this.listPhanMems.length > 0) {
      this.viewModal = true;
      setTimeout(() => {
        this.modalAddEdit.EditPhanMem(listcheck[0].Id, flag);
      }, 50);
    }
  }

  deletePhanMem() {
    let listcheck = this.listPhanMems.filter((x) => x.Checked);
    if (this.listPhanMems.length > 0) {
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

  // Confirm Ok
  deleteItemConfirm(list: string[]) {
    this.busy = this._dataService
      .delete("/api/phanmem/delete", "listid", JSON.stringify(list))
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadPhanMem();
      });
  }

  ClickRow(item: any) {
    item.Checked = !item.Checked;
    this.Icheck();
  }

  checkAll(ev) {
    this.listPhanMems.forEach((x) => (x.Checked = ev.target.checked));
    this.Icheck();
  }

  isAllChecked() {
    if (this.listPhanMems) return this.listPhanMems.every((_) => _.Checked);
  }

  Icheck() {
    let checks = this.listPhanMems.filter((x) => x.Checked);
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
    this.loadPhanMem();
  }
}

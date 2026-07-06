import {
  Component,
  ElementRef,
  OnInit,
  ViewChild,
  ViewChildren,
} from "@angular/core";
import { DataService } from "../../core/services/data.service";
import { NotificationService } from "../../core/services/notification.service";
import { MessageContstants } from "../../core/common/message.constants";
import { SystemConstants } from "../../core/common/system.constants";
import { AuthenService } from "../../core/services/authen.service";
import { UtilityService } from "../../core/services/utility.service";
import { Subscription } from "rxjs";
import { ModalDirective } from "ngx-bootstrap/modal";
import { NgForm } from "@angular/forms";
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";

import * as htmlToPdfmake from "html-to-pdfmake";
import { LoggedInUser } from "../../core/domain/loggedin.user";

@Component({
  selector: "app-comment",
  templateUrl: "./comment.component.html",
  styleUrls: ["./comment.component.css"],
})
export class CommentComponent implements OnInit {
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public listComment: any[];
  public flagDelete: boolean = false;
  public status = "";
  public listTrangThais: any[] = [
    { id: "", text: "Chọn trạng thái" },
    { id: 0, text: "Khóa" },
    { id: 1, text: "Đã kích hoạt" },
  ];
  public COMMENT_EDIT: boolean = false;
  public COMMENT_DELETE: boolean = false;

  public entity: any = {};

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) { }
  public user: LoggedInUser;
  public isQuanTri: boolean = false;
  ngOnInit() {
    this.comment = {};
    this.user = this._authenService.getLoggedInUser();
    var roles: any[] = JSON.parse(this.user.roles);
    if (roles.findIndex((x) => x == "Admin" || x == "BIENTAP") != -1) {
      this.isQuanTri = true;
    }
    this.loadKieuPdf();
    if (localStorage.getItem("trangthai") != null) {
      this.status = localStorage.getItem("trangthai");
    }
    localStorage.removeItem("trangthai");
    this.LoadComment();
    this.COMMENT_EDIT = this._authenService.hasPermission("COMMENT", "update");
    this.COMMENT_DELETE = this._authenService.hasPermission(
      "COMMENT",
      "delete"
    );
  }

  changedTrangThai(event) {
    this.pageIndex = 1;
    this.status = event.value;
    this.LoadComment();
  }

  public lstCommentFilter: any[] = [];
  LoadComment(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/comment/getlistpaging?page=" +
        this.pageIndex +
        "&pageSize=" +
        this.pageSize +
        "&status=" +
        this.status +
        "&filter=" +
        this.filter
      )
      .subscribe(
        (response: any) => {
          this.listComment = response.Items;
          this.comment = response.Items[0];
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
        },
        (error) => this._dataService.handleError(error)
      );
  }

  checkAll(ev) {
    this.listComment.forEach((x) => (x.Checked = ev.target.checked));
    this.Icheck();
  }

  isAllChecked() {
    if (this.listComment) return this.listComment.every((_) => _.Checked);
  }
  Icheck() {
    let checks = this.listComment.filter((x) => x.Checked);
    if (checks.length > 0) {
      this.flagDelete = true;
    } else {
      this.flagDelete = false;
    }
  }
  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.LoadComment();
  }

  public userCommentId: any;
  public comment: any = {};
  clickRow(item: any) {
    this.listComment.forEach((x) => {
      x.Checked = false;
    });
    item.Checked = !item.Checked;
    this.comment = item;
    this.userCommentId = item.Id;
    this.Icheck();
  }

  kichHoatKhoa(flagSatus: boolean) {
    let checkedItems = this.listComment.filter((x) => x.Checked);
    let msg = "Bạn có muốn khóa các bình luận được chọn không?";
    if (flagSatus) {
      msg = "Bạn có muốn kích hoạt các bình luận được chọn không?";
    }
    let list: any[] = [];
    checkedItems.forEach((item) => {
      list.push({
        Id: item.Id,
        status: flagSatus,
      });
    });
    this._notificationService.printConfirmationDialog(msg, () => {
      this.busy = this._dataService
        .put("/api/comment/update", JSON.stringify(list))
        .subscribe(
          (response: any) => {
            this._notificationService.printSuccessMessage(
              MessageContstants.UPDATED_OK_MSG
            );
            this.LoadComment();
          },
          (error) => {
            this._dataService.handleError(error);
          }
        );
    });
  }

  public deleteMulti() {
    let checkedItems = this.listComment.filter((x) => x.Checked);
    let list: any[] = [];
    checkedItems.forEach((item) => {
      list.push(item.Id);
    });
    this._notificationService.printConfirmationDialog(
      "Bạn có muốn xóa các bản ghi được chọn đi không?",
      () => {
        this._dataService
          .delete("/api/comment/delete", "listId", JSON.stringify(list))
          .subscribe(
            (response: any) => {
              this._notificationService.printSuccessMessage(
                MessageContstants.DELETED_OK_MSG
              );
              this.LoadComment();
            },
            (error) => this._dataService.handleError(error)
          );
      }
    );
  }

  suaBinhLuan() {
    this.entity = {};
    this._dataService
      .get("/api/comment/getbyid/" + this.userCommentId)
      .subscribe((response: any) => {
        this.entity = response;
      });
    this.modalAddEdit.show();
  }

  saveChange() {
    if (this.entity.Id) {
      this._dataService
        .put("/api/comment/updatecomment", this.entity)
        .subscribe((response: any) => {
          this._notificationService.printSuccessMessage(
            MessageContstants.UPDATED_OK_MSG
          );
          this.modalAddEdit.hide();
          this.LoadComment();
          this.entity = {};
        });
    }
  }

  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  showModalPdf() {
    this.pageIndex = 1;
    this.busy = this._dataService
      .get(
        "/api/comment/getlistpaging?page=" +
        this.pageIndex +
        "&pageSize=" +
        this.pageSize +
        "&status=" +
        this.status +
        "&filter=" +
        this.filter
      )
      .subscribe(
        (response: any) => {
          this.lstCommentFilter = response.FilterItems;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public baseFolder = SystemConstants.BASE_API;
  exportExcel() {
    this.busy = this._dataService
      .get(
        "/api/comment/getlistpaging?page=" +
        this.pageIndex +
        "&pageSize=" +
        this.pageSize +
        "&status=" +
        this.status +
        "&filter=" +
        this.filter
      )
      .subscribe(
        (response: any) => {
          this.lstCommentFilter = response.FilterItems;
          this._dataService
            .postFile("/api/comment/exportexcelcomment", this.lstCommentFilter)
            .subscribe((response: any) => {
              var a = document.createElement("a");
              a.href = this.baseFolder + response;
              a.click();
              this._notificationService.printSuccessMessage(
                MessageContstants.XUATEXCEL_SUCCESS
              );
            });
        },
        (error) => this._dataService.handleError(error)
      );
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
    pdfMake.createPdf(documentDefinition).download("binhluan.pdf");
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

  public lstCheckedTuNhayCam: any;
  @ViewChild("modalShowViPham") public modalShowViPham: ModalDirective;
  checkTuNhayCam() {
    this.busy = this._dataService
      .get(
        "/api/comment/checktunhaycam" +
        "?status=" +
        this.status +
        "&filter=" +
        this.filter
      )
      .subscribe((response: any) => {
        this.lstCheckedTuNhayCam = response;
        this.modalShowViPham.show();
        this.LoadComment();
      });
  }
}

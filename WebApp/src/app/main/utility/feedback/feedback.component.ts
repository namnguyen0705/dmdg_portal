import {
  Component,
  ElementRef,
  OnInit,
  ViewChild,
  ViewChildren,
} from "@angular/core";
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
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";

import * as htmlToPdfmake from "html-to-pdfmake";
import { ActivatedRoute } from "@angular/router";

@Component({
  selector: "app-feedback",
  templateUrl: "./feedback.component.html",
  styleUrls: ["./feedback.component.css"],
})
export class FeedbackComponent implements OnInit {
  public ckConfig: any = this._utilityService.ckConfig;
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public entityFeedback: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public Feedback: any = {};
  public listFeedbacks: any[];
  public listMucDongGops: any[] = [
    { id: 0, text: "Định mức" },
    { id: 1, text: "Đơn giá" },
    { id: 2, text: "Giá vật liệu" },
    { id: 3, text: "Giá nhân công" },
    { id: 4, text: "Giá ca máy và thiết bị thi công" },
    { id: 5, text: "Chỉ số giá" },
    { id: 6, text: "Suất vốn đầu tư" },
  ];

  public FEEDBACK_ADD: boolean = false;
  public FEEDBACK_EDIT: boolean = false;
  public FEEDBACK_DELETE: boolean = false;
  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService,
    private route: ActivatedRoute
  ) {}

  public idCurrentUser: any = "";
  public isReply: boolean = true;
  public isAdmin: boolean = false;
  ngOnInit() {
    var user = this._authenService.getLoggedInUser();
    this.idCurrentUser = user.id;
    var roles: any[] = JSON.parse(user.roles);
    this.isAdmin = false;
    if (user.username == "Admin" || roles.indexOf("QLCSDL") > -1) {
      this.isAdmin = true;
    }
    this.loadUser();
    this.loadKichHoat();
    this.loadKieuPdf();
    if (localStorage.getItem("isView") != null) {
      let item = localStorage.getItem("isView");
      let arrItem = JSON.parse(item);
      this.listFeedbacks = arrItem;
    } else {
      this.route.queryParams.subscribe((params) => {
        this.filter = params["filter"] || "";
      });
      this.loadFeedback();
    }
    localStorage.removeItem("isView");
    this.FEEDBACK_ADD = this._authenService.hasPermission("FEEDBACK", "create");
    this.FEEDBACK_EDIT = this._authenService.hasPermission(
      "FEEDBACK",
      "update"
    );
    this.FEEDBACK_DELETE = this._authenService.hasPermission(
      "FEEDBACK",
      "delete"
    );
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  lstUser: any[] = [];
  loadUser() {
    this.busy = this._dataService.get("/api/appuser/getalluser").subscribe(
      (response: any) => {
        console.log(response);
        this.lstUser = [];
        this.lstUser.push({ id: "", text: "Chọn người trả lời" }),
          response.forEach((element) => {
            if (
              this.lstUser.filter(
                (x) => x.id == element.UserId && x.text == element.FullName
              ).length == 0
            )
              this.lstUser.push({ id: element.UserId, text: element.FullName });
          });
      },
      (error) => this._dataService.handleError(error)
    );
  }

  loadFeedback(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/feedback/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter +
          "&kichhoat=" +
          this.idTrangThaiKichHoat +
          "&idreply=" +
          this.idreply
      )
      .subscribe(
        (response: any) => {
          this.listFeedbacks = response.Items;
          this.dateSort(this.listFeedbacks);
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listFeedbacks.length > 0) {
            this.listFeedbacks[0].Checked = true;
            this.Feedback = this.listFeedbacks[0];
            this.isReply = true;
            if (this.Feedback.UserId == this.idCurrentUser) {
              this.isReply = false;
            }
          } else {
            this.Feedback = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public allFeedBackFilter: any[] = [];

  ClickRow(event) {
    this.listFeedbacks.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.isReply = true;
    if (event.UserId == this.idCurrentUser) {
      this.isReply = false;
    }
    this.Feedback = event;
  }

  showAddFeedback() {
    this.entityFeedback = {};
    this.entityFeedback.Status = true;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  onShow() {
    this.FocusInput("name");
  }

  SaveCompolete(event: any) {
    this.entityFeedback.ThumbnailImage = event.Path + event.NameThumb;
    this.entityFeedback.Image = event.Path + event.NameFullSize;
  }

  showEditFeedback(flag: boolean) {
    if (this.Feedback.Id) {
      this.busy = this._dataService
        .get("/api/feedback/getbyid/" + this.Feedback.Id)
        .subscribe(
          (response: any) => {
            this.loadUser();
            this.entityFeedback = response;
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }
  onChangeUserReply(event) {
    this.entityFeedback.UserId = event.value;
    this.entityFeedback.UserName = this.lstUser.filter(
      (x) => x.id == event.value
    )[0].text;
    this.busy = this._dataService
      .put("/api/feedback/updatereply", JSON.stringify(this.entityFeedback))
      .subscribe(
        (response: any) => {
          this._notificationService.printSuccessMessage(
            "Chọn người trả lời thành công!"
          );
        },
        (error) => {
          this.flagSave = false;
          this._dataService.handleError(error);
        }
      );
  }
  public idreply: any = "";
  onChangeSearchUserReply(event) {
    this.idreply = event.value;
  }
  closeModal() {
    this.loadFeedback();
    this.modalAddEdit.hide();
  }
  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entityFeedback.Id == undefined) {
        // console.log(this.entityProduct);
        this.busy = this._dataService
          .post("/api/feedback/add", JSON.stringify(this.entityFeedback))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadFeedback();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/feedback/update", JSON.stringify(this.entityFeedback))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadFeedback();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      }
    }
  }

  deleteFeedback() {
    if (this.Feedback.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.Feedback.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/feedback/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadFeedback();
      });
  }

  dateSort(item) {
    return item.sort((a, b) => {
      return <any>new Date(b.CreatedDate) - <any>new Date(a.CreatedDate);
    });
  }

  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  showModalPdf() {
    this.pageIndex = 1;
    this.busy = this._dataService
      .get(
        "/api/feedback/getlistpaging?page=" +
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
          this.allFeedBackFilter = response.FilterItems;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public entity = {};
  exportExcel() {
    this.busy = this._dataService
      .get(
        "/api/feedback/getlistpaging?page=" +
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
          this.allFeedBackFilter = response.FilterItems;
          this._dataService
            .postFile("/api/feedback/exportexcel", this.allFeedBackFilter)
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
    pdfMake.createPdf(documentDefinition).download("ykiendonggop.pdf");
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadFeedback();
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
    this.loadFeedback();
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

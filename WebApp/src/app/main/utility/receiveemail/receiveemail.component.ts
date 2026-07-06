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
import * as XLSX from "xlsx";
import { ModalimageComponent } from "../../../shared/modalimage/modalimage.component";
@Component({
  selector: "app-receiveemail",
  templateUrl: "./receiveemail.component.html",
  styleUrls: ["./receiveemail.component.css"],
})
export class ReceiveEmailComponent implements OnInit {
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("imagePage") imagePage;
  @ViewChild("ckeditor") ckeditor;
  @ViewChild(ModalimageComponent) modalImage: ModalimageComponent;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public entityReceive: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public Receive: any = {};
  public listReceives: any[];
  public ckConfig: any = {};
  public ckConfigFull: any = {};
  public datepickerNgay = this._utilityService.datepickerOpts;
  public sentDate: Date = null;

  public RECEIVENEW_ADD: boolean = false;
  public RECEIVENEW_EDIT: boolean = false;
  public RECEIVENEW_DELETE: boolean = false;
  @ViewChildren(FocusDirective) inputs;

  public ImageSelect: any;
  public Code: number = 0;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}

  ngOnInit() {
    this.configCK();
    if (localStorage.getItem("trangthai") != null) {
      this.idTrangThaiKichHoat = localStorage.getItem("trangthai");
    }
    localStorage.removeItem("trangthai");
    this.RECEIVENEW_ADD = this._authenService.hasPermission(
      "RECEIVEEMAIL",
      "create"
    );
    this.RECEIVENEW_EDIT = this._authenService.hasPermission(
      "RECEIVEEMAIL",
      "update"
    );
    this.RECEIVENEW_DELETE = this._authenService.hasPermission(
      "RECEIVEEMAIL",
      "delete"
    );
    this.loadReceive();
    this.loadKichHoat();
  }
  configCK() {
    this.ckConfig.toolbar_Basic = [
      ["Source", "-"],
      [
        "Bold",
        "Italic",
        "Underline",
        "Strike",
        "-",
        "Subscript",
        "Superscript",
      ],
      ["NumberedList", "BulletedList", "-", "Outdent", "Indent", "Blockquote"],
      ["JustifyLeft", "JustifyCenter", "JustifyRight", "JustifyBlock"],
      ["Link", "Unlink", "Anchor"],
    ];
    this.ckConfig.toolbar = "Basic";
    this.ckConfig.height = "130px";
    this.ckConfig.removePlugins = "elementspath";

    this.ckConfigFull.allowedContent = true;
    this.ckConfigFull.extraPlugins = "divarea,collapsibleItem";
    this.ckConfigFull.extraAllowedContent =
      "p(*)[*]{*};div(*)[*]{*};i(*)[*]{*};li(*)[*]{*};ul(*)[*]{*}";
    this.ckConfigFull.protectedSource = /<i[^>]*><\/i>/g;
  }
  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  loadReceive(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/receiveemail/getlistpaging?page=" +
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
          this.listReceives = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listReceives.length > 0) {
            this.listReceives[0].Checked = true;
            this.Receive = this.listReceives[0];
          } else {
            this.Receive = {};
          }
          this.allReceiveFilter = response.FilterItems;
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public allReceiveFilter: any[] = [];

  ClickRow(event) {
    this.listReceives.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.Receive = event;
  }
  sentReceive(item: any) {
    this.busy = this._dataService
      .get("/api/receiveemail/sentmail?id=" + item.Id)
      .subscribe(
        (response: any) => {
          this._notificationService.printSuccessMessage(
            MessageContstants.CREATED_OK_MSG
          );
          this.loadReceive();
        },
        (error) => {
          this.flagSave = false;
          this._dataService.handleError(error);
        }
      );
  }
  showAddReceive() {
    this.entityReceive = {};
    this.entityReceive.Status = true;
    this.flagSave = false;
    this.sentDate = null;
    this.modalAddEdit.show();
  }

  onShow() {
    this.FocusInput("name");
  }

  SaveCompolete(event: any) {
    this.entityReceive.ThumbnailImage = event.Path + event.NameThumb;
    this.entityReceive.Image = event.Path + event.NameFullSize;
  }

  showEditReceive(flag: boolean) {
    if (this.Receive.Id) {
      this.busy = this._dataService
        .get("/api/receiveemail/getbyid/" + this.Receive.Id)
        .subscribe(
          (response: any) => {
            this.entityReceive = response;
            if (this.entityReceive.SentDate != null) {
              this.sentDate = new Date(this.entityReceive.SentDate);
            }
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.sentDate != null) {
        this.entityReceive.SentDate = moment(this.sentDate).format(
          "DD/MM/YYYY"
        );
      }
      if (this.entityReceive.Id == undefined) {
        // console.log(this.entityProduct);
        this.busy = this._dataService
          .post("/api/receiveemail/add", JSON.stringify(this.entityReceive))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadReceive();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/receiveemail/update", JSON.stringify(this.entityReceive))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadReceive();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      }
    }
  }

  deleteReceive() {
    if (this.Receive.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.Receive.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/receiveemail/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadReceive();
      });
  }

  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  showModalPdf() {
    this.pageIndex = 1;
    this.modalShowPDF.show();
  }

  @ViewChild("content") public content: ElementRef;
  exportPDFLandscape() {
    pdfMake.vfs = pdfFonts.pdfMake.vfs;
    const doc = new jsPDF();
    const pdfTable = this.content.nativeElement;
    var html = htmlToPdfmake(pdfTable.innerHTML);
    const documentDefinition = {
      content: html,
      widths: ["*"],
      pageOrientation: "landscape",
    };
    pdfMake.createPdf(documentDefinition).download("dangkynhantin.pdf");
  }

  exportPDFPortrait() {
    pdfMake.vfs = pdfFonts.pdfMake.vfs;
    const doc = new jsPDF();
    const pdfTable = this.content.nativeElement;
    var html = htmlToPdfmake(pdfTable.innerHTML);
    const documentDefinition = {
      content: html,
      widths: ["*"],
      pageOrientation: "portrait",
    };
    pdfMake.createPdf(documentDefinition).download("dangkynhantin.pdf");
  }

  public baseFolder = SystemConstants.BASE_API;
  public entity = {};
  newExportExcel() {
    this.entity = this.allReceiveFilter;
    this.busy = this._dataService
      .postFile("/api/receiveemail/exportexcel", this.entity)
      .subscribe(
        (response: any) => {
          var a = document.createElement("a");
          a.href = this.baseFolder + response;
          a.click();
          this._notificationService.printSuccessMessage(
            MessageContstants.XUATEXCEL_SUCCESS
          );
        },
        (error) => this._dataService.handleError(error)
      );
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadReceive();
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
    this.loadReceive();
  }
  openImageExplorer(event, code: number) {
    this.ImageSelect = event;
    this.Code = code;
    this.modalImage.showImage();
  }

  openImageExplorerNew(event, code: number, path: any) {
    this.ImageSelect = event;
    this.Code = code;
    this.modalImage.showImage(path);
  }
}

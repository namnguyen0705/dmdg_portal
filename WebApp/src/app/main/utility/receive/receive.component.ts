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
import { LoggedInUser } from "../../../core/domain/loggedin.user";

@Component({
  selector: "app-receive",
  templateUrl: "./receive.component.html",
  styleUrls: ["./receive.component.css"],
})
export class ReceiveComponent implements OnInit {
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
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

  public RECEIVENEW_ADD: boolean = false;
  public RECEIVENEW_EDIT: boolean = false;
  public RECEIVENEW_DELETE: boolean = false;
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
    this.RECEIVENEW_ADD = this._authenService.hasPermission(
      "RECEIVENEW",
      "create"
    );
    this.RECEIVENEW_EDIT = this._authenService.hasPermission(
      "RECEIVENEW",
      "update"
    );
    this.RECEIVENEW_DELETE = this._authenService.hasPermission(
      "RECEIVENEW",
      "delete"
    );
    this.loadKieuPdf();
    this.loadReceive();
    this.loadKichHoat();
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
        "/api/receivenew/getlistpaging?page=" +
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
          debugger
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

  showAddReceive() {
    this.entityReceive = {};
    this.entityReceive.Status = true;
    this.flagSave = false;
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
        .get("/api/receivenew/getbyid/" + this.Receive.Id)
        .subscribe(
          (response: any) => {
            this.entityReceive = response;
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
      if (this.entityReceive.Id == undefined) {
        this.busy = this._dataService
          .post("/api/receivenew/add", JSON.stringify(this.entityReceive))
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
          .put("/api/receivenew/update", JSON.stringify(this.entityReceive))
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
      .delete("/api/receivenew/delete", "id", id)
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
    this.busy = this._dataService
      .get(
        "/api/receivenew/getlistpaging?page=" +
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
          this.allReceiveFilter = response.FilterItems;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  // exportExcel() {
  //   /* table id is passed over here */
  //   let element = document.getElementById("content");
  //   const ws: XLSX.WorkSheet = XLSX.utils.table_to_sheet(element);

  //   /* generate workbook and add the worksheet */
  //   const wb: XLSX.WorkBook = XLSX.utils.book_new();
  //   XLSX.utils.book_append_sheet(wb, ws, "Sheet1");

  //   /* save to file */
  //   XLSX.writeFile(wb, "dangkynhantin.xlsx");
  // }

  @ViewChild("content") public content: ElementRef;
  // exportPDF() {
  //   pdfMake.vfs = pdfFonts.pdfMake.vfs;
  //   const doc = new jsPDF();
  //   const pdfTable = this.content.nativeElement;
  //   var html = htmlToPdfmake(pdfTable.innerHTML);
  //   const documentDefinition = {
  //     content: html,
  //     widths: ["*"],
  //    pageOrientation: this.kieuPdf,
  //   };
  //   pdfMake.createPdf(documentDefinition).download("dangkynhantin.pdf");
  // }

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
    pdfMake.createPdf(documentDefinition).download("dangkynhantin.pdf");
  }

  public baseFolder = SystemConstants.BASE_API;
  public entity = {};
  newExportExcel() {
    this.busy = this._dataService
      .get(
        "/api/receivenew/getlistpaging?page=" +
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
          this.allReceiveFilter = response.FilterItems;
          this._dataService
            .postFile("/api/receivenew/exportexcel", this.allReceiveFilter)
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

  kichHoatKhoa(kichhoat: boolean) {
    let checked = this.listReceives.filter((x) => x.Checked);
    this.entityReceive = checked[0];
    this.entityReceive.Status = kichhoat;

    this.busy = this._dataService
      .put("/api/receivenew/update", JSON.stringify(this.entityReceive))
      .subscribe(
        (response: any) => {
          if (kichhoat == true) {
            this._notificationService.printSuccessMessage(
              "Kích hoạt đăng ký nhận tin thành công"
            );
          } else {
            this._notificationService.printSuccessMessage(
              "Hủy đăng ký nhận tin thành công"
            );
          }

          this.loadReceive();
        },
        (error) => {
          this._dataService.handleError(error);
        }
      );
  }
}

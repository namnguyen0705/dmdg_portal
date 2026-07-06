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
import { UploadService } from "../../../core/services/upload.service";
import { NgForm } from "@angular/forms";
import { FocusDirective } from "../../../core/common/focus";
import { Subscription } from "rxjs";
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";

import * as htmlToPdfmake from "html-to-pdfmake";

@Component({
  selector: "app-activity",
  templateUrl: "./activity.component.html",
  styleUrls: ["./activity.component.css"],
})
export class ActivityComponent implements OnInit {
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public listActivity: any[];
  public flagDelete: boolean = false;
  datepickerTuNgay = this._utilityService.datepickerOptsTuNgay;
  datepickerDenNgay = this._utilityService.datepickerOptsDenNgay;
  public TuNgay: Date;
  public DenNgay: Date;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}
  ngOnInit() {
    this.LoadActivity(0);
    this.loadKieuPdf();
  }

  public listActivityFilter: any[] = [];
  LoadActivity(i: number) {
    if (i == 1) {
      this.pageIndex = 1;
    }
    let tuNgays: Date;
    let denNgays: Date;
    if (this.TuNgay != undefined) {
      tuNgays = moment(this.TuNgay).format("MM/DD/YYYY");
    } else {
      tuNgays = null;
    }
    if (this.DenNgay != undefined) {
      denNgays = moment(this.DenNgay).format("MM/DD/YYYY");
    } else {
      denNgays = null;
    }
    this.busy = this._dataService
      .get(
        "/api/activity/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter +
          "&tungay=" +
          tuNgays +
          "&denngay=" +
          denNgays
      )
      .subscribe(
        (response: any) => {
          this.listActivity = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          // console.log(this.listBills);
        },
        (error) => this._dataService.handleError(error)
      );
  }

  checkAll(ev) {
    this.listActivity.forEach((x) => (x.Checked = ev.target.checked));
    this.Icheck();
  }

  isAllChecked() {
    if (this.listActivity) return this.listActivity.every((_) => _.Checked);
  }
  Icheck() {
    let checks = this.listActivity.filter((x) => x.Checked);
    if (checks.length == 1) {
      if (
        checks[0].IdKhachSan != null ||
        this._authenService.hasPermission("FUNCTION", "create")
      ) {
        this.flagDelete = true;
      }
    } else if (checks.length > 1) {
      if (
        checks[0].IdKhachSan != null ||
        this._authenService.hasPermission("FUNCTION", "create")
      ) {
        this.flagDelete = true;
      }
    } else {
      this.flagDelete = false;
    }
  }
  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.LoadActivity(0);
  }

  deleteActivity() {
    let checks = this.listActivity.filter((x) => x.Checked);
    if (checks.length > 0) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(checks[0].Id)
      );
    } else {
      checks;
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }
  deleteItemConfirm(Id: string) {
    this.busy = this._dataService
      .delete("/api/bill/delete", "Id", Id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.LoadActivity(0);
      });
  }

  public deleteMulti() {
    let checkedItems = this.listActivity.filter((x) => x.Checked);
    let checkedIds = [];
    for (let item of checkedItems) checkedIds.push(item.Id);

    this._notificationService.printConfirmationDialog(
      "Bạn có muốn xóa các bản ghi được chọn đi không?",
      () => {
        this._dataService
          .delete(
            "/api/activity/deletemulti",
            "checkedCustomers",
            JSON.stringify(checkedIds)
          )
          .subscribe(
            (response: any) => {
              this._notificationService.printSuccessMessage(
                MessageContstants.DELETED_OK_MSG
              );
              this.LoadActivity(0);
            },
            (error) => this._dataService.handleError(error)
          );
      }
    );
  }
  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  showModalPdf() {
    this.pageIndex = 1;
    let tuNgays: Date;
    let denNgays: Date;
    if (this.TuNgay != undefined) {
      tuNgays = moment(this.TuNgay).format("DD/MM/YYYY");
    } else {
      tuNgays = null;
    }
    if (this.DenNgay != undefined) {
      denNgays = moment(this.DenNgay).format("DD/MM/YYYY");
    } else {
      denNgays = null;
    }
    this._dataService
      .get(
        "/api/activity/getlistpagingpdf?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter +
          "&tungay=" +
          tuNgays +
          "&denngay=" +
          denNgays
      )
      .subscribe(
        (response: any) => {
          this.listActivityFilter = response.FilterItems;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public baseFolder = SystemConstants.BASE_API;
  exportExcel() {
    let tuNgays: Date;
    let denNgays: Date;
    if (this.TuNgay != undefined) {
      tuNgays = moment(this.TuNgay).format("DD/MM/YYYY");
    } else {
      tuNgays = null;
    }
    if (this.DenNgay != undefined) {
      denNgays = moment(this.DenNgay).format("DD/MM/YYYY");
    } else {
      denNgays = null;
    }
    this.busy = this._dataService
      .get(
        "/api/activity/getlistpagingpdf?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter +
          "&tungay=" +
          tuNgays +
          "&denngay=" +
          denNgays
      )
      .subscribe(
        (response: any) => {
          this.listActivityFilter = response.FilterItems;
          this._dataService
            .postFile(
              "/api/activity/exportexcelactivity",
              this.listActivityFilter
            )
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

  public QR: any;
  @ViewChild("content") public content: ElementRef;
  exportPDF() {
    pdfMake.vfs = pdfFonts.pdfMake.vfs;
    const doc = new jsPDF();
    const pdfTable = this.content.nativeElement;
    var html = htmlToPdfmake(pdfTable.innerHTML);
    const documentDefinition = {
      content: html,
      widths: ["auto", "auto", "star-sized"],
      pageOrientation: this.kieuPdf,
      defaultStyle: {
        fontSize: 10,
      },
    };
    pdfMake.createPdf(documentDefinition).download("nhatkytruycap.pdf");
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

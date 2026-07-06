import {
  Component,
  ElementRef,
  EventEmitter,
  Input,
  OnInit,
  Output,
  ViewChild,
  ViewChildren,
} from "@angular/core";
import { DataService } from "../../../../core/services/data.service";
import { ModalDirective } from "ngx-bootstrap/modal";
import { NotificationService } from "../../../../core/services/notification.service";
import { MessageContstants } from "../../../../core/common/message.constants";
import { SystemConstants } from "../../../../core/common/system.constants";
import { AuthenService } from "../../../../core/services/authen.service";
import { UtilityService } from "../../../../core/services/utility.service";
import { NgForm } from "@angular/forms";
import { FocusDirective } from "../../../../core/common/focus";
import { Subscription } from "rxjs";
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";

import * as htmlToPdfmake from "html-to-pdfmake";
import * as XLSX from "xlsx";
import { ModalimageComponent } from "../../../../shared/modalimage/modalimage.component";

@Component({
  selector: "app-sendmailuser",
  templateUrl: "./sendmailuser.component.html",
  styleUrls: ["./sendmailuser.component.css"],
})
export class SendmailuserComponent implements OnInit {
  @Output() idMail: EventEmitter<any> = new EventEmitter();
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
  public entitySend: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public Send: any = {};
  public listSend: any[];
  public ckConfig: any = {};
  public ckConfigFull: any = {};
  public datepickerNgay = this._utilityService.datepickerOpts;
  public sentDate: Date = null;

  public RECEIVENEW_ADD: boolean = false;
  public RECEIVENEW_EDIT: boolean = false;
  public RECEIVENEW_DELETE: boolean = false;

  public isMailCount: boolean;
  @ViewChildren(FocusDirective) inputs;

  public ImageSelect: any;
  public Code: number = 0;

  public lstUser: any;
  public countMail: number = 0;

  public lstDonVi: any[] = [];
  public lstTinh: any[] = [];
  public filterUser: string = "";
  public idTinh: string = "";
  public idDonVi: string = "";
  public listUser: any[] = [];
  public userSelectCount: number = 0;
  public totalRowUser: number = 0;
  public lstHistoryUser: string = "";

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}

  ngOnInit() {
    this.configCK();
    this.loadSend();
    this.loadDonViBanHanhAndTinh();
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

  loadSend(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/portalsendemailuser/getlistpaging?page=" +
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
          this.listSend = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listSend.length > 0) {
            this.listSend[0].Checked = true;
            this.Send = this.listSend[0];
            this.idMail.emit(this.Send.Id);
          } else {
            this.Send = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  loadData(num?: number) {
    if (num) {
      this.pageIndex = num;
      this.userSelectCount = 0;
    }
    this.busy = this._dataService
      .get(
        "/api/portalsendemailuser/getlistpaginguser?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&iddonvi=" +
          this.idDonVi +
          "&filter=" +
          this.filterUser +
          "&idtinh=" +
          this.idTinh
      )
      .subscribe((response: any) => {
        this.listUser = response.Items;
        this.pageIndex = response.PageIndex;
        this.pageSize = response.PageSize;
        this.totalRowUser = response.TotalRows;
        if (this.lstHistoryUser != "") {
          this.userSelectCount = 0;
          this.listUser.forEach((x) => {
            if (this.lstHistoryUser.includes(x.UserName) == true) {
              x.Checked = true;
              this.userSelectCount++;
            }
          });
        }
      });
  }

  loadDonViBanHanhAndTinh() {
    this.busy = this._dataService
      .get("/api/portalsendemailuser/getdonvibanhanh")
      .subscribe(
        (response: any) => {
          this.lstDonVi = [];
          this.lstDonVi.push({ id: "", text: "Chọn đơn vị" });
          for (let item of response.resultDonVi) {
            this.lstDonVi.push({ id: item.Id, text: item.Ten });
          }

          this.lstTinh = [];
          this.lstTinh.push({ id: "", text: "Chọn Tỉnh" });
          for (let item of response.resultTinh) {
            this.lstTinh.push({ id: item.Id, text: item.Ten });
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  changeTinh(event: any) {
    this.idTinh = event.value;
    // this.userSelectCount = 0;
    this.loadData();
  }

  changeDonVi(event: any) {
    this.idDonVi = event.value;
    // this.userSelectCount = 0;
    this.loadData();
  }

  checkAll(ev) {
    this.listUser.forEach((x) => (x.Checked = ev.target.checked));
    this.userSelectCount = this.listUser.filter((x) => x.Checked).length;
  }

  isAllChecked() {
    if (this.listUser) return this.listUser.every((_) => _.Checked);
  }

  ClickRowUser(item) {
    item.Checked = !item.Checked;
    this.userSelectCount = this.listUser.filter((x) => x.Checked).length;
  }

  ClickRow(event) {
    this.listSend.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.Send = event;
    this.idMail.emit(this.Send.Id);
  }

  showAddSend() {
    this.entitySend = {};
    this.entitySend.Status = true;
    this.entitySend.Subject = "";
    this.entitySend.Body = "";
    this.flagSave = false;
    this.sentDate = null;
    this.listUser.forEach((x) => (x.Checked = false));
    this.userSelectCount = 0;
    this.modalAddEdit.show();
  }

  onShow() {
    this.FocusInput("name");
  }

  SaveCompolete(event: any) {
    this.entitySend.ThumbnailImage = event.Path + event.NameThumb;
    this.entitySend.Image = event.Path + event.NameFullSize;
  }

  showEditSend(flag: boolean) {
    if (this.Send.Id) {
      this.busy = this._dataService
        .get("/api/portalsendemailuser/getbyid/" + this.Send.Id)
        .subscribe(
          (response: any) => {
            this.entitySend = response.modelVm;
            this.lstHistoryUser = response.history;
            // this.userSelectCount = 0;
            // this.listUser.forEach((x) => {
            //   if (this.lstHistoryUser.includes(x.UserName) == true) {
            //     x.Checked = true;
            //     this.userSelectCount++;
            //   }
            // });
            if (this.entitySend.SentDate != null) {
              this.sentDate = new Date(this.entitySend.SentDate);
            }
            this.loadData();
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  saveChange(form: NgForm) {
    var checks = this.listUser.filter((x) => x.Checked);
    if (checks.length > 0) {
      if (form.valid) {
        if (this.sentDate != null) {
          this.entitySend.SentDate = moment(this.sentDate).format("DD/MM/YYYY");
        }
        if (this.entitySend.Id == undefined) {
          this.busy = this._dataService
            .post(
              "/api/portalsendemailuser/add",
              JSON.stringify(this.entitySend)
            )
            .subscribe(
              (response: any) => {
                if (response) {
                  this.busy = this._dataService
                    .get(
                      "/api/portalsendemailuser/sentmail?id=" +
                        response +
                        "&lstEmail=" +
                        JSON.stringify(checks.map((x) => x.Email)) +
                        "&lstUserName=" +
                        JSON.stringify(checks.map((x) => x.UserName))
                    )
                    .subscribe(
                      (response: any) => {
                        this.modalAddEdit.hide();
                        this._notificationService.printSuccessMessage(
                          "Gửi thư thành công"
                        );
                        this.loadSend();
                      },
                      (error) => {
                        this.flagSave = false;
                        this._dataService.handleError(error);
                      }
                    );
                }
              },
              (error) => {
                this.flagSave = false;
                this._dataService.handleError(error);
              }
            );
        } else {
          this.busy = this._dataService
            .put(
              "/api/portalsendemailuser/update",
              JSON.stringify(this.entitySend)
            )
            .subscribe(
              (response: any) => {
                this.busy = this._dataService
                  .get(
                    "/api/portalsendemailuser/sentmail?id=" +
                      this.entitySend.Id +
                      "&lstEmail=" +
                      JSON.stringify(checks.map((x) => x.Email)) +
                      "&lstUserName=" +
                      JSON.stringify(checks.map((x) => x.UserName))
                  )
                  .subscribe(
                    (response: any) => {
                      this.modalAddEdit.hide();
                      this._notificationService.printSuccessMessage(
                        "Gửi thư thành công"
                      );
                      this.loadSend();
                    },
                    (error) => {
                      this.flagSave = false;
                      this._dataService.handleError(error);
                    }
                  );
              },
              (error) => {
                this.flagSave = false;
                this._dataService.handleError(error);
              }
            );
        }
      }
    } else {
      this._notificationService.printErrorMessage("Không có thư để gửi");
    }
  }

  deleteSend() {
    if (this.Send.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.Send.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/portalsendemailuser/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadSend();
      });
  }

  public baseFolder = SystemConstants.BASE_API;
  public entity = {};

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadSend();
  }

  public idTrangThaiKichHoat = "";
  public lstTrangThaiKichHoat: any[] = [];
  onChangeTrangThaiKichHoat(event) {
    this.idTrangThaiKichHoat = event.value;
    this.loadSend();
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

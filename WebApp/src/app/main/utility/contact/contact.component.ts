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
  selector: "app-contact",
  templateUrl: "./contact.component.html",
  styleUrls: ["./contact.component.css"],
})
export class ContactComponent implements OnInit {
  public ckConfig: any = this._utilityService.ckConfig;
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public entityContact: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public Contact: any = {};
  public listContacts: any[];

  public CONTACT_ADD: boolean = false;
  public CONTACT_EDIT: boolean = false;
  public CONTACT_DELETE: boolean = false;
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
      this.listContacts = arrItem;
    } else {
      this.route.queryParams.subscribe((params) => {
        this.filter = params["filter"] || "";
      });
      this.loadContact();
    }
    localStorage.removeItem("isView");
    this.CONTACT_ADD = this._authenService.hasPermission("CONTACT", "create");
    this.CONTACT_EDIT = this._authenService.hasPermission("CONTACT", "update");
    this.CONTACT_DELETE = this._authenService.hasPermission(
      "CONTACT",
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
        this.lstUser = [];
        this.lstUser.push({ id: "", text: "Chọn người trả lời" }),
          response.forEach((element) => {
            if (
              this.lstUser.filter(
                (x) => x.id == element.UserId && x.text == element.FullName
              ).length == 0
            ) {
              this.lstUser.push({ id: element.UserId, text: element.FullName });
            }
          });
      },
      (error) => this._dataService.handleError(error)
    );
  }

  loadContact(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/contact/getlistpaging?page=" +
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
          this.listContacts = response.Items;
          this.dateSort(this.listContacts);
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listContacts.length > 0) {
            this.listContacts[0].Checked = true;
            this.Contact = this.listContacts[0];
            this.isReply = true;
            if (this.Contact.UserId == this.idCurrentUser) {
              this.isReply = false;
            }
          } else {
            this.Contact = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public allContactFilter: any[] = [];

  ClickRow(event) {
    this.listContacts.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.isReply = true;
    if (event.UserId == this.idCurrentUser) {
      this.isReply = false;
    }
    this.Contact = event;
  }

  showAddContact() {
    this.entityContact = {};
    this.entityContact.Status = true;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  onShow() {
    this.FocusInput("name");
  }

  SaveCompolete(event: any) {
    this.entityContact.ThumbnailImage = event.Path + event.NameThumb;
    this.entityContact.Image = event.Path + event.NameFullSize;
  }

  showEditContact(flag: boolean) {
    if (this.Contact.Id) {
      this.busy = this._dataService
        .get("/api/contact/getbyid/" + this.Contact.Id)
        .subscribe(
          (response: any) => {
            this.loadUser();
            this.entityContact = response;
            if (
              this.entityContact.UserName == "" ||
              this.entityContact.UserName == null
            ) {
              this.entityContact.UserName =
                this._authenService.getLoggedInUser().username;
            }
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
            this.loadContact();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }
  closeModal() {
    this.loadContact();
    this.modalAddEdit.hide();
  }
  onChangeUserReply(event) {
    this.entityContact.UserId = event.value;
    this.entityContact.UserName = this.lstUser.filter(
      (x) => x.id == event.value
    )[0].text;
    this.busy = this._dataService
      .put("/api/contact/updatereply", JSON.stringify(this.entityContact))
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
  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entityContact.Id == undefined) {
        // console.log(this.entityProduct);
        this.busy = this._dataService
          .post("/api/contact/add", JSON.stringify(this.entityContact))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadContact();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/contact/update", JSON.stringify(this.entityContact))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadContact();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      }
    }
  }

  deleteContact() {
    if (this.Contact.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.Contact.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/contact/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadContact();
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
        "/api/contact/getlistpaging?page=" +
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
          this.allContactFilter = response.FilterItems;
          this.dateSort(this.allContactFilter);
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public entity = {};
  exportExcel() {
    this.busy = this._dataService
      .get(
        "/api/contact/getlistpaging?page=" +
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
          this.allContactFilter = response.FilterItems;
          this.dateSort(this.allContactFilter);
          this._dataService
            .postFile("/api/contact/exportexcel", this.allContactFilter)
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
    pdfMake.createPdf(documentDefinition).download("lienhe.pdf");
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadContact();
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
    this.loadContact();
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

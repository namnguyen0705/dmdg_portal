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
import { UploadService } from "../../../core/services/upload.service";
import { ModalimageComponent } from "../../../shared/modalimage/modalimage.component";
import { LoggedInUser } from "../../../core/domain/loggedin.user";

@Component({
  selector: "app-huongdan",
  templateUrl: "./huongdan.component.html",
  styleUrls: ["./huongdan.component.css"],
})
export class HuongdanComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("imageHuongDan") imageHuongDan;
  @ViewChild("ckeditor") ckeditor;
  @ViewChild("addEditForm") form: NgForm;
  @ViewChild(ModalimageComponent) modalImage: ModalimageComponent;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  // public datepickerNgay = this._utilityService.datepickerOpts;
  public entityHuongDan: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public HuongDan: any = {};
  public listHuongDan: any[];
  public ckConfig: any = {};
  public ckConfigFull: any = {};
  public Code: number = 0;
  public ImageSelect: any;
  public idCategory: string = "";
  public listCategories: any[] = [];
  public datepickerNgay = this._utilityService.datepickerOpts;

  public tenVanBan: string = "";
  public listVanBanThayThes: any[] = [];
  public HUONGDAN_ADD: boolean = false;
  public HUONGDAN_EDIT: boolean = false;
  public HUONGDAN_DELETE: boolean = false;

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService,
    private _uploadService: UploadService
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
    this.configCK();
    this.loadHuongDan();
    this.loadCategory();
    this.loadKichHoat();
    this.HUONGDAN_ADD = this._authenService.hasPermission("HUONGDAN", "create");
    this.HUONGDAN_EDIT = this._authenService.hasPermission(
      "HUONGDAN",
      "update"
    );
    this.HUONGDAN_DELETE = this._authenService.hasPermission(
      "HUONGDAN",
      "delete"
    );
  }

  configCK() {
    // this.ckConfig.toolbar_Basic = [['Source', '-', 'Save', 'NewPage', 'Preview', '-', 'Templates'], ['Cut', 'Copy', 'Paste', 'PasteText', 'PasteFromWord', '-', 'Print', 'SpellChecker', 'Scayt'], ['Undo', 'Redo', '-', 'Find', 'Replace', '-', 'SelectAll', 'RemoveFormat'], ['Form', 'Checkbox', 'Radio', 'TextField', 'Textarea', 'Select', 'Button', 'ImageButton', 'HiddenField'], '/', ['Bold', 'Italic', 'Underline', 'Strike', '-', 'Subscript', 'Superscript'], ['NumberedList', 'BulletedList', '-', 'Outdent', 'Indent', 'Blockquote'], ['JustifyLeft', 'JustifyCenter', 'JustifyRight', 'JustifyBlock'], ['Link', 'Unlink', 'Anchor'], ['Image', 'Flash', 'Table', 'HorizontalRule', 'Smiley', 'SpecialChar', 'PageBreak'], '/', ['Styles', 'Format', 'Font', 'FontSize'], ['TextColor', 'BGColor'], ['Maximize', 'ShowBlocks', '-', 'About'], ['abbr', 'inserthtml']];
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

    this.ckConfigFull.toolbar = [
      ["Source", "-", "Templates", "-", "saveButton"],
      [
        "Cut",
        "Copy",
        "Paste",
        "PasteText",
        "PasteFromWord",
        "-",
        "Print",
        "SpellChecker",
        "Scayt",
      ],
      [
        "Undo",
        "Redo",
        "-",
        "Find",
        "Replace",
        "-",
        "SelectAll",
        "RemoveFormat",
      ],
      // ['Form', 'Checkbox', 'Radio', 'TextField', 'Textarea', 'Select', 'Button', 'ImageButton', 'HiddenField'],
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
      // ['Image', 'Flash', 'Table', 'HorizontalRule', 'Smiley', 'SpecialChar', 'PageBreak'],
      [
        "imageExplorer",
        "Table",
        "HorizontalRule",
        "Smiley",
        "SpecialChar",
        "PageBreak",
      ],
      ["Styles", "Format", "Font", "FontSize"],
      ["TextColor", "BGColor"],
      ["Maximize", "ShowBlocks", "-", "About"],
      ["abbr", "inserthtml"],
    ];
    this.ckConfigFull.allowedContent = true;
    this.ckConfigFull.extraPlugins = "divarea";
    this.ckConfigFull.extraAllowedContent =
      "p(*)[*]{*};div(*)[*]{*};i(*)[*]{*};li(*)[*]{*};ul(*)[*]{*}";
    this.ckConfigFull.protectedSource = /<i[^>]*><\/i>/g;
    this.ckConfigFull.embed_provider =
      "//ckeditor.iframe.ly/api/oembed?url={url}&callback={callback}";
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  changedCategory(event: any) {
    this.idCategory = event.value;
    this.pageIndex = 1;
    this.loadHuongDan();
  }

  openImageExplorer(event, code: number) {
    this.ImageSelect = event;
    this.Code = code;
    this.modalImage.showImage();
  }

  loadCategory() {
    this.busy = this._dataService.get("/api/danhmuchuongdan/getall").subscribe(
      (response: any[]) => {
        this.listCategories = [];
        this.listCategories.push({ id: "", text: "Chọn danh mục..." });
        response.forEach((item) => {
          this.listCategories.push({ id: item.Id, text: item.Ten });
        });
      },
      (error) => this._dataService.handleError(error)
    );
  }

  loadHuongDan(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/huongdan/getlistpaging?page=" +
        this.pageIndex +
        "&pageSize=" +
        this.pageSize +
        "&idDanhMuc=" +
        this.idCategory +
        "&filter=" +
        this.filter +
        "&kichhoat=" +
        this.idTrangThaiKichHoat
      )
      .subscribe(
        (response: any) => {
          this.listHuongDan = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listHuongDan.length > 0) {
            this.listHuongDan[0].Checked = true;
            this.HuongDan = this.listHuongDan[0];
          } else {
            this.HuongDan = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  handler() {
    this.form.resetForm();
    this.ckeditor.instance.setData("");
  }

  showAddHuongDan() {
    this.entityHuongDan = {};
    this.entityHuongDan.NoiDung = "";
    this.entityHuongDan.IdDanhMuc = this.idCategory;
    this.entityHuongDan.Status = true;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditHuongDan(flag: boolean) {
    if (this.HuongDan.Id) {
      this.busy = this._dataService
        .get("/api/huongdan/getbyid/" + this.HuongDan.Id)
        .subscribe(
          (response: any) => {
            this.entityHuongDan = response;
            this.entityHuongDan.IdDanhMuc =
              this.entityHuongDan.IdDanhMuc == null
                ? ""
                : this.entityHuongDan.IdDanhMuc;
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  changeSelectValue(event) {
    this.entityHuongDan.CategoryId = event.value;
  }

  onShow() {
    this.FocusInput("name");
  }

  SaveCompolete(event: any[]) {
    try {
      if (this.Code == 2) {
        let link = this.ckeditor.instance.document.createElement("img");
        link.setAttribute("alt", "Image");
        link.setAttribute(
          "src",
          this.baseFolder + event[0].Path + event[0].NameFullSize
        );
        this.ckeditor.instance.insertElement(link);
      } else if (this.Code == 1) {
        this.entityHuongDan.FilePath = event[0].Path + event[0].NameFullSize;
        // this.entityHuongDan.Image = event.Path + event.NameFullSize;
      }
    } catch (error) {
      // console.log((<Error>error).message);
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entityHuongDan.Id == undefined) {
        this.busy = this._dataService
          .post("/api/huongdan/add", JSON.stringify(this.entityHuongDan))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadHuongDan();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/huongdan/update", JSON.stringify(this.entityHuongDan))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadHuongDan();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      }
    }
  }

  ClickRow(event) {
    this.listHuongDan.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.HuongDan = event;
  }

  deleteHuongDan() {
    if (this.HuongDan.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.HuongDan.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/huongdan/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadHuongDan();
      });
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadHuongDan();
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
    this.loadHuongDan();
  }
}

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
  selector: "app-page",
  templateUrl: "./page.component.html",
  styleUrls: ["./page.component.css"],
})
export class PageComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("imagePage") imagePage;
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
  public entityPage: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public Page: any = {};
  public listPage: any[];
  public ckConfig: any = {};
  public ckConfigFull: any = {};
  public ImageSelect: any;
  public Code: number = 0;

  public PAGE_ADD: boolean = false;
  public PAGE_EDIT: boolean = false;
  public PAGE_DELETE: boolean = false;

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}

  ngOnInit() {
    this.configCK();
    this.loadPage();
    this.PAGE_ADD = this._authenService.hasPermission("PAGE", "create");
    this.PAGE_EDIT = this._authenService.hasPermission("PAGE", "update");
    this.PAGE_DELETE = this._authenService.hasPermission("PAGE", "delete");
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

    this.ckConfigFull.allowedContent = true;
    this.ckConfigFull.extraPlugins = "divarea,collapsibleItem";
    this.ckConfigFull.extraAllowedContent =
      "p(*)[*]{*};div(*)[*]{*};i(*)[*]{*};li(*)[*]{*};ul(*)[*]{*}";
    this.ckConfigFull.protectedSource = /<i[^>]*><\/i>/g;
    // this.ckConfigFull.autoEmbed_widget = 'embedSemantic';

    // this.ckConfigFull.extraPlugins = 'widget,lineutils,bootstrapCollapse';
    // this.ckConfigFull.contentsCss = 'https://maxcdn.bootstrapcdn.com/bootstrap/3.3.6/css/bootstrap.min.css';
    // this.ckConfigFull.allowedContent = true;
    // this.ckConfigFull.bootstrap_version = 4;
    // this.ckConfigFull.bootstrapCollapse_managePopupContent = true;
    // this.ckConfigFull.mj_variables_allow_html = false;

    // this.ckConfigFull.embed_provider = '//ckeditor.iframe.ly/api/oembed?url={url}&callback={callback}';
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  openImageExplorer(event, code: number) {
    this.ImageSelect = event;
    this.Code = code;
    this.modalImage.showImage();
  }

  loadPage(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/page/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.listPage = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listPage.length > 0) {
            this.listPage[0].Checked = true;
            this.Page = this.listPage[0];
          } else {
            this.Page = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  ChangeAlias() {
    this.entityPage.Alias = this._utilityService.MakeSeoTitle(
      this.entityPage.Name
    );
  }

  handler() {
    this.form.resetForm();
    this.ckeditor.instance.setData("");
  }

  showAddPage() {
    this.entityPage = {};
    this.entityPage.Content = "";
    this.entityPage.Image = "/assets/img/no_image-100x100.jpg";
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditPage(flag: boolean) {
    if (this.Page.Id) {
      this.busy = this._dataService
        .get("/api/page/getbyid/" + this.Page.Id)
        .subscribe(
          (response: any) => {
            this.entityPage = response;
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  onShow() {
    this.FocusInput("name");
  }

  SaveCompolete(event) {
    // console.log(event);
    try {
      if (this.Code == 1) {
        this.entityPage.Image = event[0].Path + event[0].NameFullSize;
      } else {
        let link = this.ckeditor.instance.document.createElement("img");
        link.setAttribute("alt", "Image");
        link.setAttribute("src", event[0].Path + event[0].NameFullSize);
        this.ckeditor.instance.insertElement(link);
      }
    } catch (error) {
      console.log((<Error>error).message);
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entityPage.Id == undefined) {
        // console.log(this.entityPage);
        this.busy = this._dataService
          .post("/api/page/add", JSON.stringify(this.entityPage))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadPage();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/page/update", JSON.stringify(this.entityPage))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadPage();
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
    this.listPage.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.Page = event;
  }

  deletePage() {
    if (this.Page.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.Page.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/page/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadPage();
      });
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadPage();
  }
}

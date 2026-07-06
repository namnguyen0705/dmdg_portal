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

@Component({
  selector: "app-footer",
  templateUrl: "./footer.component.html",
  styleUrls: ["./footer.component.css"],
})
export class FooterComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("imageFooter") imageFooter;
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
  public entityFooter: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public Footer: any = {};
  public listFooter: any[];
  public ckConfig: any = {};
  public ckConfigFull: any = {};
  public ImageSelect: any;

  public FOOTER_EDIT: boolean = false;

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService,
    private _uploadService: UploadService
  ) {}

  ngOnInit() {
    this.configCK();
    this.loadFooter();
    this.FOOTER_EDIT = this._authenService.hasPermission("FOOTER", "update");
  }

  configCK() {
    // this.ckConfig.toolbar_Basic = [['Source', '-', 'Save', 'NewFooter', 'Preview', '-', 'Templates'], ['Cut', 'Copy', 'Paste', 'PasteText', 'PasteFromWord', '-', 'Print', 'SpellChecker', 'Scayt'], ['Undo', 'Redo', '-', 'Find', 'Replace', '-', 'SelectAll', 'RemoveFormat'], ['Form', 'Checkbox', 'Radio', 'TextField', 'Textarea', 'Select', 'Button', 'ImageButton', 'HiddenField'], '/', ['Bold', 'Italic', 'Underline', 'Strike', '-', 'Subscript', 'Superscript'], ['NumberedList', 'BulletedList', '-', 'Outdent', 'Indent', 'Blockquote'], ['JustifyLeft', 'JustifyCenter', 'JustifyRight', 'JustifyBlock'], ['Link', 'Unlink', 'Anchor'], ['Image', 'Flash', 'Table', 'HorizontalRule', 'Smiley', 'SpecialChar', 'FooterBreak'], '/', ['Styles', 'Format', 'Font', 'FontSize'], ['TextColor', 'BGColor'], ['Maximize', 'ShowBlocks', '-', 'About'], ['abbr', 'inserthtml']];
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
    this.ckConfigFull.extraPlugins = "divarea,embed,autoembed";
    this.ckConfigFull.extraAllowedContent =
      "p(*)[*]{*};div(*)[*]{*};i(*)[*]{*};li(*)[*]{*};ul(*)[*]{*}";
    this.ckConfigFull.protectedSource = /<i[^>]*><\/i>/g;
    this.ckConfigFull.autoEmbed_widget = "embedSemantic";
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  openImageExplorer(event) {
    this.ImageSelect = event;
    this.modalImage.showImage();
  }

  loadFooter(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService.get("/api/footer/getall").subscribe(
      (response: any[]) => {
        this.listFooter = response;
        if (this.listFooter.length > 0) {
          this.listFooter[0].Checked = true;
          this.Footer = this.listFooter[0];
        } else {
          this.Footer = {};
        }
      },
      (error) => this._dataService.handleError(error)
    );
  }

  ChangeAlias() {
    this.entityFooter.Alias = this._utilityService.MakeSeoTitle(
      this.entityFooter.Name
    );
  }

  handler() {
    this.form.resetForm();
    this.ckeditor.instance.setData("");
  }

  showEditFooter(flag: boolean) {
    if (this.Footer.Id) {
      this.busy = this._dataService
        .get("/api/footer/getbyid/" + this.Footer.Id)
        .subscribe(
          (response: any) => {
            this.entityFooter = response;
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
      let link = this.ckeditor.instance.document.createElement("img");
      link.setAttribute("alt", "Image");
      link.setAttribute("src", event.Path + event.NameFullSize);
      console.log(link);
      this.ckeditor.instance.insertElement(link);
    } catch (error) {
      console.log((<Error>error).message);
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entityFooter.Id != undefined) {
        this.busy = this._dataService
          .put("/api/footer/update", JSON.stringify(this.entityFooter))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadFooter();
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
    this.listFooter.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.Footer = event;
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadFooter();
  }
}

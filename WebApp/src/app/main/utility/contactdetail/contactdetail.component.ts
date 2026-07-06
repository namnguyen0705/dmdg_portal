import { Component, OnInit, ViewChild, ViewChildren } from "@angular/core";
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
import { ModalimageComponent } from "../../../shared/modalimage/modalimage.component";
import { TabsetComponent } from "ngx-bootstrap";
import { LoggedInUser } from "../../../core/domain/loggedin.user";

@Component({
  selector: "app-contactdetail",
  templateUrl: "./contactdetail.component.html",
  styleUrls: ["./contactdetail.component.css"],
})
export class ContactDetailComponent implements OnInit {
  public showicon: boolean = false;
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild(ModalimageComponent) modalImage: ModalimageComponent;
  @ViewChild("staticTabs") staticTabs: TabsetComponent;
  @ViewChild("ckeditor") ckeditor;
  public flagEdit: boolean = false;
  public flagDelete: boolean = false;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public entityLienHe: any;
  public flagXem: boolean = false;
  public listLienHes: any[];
  public ImageSelect: any;
  public ckConfigFull: any = {};
  public Code: number = 0;

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {
    if (_authenService.checkAccess("CONTACTDETAIL") == false) {
      _utilityService.navigateToError();
    }
  }

  public user: LoggedInUser;
  public isQuanTri: boolean = false;
  ngOnInit() {
    this.user = this._authenService.getLoggedInUser();
    var roles: any[] = JSON.parse(this.user.roles);
    if (roles.findIndex((x) => x == "Admin" || x == "BIENTAP") != -1) {
      this.isQuanTri = true;
    }
    this.loadLienHe();
    this.configCK();
  }

  configCK() {
    this.ckConfigFull.toolbar_Basic = [
      ["Source", "-", "Templates"],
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
    // this.ckConfigFull.filebrowserBrowseUrl = '/browser/browse.php';
    // this.ckConfigFull.filebrowserUploadUrl = this.baseFolder + '/api/upload/saveImage?type=product';
    this.ckConfigFull.toolbar = "Basic";
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }
  onShow(event) {
    this.staticTabs.tabs.forEach((x) => (x.active = false));
    this.staticTabs.tabs[0].active = true;
    this.FocusInput("manhom");
  }

  showAddLienHe() {
    this.entityLienHe = {};
    this.entityLienHe.Status = true;
    this.entityLienHe.Logo = "/assets/images/no_image-100x100.jpg";
    this.modalAddEdit.show();
  }

  showEditLienHe() {
    let listcheck = this.listLienHes.filter((x) => x.Checked);
    if (listcheck.length > 0) {
      this.busy = this._dataService
        .get("/api/contactdetail/getbyid/" + listcheck[0].Id)
        .subscribe(
          (response: any) => {
            console.log(response);
            this.entityLienHe = response;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  openImageExplorer(event, code: number) {
    this.Code = code;
    this.ImageSelect = event;
    this.modalImage.showImage();
  }

  openImageExplorerNew(event, code: number, path: any) {
    this.Code = code;
    this.ImageSelect = event;
    this.modalImage.showImage(path);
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
      } else {
        if (this.Code == 1) {
          this.entityLienHe.Logo = event[0].Path + event[0].NameFullSize;
        }
        if (this.Code == 3) {
          this.entityLienHe.facebookImg = event[0].Path + event[0].NameFullSize;
        }
        if (this.Code == 4) {
          this.entityLienHe.youtubeImg = event[0].Path + event[0].NameFullSize;
        }
        if (this.Code == 5) {
          this.entityLienHe.googleImg = event[0].Path + event[0].NameFullSize;
        }
        if (this.Code == 6) {
          this.entityLienHe.twitterImg = event[0].Path + event[0].NameFullSize;
        }
        if (this.Code == 7) {
          this.entityLienHe.instagramImg =
            event[0].Path + event[0].NameFullSize;
        }
        if (this.Code == 8) {
          this.entityLienHe.Favicon = event[0].Path + event[0].NameFullSize;
        }
      }
    } catch (error) {
      // console.log((<Error>error).message);
    }
  }

  loadLienHe(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/contactdetail/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.listLienHes = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          this.listLienHes.forEach((item) => {
            if (item.IdKhachSan != null) {
              item.MaNhom = item.Name.substring(36, item.Name.length);
            } else {
              item.MaNhom = item.Name;
            }
          });
        },
        (error) => this._dataService.handleError(error)
      );
  }
  clearLogo() {
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_TEPTIN,
      () => {
        this.entityLienHe.Logo = "";
      }
    );
  }
  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entityLienHe.Id == undefined) {
        this.busy = this._dataService
          .post("/api/contactdetail/add", JSON.stringify(this.entityLienHe))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              form.resetForm();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadLienHe();
            },
            (error) => this._dataService.handleError(error)
          );
      } else {
        let formData: FormData = new FormData();
        if (this.fileSelect != undefined)
          formData.append("filetochuc", this.fileSelect, this.fileSelect.name);
        if (this.fileCaNhanSelect != undefined)
          formData.append(
            "filecanhan",
            this.fileCaNhanSelect,
            this.fileCaNhanSelect.name
          );

        if (this.fileThayDoiSelect != undefined)
          formData.append(
            "filethaydoi",
            this.fileThayDoiSelect,
            this.fileThayDoiSelect.name
          );
        formData.append("model", JSON.stringify(this.entityLienHe));
        this.busy = this._dataService
          .postFile("/api/contactdetail/update", formData)
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              form.resetForm();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadLienHe();
            },
            (error) => this._dataService.handleError(error)
          );
      }
    }
  }

  checkAll(ev) {
    this.listLienHes.forEach((x) => (x.Checked = ev.target.checked));
    this.Icheck();
  }

  isAllChecked() {
    if (this.listLienHes) return this.listLienHes.every((_) => _.Checked);
  }
  Icheck() {
    let checks = this.listLienHes.filter((x) => x.Checked);
    if (checks.length == 1) {
      this.flagDelete = true;
      this.flagEdit = true;
    } else if (checks.length > 1) {
      this.flagDelete = true;
      this.flagEdit = false;
    } else {
      this.flagDelete = false;
      this.flagEdit = false;
    }
  }
  // Phân trang
  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadLienHe();
  }

  deleteLienHe() {
    let checks = this.listLienHes.filter((x) => x.Checked);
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
      .delete("/api/contactdetail/delete", "Id", Id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadLienHe();
      });
  }

  handler() {
    this.ckeditor.instance.setData("");
  }

  clearImage(code: number) {
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_TEPTIN,
      () => {
        if (code == 3) {
          this.entityLienHe.facebookImg = "";
        }
        if (code == 4) {
          this.entityLienHe.youtubeImg = "";
        }
        if (code == 5) {
          this.entityLienHe.googleImg = "";
        }
        if (code == 6) {
          this.entityLienHe.twitterImg = "";
        }
        if (code == 7) {
          this.entityLienHe.instagramImg = "";
        }
      }
    );
  }

  public fileSelect: any;
  fileSelected(file) {
    this.fileSelect = file;
    this.entityLienHe.TenFileMau = file.name;
  }

  public fileCaNhanSelect: any;
  fileCaNhanSelected(fileCaNhan) {
    this.fileCaNhanSelect = fileCaNhan;
    this.entityLienHe.TenFileMauCaNhan = fileCaNhan.name;
  }
  public fileThayDoiSelect: any;
  fileThayDoiSelected(fileThayDoi) {
    this.fileThayDoiSelect = fileThayDoi;
    this.entityLienHe.TenFileMauThayDoi = fileThayDoi.name;
  }
}

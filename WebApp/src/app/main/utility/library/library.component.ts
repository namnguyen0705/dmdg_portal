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
  selector: "app-library",
  templateUrl: "./library.component.html",
  styleUrls: ["./library.component.css"],
})
export class LibraryComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild(ModalimageComponent) modalImage: ModalimageComponent;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public entityLibrary: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public Library: any = {};
  public listLibrarys: any[];
  public listTypes: any[] = [];
  public listImages: any[] = [];
  public Code: number = 0;
  public IdTemp: number = 0;
  public ImageSelect: any;
  public ckConfig: any = {};

  public LIBRARY_ADD: boolean = false;
  public LIBRARY_EDIT: boolean = false;
  public LIBRARY_DELETE: boolean = false;
  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) { }

  ngOnInit() {
    this.LIBRARY_ADD = this._authenService.hasPermission("LIBRARY", "create");
    this.LIBRARY_EDIT = this._authenService.hasPermission("LIBRARY", "update");
    this.LIBRARY_DELETE = this._authenService.hasPermission(
      "LIBRARY",
      "delete"
    );
    this.loadLibrary();
    this.configCK();
    this.listTypes = [];
    this.listTypes.push({ id: "0", text: "Hình ảnh" });
    this.listTypes.push({ id: "1", text: "Video" });
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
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
    this.ckConfig.height = "100px";
    this.ckConfig.removePlugins = "elementspath";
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
  loadLibrary() {
    this.busy = this._dataService
      .get(
        "/api/library/getlistpaging?page=" +
        this.pageIndex +
        "&pageSize=" +
        this.pageSize +
        "&filter=" +
        this.filter
      )
      .subscribe(
        (response: any) => {
          this.listLibrarys = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listLibrarys.length > 0) {
            this.listLibrarys[0].Checked = true;
            this.Library = this.listLibrarys[0];
          } else {
            this.Library = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  ClickRow(event) {
    this.listLibrarys.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.Library = event;
  }

  showAddLibrary() {
    this.entityLibrary = {};
    this.entityLibrary.ThumbnailImage = "/assets/img/no_image-100x100.jpg";
    this.entityLibrary.Type = 0;
    this.entityLibrary.Status = true;
    this.flagSave = false;
    this.listImages = [];
    this.listImages.push({
      IdTemp: this.IdTemp,
      ThumbnailImage: "/assets/img/no_image-100x100.jpg",
    });
    this.modalAddEdit.show();
  }

  onShow() {
    this.FocusInput("name");
  }

  SaveCompolete(event: any[]) {
    if (this.Code == 1) {
      this.entityLibrary.ThumbnailImage = event[0].Path + event[0].NameThumb;
      this.entityLibrary.Url = event[0].Path + event[0].NameFullSize;
    } else if (this.Code == 3) {
      let dem: boolean = true;
      for (let item of event) {
        this.IdTemp = this.IdTemp + 1;
        if (dem) {
          this.ImageSelect.Path = item.Path + item.NameFullSize;
          this.ImageSelect.ThumbnailImage = item.Path + item.NameThumb;
          dem = false;
        } else {
          this.listImages.push({
            IdTemp: this.IdTemp,
            ThumbnailImage: item.Path + item.NameThumb,
            Path: item.Path + item.NameFullSize,
          });
        }
      }

      this.listImages.push({
        IdTemp: this.IdTemp,
        ThumbnailImage: "/assets/img/no_image-100x100.jpg",
      });
      this.FocusInput("Caption" + this.ImageSelect.IdTemp);
    }
  }

  showEditLibrary(flag: boolean) {
    if (this.Library.Id) {
      this.busy = this._dataService
        .get("/api/library/getbyid/" + this.Library.Id)
        .subscribe(
          (response: any) => {
            this.entityLibrary = response;
            this.flagView = flag;
            this.flagSave = false;
            this.listImages = [];
            this.entityLibrary.PortalLibraryDetails.forEach((item) => {
              this.IdTemp = this.IdTemp + 1;
              this.listImages.push({
                IdTemp: this.IdTemp,
                Caption: item.Caption,
                Path: item.Path,
                ThumbnailImage: item.ThumbnailImage,
                DisplayOrder: item.DisplayOrder,
              });
            });
            if (!this.flagView) {
              this.IdTemp++;
              this.listImages.push({
                IdTemp: this.IdTemp,
                ThumbnailImage: "/assets/img/no_image-100x100.jpg",
              });
            }
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      this.entityLibrary.PortalLibraryDetails = [];
      this.listImages.forEach((item) => {
        if (item.Path != null) {
          this.entityLibrary.PortalLibraryDetails.push({
            Path: item.Path,
            Caption: item.Caption,
            ThumbnailImage: item.ThumbnailImage,
            DisplayOrder: item.DisplayOrder,
          });
        }
      });
      if (this.entityLibrary.Id == undefined) {
        // console.log(this.entityProduct);
        this.busy = this._dataService
          .post("/api/library/add", JSON.stringify(this.entityLibrary))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadLibrary();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/library/update", JSON.stringify(this.entityLibrary))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadLibrary();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      }
    }
  }

  deleteLibrary() {
    if (this.Library.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.Library.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/library/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadLibrary();
      });
  }

  DeleteImage(i: number) {
    this.listImages.splice(i, 1);
  }

  ChangeAlias() {
    this.entityLibrary.Alias = this._utilityService.MakeSeoTitle(
      this.entityLibrary.Name
    );
  }
}

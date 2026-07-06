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
import { LoggedInUser } from "../../../core/domain/loggedin.user";

@Component({
  selector: "app-slide",
  templateUrl: "./slide.component.html",
  styleUrls: ["./slide.component.css"],
})
export class SlideComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("modalShowAnhGoc") public modalShowAnhGoc: ModalDirective;
  @ViewChild(ModalimageComponent) modalImage: ModalimageComponent;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public entitySlide: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public Slide: any = {};
  public listSlides: any[];
  public ckConfig: any = {};
  public listTypes: any[] = [];

  public SLIDE_ADD: boolean = false;
  public SLIDE_EDIT: boolean = false;
  public SLIDE_DELETE: boolean = false;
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
    this.SLIDE_ADD = this._authenService.hasPermission("SLIDE", "create");
    this.SLIDE_EDIT = this._authenService.hasPermission("SLIDE", "update");
    this.SLIDE_DELETE = this._authenService.hasPermission("SLIDE", "delete");
    this.configCK();
    this.loadSlide();
    this.loadKichHoat();
    this.loadKieu();
  }

  loadKieu() {
    this.listTypes = [
      { id: "1", text: "Banner trang chủ" },
      {
        id: "2",
        text: "Banner trang tra cứu CSDL",
      },
      {
        id: "3",
        text: "Banner liên kết trang tra cứu CSDL",
      },
      { id: "4", text: "Banner trái" },
      { id: "5", text: "Banner phải" },
      { id: "6", text: "Banner chân trang" },
    ];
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
    this.ckConfig.height = "100px";
    this.ckConfig.removePlugins = "elementspath";
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  openImageExplorerNew(path: any) {
    this.modalImage.showImage(path);
  }

  loadSlide(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/slide/getlistpaging?page=" +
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
          this.listSlides = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listSlides.length > 0) {
            this.listSlides[0].Checked = true;
            this.Slide = this.listSlides[0];
          } else {
            this.Slide = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  ClickRow(event) {
    this.listSlides.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.Slide = event;
  }

  showAddSlide() {
    this.entitySlide = {};
    this.entitySlide.ThumbnailImage = "/assets/img/no_image-100x100.jpg";
    this.entitySlide.Type = 1;
    this.entitySlide.Status = true;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  onShow() {
    this.FocusInput("name");
  }

  SaveCompolete(event: any[]) {
    this.entitySlide.ThumbnailImage = event[0].Path + event[0].NameThumb;
    this.entitySlide.Image = event[0].Path + event[0].NameFullSize;
  }

  showEditSlide(flag: boolean) {
    let type;
    this.showText = "";
    if (this.Slide.Id) {
      this.busy = this._dataService
        .get("/api/slide/getbyid/" + this.Slide.Id)
        .subscribe(
          (response: any) => {
            this.entitySlide = response;
            type = this.entitySlide.Type;
            this.getThongBao(type);
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  saveChange(form: NgForm) {
    let name = this.getFileNameBool(this.entitySlide.Image);
    if (form.valid) {
      if (this.entitySlide.Id == undefined) {
        this.busy = this._dataService
          .post("/api/slide/add", JSON.stringify(this.entitySlide))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadSlide();
            },
            (error) => {
              this.flagSave = false;
              // this._dataService.handleError(error);
              if (name == false) {
                // this._dataService.handleError(error);
                this._notificationService.printErrorMessage(
                  "Sai định dạng file."
                );
              }
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/slide/update", JSON.stringify(this.entitySlide))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadSlide();
            },
            (error) => {
              this.flagSave = false;
              // this._dataService.handleError(error);
              if (name == false) {
                // this._dataService.handleError(error);
                this._notificationService.printErrorMessage(
                  "Sai định dạng file."
                );
              }
            }
          );
      }
    }
  }

  getFileNameBool(filename: string): boolean {
    let duoifile = filename
      .slice(filename.lastIndexOf(".") + 1, filename.length)
      .toLowerCase();
    let arr = [
      "jpg",
      "png",
      "gif",
      "jpeg",
      "bmp",
      "dib",
      "jpe",
      "tif",
      "tiff",
      "jfif",
      "heic",
    ];
    if (arr.indexOf(duoifile) > -1) {
      return true;
    } else {
      return false;
    }
  }

  deleteSlide() {
    if (this.Slide.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.Slide.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/slide/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadSlide();
      });
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadSlide();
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
    this.loadSlide();
  }

  public showText: any;
  public textThongBao: string;
  changeKieu(event) {
    this.showText = event.value;
    this.getThongBao(this.showText);
  }

  getThongBao(type: number) {
    if (type == 1) {
      this.textThongBao =
        "Chọn ảnh có kích thước 1050px x 115px để hiển thị tốt nhất";
    }
    if (type == 2) {
      this.textThongBao =
        "Chọn ảnh có kích thước 1050px x 115px để hiển thị tốt nhất";
    }
    if (type == 3) {
      this.textThongBao =
        "Chọn ảnh có kích thước 1050px x 70px để hiển thị tốt nhất";
    }
    if (type == 4) {
      this.textThongBao =
        "Chọn ảnh có kích thước 140px x 500px để hiển thị tốt nhất";
    }
    if (type == 5) {
      this.textThongBao =
        "Chọn ảnh có kích thước 140px x 500px để hiển thị tốt nhất";
    }
    if (type == 6) {
      this.textThongBao =
        "Chọn ảnh có kích thước 1050px x 120px để hiển thị tốt nhất";
    }
  }

  deleteFile(event) {
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_TEPTIN,
      () => {
        this.entitySlide.ThumbnailImage = "";
      }
    );
  }

  public anhGoc: string;
  showAnhGoc(item) {
    let checked = this.listSlides.filter((x) => x.Checked);
    this.anhGoc = "";
    this.anhGoc = this.baseFolder + item.Image;
    this.modalShowAnhGoc.show();
  }
}

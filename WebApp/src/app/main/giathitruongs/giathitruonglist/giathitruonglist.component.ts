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
import { UploadService } from "../../../core/services/upload.service";
import { ModalimageComponent } from "../../../shared/modalimage/modalimage.component";
import { TabsetComponent } from "ngx-bootstrap";
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";

import * as htmlToPdfmake from "html-to-pdfmake";

@Component({
  selector: "app-giathitruonglist",
  templateUrl: "./giathitruonglist.component.html",
  styleUrls: ["./giathitruonglist.component.css"],
})
export class GiathitruonglistComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("imagePost") imagePost;
  @ViewChild("ckeditor") ckeditor;
  @ViewChild("addEditForm") form: NgForm;
  @ViewChild("staticTabs") staticTabs: TabsetComponent;
  @ViewChild(ModalimageComponent) modalImage: ModalimageComponent;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public datepickerNgay = this._utilityService.datepickerOpts;
  public NgayBanHanh: Date = null;
  public ThoiDiemBaoGia: Date = null;
  public ThoiHanBaoGia: Date = null;
  public filter: string = "";
  public totalRow: number;
  public namePost: any = "";
  // public datepickerNgay = this._utilityService.datepickerOpts;
  public entityPost: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public Post: any = {};
  public listPost: any[];
  public ckConfig: any = {};
  public ckConfigFull: any = {};
  public Code: number = 0;
  public listCategories: any[];
  public ddlCategories: any[];
  public listCheck: any[];
  public ImageSelect: any;
  public CategoryId: string = "";
  public listHienThis: any[] = [
    { id: "", text: "Tất cả" },
    { id: "1", text: "Cổng thông tin" },
    { id: "2", text: "Tra cứu" },
  ];

  public POSTLIST_ADD: boolean = false;
  public POSTLIST_EDIT: boolean = false;
  public POSTLIST_DELETE: boolean = false;

  public datepickerTuNgay = this._utilityService.datepickerOptsTuNgay;
  public datepickerDenNgay = this._utilityService.datepickerOptsDenNgay;
  public TuNgay: Date = null;
  public DenNgay: Date = null;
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
    this.loadCategory();
    this.loadTinhs();
    this.loadPost();
    this.loadKieuPdf();
    this.POSTLIST_ADD = this._authenService.hasPermission(
      "GIATHITRUONGLIST",
      "create"
    );
    this.POSTLIST_EDIT = this._authenService.hasPermission(
      "GIATHITRUONGLIST",
      "update"
    );
    this.POSTLIST_DELETE = this._authenService.hasPermission(
      "GIATHITRUONGLIST",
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

  changeSelectValueTimKiem(event) {
    this.CategoryId = event.value;
    this.loadPost();
  }

  public listPostFilter: any[] = [];
  loadPost(num?: number) {
    let tuNgay = null;
    if (this.TuNgay != null) tuNgay = moment(this.TuNgay).format("DD/MM/YYYY");
    let denNgay = null;
    if (this.DenNgay != null)
      denNgay = moment(this.DenNgay).format("DD/MM/YYYY");
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/portalgtt/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&idCategory=" +
          this.CategoryId +
          "&filter=" +
          this.filter +
          "&tuNgay=" +
          tuNgay +
          "&denNgay=" +
          denNgay
      )
      .subscribe(
        (response: any) => {
          this.listPost = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listPost.length > 0) {
            this.listPost[0].Checked = true;
            this.Post = this.listPost[0];
          } else {
            this.Post = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }
  public danhmuctinhs: any[] = [];
  loadTinhs() {
    this.danhmuctinhs = [];
    this.busy = this._dataService
      .get("/api/damhmuctinh/getallforgiatt")
      .subscribe(
        (response: any[]) => {
          this.danhmuctinhs = [];
          response.forEach((el) => {
            this.danhmuctinhs.push({
              id: el.IDTinh.toString(),
              text: el.Ten,
            });
          });
        },
        (error) => this._dataService.handleError(error)
      );
  }
  ChangeAlias() {
    this.entityPost.Alias = this._utilityService.MakeSeoTitle(
      this.entityPost.Name
    );
  }
  checkNhom(event: any, id: any) {
    let item = this.listCheck.filter((x) => x.Id == id)[0];
    item.Checked = event.target.checked;
  }
  loadCategory() {
    this.busy = this._dataService
      .get("/api/portalgiathitruongcategory/getall")
      .subscribe(
        (response: any[]) => {
          this.listCategories = [];

          this.listCategories = this.BuildTreeCategory("", response);
          this.ddlCategories = [...this.listCategories];
          this.ddlCategories.unshift({ id: "", text: "Tất cả" });
        },
        (error) => this._dataService.handleError(error)
      );
  }

  handler() {
    this.form.resetForm();
    this.ckeditor.instance.setData("");
  }
  resetCheckbox() {
    this.listCheck.forEach((e) => {
      e.Checked = false;
    });
  }
  showAddPost() {
    this.resetCheckbox();
    this.entityPost = {};
    this.entityPost.CategoryId = "";
    this.entityPost.HienThi = "";
    this.entityPost.Status = true;
    this.entityPost.Image = "/assets/img/no_image-100x100.jpg";
    this.NgayBanHanh = null;
    this.flagSave = false;
    this.modalAddEdit.show();
  }
  public avatarUrl: any;
  showEditPost(flag: boolean) {
    if (this.Post.Id) {
      this.resetCheckbox();
      this.busy = this._dataService
        .get("/api/portalgtt/getbyid/" + this.Post.Id)
        .subscribe(
          (response: any) => {
            this.entityPost = response;
            if (this.entityPost.NgayBanHanh != null) {
              this.NgayBanHanh = new Date(this.entityPost.NgayBanHanh);
            }
            if (this.entityPost.ThoiDiemBaoGia != null) {
              this.ThoiDiemBaoGia = new Date(this.entityPost.ThoiDiemBaoGia);
            }
            if (this.entityPost.ThoiHanBaoGia != null) {
              this.ThoiHanBaoGia = new Date(this.entityPost.ThoiHanBaoGia);
            }
            this.entityPost.Alias = this._utilityService.MakeSeoTitle(
              this.entityPost.Name
            );
            if (this.entityPost.PortalGTTNhoms.length > 0) {
              this.entityPost.PortalGTTNhoms.forEach((element) => {
                if (this.listCheck != undefined) {
                  let chk = this.listCheck.filter(
                    (x) => x.Id == element.CategoryId
                  );
                  if (chk != undefined) {
                    chk[0].Checked = true;
                  }
                }
              });
            }
            this.entityPost.HienThi =
              this.entityPost.HienThi == null ? "" : this.entityPost.HienThi;
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  changeSelectValue(event) {
    this.entityPost.CategoryId = event.value;
  }

  onShow() {
    // this.staticTabs.tabs.forEach((x) => (x.active = false));
    // this.staticTabs.tabs[0].active = true;
    // this.FocusInput("name");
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
        this.entityPost.FilePath = event[0].Path + event[0].NameThumb;
        // this.entityPost.Image = event.Path + event.NameFullSize;
      } else if (this.Code == 0) {
        this.entityPost.Image = event[0].Path + event[0].NameThumb;
        // this.entityPost.Image = event.Path + event.NameFullSize;
      }
    } catch (error) {
      console.log((<Error>error).message);
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.NgayBanHanh != null) {
        this.entityPost.NgayBanHanh = moment(this.NgayBanHanh).format(
          "DD/MM/YYYY"
        );
      }
      if (this.ThoiDiemBaoGia != null) {
        this.entityPost.ThoiDiemBaoGia = moment(this.ThoiDiemBaoGia).format(
          "DD/MM/YYYY"
        );
      }
      if (this.ThoiHanBaoGia != null) {
        this.entityPost.ThoiHanBaoGia = moment(this.ThoiHanBaoGia).format(
          "DD/MM/YYYY"
        );
      }
      this.entityPost.PortalGTTNhoms = [];
      this.listCheck
        .filter((x) => x.Checked)
        .forEach((el) => {
          this.entityPost.PortalGTTNhoms.push({
            CategoryId: el.Id,
          });
        });
      if (this.entityPost.Id == undefined) {
        this.busy = this._dataService
          .post("/api/portalgtt/add", JSON.stringify(this.entityPost))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadPost();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/portalgtt/update", JSON.stringify(this.entityPost))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadPost();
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
    debugger;
    this.listPost.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.Post = event;
    this.avatarUrl = this.Post.AvatarDonVi;
  }

  //----------------------Dropdown tree -----------------------
  BuildTreeCategory = (idEdit: string, arr: any[]): any[] => {
    this.listCheck = [];
    let roots: any[] = [];
    let parent = arr.filter((x) => x.ParentId == null);
    for (let item of parent) {
      if (item.Id != idEdit) {
        roots.push(item);
        this.TreeCategory(idEdit, arr, item);
      }
    }
    return roots;
  };

  TreeCategory(idEdit: string, arr: any[], list: any) {
    if (list.IdDuAn != idEdit) {
      let childs = arr.filter((x) => x.ParentId == list.Id && x.Id != idEdit);
      list.expanded = true;
      list.text = list.Name;
      list.id = list.Id;
      list.children = childs;
      for (var i = 0; i < childs.length; i++) {
        childs[i].Checked = false;
        this.TreeCategory(idEdit, arr, childs[i]);
        this.listCheck.push(childs[i]);
      }
    }
  }

  deletePost() {
    if (this.Post.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.Post.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/portalgtt/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadPost();
      });
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadPost();
  }

  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  showModalPdf() {
    this.pageIndex = 1;
    this._dataService
      .get(
        "/api/portalgtt/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&idCategory=" +
          this.CategoryId +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.listPostFilter = response.FilterItems;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  exportExcel() {
    this.busy = this._dataService
      .get(
        "/api/portalgtt/excelgtt?idCategory=" +
          this.CategoryId +
          "&filter=" +
          this.filter
      )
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
    pdfMake.createPdf(documentDefinition).download("giathitruong.pdf");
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

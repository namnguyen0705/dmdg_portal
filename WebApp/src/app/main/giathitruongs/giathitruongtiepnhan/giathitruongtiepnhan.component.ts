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
  selector: "app-giathitruongtiepnhan",
  templateUrl: "./giathitruongtiepnhan.component.html",
  styleUrls: ["./giathitruongtiepnhan.component.css"],
})
export class GiathitruongtiepnhanComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  public baseApiCuc = SystemConstants.BASE_API_CUC;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("modalAddGTT") public modalAddGTT: ModalDirective;
  @ViewChild("imagePost") imagePost;
  @ViewChild("ckeditor") ckeditor;
  @ViewChild("addEditForm") form: NgForm;
  @ViewChild("staticTabs") staticTabs: TabsetComponent;
  @ViewChild(ModalimageComponent) modalImage: ModalimageComponent;
  public datepickerNgay = this._utilityService.datepickerOpts;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public entityPost: any;
  public entityPostTN: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public Post: any = {};
  public listPost: any[];
  public ckConfig: any = {};
  public ckConfigFull: any = {};
  public Code: number = 0;
  public listCategories: any[];
  public ImageSelect: any;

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
    this.loadTinhs();
    this.loadPost();
    this.loadCategory();
    this.loadKieuPdf();
    this.POSTLIST_ADD = this._authenService.hasPermission(
      "GIATHITRUONGTIEPNHAN",
      "create"
    );
    this.POSTLIST_EDIT = this._authenService.hasPermission(
      "GIATHITRUONGTIEPNHAN",
      "update"
    );
    this.POSTLIST_DELETE = this._authenService.hasPermission(
      "GIATHITRUONGTIEPNHAN",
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
        "/api/postgtttiepnhan/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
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
            this.namePost = this.listPost[0].FullName;
            this.avatarUrl = this.listPost[0].Avatar;
            this.Post = this.listPost[0];
          } else {
            this.Post = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  ChangeAlias() {
    this.entityPost.Alias = this._utilityService.MakeSeoTitle(
      this.entityPost.Name
    );
  }

  handler() {
    this.ckeditor.instance.setData("");
  }

  showAddPost() {
    this.entityPost = {};
    this.entityPost.CategoryId = "";
    this.entityPost.HienThi = "";
    this.entityPost.Status = true;
    this.entityPost.Image = "/assets/img/no_image-100x100.jpg";
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditPostTiepNhan(flag: boolean) {
    if (this.Post.Id) {
      this.busy = this._dataService
        .get("/api/postgtttiepnhan/getbyid/" + this.Post.Id)
        .subscribe(
          (response: any) => {
            this.entityPostTN = response;
            this.entityPostTN.TenFile = "";
            if (this.entityPostTN.FilePath != "") {
              this.entityPostTN.TenFile = this.entityPostTN.FilePath.replace(
                /^.*[\\\/]/,
                ""
              );
            }
            this.entityPostTN.HienThi =
              this.entityPostTN.HienThi == null
                ? ""
                : this.entityPostTN.HienThi;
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

  onShow() {}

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
      // if (this.entityPost.Id == undefined) {
      this.busy = this._dataService
        .post("/api/portalgtt/addtiepnhan", JSON.stringify(this.entityPost))
        .subscribe(
          (response: any) => {
            this.modalAddEdit.hide();
            this._notificationService.printSuccessMessage(
              MessageContstants.CREATED_OK_MSG
            );
            this._dataService
              .get("/api/postgtttiepnhan/updatetrangthai?id=" + this.Post.Id)
              .subscribe((response: any) => {
                this.loadPost();
              });
            // this.loadPost();
            this.modalAddGTT.hide();
          },
          (error) => {
            this.flagSave = false;
            this._dataService.handleError(error);
          }
        );
      // }
      // else {
      //   this._dataService
      //     .get("/api/postgtttiepnhan/updatetrangthai?id=" + this.Post.Id)
      //     .subscribe((response: any) => {
      //       this._notificationService.printSuccessMessage(
      //         MessageContstants.UPDATED_OK_MSG
      //       );
      //       this.loadPost();
      //       this.modalAddGTT.hide();
      //     });
      // }
    }
  }

  public namePost: any;
  public avatarUrl: any;
  ClickRow(event) {
    this.listPost.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.Post = event;
    this.namePost = this.Post.FullName;
    this.avatarUrl = this.Post.AvatarDonVi;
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
      .delete("/api/postgtttiepnhan/delete", "id", id)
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
        "/api/postgtttiepnhan/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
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
        "/api/postgtttiepnhan/excelgtttiepnhan?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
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
    pdfMake.createPdf(documentDefinition).download("giathitruongtiepnhan.pdf");
  }

  loadCategory() {
    this.busy = this._dataService
      .get("/api/portalgiathitruongcategory/getall")
      .subscribe(
        (response: any[]) => {
          this.listCategories = this.BuildTreeCategory("", response);
        },
        (error) => this._dataService.handleError(error)
      );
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
  showEditPost(flag: boolean) {
    if (this.Post.Id) {
      this.busy = this._dataService
        .get("/api/postgtttiepnhan/getbyid/" + this.Post.Id)
        .subscribe(
          (response: any) => {
            this.entityPost = {};
            var temp: any = {};
            temp = response;
            this.entityPost.Id = response.Id;
            this.entityPost.TrangThai = response.TrangThai;
            this.entityPost.Alias = this._utilityService.MakeSeoTitle(
              response.Name
            );
            if (response.NgayBanHanh != null) {
              this.NgayBanHanh = new Date(response.NgayBanHanh.split(" ")[0]);
            }
            if (temp.ThoiDiemBaoGia != null) {
              this.ThoiDiemBaoGia = new Date(
                moment(temp.ThoiDiemBaoGia.split(" ")[0], "DD/MM/YYYY").format(
                  "MM/DD/YYYY"
                )
              );
            }
            if (temp.ThoiHanBaoGia != null) {
              this.ThoiHanBaoGia = new Date(
                moment(temp.ThoiHanBaoGia.split(" ")[0], "DD/MM/YYYY").format(
                  "MM/DD/YYYY"
                )
              );
            }
            if (this.listCheck != undefined) {
              if (response.PortalGTTNhoms.length > 0) {
                response.PortalGTTNhoms.forEach((element) => {
                  let chk = this.listCheck.filter(
                    (x) => x.Id == element.CategoryId
                  );
                  if (chk != undefined) {
                    chk[0].Checked = true;
                  }
                });
              }
            }
            this.entityPost.ToChucBaoGia = response.ToChucBaoGia;
            this.entityPost.Name = response.Name;
            this.entityPost.DonViBaoGia = response.TenDoanhNghiep;
            this.entityPost.DiaDiemBaoGia = response.DiaDiemBaoGia;
            this.entityPost.IdCoQuanBanHanh = response.DiaDiemBaoGia;
            this.entityPost.Content = response.Content;
            this.entityPost.FilePath = response.FilePath;
            this.entityPost.Image = response.Image;
            this.entityPost.AvatarDonVi = response.Avatar;
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddGTT.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }
  checkNhom(event: any, id: any) {
    let item = this.listCheck.filter((x) => x.Id == id)[0];
    item.Checked = event.target.checked;
  }
  public ThoiDiemBaoGia: Date = null;
  public ThoiHanBaoGia: Date = null;
  public NgayBanHanh: Date = null;
  public danhmuctinhs: any[] = [];
  public listCheck: any[] = [];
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
  findTenTinh(id: any) {
    var chk = this.danhmuctinhs.filter((x) => x.id == id)[0];
    if (chk != undefined) {
      return chk.text;
    } else {
      return "";
    }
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

import { SelectService } from "./../../../core/services/common/select.service";
import {
  AfterViewInit,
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
import { ModalvideoComponent } from "../../../shared/modalvideo/modalvideo.component";
import { TabsetComponent } from "ngx-bootstrap";
import * as jsPDF from "jspdf";
import * as _html2canvas from "html2canvas";
import * as pdfMake from "pdfmake/build/pdfmake";
import * as pdfFonts from "pdfmake/build/vfs_fonts";

import * as htmlToPdfmake from "html-to-pdfmake";
import { LoggedInUser } from "../../../core/domain/loggedin.user";

@Component({
  selector: "app-post-list",
  templateUrl: "./post-list.component.html",
  styleUrls: ["./post-list.component.css"],
})
export class PostListComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild("modalShowViPham") public modalShowViPham: ModalDirective;
  @ViewChild("imagePost") imagePost;
  @ViewChild("ckeditor") ckeditor;
  @ViewChild("addEditForm") form: NgForm;
  @ViewChild("staticTabs") staticTabs: TabsetComponent;
  @ViewChild(ModalimageComponent) modalImage: ModalimageComponent;
  @ViewChild(ModalvideoComponent) modalVideo: ModalvideoComponent;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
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
  public ImageSelect: any;
  public CategoryId: string = "";
  public listHienThis: any[] = [
    { id: "", text: "Tất cả" },
    { id: "1", text: "Cổng thông tin" },
    { id: "2", text: "Tra cứu" },
  ];
  public datepickerTuNgay = this._utilityService.datepickerOptsTuNgay;
  public datepickerDenNgay = this._utilityService.datepickerOptsDenNgay;
  public TuNgay: Date = null;
  public DenNgay: Date = null;
  public POSTLIST_ADD: boolean = false;
  public POSTLIST_EDIT: boolean = false;
  public POSTLIST_DELETE: boolean = false;

  @ViewChildren(FocusDirective) inputs;

  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService,
    private _uploadService: UploadService,
    private _selectService: SelectService
  ) {}

  public store: any;
  public user: LoggedInUser;
  public isQuanTri: boolean = false;
  ngOnInit() {
    this.user = this._authenService.getLoggedInUser();
    var roles: any[] = JSON.parse(this.user.roles);
    if (roles.findIndex((x) => x == "Admin" || x == "BIENTAP") != -1) {
      this.isQuanTri = true;
    }
    this.configCK();
    this.loadCategory();
    this.loadKichHoat();
    this.loadKieuPdf();
    // this.loadPostFilter();
    this.POSTLIST_ADD = this._authenService.hasPermission("POSTLIST", "create");
    this.POSTLIST_EDIT = this._authenService.hasPermission(
      "POSTLIST",
      "update"
    );
    this.POSTLIST_DELETE = this._authenService.hasPermission(
      "POSTLIST",
      "delete"
    );

    if (localStorage.getItem("trangthai") != null) {
      this.idTrangThaiKichHoat = localStorage.getItem("trangthai");
    }
    this.loadPost();
    localStorage.removeItem("trangthai");
    this.searchLoaiThoiGian = [];
    this.searchLoaiThoiGian.push({ id: "", text: "Loại thời gian" });
    this.searchLoaiThoiGian.push({ id: "1", text: "Ngày gửi" });
    this.searchLoaiThoiGian.push({ id: "2", text: "Ngày duyệt" });
  }

  public idLoaThoiGian: string = "";
  public searchLoaiThoiGian: any[] = [];
  onChangeLoaiThoiGian(event) {
    this.idLoaThoiGian = event.value;
    this.loadPost();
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
    // this.ckConfig.pasteFromWordRemoveFontStyles = false;
    // this.ckConfig.forcePasteAsPlainText = "allow-word";
    // this.ckConfig.pasteFilter = "plain-text";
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
        "videoUrl",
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
    this.ckConfigFull.forcePasteAsPlainText = false;
    this.ckConfigFull.pasteFilter = "allow-word";
    this.ckConfigFull.extraPlugins = "divarea";
    // this.ckConfigFull.pasteFromWordRemoveFontStyles = false;
    // this.ckConfigFull.forcePasteAsPlainText = "allow-word";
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

  addVideoUrl(event) {
    this.modalVideo.showModal();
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
        "/api/post/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&idCategory=" +
          this.CategoryId +
          "&filter=" +
          this.filter +
          "&kichhoat=" +
          this.idTrangThaiKichHoat +
          "&tuNgay=" +
          tuNgay +
          "&denNgay=" +
          denNgay +
          "&loaiThoiGian=" +
          this.idLoaThoiGian
      )
      .subscribe(
        (response: any) => {
          this.listPost = response.Items;
          this.listPost.forEach((x) => {
            return (x.TenDanhMuc = this.loadTenDanhMuc(x));
          });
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
  public postFilter: any[] = [];

  loadTenDanhMuc(baiviet): any {
    let TenDanhMuc: any = "";
    this.listCategories.forEach((dstendanhmuc) => {
      if (baiviet.CategoryId == dstendanhmuc.id) {
        TenDanhMuc = dstendanhmuc.Name;
      }
    });
    return TenDanhMuc;
  }

  ChangeAlias() {
    this.entityPost.Alias = this._utilityService.MakeSeoTitle(
      this.entityPost.Name
    );
  }

  loadCategory() {
    this.busy = this._dataService.get("/api/postCategory/getall").subscribe(
      (response: any[]) => {
        this.listCategories = this.BuildTreeCategory("", response);
        // console.log(this.listCategories);
      },
      (error) => this._dataService.handleError(error)
    );
  }

  handler() {
    this.form.resetForm();
    this.ckeditor.instance.setData("");
  }

  showAddPost() {
    this.entityPost = {};
    this.entityPost.Content = "";
    this.entityPost.Description = "";
    this.entityPost.CategoryId = "";
    this.entityPost.HienThi = "";
    this.entityPost.Status = false;
    this.entityPost.Image = "/assets/img/no_image-100x100.jpg";
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  showEditPost(flag: boolean) {
    if (this.Post.Id) {
      this.busy = this._dataService
        .get("/api/post/getbyid/" + this.Post.Id)
        .subscribe(
          (response: any) => {
            this.entityPost = response;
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

  viewPost(flag: boolean) {
    const url =
      SystemConstants.BASE_API +
      "/tin-tuc/" +
      this.Post.Alias +
      ".t-" +
      this.Post.Id +
      ".html";
    window.open(url, "_blank");
  }

  changeSelectValue(event) {
    this.entityPost.CategoryId = event.value;
  }

  onShow() {
    this.staticTabs.tabs.forEach((x) => (x.active = false));
    this.staticTabs.tabs[0].active = true;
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
        this.entityPost.Image = event[0].Path + event[0].NameThumb;
      }
    } catch (error) {
      console.log((<Error>error).message);
    }
  }

  SaveCompoleteVideo(event: any) {
    debugger;
    // try {
    let newVideo = this.ckeditor.instance.document.createElement("div");
    newVideo.setAttribute("id", "newVideo");
    // newVideo.setAttribute("width", event.Width);
    // newVideo.setAttribute("height", event.Height);
    newVideo.setAttribute("max-width", "100%");
    newVideo.setAttribute("height", "auto");
    newVideo.setHtml(event.Url);
    // switch (event.Align) {
    //   case "0": {
    newVideo.setAttribute("style", "text-align: center;");
    //     break;
    //   }
    //   case "1": {
    //     newVideo.setAttribute("style", "text-align: left;");
    //     break;
    //   }
    //   case "2": {
    // newVideo.setAttribute("style", "text-align: right;");
    //     break;
    //   }
    // }
    // newVideo.insertHtml(event.Url);

    this.ckeditor.instance.insertElement(newVideo);

    // } catch (error) {
    //   console.log((<Error>error).message);
    // }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      if (this.entityPost.Id == undefined) {
        // console.log(this.entityPost);
        this.busy = this._dataService
          .post("/api/post/add", JSON.stringify(this.entityPost))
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
          .put("/api/post/update", JSON.stringify(this.entityPost))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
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
    this.listPost.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.Post = event;
  }

  //----------------------Dropdown tree -----------------------
  BuildTreeCategory = (idEdit: string, arr: any[]): any[] => {
    let roots: any[] = [];
    let parent = arr.filter((x) => x.ParentId == null);
    for (let item of parent) {
      if (item.Id != idEdit) {
        roots.push(item);
        this.TreeCategory(idEdit, arr, item);
      }
    }
    roots.unshift({ id: "", text: "Chọn danh mục ..." });
    return roots;
  };

  TreeCategory(idEdit: string, arr: any[], list: any) {
    if (list.IdDuAn != idEdit) {
      let childs = arr.filter((x) => x.ParentId == list.Id && x.Id != idEdit);
      list.expanded = true;
      list.text = list.Name;
      list.id = list.Id;
      list.children = childs;
      // list.disable = true;
      for (var i = 0; i < childs.length; i++) {
        this.TreeCategory(idEdit, arr, childs[i]);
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
      .delete("/api/post/delete", "id", id)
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

  public html2canvas: any = _html2canvas;

  loadTenDanhMucPdf(id) {
    let name;
    this.listPost.forEach((x) => {
      if (x.Id == id) {
        name = x.TenDanhMuc;
      }
    });
    return name;
  }

  public postClone: any[] = [];

  @ViewChild("modalShowPDF") public modalShowPDF: ModalDirective;
  showModalPdf() {
    let tuNgay = null;
    if (this.TuNgay != null) tuNgay = moment(this.TuNgay).format("DD/MM/YYYY");
    let denNgay = null;
    if (this.DenNgay != null)
      denNgay = moment(this.DenNgay).format("DD/MM/YYYY");
    this.pageIndex = 1;
    this.busy = this._dataService
      .get(
        "/api/post/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&idCategory=" +
          this.CategoryId +
          "&filter=" +
          this.filter +
          "&kichhoat=" +
          this.idTrangThaiKichHoat +
          "&tuNgay=" +
          tuNgay +
          "&denNgay=" +
          denNgay +
          "&loaiThoiGian=" +
          this.idLoaThoiGian
      )
      .subscribe(
        (response: any) => {
          this.postFilter = response.FilterItems;
          this.modalShowPDF.show();
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public entity = {};
  exportExcel() {
    let tuNgay = null;
    if (this.TuNgay != null) tuNgay = moment(this.TuNgay).format("DD/MM/YYYY");
    let denNgay = null;
    if (this.DenNgay != null)
      denNgay = moment(this.DenNgay).format("DD/MM/YYYY");
    this.busy = this._dataService
      .get(
        "/api/post/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&idCategory=" +
          this.CategoryId +
          "&filter=" +
          this.filter +
          "&kichhoat=" +
          this.idTrangThaiKichHoat +
          "&tuNgay=" +
          tuNgay +
          "&denNgay=" +
          denNgay +
          "&loaiThoiGian=" +
          this.idLoaThoiGian
      )
      .subscribe(
        (response: any) => {
          this.postFilter = response.FilterItems;
          this._dataService
            .postFile("/api/post/exportexcel", this.postFilter)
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
    pdfMake.createPdf(documentDefinition).download("baiviet.pdf");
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
    this.loadPost();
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

  deleteFile(event) {
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_TEPTIN,
      () => {
        this.entityPost.Image = "";
      }
    );
  }
  onShowAnh() {
    this.FocusInput("name");
  }
  @ViewChild("modalShowAnhGoc") public modalShowAnhGoc: ModalDirective;
  public anhGoc: string;
  showAnhGoc(item) {
    let checked = this.listPost.filter((x) => x.Checked);
    this.anhGoc = "";
    this.anhGoc = this.baseFolder + item.Image;
    this.modalShowAnhGoc.show();
  }

  public lstCheckedTuNhayCam: any;
  checkTuNhayCam() {
    this.busy = this._dataService
      .get(
        "/api/post/checktunhaycam?idCategory=" +
          this.CategoryId +
          "&filter=" +
          this.filter +
          "&kichhoat=" +
          this.idTrangThaiKichHoat
      )
      .subscribe((response: any) => {
        this.lstCheckedTuNhayCam = response;
        this.modalShowViPham.show();
        this.loadPost();
      });
  }
}

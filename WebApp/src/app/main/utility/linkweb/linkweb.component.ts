import {
  Component,
  OnChanges,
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
import { ModalimageComponent } from "../../../shared/modalimage/modalimage.component";
import { LoggedInUser } from "../../../core/domain/loggedin.user";

@Component({
  selector: "app-linkweb",
  templateUrl: "./linkweb.component.html",
  styleUrls: ["./linkweb.component.css"],
})
export class LinkwebComponent implements OnInit {
  public baseFolder = SystemConstants.BASE_API;
  @ViewChild("modalAddEdit") public modalAddEdit: ModalDirective;
  @ViewChild(ModalimageComponent) modalImage: ModalimageComponent;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public entityLinkWeb: any;
  public flagView: boolean = false;
  public flagSave: boolean = false;
  public LinkWeb: any = {};
  public listLinkWebs: any[];
  public listTypeLinks: any[] = [
    { id: 0, text: "Liên kết trang" },
    { id: 1, text: "Quảng bá" },
  ];
  public ThoiGianDang: any;
  public ThoiGianHetHan: any;
  public LINKWEB_ADD: boolean = false;
  public LINKWEB_EDIT: boolean = false;
  public LINKWEB_DELETE: boolean = false;
  @ViewChildren(FocusDirective) inputs;
  public datepickerNgay = this._utilityService.datepickerOpts;
  public idKieu: number = 0;
  constructor(
    private _dataService: DataService,
    private _notificationService: NotificationService,
    public _authenService: AuthenService,
    private _utilityService: UtilityService
  ) {}

  public user: LoggedInUser;
  public isQuanTri: boolean = false;
  public isHetHan: boolean = false;
  ngOnInit() {
    if (localStorage.getItem("thoigian") != null) {
      this.idKieuLink = "1";
      this.isHetHan = true;
    }
    localStorage.removeItem("thoigian");
    this.user = this._authenService.getLoggedInUser();
    var roles: any[] = JSON.parse(this.user.roles);
    if (roles.findIndex((x) => x == "Admin" || x == "BIENTAP") != -1) {
      this.isQuanTri = true;
    }
    this.loadKichHoat();
    // if (localStorage.getItem("thoigian") != null) {
    //   this.loadThoiGianHetHan();
    // } else {
    this.loadLinkWeb();
    // }
    localStorage.removeItem("thoigian");
    this.LINKWEB_ADD = this._authenService.hasPermission("LINKWEB", "create");
    this.LINKWEB_EDIT = this._authenService.hasPermission("LINKWEB", "update");
    this.LINKWEB_DELETE = this._authenService.hasPermission(
      "LINKWEB",
      "delete"
    );
  }

  loadThoiGianHetHan() {
    this._dataService
      .get("/api/linkweb/getbythoigianhethan")
      .subscribe((response: any) => {
        this.listLinkWebs = response;
      });
  }

  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }

  openImageExplorer() {
    this.modalImage.showImage();
    console.log(this.entityLinkWeb);
  }

  loadLinkWeb(num?: number) {
    if (num) {
      this.pageIndex = num;
    }
    this.busy = this._dataService
      .get(
        "/api/linkweb/getlistpaging?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter +
          "&kichhoat=" +
          this.idTrangThaiKichHoat +
          "&typelink=" +
          this.idKieuLink +
          "&hethan=" +
          this.isHetHan
      )
      .subscribe(
        (response: any) => {
          this.listLinkWebs = response.Items;
          this.pageIndex = response.PageIndex;
          this.pageSize = response.PageSize;
          this.totalRow = response.TotalRows;
          if (this.listLinkWebs.length > 0) {
            this.listLinkWebs[0].Checked = true;
            this.LinkWeb = this.listLinkWebs[0];
          } else {
            this.LinkWeb = {};
          }
        },
        (error) => this._dataService.handleError(error)
      );
  }

  ClickRow(event) {
    this.listLinkWebs.forEach((x) => (x.Checked = false));
    event.Checked = true;
    this.LinkWeb = event;
  }

  showAddLinkWeb() {
    this.entityLinkWeb = {};
    this.entityLinkWeb.Image = "/assets/img/no_image-100x100.jpg";
    this.entityLinkWeb.TypeLink = 0;
    this.entityLinkWeb.Status = true;
    this.flagSave = false;
    this.modalAddEdit.show();
  }

  onShow() {
    this.FocusInput("name");
  }

  SaveCompolete(event: any[]) {
    this.entityLinkWeb.Image = event[0].Path + event[0].NameFullSize;
  }

  showEditLinkWeb(flag: boolean) {
    if (this.LinkWeb.Id) {
      this.busy = this._dataService
        .get("/api/linkweb/getbyid/" + this.LinkWeb.Id)
        .subscribe(
          (response: any) => {
            this.entityLinkWeb = response;
            this.idKieu = this.entityLinkWeb.TypeLink;
            this.ThoiGianDang =
              this.entityLinkWeb.ThoiGianDang == null
                ? null
                : new Date(this.entityLinkWeb.ThoiGianDang);
            this.ThoiGianHetHan =
              this.entityLinkWeb.ThoiGianHetHan == null
                ? null
                : new Date(this.entityLinkWeb.ThoiGianHetHan);
            console.log(this.ThoiGianDang);
            console.log(this.ThoiGianHetHan);
            this.flagView = flag;
            this.flagSave = false;
            this.modalAddEdit.show();
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  saveChange(form: NgForm) {
    if (form.valid) {
      this.entityLinkWeb.ThoiGianDang =
        this.ThoiGianDang == null
          ? null
          : moment(this.ThoiGianDang).format("DD/MM/YYYY");
      this.entityLinkWeb.ThoiGianHetHan =
        this.ThoiGianHetHan == null
          ? null
          : moment(this.ThoiGianHetHan).format("DD/MM/YYYY");
      if (this.entityLinkWeb.Id == undefined) {
        // console.log(this.entityProduct);
        this.busy = this._dataService
          .post("/api/linkweb/add", JSON.stringify(this.entityLinkWeb))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.CREATED_OK_MSG
              );
              this.loadLinkWeb();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      } else {
        this.busy = this._dataService
          .put("/api/linkweb/update", JSON.stringify(this.entityLinkWeb))
          .subscribe(
            (response: any) => {
              this.modalAddEdit.hide();
              this._notificationService.printSuccessMessage(
                MessageContstants.UPDATED_OK_MSG
              );
              this.loadLinkWeb();
            },
            (error) => {
              this.flagSave = false;
              this._dataService.handleError(error);
            }
          );
      }
    }
  }

  deleteLinkWeb() {
    if (this.LinkWeb.Id) {
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => this.deleteItemConfirm(this.LinkWeb.Id)
      );
    } else {
      this._notificationService.prinWarningMessage(MessageContstants.WARNING);
    }
  }

  deleteItemConfirm(id: string) {
    this.busy = this._dataService
      .delete("/api/linkweb/delete", "id", id)
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadLinkWeb();
      });
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
    this.loadLinkWeb();
  }

  public idTrangThaiKichHoat = "";
  public idKieuLink = "";
  public lstTrangThaiKichHoat: any[] = [];
  public lstKieuLink: any[] = [];
  loadKichHoat() {
    this.lstTrangThaiKichHoat.push(
      { id: "", text: "Chọn trạng thái" },
      { id: 0, text: "Khóa" },
      { id: 1, text: "Kích hoạt" }
    );

    this.lstKieuLink.push(
      { id: "", text: "Chọn kiểu" },
      { id: 0, text: "Liên kết trang" },
      { id: 1, text: "Quảng bá" }
    );
  }
  onChangeTrangThaiKichHoat(event) {
    this.idTrangThaiKichHoat = event.value;
    this.loadLinkWeb();
  }
  onChangeKieuLink(event) {
    this.idKieuLink = event.value;
    this.loadLinkWeb();
  }
  changeKieu(event) {
    this.idKieu = event.value;
  }

  deleteFile(event) {
    this._notificationService.printConfirmationDialog(
      MessageContstants.CONFIRM_DELETE_TEPTIN,
      () => {
        this.entityLinkWeb.Image = "";
      }
    );
  }

  @ViewChild("modalShowAnhGoc") public modalShowAnhGoc: ModalDirective;
  public anhGoc: string;
  showAnhGoc(item) {
    let checked = this.listLinkWebs.filter((x) => x.Checked);
    this.anhGoc = "";
    this.anhGoc = this.baseFolder + item.Image;
    this.modalShowAnhGoc.show();
  }
}

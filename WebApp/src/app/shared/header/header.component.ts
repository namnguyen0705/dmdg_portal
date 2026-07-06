import {
  Component,
  OnInit,
  ViewChild,
  ViewChildren,
  NgZone,
} from "@angular/core";
import { AuthenService } from "../../core/services/authen.service";
import { SystemConstants } from "../../core/common/system.constants";
import { UtilityService } from "../../core/services/utility.service";
import { UrlConstants } from "../../core/common/url.constants";
import { LoggedInUser } from "../../core/domain/loggedin.user";
import { ModalDirective } from "ngx-bootstrap/modal";
import { DataService } from "../../core/services/data.service";
import { NotificationService } from "../../core/services/notification.service";
import { MessageContstants } from "../../core/common/message.constants";
import { FocusDirective } from "../../core/common/focus";
import { Router } from "@angular/router";
import { SelectService } from "../../core/services/common/select.service";
import { SignalrService } from "../../core/services/signalr.service";
import { Subscription } from "rxjs";

@Component({
  selector: "app-header",
  templateUrl: "./header.component.html",
  styleUrls: ["./header.component.css"],
})
export class HeaderComponent implements OnInit {
  @ViewChild("modalEditPass") public modalEditPass: ModalDirective;
  @ViewChild("modalThongBao") public modalThongBao: ModalDirective;
  public busy: Subscription;
  public user: LoggedInUser;
  public entity: any;
  public functions: any[];
  public listCoSos: any[];
  public baseFolder: string = SystemConstants.BASE_API;
  @ViewChildren(FocusDirective) inputs;

  public thongbaos: any[];
  public listreads: any[];
  public danhsachthongbaos: any[];
  public isRead: any = "";
  public chontoanbotb: boolean = false;
  public listchontoanbo: any[];

  constructor(
    private utilityService: UtilityService,
    private _authenService: AuthenService,
    private _selectService: SelectService,
    private _dataService: DataService,
    private _notificationService: NotificationService,
    private _signalRService: SignalrService,
    private _ngZone: NgZone,
    private router: Router
  ) {
    this.subscribeToEvents();
    this.canSendMessage = _signalRService.connectionExists;
  }

  ngOnInit() {
    this.loadMenu();
    this.user = this._authenService.getLoggedInUser();
    this.loadThongBao();
  }

  clickHome() {
    let dataNull: any = [];
    this._selectService.notifyOther(dataNull);
    this.router.navigate(["/main/home"], { skipLocationChange: false });
  }
  FocusInput(Name: string) {
    this.inputs.toArray().some((myInput) => myInput.focusIf(Name));
  }
  private loadMenu() {
    this._dataService.get("/api/function/getlisthierarchy").subscribe(
      (response: any[]) => {
        this.functions = [];
        this.functions = this.BuildTree(response).sort((n1, n2) => {
          if (n1.DisplayOrder > n2.DisplayOrder) return 1;
          else if (n1.DisplayOrder < n2.DisplayOrder) return -1;
          return 0;
        });
        let url: any[] = this.router.url.split("/");
        let idFunction = "/" + url[1] + "/" + url[2];
        setTimeout(() => {
          let u = this.functions.filter((x) => x.Url == idFunction)[0];
          if (u != undefined) this._selectService.notifyOther(u.children);
        }, 100);
      },
      (error) => this._dataService.handleError(error)
    );
  }
  activeMenu(id) {
    // setTimeout(() => {
    //   this._selectService.notifyOther(
    //     this.functions
    //       .filter((x) => x.IdFunction == id)[0]
    //       .children.sort((n1, n2) => {
    //         if (n1.DisplayOrder > n2.DisplayOrder) return 1;
    //         else if (n1.DisplayOrder < n2.DisplayOrder) return -1;
    //         return 0;
    //       })
    //   );
    // }, 100);
    // localStorage.removeItem(SystemConstants.CURRENT_PARENTID);
    // localStorage.setItem(SystemConstants.CURRENT_PARENTID, id);
  }
  BuildTree = (arr: any[]): any[] => {
    let roots: any[] = [];
    roots = arr.filter((x) => x.ParentId == null);
    for (var i = 0; i < roots.length; i++) {
      this.Tree(arr, roots[i]);
    }
    return roots;
  };

  Tree(arr: any[], list: any) {
    let childs = arr.filter((x) => x.ParentId == list.IdFunction);
    list.children = childs;
    for (var i = 0; i < childs.length; i++) {
      this.Tree(arr, childs[i]);
    }
  }
  logout() {
    this._dataService.post("/api/appUser/logout", null).subscribe(
      (response: any) => {
        sessionStorage.removeItem(SystemConstants.CURRENT_USER);
        localStorage.removeItem(SystemConstants.CURRENT_USER);
        localStorage.removeItem(SystemConstants.CURRENT_PARENTID);
        this.utilityService.navigate(UrlConstants.LOGIN);
      },
      (error) => this._dataService.handleError(error)
    );
  }

  showEditPassModal() {
    this.entity = {};
    this.modalEditPass.show();
  }

  onShow(event) {
    this.FocusInput("currentPassword");
  }

  saveChangePass(valid: boolean) {
    if (valid) {
      this._dataService
        .put("/api/appUser/updatepass", JSON.stringify(this.entity))
        .subscribe(
          (response: any) => {
            this.modalEditPass.hide();
            this._notificationService.printSuccessMessage(
              MessageContstants.CREATED_OK_MSG
            );
          },
          (error) => this._dataService.handleError(error)
        );
    }
  }

  public canSendMessage: Boolean;
  //SignalR
  private subscribeToEvents(): void {
    var self = this;
    // self.announcements = [];
    // if connection exists it can call of method.
    this._signalRService.connectionEstablished.subscribe(() => {
      this.canSendMessage = true;
    });

    this._signalRService.publicNewReceived.subscribe((noti: any) => {
      this._ngZone.run(() => {
        noti.CreatedDate = moment(
          moment(noti.CreatedDate).format("YYYYMMDD"),
          "YYYYMMDD"
        ).fromNow();
        this.thongbaos.push(noti);
        this._notificationService.pushNotification(
          "Thông báo: " + noti.Title + "</br>Nội dung: " + noti.Content
        );
        this.loadThongBao();
      });
    });
  }

  danhDauDaDocThongBao(id: number) {
    this._dataService
      .get("/api/thongbao/danhdaudadoc?id=" + id.toString())
      .subscribe((response: any) => {
        if (response) {
          var itemRead = this.thongbaos.filter((x) => (x.Id = id))[0];
          this.thongbaos.forEach((item, index) => {
            if (item === itemRead) this.thongbaos.splice(index, 1);
          });
          this.loadThongBao();
        }
      });
  }

  private loadThongBao() {
    this._dataService
      .get("/api/thongbao/getTopThongBao")
      .subscribe((response: any) => {
        this.thongbaos = [];
        this.thongbaos = response;
      });
  }

  redirectTo(link: string, ten: string, id: string) {
    this._dataService
      .get("/api/thongbao/danhdaudadoc?id=" + id)
      .subscribe((response: any) => {
        if (response) {
          // var itemRead = this.thongbaos.filter(x => x.Id = id)[0];
          // this.thongbaos.forEach((item, index) => {
          //   if (item === itemRead) this.thongbaos.splice(index, 1);
          // });
          this._dataService.get("/api/function/getlisthierarchy").subscribe(
            (response: any[]) => {
              this.functions = this.BuildTree(response).sort((n1, n2) => {
                if (n1.DisplayOrder > n2.DisplayOrder) return 1;
                else if (n1.DisplayOrder < n2.DisplayOrder) return -1;
                return 0;
              });
              setTimeout(() => {
                let u = this.functions.filter(
                  (x) => x.IdFunction == "COSODULIEU"
                )[0];
                if (u != undefined) this._selectService.notifyOther(u.children);
                this.router.navigate([link], { skipLocationChange: false });
              }, 100);
            },
            (error) => this._dataService.handleError(error)
          );
          this.router.navigate([link], {
            queryParams: { filter: ten },
            skipLocationChange: false,
          });
          this.loadThongBao();
          this.modalThongBao.hide();
        }
      });
  }

  public maxSizeTB: number = SystemConstants.pageDisplay;
  public pageIndexTB: number = SystemConstants.pageIndex;
  public pageSizeTB: number = SystemConstants.pageSize;
  public filterTB: string = "";
  public totalRowTB: number;

  showAllThongBao() {
    this.loadDanhSachThongBao();
    this.modalThongBao.show();
  }

  chontatca() {
    this.chontoanbotb = !this.chontoanbotb;
    if (this.chontoanbotb) {
      this._dataService
        .get("/api/thongbao/getall")
        .subscribe((response: any) => {
          this.danhsachthongbaos.forEach((x) => (x.Checked = true));
          this.listchontoanbo = response.map((x) => x.Id);
        });
    } else {
      this.listchontoanbo = [];
      this.danhsachthongbaos.forEach((x) => (x.Checked = false));
    }
  }

  loadDanhSachThongBao() {
    this._dataService
      .get(
        "/api/thongbao/getlistpaging?pageIndex=" +
          this.pageIndexTB +
          "&pageSize=" +
          this.pageSizeTB +
          "&keyword=" +
          this.filterTB +
          "&isRead=" +
          this.isRead
      )
      .subscribe((response: any) => {
        this.danhsachthongbaos = response.Items;
        if (this.chontoanbotb)
          this.danhsachthongbaos.forEach((x) => (x.Checked = true));
        this.totalRowTB = response.TotalRows;
      });
  }

  ClickRow(item: any) {
    item.Checked = !item.Checked;
    this.Icheck();
  }

  checkAll(ev) {
    this.danhsachthongbaos.forEach((x) => (x.Checked = ev.target.checked));
    this.Icheck();
  }

  isAllChecked() {
    if (this.danhsachthongbaos)
      return this.danhsachthongbaos.every((_) => _.Checked);
  }

  Icheck() {
    let checks = this.danhsachthongbaos.filter((x) => x.Checked);
  }

  pageChangedTB(event: any): void {
    this.pageIndexTB = event.page;
    this.loadDanhSachThongBao();
  }

  xoaThongBao() {
    if (this.chontoanbotb) {
      let listcheck = this.listchontoanbo;
      this._notificationService.printConfirmationDialog(
        MessageContstants.CONFIRM_DELETE_MSG,
        () => {
          this._dataService
            .delete("/api/thongbao/delete", "listid", listcheck.join(","))
            .subscribe((response: Response) => {
              this._notificationService.printSuccessMessage(
                MessageContstants.DELETED_OK_MSG
              );
              this.chontoanbotb = false;
              this.loadDanhSachThongBao();
              this.loadThongBao();
            });
        }
      );
    } else {
      let listcheck = this.danhsachthongbaos.filter((x) => x.Checked);
      if (this.danhsachthongbaos.length > 0) {
        let checkIds: string[] = [];
        for (let item of listcheck) {
          checkIds.push(item.Id);
        }
        this._notificationService.printConfirmationDialog(
          MessageContstants.CONFIRM_DELETE_MSG,
          () => this.deleteItemConfirmTB(checkIds)
        );
      } else {
        this._notificationService.prinWarningMessage(MessageContstants.WARNING);
      }
    }
  }

  deleteItemConfirmTB(list: string[]) {
    this.busy = this._dataService
      .delete("/api/thongbao/delete", "listid", list.join(","))
      .subscribe((response: Response) => {
        this._notificationService.printSuccessMessage(
          MessageContstants.DELETED_OK_MSG
        );
        this.loadDanhSachThongBao();
        this.loadThongBao();
      });
  }

  daxemnhieu() {
    if (this.chontoanbotb) {
      let listcheck = this.listchontoanbo;
      if (this.listchontoanbo.length > 0) {
        let checkIds: string[] = [];
        for (let item of listcheck) {
          checkIds.push(item);
        }
        this.busy = this._dataService
          .delete("/api/thongbao/readall", "listid", checkIds.join(","))
          .subscribe((response: Response) => {
            this._notificationService.printSuccessMessage(
              MessageContstants.UPDATED_OK_MSG
            );
            this.loadDanhSachThongBao();
            this.loadThongBao();
          });
      } else {
        this._notificationService.prinWarningMessage(MessageContstants.WARNING);
      }
    } else {
      let listcheck = this.danhsachthongbaos.filter((x) => x.Checked);
      if (this.danhsachthongbaos.length > 0) {
        let checkIds: string[] = [];
        for (let item of listcheck) {
          checkIds.push(item.Id);
        }
        this.busy = this._dataService
          .delete("/api/thongbao/readall", "listid", checkIds.join(","))
          .subscribe((response: Response) => {
            this._notificationService.printSuccessMessage(
              MessageContstants.UPDATED_OK_MSG
            );
            this.loadDanhSachThongBao();
            this.loadThongBao();
          });
      } else {
        this._notificationService.prinWarningMessage(MessageContstants.WARNING);
      }
    }
  }
}

import { Component, OnInit, ElementRef, ViewChildren } from "@angular/core";
import { Router } from "@angular/router";
import { AuthenService } from "../core/services/authen.service";
import { NotificationService } from "../core/services/notification.service";
import { UtilityService } from "../core/services/utility.service";
import { UrlConstants } from "../core/common/url.constants";
import { MessageContstants } from "../core/common/message.constants";
import { Subscription } from "rxjs";
import { FocusDirective } from "../core/common/focus";
import { SystemConstants } from "../core/common/system.constants";
import { DataService } from "../core/services/data.service";
import { DomSanitizer } from "@angular/platform-browser";

@Component({
  selector: "app-login",
  templateUrl: "./login.component.html",
  styleUrls: ["./login.component.css"],
})
export class LoginComponent implements OnInit {
  loading = false;
  model: any = {};
  returnUrl: string;
  busy: Subscription;
  public BASE_API = SystemConstants.BASE_API;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public filter: string = "";
  public totalRow: number;
  public listLienHes: any[];
  public footer: any;
  public BGFooter: any;

  public headerOffice: any;
  public headerName: any;
  public headerTenTiengAnh: any;
  public logo: any;
  public BGHeader: any;
  @ViewChildren(FocusDirective) inputs;

  constructor(
    private elementRef: ElementRef,
    private authenService: AuthenService,
    private notificationService: NotificationService,
    private router: Router,
    private _dataService: DataService,
    private _sanitizer: DomSanitizer
  ) {}

  ngOnInit() {
    let body = document.getElementsByTagName("body")[0];
    body.classList.add("hold-transition");
    body.classList.add("login-page");
    setTimeout(() => {
      //this.FocusInput('username');
    }, 100);
    this.loadLienHe();
  }

  // FocusInput(Name: string) {
  //   this.inputs.toArray().some(myInput =>
  //     myInput.focusIf(Name));
  // }

  login() {
    this.loading = true;
    this.authenService
      .login(this.model.username, this.model.password)
      .subscribe(
        (data) => {
          this.router.navigate([UrlConstants.MAIN]);
        },
        (error) => {
          //this.notificationService.printErrorMessage(MessageContstants.SYSTEM_ERROR_MSG);
          //console.log(error);
          if (error.status == 400) {
            this.notificationService.printErrorMessage(
              JSON.parse(error._body).error_description
            );
          } else {
            this.notificationService.printErrorMessage(
              MessageContstants.SYSTEM_ERROR_MSG
            );
          }
          this.loading = false;
        }
      );
  }

  loadLienHe() {
    this.busy = this._dataService
      .getWithoutLogin(
        "/api/contactdetail/getlistpagingloginfooter?page=" +
          this.pageIndex +
          "&pageSize=" +
          this.pageSize +
          "&filter=" +
          this.filter
      )
      .subscribe(
        (response: any) => {
          this.listLienHes = response.Items;
          this.BGFooter = this.BASE_API + response.BGFooter;
          this.footer = this._sanitizer.bypassSecurityTrustHtml(
            this.listLienHes[0].Other
          );

          this.BGHeader = this.BASE_API + response.Slide;
          this.logo = this.BASE_API + this.listLienHes[0].Logo;
          this.headerOffice = this.listLienHes[0].Office;
          this.headerName = this.listLienHes[0].Name;
          this.headerTenTiengAnh = this.listLienHes[0].TenTiengAnh;
        },
        (error) => this._dataService.handleError(error)
      );
  }

  public class: string = "fa fa-eye icon-pos";
  showPassword() {
    var x = <HTMLInputElement>document.getElementById("password");
    if (x.type === "password") {
      x.type = "text";
      this.class = "fa fa-eye-slash icon-pos";
    } else {
      x.type = "password";
      this.class = "fa fa-eye icon-pos";
    }
  }
}

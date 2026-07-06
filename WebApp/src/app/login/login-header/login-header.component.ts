import { Component, Input, OnInit } from "@angular/core";
import { DomSanitizer } from "@angular/platform-browser";
import { Subscription } from "rxjs";
import { SystemConstants } from "../../core/common/system.constants";
import { DataService } from "../../core/services/data.service";

@Component({
  selector: "app-login-header",
  templateUrl: "./login-header.component.html",
  styleUrls: ["./login-header.component.css"],
})
export class LoginHeaderComponent implements OnInit {
  busy: Subscription;
  constructor() {}

  ngOnInit() {}

  @Input() headerOffice: any;
  @Input() headerName: any;
  @Input() headerTenTiengAnh: any;
  @Input() logo: any;
  @Input() BGHeader: any;
}

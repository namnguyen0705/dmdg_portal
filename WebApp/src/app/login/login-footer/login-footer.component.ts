import { Component, Input, OnInit } from "@angular/core";
import { Subscription } from "rxjs";

@Component({
  selector: "app-login-footer",
  templateUrl: "./login-footer.component.html",
  styleUrls: ["./login-footer.component.css"],
})
export class LoginFooterComponent implements OnInit {
  busy: Subscription;
  constructor() {}

  ngOnInit() {}

  @Input() footer: any;
  @Input() BGFooter: any;
}

import { Component, OnInit } from "@angular/core";

@Component({
  selector: "app-usermail",
  templateUrl: "./usermail.component.html",
  styleUrls: ["./usermail.component.css"],
})
export class UsermailComponent implements OnInit {
  public idMail: any;
  constructor() {}

  ngOnInit() {}

  getIdMail(event) {
    this.idMail = event;
  }
}

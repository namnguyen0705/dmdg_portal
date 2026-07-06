import { DataService } from "./../../../../core/services/data.service";
import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  OnInit,
  Output,
} from "@angular/core";
import { Subscription } from "rxjs";
import { SystemConstants } from "../../../../core/common/system.constants";

@Component({
  selector: "app-sendmailhistory",
  templateUrl: "./sendmailhistory.component.html",
  styleUrls: ["./sendmailhistory.component.css"],
})
export class SendmailhistoryComponent implements OnInit {
  @Input() idMail: any;
  public busy: Subscription;
  public maxSize: number = SystemConstants.pageDisplay;
  public pageIndex: number = SystemConstants.pageIndex;
  public pageSize: number = SystemConstants.pageSize;
  public totalRow: number = 0;
  public listUserHistory: any[] = [];

  constructor(private _dataService: DataService) {}

  ngOnInit() {}

  ngOnChanges() {
    if (this.idMail != null) {
      this.getListHistory();
    }
  }

  pageChanged(event: any): void {
    this.pageIndex = event.page;
  }

  getListHistory() {
    this.busy = this._dataService
      .get("/api/portalsendemailuser/getlisthistory?id=" + this.idMail)
      .subscribe((response: any) => {
        this.listUserHistory = response;
      });
  }
}

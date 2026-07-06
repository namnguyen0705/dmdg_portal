import { AuthenService } from "../../core/services/authen.service";
import { Routes, RouterModule } from "@angular/router";
import { NgModule } from "@angular/core";
import { CommonModule } from "@angular/common";
import { UtilityService } from "../../core/services/utility.service";
import { DataService } from "../../core/services/data.service";
import { NotificationService } from "../../core/services/notification.service";
import { FormsModule } from "@angular/forms";
import { TabsModule } from "ngx-bootstrap/tabs";
import { BusyModule } from "angular2-busy";
import { SelectService } from "../../core/services/common/select.service";
import { congthongtinRoutes } from "./congthongtin.router";

@NgModule({
  imports: [CommonModule,
    RouterModule.forChild(congthongtinRoutes),
    BusyModule
  ],
  providers: [
    AuthenService,
    UtilityService,
    DataService,
    NotificationService,
    SelectService,
  ],
  declarations: [],
})
export class CongthongtinModule { }

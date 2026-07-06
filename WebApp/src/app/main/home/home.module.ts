import { AuthenService } from "../../core/services/authen.service";
import { Routes, RouterModule } from "@angular/router";
import { NgModule } from "@angular/core";
import { CommonModule } from "@angular/common";
import { HomeComponent } from "./home.component";
import { UtilityService } from "../../core/services/utility.service";
import { DataService } from "../../core/services/data.service";
import { NotificationService } from "../../core/services/notification.service";
import { FormsModule } from "@angular/forms";
import { TabsModule } from "ngx-bootstrap/tabs";
import { BusyModule } from "angular2-busy";
import { SelectService } from "../../core/services/common/select.service";

export const routes: Routes = [{ path: "", component: HomeComponent }];

@NgModule({
  imports: [CommonModule, RouterModule.forChild(routes), BusyModule],
  providers: [
    AuthenService,
    UtilityService,
    DataService,
    NotificationService,
    SelectService,
  ],
  declarations: [HomeComponent],
})
export class HomeModule {}

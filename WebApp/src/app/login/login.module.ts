import { UtilityService } from "./../core/services/utility.service";
import { DataService } from "./../core/services/data.service";
import { NgModule } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { CommonModule } from "@angular/common";
import { LoginComponent } from "./login.component";
import { Routes, RouterModule } from "@angular/router";
import { AuthenService } from "../core/services/authen.service";
import { NotificationService } from "../core/services/notification.service";
import { BusyModule } from "angular2-busy";
import { FocusModule } from "../core/common/forcus.module";
import { LoginHeaderComponent } from "./login-header/login-header.component";
import { LoginFooterComponent } from "./login-footer/login-footer.component";

export const routes: Routes = [{ path: "", component: LoginComponent }];

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    BusyModule,
    FocusModule,
    RouterModule.forChild(routes),
  ],
  providers: [AuthenService, NotificationService, DataService, UtilityService],
  declarations: [LoginComponent, LoginHeaderComponent, LoginFooterComponent],
})
export class LoginModule {}

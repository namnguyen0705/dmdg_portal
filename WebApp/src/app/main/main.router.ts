import { Routes } from "@angular/router";
import { MainComponent } from "./main.component";

export const mainRoutes: Routes = [
  {
    path: "",
    component: MainComponent,
    children: [
      { path: "", redirectTo: "home", pathMatch: "full" },
      { path: "home", loadChildren: "./home/home.module#HomeModule" },
      { path: "system", loadChildren: "./system/system.module#SystemModule" },
      { path: "congthongtin", loadChildren: "./congthongtin/congthongtin.module#CongthongtinModule" },
      { path: "qldx", loadChildren: "./quanlydexuat/quan-ly-de-xuat.module#QuanLyDeXuatModule" },
      { path: "csdl", loadChildren: "./congbo/csdl-congbo.module#CSDLCONGBOModule" },
      { path: "giathitruong", loadChildren: "./giathitruongs/giathitruongs.module#GiaThiTruongsModule" },
      { path: "diendan", loadChildren: "./diendan/diendan.module#DiendanModule" }
    ],
  },
];

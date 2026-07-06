import { Routes } from "@angular/router";

export const congthongtinRoutes: Routes = [
  { path: "", redirectTo: "post", pathMatch: "full" },
  { path: "utility", loadChildren: "../utility/utility.module#UtilityModule" },
  { path: "post", loadChildren: "../post/post.module#PostModule" },
  { path: "document", loadChildren: "../document/document.module#DocumentModule" },
  { path: "comment", loadChildren: "../comment/comment.module#CommentModule" },
  { path: "huongdan", loadChildren: "../huongdan/huongdan.module#HuongdanModule" }
];

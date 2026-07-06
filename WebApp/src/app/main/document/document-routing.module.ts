import { NgModule } from "@angular/core";
import { Routes, RouterModule } from "@angular/router";
import { DocumentlistComponent } from "./documentlist/documentlist.component";
import { DocumentcategoryComponent } from "./documentcategory/documentcategory.component";
import { CoquanbanhanhComponent } from "./coquanbanhanh/coquanbanhanh.component";

const routes: Routes = [
  { path: "", redirectTo: "documentlist" },
  { path: "documentlist", component: DocumentlistComponent },
  { path: "documentcategory", component: DocumentcategoryComponent },
  { path: "coquanbanhanh", component: CoquanbanhanhComponent },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class DocumentRoutingModule {}

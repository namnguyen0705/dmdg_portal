import { UsermailComponent } from "./usermail/usermail.component";
import { Routes, RouterModule } from "@angular/router";
import { FeedbackComponent } from "./feedback/feedback.component";
import { FooterComponent } from "./footer/footer.component";
import { SlideComponent } from "./slide/slide.component";
import { ContactDetailComponent } from "./contactdetail/contactdetail.component";
import { PageComponent } from "./page/page.component";
import { LinkwebComponent } from "./linkweb/linkweb.component";
import { LibraryComponent } from "./library/library.component";
import { ReceiveComponent } from "./receive/receive.component";
import { ReceiveEmailComponent } from "./receiveemail/receiveemail.component";
import { ContactComponent } from "./contact/contact.component";
import { MenuComponent } from "./menu/menu.component";
import { PagephanmemComponent } from "./pagephanmem/pagephanmem.component";
import { QuanlyfileComponent } from "./quanlyfile/quanlyfile.component";

const routes: Routes = [
  { path: "", redirectTo: "feedback", pathMatch: "full" },
  { path: "feedback", component: FeedbackComponent },
  { path: "footer", component: FooterComponent },
  { path: "slide", component: SlideComponent },
  { path: "contactdetail", component: ContactDetailComponent },
  { path: "page", component: PageComponent },
  { path: "linkweb", component: LinkwebComponent },
  { path: "library", component: LibraryComponent },
  { path: "receive", component: ReceiveComponent },
  { path: "receiveemail", component: ReceiveEmailComponent },
  { path: "contact", component: ContactComponent },
  { path: "menu", component: MenuComponent },
  { path: "pagephanmem", component: PagephanmemComponent },
  { path: "quanlyfile", component: QuanlyfileComponent },
  { path: "sendmailuser", component: UsermailComponent },
];
export const UtilityRouter = RouterModule.forChild(routes);

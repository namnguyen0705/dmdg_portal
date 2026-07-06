import { Routes, RouterModule } from '@angular/router';
import { PostCategoryComponent } from './post-category/post-category.component';
import { PostListComponent } from './post-list/post-list.component';

const routes: Routes = [
    { path: '', redirectTo: 'postlist', pathMatch: 'full' },
    { path: 'postlist', component: PostListComponent },
    { path: 'postcategory', component: PostCategoryComponent }
];
export const PostRouter = RouterModule.forChild(routes);
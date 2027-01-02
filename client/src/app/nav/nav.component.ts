import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AccountService } from '../_services/account.service';
import { BsDropdownModule } from 'ngx-bootstrap/dropdown';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { Notifications } from '../notifications';
import { HasRoleDirective } from '../_directives/has-role.directive';


@Component({
  selector: 'app-nav',
  imports: [FormsModule,BsDropdownModule,RouterLink,RouterLinkActive,HasRoleDirective],
  templateUrl: './nav.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './nav.component.css'
})
export class NavComponent {
model: any = {};
 accountService = inject(AccountService);
private router = inject(Router)
private notifications = inject(Notifications);
login(){
  this.accountService.login(this.model).subscribe({
    next: () =>{
      this.router.navigateByUrl('/members')
   
    },
    error: response => {
      // The interceptor already reports the status. Only add a textual login reason.
      const reason = response?.error;
      if (typeof reason === 'string' && reason.trim()) this.notifications.error(reason);
    }
  })
}

logout(){
  this.accountService.logout();
  this.router.navigateByUrl('/')
}

}

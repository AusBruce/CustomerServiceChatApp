import { inject } from '@angular/core';
import { CanActivateFn } from '@angular/router';
import { AccountService } from '../_services/account.service';
import { Notifications } from '../notifications';



export const adminGuard: CanActivateFn = (route, state) => {


  
  const accountService = inject(AccountService);
  
  const notifications = inject(Notifications);
  
  if (accountService.roles().includes('Admin') || accountService.roles().includes('Moderator')) {
    return true;
  } else {
    notifications.error('You cannot enter this area');
    return false;
  }
};
import { HTTP_INTERCEPTORS, HttpClient, provideHttpClient, withInterceptorsFromDi } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Subject } from 'rxjs';
import { vi } from 'vitest';
import { AuthenticationService } from '../authentication/services/authentication.service';
import { AuthenticationInterceptor } from './authentication.interceptor';

describe('AuthenticationInterceptor', () => {
  let http: HttpClient;
  let backend: HttpTestingController;
  const service = {
    getToken: () => 'token',
    onUserUnauthorized: new Subject<string>(),
    notifyForbidden: vi.fn()
  };

  beforeEach(() => {
    service.notifyForbidden.mockClear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptorsFromDi()),
        provideHttpClientTesting(),
        { provide: AuthenticationService, useValue: service },
        { provide: HTTP_INTERCEPTORS, useClass: AuthenticationInterceptor, multi: true }
      ]
    });
    http = TestBed.inject(HttpClient);
    backend = TestBed.inject(HttpTestingController);
  });

  it('sends the token', () => {
    http.get('/x').subscribe();
    expect(backend.expectOne('/x').request.headers.get('Authorization')).toBe('token');
  });

  it('asks for a new login on 401', () => {
    const unauthorized = vi.fn();
    const subscription = service.onUserUnauthorized.subscribe(unauthorized);
    http.get('/x').subscribe();
    backend.expectOne('/x').flush(null, { status: 401, statusText: 'Unauthorized' });
    subscription.unsubscribe();

    expect(unauthorized).toHaveBeenCalledTimes(1);
    expect(service.notifyForbidden).not.toHaveBeenCalled();
  });

  it('keeps the session and reports the error on 403', () => {
    const unauthorized = vi.fn();
    const error = vi.fn();
    const subscription = service.onUserUnauthorized.subscribe(unauthorized);
    http.get('/x').subscribe({ error });
    backend.expectOne('/x').flush(null, { status: 403, statusText: 'Forbidden' });
    subscription.unsubscribe();

    expect(service.notifyForbidden).toHaveBeenCalledTimes(1);
    expect(error).toHaveBeenCalledTimes(1);
    expect(unauthorized).not.toHaveBeenCalled();
  });
});

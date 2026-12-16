import { Component, signal } from '@angular/core';
import { ReactiveFormsModule, FormControl, FormGroup } from '@angular/forms';
import { bootstrapApplication } from '@angular/platform-browser';

@Component({
  selector: 'app-root',
  imports: [ReactiveFormsModule],
  template: `
    <main>
      <small>ENGINEERING PREVIEW &nbsp; / &nbsp; 01</small>
      <h1>DataBridge</h1>
      <p>Compare two ordered sets of synthetic row keys.</p>
      <section>Source 1, 3, 5 · Target 2, 3, 5</section>
      <button (click)="run()" [disabled]="busy()">{{ busy() ? 'Running…' : 'Run sample' }}</button>
      <div aria-live="polite">@for (row of rows(); track row) { <p>{{ row }}</p> }</div>
    <h2>Check a connection draft</h2>
      <p>This check validates fields only. Save and SQL connection testing follow later.</p>
      <form [formGroup]="draft" (ngSubmit)="validateDraft()">
        <label>Provider <select formControlName="provider"><option>SqlServer</option><option>AzureSql</option></select></label>
        <label>Host <input formControlName="host" maxlength="253"></label>
        <label>Port <input formControlName="port" type="number" min="1" max="65535"></label>
        <label>Database <input formControlName="database" maxlength="128"></label>
        <label>Authentication <select formControlName="authentication"><option>SqlPassword</option><option>Windows</option><option>Entra</option></select></label>
        <label>Secret reference <input formControlName="secretRef" maxlength="128" placeholder="local/demo-reader"></label>
        <button type="submit" [disabled]="checking()">Check draft</button>
      </form>
      <div role="status" aria-live="polite">{{ validation() }}</div>
    </main>`,
  styles: `
    :host {display:block; min-height:96vh; background:#eef4f6; padding:8vw; box-sizing:border-box}
    main {max-width:660px; margin:auto; padding:6%; background:white; color:#132d46; font:17px/1.65 system-ui}
    small {letter-spacing:2px; color:#006e69; font-weight:700}
    h1 {font-size:clamp(24px,5vw,44px); line-height:1.1}
    section {border-left:4px solid #02867b; padding:14px; background:#edf8f6}
    label {display:block;margin:12px 0} input,select {display:block;padding:8px;width:100%;box-sizing:border-box}
    button {margin:22px 0; background:#153654; color:white; border:none; padding:14px 24px; cursor:pointer}
  `
})
class App {
  readonly busy = signal(false);
  readonly rows = signal<string[]>([]);

  readonly checking = signal(false);
  readonly validation = signal('');
  readonly draft = new FormGroup({
    provider: new FormControl('SqlServer', {nonNullable: true}),
    host: new FormControl('', {nonNullable: true}),
    port: new FormControl(1433, {nonNullable: true}),
    database: new FormControl('', {nonNullable: true}),
    authentication: new FormControl('SqlPassword', {nonNullable: true}),
    secretRef: new FormControl('', {nonNullable: true})
  });

  async validateDraft() {
    if (this.checking()) return;
    this.checking.set(true);
    this.validation.set('Checking…');
    try {
      const draft = this.draft.getRawValue();
      const response = await fetch('/api/v1/connection-drafts/validate', {
        method: 'POST', headers: {'Content-Type': 'application/json'},
        body: JSON.stringify({...draft, secretRef: draft.secretRef || null})
      });
      if (response.ok) this.validation.set('Draft fields are valid. No connection was opened or saved.');
      else if (response.status === 422) {
        const problem = await response.json() as {errors: Record<string, string[]>};
        this.validation.set(Object.values(problem.errors).flat().join(' '));
      } else this.validation.set('The draft could not be checked. Please retry.');
    } catch {
      this.validation.set('Service unavailable. Your draft has been kept for retry.');
    } finally {
      this.checking.set(false);
    }
  }

  async run() {
    this.busy.set(true);
    try {
      const response = await fetch('/api/v1/demo');
      if (!response.ok) throw new Error();
      this.rows.set((await response.json()).results);
    } catch {
      this.rows.set(['Sample unavailable. Check that the local API is running.']);
    } finally {
      this.busy.set(false);
    }
  }
}

bootstrapApplication(App).catch(console.error);

# InvoiceFlow-front

Invoice Approval System - Vue 3 frontend application for determining invoice approvers based on amount and vendor preferences.

## Features

- **Invoice Form**: Input invoice amount and select preferred vendor option
- **Approver Workflow**: Display required approvers based on API response
- **Form Validation**: Client-side validation for amount (required, > 0)
- **Responsive Design**: Mobile-friendly layout
- **Unit Tests**: Vitest test suite for components and services
- **E2E Tests**: Playwright tests with visual screenshots

## Setup

### Prerequisites

- Node.js 18+
- Backend API running on `http://localhost:5268`

### Installation

**Recommended for development** - Use `npm ci` to install exact versions from `package-lock.json`:

```sh
npm ci
```

This ensures consistent dependencies across all environments and is the preferred method for team development.

Alternatively, for fresh installations:

```sh
npm install
```

**Note**: `npm ci` is recommended because it:

- Installs exact versions from `package-lock.json`
- Prevents automatic package updates
- Ensures reproducible builds across different machines
- Fails if `package-lock.json` is missing (helps catch issues early)

### Environment Configuration

Create `.env` file in root directory:

```env
VITE_API_BASE_URL=http://localhost:5268
```

**Important**: The backend API must be running on port 5268 to avoid CORS errors during development.

## Development

### Start Dev Server

```sh
npm run dev
```

Runs on `http://localhost:5173`

### Build for Production

```sh
npm run build
```

## Testing

### Unit Tests with Vitest

```sh
npm run test:unit
```

Tests located in `src/**/*.spec.ts`. Covers:

- Service layer (invoiceService)
- Component rendering and validation
- User interactions

### E2E Tests with Playwright

**First time setup** (install browsers):

```sh
npx playwright install
```

**Run all e2e tests**:

```sh
npm run test:e2e
```

**Common commands**:

```sh
# Run specific test file
npm run test:e2e -- e2e/vue.spec.ts

# Run in debug mode
npm run test:e2e -- --debug

# View HTML report
npx playwright show-report
```

**Tests** (`e2e/vue.spec.ts`):

- Complete flow: Fill form → Get approvers → Clear
- Validation: Negative amounts trigger error
- Preferred vendor: No approvers when amount < 1000 with vendor flag

Screenshots are captured at key steps in `test-results/` directory.

### Lint

```sh
npm run lint
```

## Architecture

- **src/services/invoiceService.ts**: API client with typed requests/responses
- **src/components/InvoiceForm.vue**: Form input component
- **src/components/ApprovalWorkflow.vue**: Approvers display component
- **src/views/HomeView.vue**: Main container with state management
- **src/router/index.ts**: Vue Router configuration

## Troubleshooting

**CORS Error**: Ensure backend API is running on `http://localhost:5268` and `VITE_API_BASE_URL` env variable is set correctly.

**Test Failures**: Clear `node_modules` and reinstall:

```sh
rm -r node_modules
npm install
```

## Tech Stack

- Vue 3 (Composition API)
- TypeScript (strict mode)
- Vite (build tool)
- Axios (HTTP client)
- Vitest (unit testing)
- Playwright (e2e testing)

import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { App } from './App.tsx'
import { QueryProvider } from './providers/query-provider.tsx'
import { MsalClientProvider } from './providers/msal-provider.tsx'
import { ThemeProvider } from './providers/theme-provider.tsx'
import { PrimeReactProvider } from 'primereact/api';

createRoot(document.getElementById('root')!).render(
	<StrictMode>
		<ThemeProvider>
			<MsalClientProvider>
				<PrimeReactProvider>
					<QueryProvider>
						<App />
					</QueryProvider>
				</PrimeReactProvider>
			</MsalClientProvider>
		</ThemeProvider>
	</StrictMode>,
)

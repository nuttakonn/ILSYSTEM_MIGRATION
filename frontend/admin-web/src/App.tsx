import { useState } from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { ProvinceContainer } from './features/master-data/provinces';
import { CustomerContainer } from './features/customers';
import { LoanIntakeStepper } from './features/loans';
import { ApprovalQueue } from './features/approvals';
import { DisbursementPanel } from './features/financial';
import { RepaymentPanel } from './features/servicing';

const queryClient = new QueryClient();

function App() {
  const [currentView, setCurrentView] = useState<'provinces' | 'customers' | 'loans' | 'approvals' | 'disbursement' | 'servicing'>('loans');

  const getTitle = () => {
    switch (currentView) {
      case 'customers': return 'Customer Management';
      case 'provinces': return 'Province Master Data';
      case 'loans': return 'Loan Origination';
      case 'approvals': return 'Approval Queue';
      case 'disbursement': return 'Loan Disbursement';
      case 'servicing': return 'Loan Servicing';
      default: return 'ILSystem Admin';
    }
  };

  return (
    <QueryClientProvider client={queryClient}>
      <div className="min-h-screen bg-gray-100 flex">
        {/* Sidebar */}
        <aside className="w-64 bg-slate-900 text-white flex flex-col">
          <div className="p-4 text-xl font-bold border-b border-slate-800">
            ILSystem Admin
          </div>
          <nav className="flex-1 p-4 space-y-2">
            <button
              onClick={() => setCurrentView('loans')}
              className={`w-full text-left px-4 py-2 rounded ${currentView === 'loans' ? 'bg-blue-600' : 'hover:bg-slate-800'}`}
            >
              Loan Origination
            </button>
            <button
              onClick={() => setCurrentView('approvals')}
              className={`w-full text-left px-4 py-2 rounded ${currentView === 'approvals' ? 'bg-blue-600' : 'hover:bg-slate-800'}`}
            >
              Approval Queue
            </button>
            <button
              onClick={() => setCurrentView('disbursement')}
              className={`w-full text-left px-4 py-2 rounded ${currentView === 'disbursement' ? 'bg-blue-600' : 'hover:bg-slate-800'}`}
            >
              Disbursement
            </button>
            <button
              onClick={() => setCurrentView('servicing')}
              className={`w-full text-left px-4 py-2 rounded ${currentView === 'servicing' ? 'bg-blue-600' : 'hover:bg-slate-800'}`}
            >
              Servicing
            </button>
            <button
              onClick={() => setCurrentView('customers')}
              className={`w-full text-left px-4 py-2 rounded ${currentView === 'customers' ? 'bg-blue-600' : 'hover:bg-slate-800'}`}
            >
              Customers
            </button>
            <button
              onClick={() => setCurrentView('provinces')}
              className={`w-full text-left px-4 py-2 rounded ${currentView === 'provinces' ? 'bg-blue-600' : 'hover:bg-slate-800'}`}
            >
              Provinces Master
            </button>
          </nav>
        </aside>

        {/* Main Content */}
        <main className="flex-1 overflow-auto">
          <header className="bg-white shadow px-6 py-4">
            <h1 className="text-xl font-semibold text-gray-800">
              {getTitle()}
            </h1>
          </header>
          
          <div className="container mx-auto p-6">
            {currentView === 'customers' && <CustomerContainer />}
            {currentView === 'provinces' && <ProvinceContainer />}
            {currentView === 'loans' && <LoanIntakeStepper />}
            {currentView === 'approvals' && <ApprovalQueue />}
            {currentView === 'disbursement' && <DisbursementPanel loanId={1} />}
            {currentView === 'servicing' && <RepaymentPanel loanId={1} />}
          </div>
        </main>
      </div>
    </QueryClientProvider>
  );
}

export default App;

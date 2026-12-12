import { SuppliersPage } from './pages/SuppliersPage';
import { Navigate, Route, Routes } from 'react-router-dom';
import { AppLayout } from './components/AppLayout';
import { RequireAuth } from './components/RequireAuth';
import { LoginPage } from './auth/LoginPage';
import { ItemsPage } from './pages/ItemsPage';
import { ItemFormPage } from './pages/ItemFormPage';
import { ItemStockPage } from './pages/ItemStockPage';
import { InventoryPage } from './pages/InventoryPage';
import { PosPage } from './pages/PosPage';
import { SalesHistoryPage } from './pages/SalesHistoryPage';
import { DashboardPage } from './pages/DashboardPage';
import { CustomersPage } from './pages/CustomersPage';
import { CustomerAccountPage } from './pages/CustomerAccountPage';
import { CustomerFormPage } from './pages/CustomerFormPage';
import { PurchasesPage } from './pages/PurchasesPage';
import { PrescriptionsPage } from './pages/PrescriptionsPage';
import { UsersPage } from './pages/UsersPage';
import { ReturnsPage } from './pages/ReturnsPage';
import { SettingsPage } from './pages/SettingsPage';
import { ShiftPage } from './pages/ShiftPage';
import { ReportsPage } from './pages/ReportsPage';
import { AuditPage } from './pages/AuditPage';
import { HerbsPage } from './pages/HerbsPage';
import { MedicationPlansPage } from './pages/MedicationPlansPage';
import { TradeInsPage } from './pages/TradeInsPage';
export function App() {
    return (<Routes>
      <Route path="/login" element={<LoginPage />}/>

      <Route element={<RequireAuth />}>
        <Route element={<AppLayout />}>
          <Route path="/dashboard" element={<DashboardPage />}/>
          <Route path="/items" element={<ItemsPage />}/>
          <Route path="/items/new" element={<ItemFormPage />}/>
          <Route path="/items/:id/edit" element={<ItemFormPage />}/>
          <Route path="/items/:id/stock" element={<ItemStockPage />}/>
          <Route path="/inventory" element={<InventoryPage />}/>
          <Route path="/pos" element={<PosPage />}/>
          <Route path="/sales" element={<SalesHistoryPage />}/>
          <Route path="/prescriptions" element={<PrescriptionsPage />}/>
          <Route path="/customers" element={<CustomersPage />}/>
          <Route path="/customers/new" element={<CustomerFormPage />}/>
          <Route path="/customers/:id" element={<CustomerFormPage />}/>
          <Route path="/customers/:id/account" element={<CustomerAccountPage />}/>
          <Route path="/suppliers" element={<SuppliersPage />}/>
          <Route path="/purchases" element={<PurchasesPage />}/>
          <Route path="/returns" element={<ReturnsPage />}/>
          <Route path="/shift" element={<ShiftPage />}/>
          <Route path="/reports" element={<ReportsPage />}/>
          <Route path="/audit" element={<AuditPage />}/>
          <Route path="/settings" element={<SettingsPage />}/>
          <Route path="/herbs" element={<HerbsPage />}/>
          <Route path="/plans" element={<MedicationPlansPage />}/>
          <Route path="/trade-ins" element={<TradeInsPage />}/>
          {/* Developer-only. Deliberately not in the sidebar: reach it by URL. */}
          <Route path="/users" element={<UsersPage />}/>
        </Route>
      </Route>

      <Route path="/" element={<Navigate to="/dashboard" replace/>}/>
      <Route path="*" element={<Navigate to="/dashboard" replace/>}/>
    </Routes>);
}

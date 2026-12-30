import { Outlet } from "react-router-dom";
import Navbar from "./Navbar";
import Sidebar from "./Sidebar";
import { useState } from "react";

const AppLayout = () => {
    const [isMobileMenuOpen, setIsMobileMenuOpen] = useState(false);
    return (
        <div className="app">
            <Navbar onMenuClick={() => setIsMobileMenuOpen(true)}/>
            
            <div className="page-layout">
                <Sidebar isMobileMenuOpen={isMobileMenuOpen} onClose={() => setIsMobileMenuOpen(false)}/>
                {isMobileMenuOpen && (
                    <div className="mobile-sidebar-overlay" onClick={() => setIsMobileMenuOpen(false)}/>      
                )}
                <main className="main-content">
                    <Outlet />
                </main>
            </div>
        </div>
    )
}

export default AppLayout
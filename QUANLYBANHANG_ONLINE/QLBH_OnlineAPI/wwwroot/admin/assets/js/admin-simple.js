// Admin Dashboard JavaScript - SIMPLIFIED VERSION
const API_BASE = window.location.origin;
let authToken = localStorage.getItem('adminToken');
let currentUser = JSON.parse(localStorage.getItem('adminUser') || '{}');

// Initialize
document.addEventListener('DOMContentLoaded', function() {
    console.log('Admin JS loaded');
    console.log('Token:', authToken);
    console.log('User:', currentUser);
    
    checkAuth();
    loadUserInfo();
    showSection('dashboard');
});

// Authentication
function checkAuth() {
    if (!authToken) {
        console.log('No token, redirecting to login');
        window.location.href = 'login.html';
        return;
    }
    
    // Kiểm tra quyền admin
    if (!isAdmin()) {
        alert('Bạn không có quyền truy cập vào khu vực admin!');
        logout();
        return;
    }
    
    console.log('Auth OK');
}

function isAdmin() {
    return currentUser.username === 'admin' || 
           currentUser.role === 'Admin' || 
           currentUser.type === 'Admin';
}

function loadUserInfo() {
    if (currentUser.fullName) {
        document.getElementById('admin-name').textContent = currentUser.fullName;
    } else {
        document.getElementById('admin-name').textContent = currentUser.username || 'Admin';
    }
}

function logout() {
    localStorage.removeItem('adminToken');
    localStorage.removeItem('adminUser');
    window.location.href = 'login.html';
}

// Navigation
function showSection(sectionName) {
    console.log('Show section:', sectionName);
    
    // Hide all sections
    const sections = document.querySelectorAll('.content-section');
    sections.forEach(section => section.style.display = 'none');
    
    // Show selected section
    const selectedSection = document.getElementById(sectionName + '-section');
    if (selectedSection) {
        selectedSection.style.display = 'block';
    }
    
    // Update active menu
    document.querySelectorAll('.sidebar-menu a').forEach(link => {
        link.classList.remove('active');
    });
    const activeLink = document.querySelector(`[onclick="showSection('${sectionName}')"]`);
    if (activeLink) {
        activeLink.classList.add('active');
    }
    
    // Load data for section
    switch(sectionName) {
        case 'dashboard':
            loadDashboard();
            break;
        case 'products':
            loadProducts();
            break;
        case 'customers':
            loadCustomers();
            break;
        case 'orders':
            loadOrders();
            break;
        case 'categories':
            loadCategories();
            break;
    }
}

// API Helper - SIMPLIFIED
async function apiCall(endpoint, options = {}) {
    console.log('API Call:', endpoint);
    
    const defaultOptions = {
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${authToken}`
        }
    };

    try {
        const response = await fetch(`${API_BASE}${endpoint}`, {
            ...defaultOptions,
            ...options,
            headers: { ...defaultOptions.headers, ...options.headers }
        });

        console.log('Response status:', response.status);

        if (response.status === 401) {
            console.log('Unauthorized, logging out');
            logout();
            return;
        }

        if (!response.ok) {
            const errorText = await response.text();
            console.error('API Error:', errorText);
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const data = await response.json();
        console.log('Response data:', data);
        return data;
    } catch (error) {
        console.error('API call error:', error);
        showAlert('Lỗi kết nối API: ' + error.message, 'danger');
        throw error;
    }
}

// Dashboard Functions
async function loadDashboard() {
    console.log('Loading dashboard...');
    try {
        showLoading();
        
        // Gọi Admin API Dashboard
        const dashboard = await apiCall('/api/Admin/Dashboard');
        console.log('Dashboard data:', dashboard);
        
        // Update stats
        document.getElementById('total-products').textContent = dashboard.totalProducts || 0;
        document.getElementById('total-customers').textContent = dashboard.totalCustomers || 0;
        document.getElementById('total-orders').textContent = dashboard.totalOrders || 0;
        document.getElementById('total-revenue').textContent = formatCurrency(dashboard.totalRevenue || 0);
        
        // Load recent orders if available
        if (dashboard.recentOrders && dashboard.recentOrders.length > 0) {
            const tbody = document.getElementById('recent-orders');
            if (tbody) {
                tbody.innerHTML = dashboard.recentOrders.slice(0, 5).map(order => `
                    <tr>
                        <td>#${order.orderId || order.mahoadon}</td>
                        <td>${order.customerName || 'N/A'}</td>
                        <td>${new Date(order.orderDate || order.ngay).toLocaleDateString('vi-VN')}</td>
                        <td>${formatCurrency(order.totalAmount || order.tongtien || 0)}</td>
                        <td>
                            <button class="btn btn-sm btn-outline-info" onclick="alert('View order: ${order.orderId || order.mahoadon}')">
                                <i class="fas fa-eye"></i>
                            </button>
                        </td>
                    </tr>
                `).join('');
            }
        }
        
        hideLoading();
        console.log('Dashboard loaded successfully!');
    } catch (error) {
        console.error('Error loading dashboard:', error);
        hideLoading();
        showAlert('Không thể tải dashboard: ' + error.message, 'danger');
    }
}

// Products Functions
async function loadProducts() {
    console.log('Loading products...');
    try {
        showLoading();
        
        // Gọi Admin API Products
        const response = await apiCall('/api/Admin/Products');
        const products = response.products || response || [];
        console.log('Products loaded:', products.length);
        
        const tbody = document.getElementById('products-table');
        if (!tbody) {
            console.error('products-table not found');
            return;
        }
        
        tbody.innerHTML = products.map(product => `
            <tr>
                <td>${product.productId || product.masanpham}</td>
                <td>${product.productName || product.tensanpham || 'N/A'}</td>
                <td>${product.categoryName || product.madanhmucNavigation?.tendanhmuc || 'N/A'}</td>
                <td>${formatCurrency(product.price || product.dongia || 0)}</td>
                <td>
                    <span class="badge ${(product.stock || product.soluong || 0) > 10 ? 'bg-success' : (product.stock || product.soluong || 0) > 0 ? 'bg-warning' : 'bg-danger'}">
                        ${product.stock || product.soluong || 0}
                    </span>
                </td>
                <td>
                    <button class="btn btn-sm btn-outline-primary me-1" onclick="alert('Edit: ${product.productId || product.masanpham}')">
                        <i class="fas fa-edit"></i>
                    </button>
                    <button class="btn btn-sm btn-outline-danger" onclick="alert('Delete: ${product.productId || product.masanpham}')">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
            </tr>
        `).join('');
        
        hideLoading();
        console.log('Products loaded:', products.length);
    } catch (error) {
        console.error('Error loading products:', error);
        hideLoading();
        showAlert('Không thể tải sản phẩm: ' + error.message, 'danger');
    }
}

// Customers Functions
async function loadCustomers() {
    console.log('Loading customers...');
    try {
        showLoading();
        
        // Gọi Admin API Customers
        const response = await apiCall('/api/Admin/Customers');
        const customers = response.customers || response || [];
        console.log('Customers loaded:', customers.length);
        
        const tbody = document.getElementById('customers-table');
        if (!tbody) {
            console.error('customers-table not found');
            return;
        }
        
        tbody.innerHTML = customers.map(customer => `
            <tr>
                <td>${customer.customerId || customer.makhachhang}</td>
                <td>${customer.fullName || customer.hoten || 'N/A'}</td>
                <td>${customer.email || 'N/A'}</td>
                <td>${customer.username || customer.taikhoan || 'N/A'}</td>
                <td>
                    <span class="badge ${(customer.gender || customer.gioitinh) === 'Nam' ? 'bg-primary' : 'bg-info'}">
                        ${customer.gender || customer.gioitinh || 'N/A'}
                    </span>
                </td>
                <td>
                    <button class="btn btn-sm btn-outline-info me-1" onclick="alert('View: ${customer.customerId || customer.makhachhang}')">
                        <i class="fas fa-eye"></i>
                    </button>
                    <button class="btn btn-sm btn-outline-danger" onclick="alert('Delete: ${customer.customerId || customer.makhachhang}')">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
            </tr>
        `).join('');
        
        hideLoading();
        console.log('Customers loaded:', customers.length);
    } catch (error) {
        console.error('Error loading customers:', error);
        hideLoading();
        showAlert('Không thể tải khách hàng: ' + error.message, 'danger');
    }
}

// Orders Functions
async function loadOrders() {
    console.log('Loading orders...');
    try {
        showLoading();
        
        // Gọi Admin API Orders
        const response = await apiCall('/api/Admin/Orders');
        const orders = response.orders || response || [];
        console.log('Orders loaded:', orders.length);
        
        const tbody = document.getElementById('orders-table');
        if (!tbody) {
            console.error('orders-table not found');
            return;
        }
        
        tbody.innerHTML = orders.map(order => `
            <tr>
                <td>#${order.orderId || order.mahoadon}</td>
                <td>${order.customerName || order.makhachhangNavigation?.hoten || 'N/A'}</td>
                <td>${new Date(order.orderDate || order.ngay).toLocaleDateString('vi-VN')}</td>
                <td>${formatCurrency(order.totalAmount || order.tongtien || 0)}</td>
                <td>
                    <button class="btn btn-sm btn-outline-info me-1" onclick="alert('View: ${order.orderId || order.mahoadon}')">
                        <i class="fas fa-eye"></i>
                    </button>
                    <button class="btn btn-sm btn-outline-danger" onclick="alert('Delete: ${order.orderId || order.mahoadon}')">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
            </tr>
        `).join('');
        
        hideLoading();
        console.log('Orders loaded:', orders.length);
    } catch (error) {
        console.error('Error loading orders:', error);
        hideLoading();
        showAlert('Không thể tải đơn hàng: ' + error.message, 'danger');
    }
}

// Categories Functions
async function loadCategories() {
    console.log('Loading categories...');
    try {
        showLoading();
        
        // Gọi Admin API Categories
        const categories = await apiCall('/api/Admin/Categories');
        console.log('Categories loaded:', categories.length);
        
        const tbody = document.getElementById('categories-table');
        if (!tbody) {
            console.error('categories-table not found');
            return;
        }
        
        tbody.innerHTML = categories.map(category => `
            <tr>
                <td>${category.categoryId || category.madanhmuc}</td>
                <td>${category.categoryName || category.tendanhmuc || 'N/A'}</td>
                <td>${category.description || category.mota || 'N/A'}</td>
                <td>
                    <button class="btn btn-sm btn-outline-primary me-1" onclick="alert('Edit: ${category.categoryId || category.madanhmuc}')">
                        <i class="fas fa-edit"></i>
                    </button>
                    <button class="btn btn-sm btn-outline-danger" onclick="alert('Delete: ${category.categoryId || category.madanhmuc}')">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
            </tr>
        `).join('');
        
        hideLoading();
        console.log('Categories loaded:', categories.length);
    } catch (error) {
        console.error('Error loading categories:', error);
        hideLoading();
        showAlert('Không thể tải danh mục: ' + error.message, 'danger');
    }
}

// Helper Functions
function showLoading() {
    console.log('Show loading');
    const loading = document.getElementById('loading-overlay');
    if (loading) loading.style.display = 'flex';
}

function hideLoading() {
    console.log('Hide loading');
    const loading = document.getElementById('loading-overlay');
    if (loading) loading.style.display = 'none';
}

function showAlert(message, type = 'info') {
    console.log('Alert:', type, message);
    
    const alertDiv = document.createElement('div');
    alertDiv.className = `alert alert-${type} alert-dismissible fade show position-fixed top-0 end-0 m-3`;
    alertDiv.style.zIndex = '9999';
    alertDiv.innerHTML = `
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    
    document.body.appendChild(alertDiv);
    
    setTimeout(() => {
        alertDiv.remove();
    }, 3000);
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN', { 
        style: 'currency', 
        currency: 'VND' 
    }).format(amount);
}

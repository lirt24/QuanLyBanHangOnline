// Admin Dashboard JavaScript
const API_BASE = window.location.origin;
let authToken = localStorage.getItem('adminToken');
let currentUser = JSON.parse(localStorage.getItem('adminUser') || '{}');

// Initialize
document.addEventListener('DOMContentLoaded', function() {
    checkAuth();
    loadUserInfo();
    showSection('dashboard');
});

// Authentication
function checkAuth() {
    if (!authToken) {
        window.location.href = 'index.html';
        return;
    }
    
    // Kiểm tra quyền admin
    if (!isAdmin()) {
        alert('Bạn không có quyền truy cập vào khu vực admin!');
        logout();
        return;
    }
}

function isAdmin() {
    // Kiểm tra username là admin HOẶC role là Admin
    return currentUser.username === 'admin' || 
           currentUser.role === 'Admin' || 
           currentUser.type === 'Admin';
}

function loadUserInfo() {
    if (currentUser.fullName) {
        document.getElementById('admin-name').textContent = currentUser.fullName;
    }
}

function logout() {
    localStorage.removeItem('adminToken');
    localStorage.removeItem('adminUser');
    window.location.href = 'index.html';
}

// Navigation
function showSection(sectionName) {
    // Hide all sections
    const sections = document.querySelectorAll('.content-section');
    sections.forEach(section => section.style.display = 'none');
    
    // Show selected section
    document.getElementById(sectionName + '-section').style.display = 'block';
    
    // Update active nav
    const navLinks = document.querySelectorAll('.sidebar .nav-link');
    navLinks.forEach(link => link.classList.remove('active'));
    if (event && event.target) {
        event.target.classList.add('active');
    }
    
    // Load section data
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

// API Helper
async function apiCall(endpoint, options = {}) {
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

        if (response.status === 401) {
            logout();
            return;
        }

        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        return await response.json();
    } catch (error) {
        console.error('API call error:', error);
        showAlert('Lỗi kết nối API: ' + error.message, 'danger');
        throw error;
    }
}

// Dashboard Functions
async function loadDashboard() {
    try {
        showLoading();
        
        // Gọi Admin API Dashboard
        const dashboard = await apiCall('/api/Admin/Dashboard');
        
        // Update stats từ dashboard
        document.getElementById('total-products').textContent = dashboard.totalProducts || 0;
        document.getElementById('total-customers').textContent = dashboard.totalCustomers || 0;
        document.getElementById('total-orders').textContent = dashboard.totalOrders || 0;
        document.getElementById('total-revenue').textContent = 
            new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(dashboard.totalRevenue || 0);

        // Load recent orders nếu có
        if (dashboard.recentOrders && dashboard.recentOrders.length > 0) {
            loadRecentOrders(dashboard.recentOrders.slice(0, 5));
        }
        
        hideLoading();
    } catch (error) {
        console.error('Error loading dashboard:', error);
        hideLoading();
        showAlert('Không thể tải dashboard. Vui lòng kiểm tra quyền truy cập.', 'danger');
    }
}

function loadRecentOrders(orders) {
    const tbody = document.getElementById('recent-orders');
    tbody.innerHTML = orders.map(order => `
        <tr>
            <td>#${order.mahoadon}</td>
            <td>${order.makhachhangNavigation?.hoten || 'N/A'}</td>
            <td>${new Date(order.ngay).toLocaleDateString('vi-VN')}</td>
            <td>${formatCurrency(order.tongtien || 0)}</td>
            <td>
                <button class="btn btn-sm btn-outline-info" onclick="viewOrderDetails(${order.mahoadon})">
                    <i class="fas fa-eye"></i>
                </button>
            </td>
        </tr>
    `).join('');
}

// Products Functions
async function loadProducts() {
    try {
        showLoading();
        // Gọi Admin API
        const response = await apiCall('/api/Admin/Products');
        const products = response.products || response || [];
        
        const tbody = document.getElementById('products-table');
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
                    <button class="btn btn-sm btn-outline-primary me-1" onclick="editProduct(${product.productId || product.masanpham})">
                        <i class="fas fa-edit"></i>
                    </button>
                    <button class="btn btn-sm btn-outline-danger" onclick="deleteProduct(${product.productId || product.masanpham})">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
            </tr>
        `).join('');
        
        hideLoading();
    } catch (error) {
        console.error('Error loading products:', error);
        hideLoading();
        showAlert('Không thể tải danh sách sản phẩm', 'danger');
    }
}

// Customers Functions
async function loadCustomers() {
    try {
        showLoading();
        // Gọi Admin API
        const response = await apiCall('/api/Admin/Customers');
        const customers = response.customers || response || [];
        
        const tbody = document.getElementById('customers-table');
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
                    <button class="btn btn-sm btn-outline-info me-1" onclick="viewCustomer(${customer.customerId || customer.makhachhang})">
                        <i class="fas fa-eye"></i>
                    </button>
                    <button class="btn btn-sm btn-outline-danger" onclick="deleteCustomer(${customer.customerId || customer.makhachhang})">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
            </tr>
        `).join('');
        
        hideLoading();
    } catch (error) {
        console.error('Error loading customers:', error);
        hideLoading();
        showAlert('Không thể tải danh sách khách hàng', 'danger');
    }
}

// Orders Functions
async function loadOrders() {
    try {
        showLoading();
        // Gọi Admin API
        const response = await apiCall('/api/Admin/Orders');
        const orders = response.orders || response || [];
        
        const tbody = document.getElementById('orders-table');
        tbody.innerHTML = orders.map(order => `
            <tr>
                <td>#${order.orderId || order.mahoadon}</td>
                <td>${order.customerName || order.makhachhangNavigation?.hoten || 'N/A'}</td>
                <td>${new Date(order.orderDate || order.ngay).toLocaleDateString('vi-VN')}</td>
                <td>${formatCurrency(order.totalAmount || order.tongtien || 0)}</td>
                <td>
                    <button class="btn btn-sm btn-outline-info me-1" onclick="viewOrderDetails(${order.orderId || order.mahoadon})">
                        <i class="fas fa-eye"></i>
                    </button>
                    <button class="btn btn-sm btn-outline-danger" onclick="deleteOrder(${order.orderId || order.mahoadon})">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
            </tr>
        `).join('');
        
        hideLoading();
    } catch (error) {
        console.error('Error loading orders:', error);
        hideLoading();
        showAlert('Không thể tải danh sách đơn hàng', 'danger');
    }
}

// Categories Functions
async function loadCategories() {
    try {
        showLoading();
        // Gọi Admin API
        const categories = await apiCall('/api/Admin/Categories');
        
        const tbody = document.getElementById('categories-table');
        tbody.innerHTML = categories.map(category => `
            <tr>
                <td>${category.madanhmuc}</td>
                <td>${category.tendanhmuc || 'N/A'}</td>
                <td>${category.mota || 'N/A'}</td>
                <td>
                    <button class="btn btn-sm btn-outline-primary me-1" onclick="editCategory(${category.madanhmuc})">
                        <i class="fas fa-edit"></i>
                    </button>
                    <button class="btn btn-sm btn-outline-danger" onclick="deleteCategory(${category.madanhmuc})">
                        <i class="fas fa-trash"></i>
                    </button>
                </td>
            </tr>
        `).join('');
        
        hideLoading();
    } catch (error) {
        console.error('Error loading categories:', error);
        hideLoading();
    }
}

// Category CRUD Operations
function showAddCategoryModal() {
    document.getElementById('categoryModalTitle').textContent = 'Thêm danh mục';
    document.getElementById('categoryId').value = '';
    document.getElementById('categoryName').value = '';
    document.getElementById('categoryDescription').value = '';
    
    const modal = new bootstrap.Modal(document.getElementById('categoryModal'));
    modal.show();
}

async function editCategory(id) {
    try {
        showLoading();
        const category = await apiCall(`/api/DanhMucs/${id}`);
        
        document.getElementById('categoryModalTitle').textContent = 'Sửa danh mục';
        document.getElementById('categoryId').value = category.madanhmuc;
        document.getElementById('categoryName').value = category.tendanhmuc || '';
        document.getElementById('categoryDescription').value = category.mota || '';
        
        const modal = new bootstrap.Modal(document.getElementById('categoryModal'));
        modal.show();
        
        hideLoading();
    } catch (error) {
        console.error('Error loading category:', error);
        showAlert('Không thể tải thông tin danh mục', 'danger');
        hideLoading();
    }
}

async function saveCategory() {
    const id = document.getElementById('categoryId').value;
    const name = document.getElementById('categoryName').value.trim();
    const description = document.getElementById('categoryDescription').value.trim();
    
    if (!name) {
        showAlert('Vui lòng nhập tên danh mục', 'warning');
        return;
    }
    
    const categoryData = {
        tendanhmuc: name,
        mota: description
    };
    
    try {
        showLoading();
        
        if (id) {
            // Update existing category
            categoryData.madanhmuc = parseInt(id);
            await apiCall(`/api/DanhMucs/${id}`, {
                method: 'PUT',
                body: JSON.stringify(categoryData)
            });
            showAlert('Cập nhật danh mục thành công!', 'success');
        } else {
            // Create new category
            await apiCall('/api/DanhMucs', {
                method: 'POST',
                body: JSON.stringify(categoryData)
            });
            showAlert('Thêm danh mục thành công!', 'success');
        }
        
        // Close modal
        const modal = bootstrap.Modal.getInstance(document.getElementById('categoryModal'));
        modal.hide();
        
        // Reload categories
        await loadCategories();
        
        hideLoading();
    } catch (error) {
        console.error('Error saving category:', error);
        showAlert('Lỗi khi lưu danh mục: ' + error.message, 'danger');
        hideLoading();
    }
}

async function deleteCategory(id) {
    if (!confirm('Bạn có chắc chắn muốn xóa danh mục này?')) {
        return;
    }
    
    try {
        showLoading();
        await apiCall(`/api/DanhMucs/${id}`, {
            method: 'DELETE'
        });
        
        showAlert('Xóa danh mục thành công!', 'success');
        await loadCategories();
        hideLoading();
    } catch (error) {
        console.error('Error deleting category:', error);
        showAlert('Lỗi khi xóa danh mục: ' + error.message, 'danger');
        hideLoading();
    }
}

// Utility Functions
function formatCurrency(amount) {
    return new Intl.NumberFormat('vi-VN', { 
        style: 'currency', 
        currency: 'VND' 
    }).format(amount);
}

function showLoading() {
    const activeSection = document.querySelector('.content-section[style*="block"]');
    if (activeSection) {
        const loadingDiv = document.createElement('div');
        loadingDiv.className = 'text-center p-4';
        loadingDiv.id = 'loading-spinner';
        loadingDiv.innerHTML = '<div class="spinner-border text-primary" role="status"></div> <span class="ms-2">Đang tải...</span>';
        activeSection.appendChild(loadingDiv);
    }
}

function hideLoading() {
    const loadingSpinner = document.getElementById('loading-spinner');
    if (loadingSpinner) {
        loadingSpinner.remove();
    }
}

function showAlert(message, type = 'info') {
    const alertDiv = document.createElement('div');
    alertDiv.className = `alert alert-${type} alert-dismissible fade show position-fixed`;
    alertDiv.style.cssText = 'top: 80px; right: 20px; z-index: 9999; min-width: 300px;';
    alertDiv.innerHTML = `
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    
    document.body.appendChild(alertDiv);
    
    setTimeout(() => {
        if (alertDiv.parentNode) {
            alertDiv.remove();
        }
    }, 5000);
}

// Placeholder CRUD Operations
function editProduct(id) {
    showAlert('Chức năng sửa sản phẩm đang phát triển', 'info');
}

function deleteProduct(id) {
    if (confirm('Bạn có chắc chắn muốn xóa sản phẩm này?')) {
        showAlert('Chức năng xóa sản phẩm đang phát triển', 'info');
    }
}

function viewCustomer(id) {
    showAlert('Chức năng xem chi tiết khách hàng đang phát triển', 'info');
}

function deleteCustomer(id) {
    if (confirm('Bạn có chắc chắn muốn xóa khách hàng này?')) {
        showAlert('Chức năng xóa khách hàng đang phát triển', 'info');
    }
}

function viewOrderDetails(id) {
    showAlert('Chức năng xem chi tiết đơn hàng đang phát triển', 'info');
}

function deleteOrder(id) {
    if (confirm('Bạn có chắc chắn muốn xóa đơn hàng này?')) {
        showAlert('Chức năng xóa đơn hàng đang phát triển', 'info');
    }
}

function showAddProductModal() {
    showAlert('Chức năng thêm sản phẩm đang phát triển', 'info');
}

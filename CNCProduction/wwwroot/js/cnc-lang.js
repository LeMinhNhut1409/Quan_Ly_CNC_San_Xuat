const CNC_DICT = {
    vi: {
        nav_dashboard: "Dashboard",
        nav_production: "Sản xuất",
        nav_employees: "Công nhân",
        nav_machines: "Máy CNC",
        nav_products: "Sản phẩm",
        page_title: "Tổng quan sản xuất hôm nay",
        page_subtitle: "Theo dõi tiến độ lệnh sản xuất và trạng thái máy CNC theo thời gian thực",
        kpi_orders: "Lệnh sản xuất",
        kpi_target: "Mục tiêu",
        kpi_actual: "Thực tế",
        kpi_rate: "Tỷ lệ đạt",
        running_list: "Danh sách đang chạy",
        create_order: "Tạo lệnh sản xuất",
        col_worker: "Công nhân",
        col_machine: "Máy",
        col_sku: "Mã hàng",
        col_target: "Mục tiêu",
        col_actual: "Thực tế",
        col_action: "Thao tác",
        detail: "Chi tiết",
        report_title: "Báo cáo sản xuất tuần / tháng",
        report_range: "Khoảng thời gian",
        period_week: "Theo tuần",
        period_month: "Theo tháng",
        dept_total_actual: "Tổng bộ phận sản xuất",
        dept_total_target: "Tổng mục tiêu bộ phận",
        dept_active_emp: "Nhân viên có sản lượng",
        dept_rate: "Tỷ lệ đạt bộ phận",
        col_dept: "Bộ phận",
        col_runs: "Số lệnh",
        col_rate: "Tỷ lệ đạt",
        no_report_data: "Chưa có dữ liệu sản xuất trong kỳ này",
    },
    zh: {
        nav_dashboard: "仪表盘",
        nav_production: "生产管理",
        nav_employees: "员工管理",
        nav_machines: "CNC 设备",
        nav_products: "产品管理",
        page_title: "今日生产概览",
        page_subtitle: "实时监控生产工单进度与 CNC 设备状态",
        kpi_orders: "生产工单",
        kpi_target: "目标产量",
        kpi_actual: "实际产量",
        kpi_rate: "达成率",
        running_list: "运行中列表",
        create_order: "新建生产工单",
        col_worker: "操作员",
        col_machine: "机台",
        col_sku: "产品编号",
        col_target: "目标",
        col_actual: "实际",
        col_action: "操作",
        detail: "详情",
        report_title: "周 / 月度生产报表",
        report_range: "统计周期",
        period_week: "按周统计",
        period_month: "按月统计",
        dept_total_actual: "部门实际总产量",
        dept_total_target: "部门计划总目标",
        dept_active_emp: "参与生产人数",
        dept_rate: "部门达成率",
        col_dept: "部门",
        col_runs: "工单数",
        col_rate: "达成率",
        no_report_data: "当前周期内暂无生产数据"
    },
    en: {
        nav_dashboard: "Dashboard",
        nav_production: "Production",
        nav_employees: "Employees",
        nav_machines: "CNC Machines",
        nav_products: "Products",
        page_title: "Today's Production Overview",
        page_subtitle: "Monitor active work orders and CNC machine progress in real time",
        kpi_orders: "Work Orders",
        kpi_target: "Target",
        kpi_actual: "Actual",
        kpi_rate: "Completion Rate",
        running_list: "Running List",
        create_order: "Create Work Order",
        col_worker: "Operator",
        col_machine: "Machine",
        col_sku: "Item Code",
        col_target: "Target",
        col_actual: "Actual",
        col_action: "Action",
        detail: "Details",
        report_title: "Weekly / Monthly Production Report",
        report_range: "Date Range",
        period_week: "Weekly",
        period_month: "Monthly",
        dept_total_actual: "Department Total Actual",
        dept_total_target: "Department Total Target",
        dept_active_emp: "Active Employees",
        dept_rate: "Department Rate",
        col_dept: "Department",
        col_runs: "Runs",
        col_rate: "Rate",
        no_report_data: "No production data for this period"
    }
};

function applyCncLanguage(lang) {
    const dict = CNC_DICT[lang] || CNC_DICT.vi;
    localStorage.setItem("cnc_lang", lang);
    document.documentElement.lang = lang;

    document.querySelectorAll("[data-i18n]").forEach((el) => {
        const key = el.getAttribute("data-i18n");
        if (dict[key]) {
            el.textContent = dict[key];
        }
    });

    document.querySelectorAll(".lang-btn").forEach((btn) => {
        btn.classList.toggle("active", btn.getAttribute("data-lang") === lang);
    });
}

document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll(".lang-btn").forEach((btn) => {
        btn.addEventListener("click", (e) => {
            e.preventDefault();
            applyCncLanguage(btn.getAttribute("data-lang"));
        });
    });

    const savedLang = localStorage.getItem("cnc_lang") || "vi";
    applyCncLanguage(savedLang);
});
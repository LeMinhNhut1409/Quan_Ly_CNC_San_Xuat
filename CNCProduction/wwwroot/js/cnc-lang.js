const CNC_DICT = {
    vi: {
        // Menu chung
        nav_dashboard: "Dashboard",
        nav_production: "Sản xuất",
        nav_employees: "Công nhân",
        nav_machines: "Máy CNC",
        nav_products: "Sản phẩm",

        // Nút & thao tác chung
        btn_create: "+ Thêm mới",
        btn_create_run: "+ Tạo lệnh sản xuất",
        btn_create_order: "Tạo lệnh",
        btn_create_and_plan: "Tạo và tính kế hoạch giờ",
        btn_add_worker: "Thêm công nhân",
        btn_add_machine: "Thêm máy",
        btn_add_product: "Thêm sản phẩm",
        btn_edit: "Sửa",
        btn_delete: "Xóa",
        btn_stop: "Ngừng",
        btn_open: "Mở",
        btn_detail: "Chi tiết",
        btn_save: "Lưu",
        btn_cancel: "Hủy",
        btn_back: "Quay lại",
        btn_search: "Tìm kiếm",
        search_placeholder: "Nhập từ khóa tìm kiếm...",
        opt_select: "-- Chọn --",
        no_data: "Chưa có dữ liệu",

        // Cột bảng & nhãn chung
        col_code: "Mã",
        col_name: "Tên",
        col_worker: "Công nhân",
        col_fullname: "Họ tên",
        col_zh_name: "Tên Trung",
        col_machine: "Máy",
        col_machine_code: "Mã máy",
        col_area: "Khu vực",
        col_cycle_time: "Cycle time (giây)",
        col_product: "Mã hàng",
        col_product_name: "Tên hàng",
        col_default_note: "Ghi chú mặc định",
        col_dept: "Bộ phận",
        col_shift: "Ca",
        col_date: "Ngày",
        col_runs: "Số lệnh",
        col_target: "Mục tiêu",
        col_actual: "Thực tế",
        col_rate: "Tỷ lệ đạt",
        col_status: "Trạng thái",
        col_action: "Thao tác",

        // Trạng thái
        status_working: "Đang làm",
        status_running: "Đang chạy",
        status_completed: "Hoàn thành",
        status_planned: "Đã lên kế hoạch",
        status_paused: "Tạm dừng",
        status_inactive: "Ngừng làm",

        // Tiêu đề danh sách, tạo mới & chỉnh sửa
        page_production_title: "Lệnh sản xuất",
        page_production_create: "Tạo lệnh sản xuất",
        page_production_edit: "Sửa lệnh sản xuất",
        page_employees_title: "Công nhân",
        page_employee_create: "Thêm công nhân",
        page_employee_edit: "Sửa công nhân",
        page_machines_title: "Máy CNC",
        page_machine_create: "Thêm máy CNC",
        page_machine_edit: "Sửa máy CNC",
        page_products_title: "Sản phẩm",
        page_product_create: "Thêm sản phẩm",
        page_product_edit: "Sửa sản phẩm",

        // Nhãn form Tạo / Sửa lệnh sản xuất
        lbl_prod_date: "Ngày sản xuất",
        lbl_employee: "Công nhân",
        lbl_machine: "Máy CNC",
        lbl_product_code: "Mã sản phẩm",
        lbl_shift: "Ca làm việc",
        lbl_req_qty: "Sản lượng yêu cầu",
        lbl_manual_target: "Mục tiêu ca nhập tay (không bắt buộc)",
        lbl_actual_cycle: "Cycle time thực tế (giây/sản phẩm, tùy chọn)",
        ph_actual_cycle: "Để trống dùng định mức mã hàng",
        lbl_start_at: "Bắt đầu",
        lbl_end_at: "Kết thúc",
        hint_shift_time: "Mặc định ca ngày 07:30–19:30. Ca đêm cần chọn ngày bắt đầu và giờ kết thúc sang ngày kế tiếp (19:30–07:30).",

        // Nhãn form Thêm / Sửa công nhân
        lbl_emp_code: "Mã công nhân",
        lbl_emp_fullname: "Họ tên",
        lbl_emp_zh_name: "Tên tiếng Trung",

        // Nhãn form Thêm / Sửa máy CNC
        lbl_machine_code: "Mã máy",
        lbl_machine_name: "Tên máy",
        lbl_area: "Khu vực",
        lbl_machine_cycle: "Cycle time mặc định (giây/sản phẩm)",

        // Nhãn form Thêm / Sửa sản phẩm
        lbl_prod_code: "Mã hàng",
        lbl_prod_name: "Tên sản phẩm",
        lbl_prod_cycle: "Cycle time (giây/sản phẩm)",
        lbl_prod_note: "Lưu ý mặc định",

        // Dashboard
        today_overview: "Tổng quan sản xuất hôm nay",
        today_subtitle: "Theo dõi tiến độ lệnh sản xuất và trạng thái máy CNC theo thời gian thực",
        kpi_runs: "Lệnh sản xuất",
        kpi_target: "Mục tiêu",
        kpi_actual: "Thực tế",
        kpi_rate: "Tỷ lệ đạt",
        running_list: "Danh sách đang chạy",
        no_running_runs: "Chưa có lệnh sản xuất nào hôm nay",
        report_title: "Báo cáo sản xuất ngày / tuần / tháng",
        report_range: "Khoảng thời gian",
        period_day: "Hôm nay",
        period_week: "Theo tuần",
        period_month: "Theo tháng",
        dept_total_actual: "Tổng bộ phận sản xuất",
        dept_total_target: "Tổng mục tiêu bộ phận",
        dept_active_emp: "Nhân viên có sản lượng",
        dept_rate: "Tỷ lệ đạt bộ phận",
        no_report_data: "Chưa có dữ liệu sản xuất trong kỳ này",
        // Trong details:
        detail_title_prefix: "Chi tiết lệnh",
        detail_diff: "Chênh lệch",
        detail_hourly_title: "Sản lượng theo giờ",
        detail_slot: "Khung giờ",
        detail_planned: "Kế hoạch",
        detail_note: "Ghi chú",
        detail_special_notes: "Lưu ý đặc biệt / bàn giao",
        detail_important: "Quan trọng",
        ph_note: "Ghi chú",
        ph_add_note: "Nhập nội dung lưu ý / bàn giao...",
    },
    zh: {
        // 通用菜单
        nav_dashboard: "仪表盘",
        nav_production: "生产管理",
        nav_employees: "员工管理",
        nav_machines: "CNC 机台",
        nav_products: "产品管理",

        // 通用按钮与操作
        btn_create: "+ 新增",
        btn_create_run: "+ 新建生产工单",
        btn_create_order: "创建工单",
        btn_create_and_plan: "创建并计算小时计划",
        btn_add_worker: "添加员工",
        btn_add_machine: "添加机台",
        btn_add_product: "添加产品",
        btn_edit: "编辑",
        btn_delete: "删除",
        btn_stop: "停用",
        btn_open: "打开",
        btn_detail: "详情",
        btn_save: "保存",
        btn_cancel: "取消",
        btn_back: "返回",
        btn_search: "搜索",
        search_placeholder: "输入关键字搜索...",
        opt_select: "-- 请选择 --",
        no_data: "暂无数据",

        // 通用列与字段
        col_code: "编号",
        col_name: "名称",
        col_worker: "操作员",
        col_fullname: "姓名",
        col_zh_name: "中文名",
        col_machine: "机台",
        col_machine_code: "机台编号",
        col_area: "区域",
        col_cycle_time: "周期时间 (秒)",
        col_product: "物料编号",
        col_product_name: "产品名称",
        col_default_note: "默认备注",
        col_dept: "部门",
        col_shift: "班次",
        col_date: "日期",
        col_runs: "工单数",
        col_target: "目标",
        col_actual: "实际",
        col_rate: "达成率",
        col_status: "状态",
        col_action: "操作",

        // 状态
        status_working: "在职",
        status_running: "运行中",
        status_completed: "已完成",
        status_planned: "已排产",
        status_paused: "已暂停",
        status_inactive: "已停用",

        // 列表、新建与编辑页标题
        page_production_title: "生产工单",
        page_production_create: "新建生产工单",
        page_production_edit: "编辑生产工单",
        page_employees_title: "员工管理",
        page_employee_create: "添加员工",
        page_employee_edit: "编辑员工",
        page_machines_title: "CNC 机台",
        page_machine_create: "添加 CNC 机台",
        page_machine_edit: "编辑 CNC 机台",
        page_products_title: "产品管理",
        page_product_create: "添加产品",
        page_product_edit: "编辑产品",

        // 新建 / 编辑生产工单表单
        lbl_prod_date: "生产日期",
        lbl_employee: "操作员",
        lbl_machine: "CNC 机台",
        lbl_product_code: "产品编号",
        lbl_shift: "班次",
        lbl_req_qty: "需求数量",
        lbl_manual_target: "手动班次目标（可选）",
        lbl_actual_cycle: "实际周期时间（秒/件，可选）",
        ph_actual_cycle: "留空则使用产品标准周期",
        lbl_start_at: "开始时间",
        lbl_end_at: "结束时间",
        hint_shift_time: "白班默认 07:30–19:30；夜班需选择开始日期并将结束时间设为次日（19:30–07:30）。",

        // 添加 / 编辑员工表单
        lbl_emp_code: "员工编号",
        lbl_emp_fullname: "姓名",
        lbl_emp_zh_name: "中文姓名",

        // 添加 / 编辑 CNC 机台表单
        lbl_machine_code: "机台编号",
        lbl_machine_name: "机台名称",
        lbl_area: "区域",
        lbl_machine_cycle: "默认周期时间（秒/件）",

        // 添加 / 编辑产品表单
        lbl_prod_code: "产品编号",
        lbl_prod_name: "产品名称",
        lbl_prod_cycle: "周期时间（秒/件）",
        lbl_prod_note: "默认注意事项",

        // 仪表盘
        today_overview: "今日生产概览",
        today_subtitle: "实时监控生产工单进度与 CNC 设备状态",
        kpi_runs: "生产工单",
        kpi_target: "目标产量",
        kpi_actual: "实际产量",
        kpi_rate: "达成率",
        running_list: "进行中工单",
        no_running_runs: "今日暂无生产工单",
        report_title: "日 / 周 / 月度生产报表",
        report_range: "统计时间段",
        period_day: "今日",
        period_week: "按周",
        period_month: "按月",
        dept_total_actual: "部门总产量",
        dept_total_target: "部门总目标",
        dept_active_emp: "有产量员工数",
        dept_rate: "部门达成率",
        no_report_data: "当前周期暂无生产数据",
        // Trong details:
        detail_title_prefix: "工单详情",
        detail_diff: "差异",
        detail_hourly_title: "每小时产量",
        detail_slot: "时段",
        detail_planned: "计划",
        detail_note: "备注",
        detail_special_notes: "特殊注意事项 / 交接",
        detail_important: "重要",
        ph_note: "备注",
        ph_add_note: "输入注意事项或交接内容...",
    },
    en: {
        // Common menu
        nav_dashboard: "Dashboard",
        nav_production: "Production",
        nav_employees: "Employees",
        nav_machines: "CNC Machines",
        nav_products: "Products",

        // Common buttons & actions
        btn_create: "+ Add New",
        btn_create_run: "+ New Production Run",
        btn_create_order: "Create Order",
        btn_create_and_plan: "Create & Calculate Hourly Plan",
        btn_add_worker: "Add Operator",
        btn_add_machine: "Add Machine",
        btn_add_product: "Add Product",
        btn_edit: "Edit",
        btn_delete: "Delete",
        btn_stop: "Stop",
        btn_open: "Open",
        btn_detail: "Details",
        btn_save: "Save",
        btn_cancel: "Cancel",
        btn_back: "Back",
        btn_search: "Search",
        search_placeholder: "Type to search...",
        opt_select: "-- Select --",
        no_data: "No data available",

        // Common columns & labels
        col_code: "Code",
        col_name: "Name",
        col_worker: "Operator",
        col_fullname: "Full Name",
        col_zh_name: "Chinese Name",
        col_machine: "Machine",
        col_machine_code: "Machine Code",
        col_area: "Area",
        col_cycle_time: "Cycle Time (sec)",
        col_product: "Product Code",
        col_product_name: "Product Name",
        col_default_note: "Default Note",
        col_dept: "Department",
        col_shift: "Shift",
        col_date: "Date",
        col_runs: "Runs",
        col_target: "Target",
        col_actual: "Actual",
        col_rate: "Rate",
        col_status: "Status",
        col_action: "Action",

        // Statuses
        status_working: "Active",
        status_running: "Running",
        status_completed: "Completed",
        status_planned: "Planned",
        status_paused: "Paused",
        status_inactive: "Inactive",

        // List, Create & Edit page titles
        page_production_title: "Production Runs",
        page_production_create: "Create Production Run",
        page_production_edit: "Edit Production Run",
        page_employees_title: "Employees",
        page_employee_create: "Add Employee",
        page_employee_edit: "Edit Employee",
        page_machines_title: "CNC Machines",
        page_machine_create: "Add CNC Machine",
        page_machine_edit: "Edit CNC Machine",
        page_products_title: "Products",
        page_product_create: "Add Product",
        page_product_edit: "Edit Product",

        // Create / Edit Production Run form
        lbl_prod_date: "Production Date",
        lbl_employee: "Operator",
        lbl_machine: "CNC Machine",
        lbl_product_code: "Product Code",
        lbl_shift: "Shift",
        lbl_req_qty: "Required Quantity",
        lbl_manual_target: "Manual Shift Target (optional)",
        lbl_actual_cycle: "Actual Cycle Time (sec/unit, optional)",
        ph_actual_cycle: "Leave blank to use product standard",
        lbl_start_at: "Start Time",
        lbl_end_at: "End Time",
        hint_shift_time: "Default day shift is 07:30–19:30. Night shift requires start date and end time on the next day (19:30–07:30).",

        // Add / Edit Employee form
        lbl_emp_code: "Employee Code",
        lbl_emp_fullname: "Full Name",
        lbl_emp_zh_name: "Chinese Name",

        // Add / Edit CNC Machine form
        lbl_machine_code: "Machine Code",
        lbl_machine_name: "Machine Name",
        lbl_area: "Area",
        lbl_machine_cycle: "Default Cycle Time (sec/unit)",

        // Add / Edit Product form
        lbl_prod_code: "Product Code",
        lbl_prod_name: "Product Name",
        lbl_prod_cycle: "Cycle Time (sec/unit)",
        lbl_prod_note: "Default Note",

        // Dashboard
        today_overview: "Today's Production Overview",
        today_subtitle: "Track production run progress and CNC machine status in real time",
        kpi_runs: "Production Runs",
        kpi_target: "Target",
        kpi_actual: "Actual",
        kpi_rate: "Completion Rate",
        running_list: "Running Orders",
        no_running_runs: "No production runs for today yet",
        report_title: "Daily / Weekly / Monthly Production Report",
        report_range: "Date Range",
        period_day: "Today",
        period_week: "Weekly",
        period_month: "Monthly",
        dept_total_actual: "Dept. Total Actual",
        dept_total_target: "Dept. Total Target",
        dept_active_emp: "Active Operators",
        dept_rate: "Dept. Completion Rate",
        no_report_data: "No production data in this period",
        detail_title_prefix: "Order Details",
        detail_diff: "Variance",
        detail_hourly_title: "Hourly Production",
        detail_slot: "Time Slot",
        detail_planned: "Planned",
        detail_note: "Note",
        detail_special_notes: "Special Notes / Handover",
        detail_important: "Important",
        ph_note: "Note",
        ph_add_note: "Enter special note or handover...",
    }
};

function updateLangButtons(selected) {
    document.querySelectorAll("[data-lang-btn]").forEach((btn) => {
        const btnLang = btn.getAttribute("data-lang-btn");
        const isActive = btnLang === selected;
        btn.classList.toggle("active", isActive);
        btn.classList.toggle("btn-light", isActive);
        btn.classList.toggle("btn-outline-light", !isActive);
    });
}

function translateElement(el, dict) {
    const key = el.getAttribute("data-i18n");
    if (!key || dict[key] === undefined) return;

    const attrTarget = el.getAttribute("data-i18n-attr");
    if (attrTarget === "placeholder") {
        el.setAttribute("placeholder", dict[key]);
    } else if (attrTarget === "title") {
        el.setAttribute("title", dict[key]);
    } else {
        el.textContent = dict[key];
    }
}

function applyCncLang(lang) {
    const selected = CNC_DICT[lang] ? lang : "vi";
    const dict = CNC_DICT[selected];

    try {
        localStorage.setItem("cnc_lang", selected);
    } catch (_) {
        // Bỏ qua nếu trình duyệt chặn storage
    }

    document.documentElement.setAttribute("lang", selected);

    document.querySelectorAll("[data-i18n]").forEach((el) => {
        translateElement(el, dict);
    });

    updateLangButtons(selected);
}

window.applyCncLang = applyCncLang;

document.addEventListener("DOMContentLoaded", () => {
    let saved = "vi";
    try {
        saved = localStorage.getItem("cnc_lang") || "vi";
    } catch (_) {
        saved = "vi";
    }
    applyCncLang(saved);
});
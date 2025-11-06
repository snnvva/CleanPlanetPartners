using CleanPlanetPartners.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace CleanPlanetPartners
{
    public class DatabaseHelper
    {
        private string connectionString = "Server=localhost;Database=clean_planet_partners;Uid=root;Pwd=12345;";

        public DataTable ExecuteQuery(string query)
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dataTable;
        }

        public int ExecuteNonQuery(string query)
        {
            int result = 0;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        result = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return result;
        }

        public object ExecuteScalar(string query)
        {
            object result = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        result = command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return result;
        }

        public DataTable GetMaterialTypes()
        {
            string query = @"
        SELECT DISTINCT material_type 
        FROM materials 
        WHERE material_type IS NOT NULL AND material_type != ''
        ORDER BY material_type";

            return ExecuteQuery(query);
        }
        // Получить историю рейтинга партнера
        public DataTable GetPartnerRatingHistory(int partnerId)
        {
            string query = $@"
                SELECT 
                    prh.old_rating as 'Старый рейтинг',
                    prh.new_rating as 'Новый рейтинг',
                    prh.change_date as 'Дата изменения',
                    e.full_name as 'Кто изменил',
                    prh.reason as 'Причина'
                FROM partner_rating_history prh
                JOIN employees e ON prh.changed_by = e.employee_id
                WHERE prh.partner_id = {partnerId}
                ORDER BY prh.change_date DESC";

            return ExecuteQuery(query);
        }

        // Обновить рейтинг партнера
        public bool UpdatePartnerRating(int partnerId, decimal newRating, int changedBy, string reason)
        {
            try
            {
                // Получаем текущий рейтинг
                string getCurrentRatingQuery = $"SELECT current_rating FROM partners WHERE partner_id = {partnerId}";
                decimal oldRating = Convert.ToDecimal(ExecuteScalar(getCurrentRatingQuery));

                // Обновляем рейтинг
                string updateQuery = $@"
                    UPDATE partners 
                    SET current_rating = {newRating.ToString().Replace(',', '.')}, 
                        updated_at = CURRENT_TIMESTAMP 
                    WHERE partner_id = {partnerId}";

                int result = ExecuteNonQuery(updateQuery);

                if (result > 0)
                {
                    // Добавляем запись в историю
                    string historyQuery = $@"
                        INSERT INTO partner_rating_history 
                        (partner_id, old_rating, new_rating, changed_by, reason)
                        VALUES 
                        ({partnerId}, {oldRating.ToString().Replace(',', '.')}, {newRating.ToString().Replace(',', '.')}, {changedBy}, '{reason}')";

                    ExecuteNonQuery(historyQuery);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении рейтинга: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Получить все услуги с расчетом себестоимости
        public DataTable GetServicesWithCost()
        {
            string query = @"
                SELECT 
                    service_id as 'ID',
                    service_code as 'Код услуги',
                    service_type as 'Тип услуги',
                    name as 'Наименование',
                    description as 'Описание',
                    min_partner_price as 'Мин. цена',
                    standard_time as 'Норма времени (мин)',
                    calculated_cost as 'Себестоимость',
                    workshop_number as 'Цех',
                    required_staff as 'Персонал'
                FROM services
                ORDER BY service_type, name";

            return ExecuteQuery(query);
        }

        // Рассчитать себестоимость услуги
        public decimal CalculateServiceCost(int serviceId)
        {
            string query = $@"
                SELECT SUM(m.cost * sm.consumption_rate) as total_cost
                FROM service_materials sm
                JOIN materials m ON sm.material_id = m.material_id
                WHERE sm.service_id = {serviceId}";

            object result = ExecuteScalar(query);
            return result != null ? Convert.ToDecimal(result) : 0;
        }

        // Обновить себестоимость услуги
        public void UpdateServiceCalculatedCost(int serviceId, decimal cost)
        {
            string query = $@"
                UPDATE services 
                SET calculated_cost = {cost.ToString().Replace(',', '.')} 
                WHERE service_id = {serviceId}";

            ExecuteNonQuery(query);
        }

        // Добавить нового партнера
        public bool AddPartner(string partnerType, string name, string legalAddress, string inn,
                              string directorName, string phone, string email, decimal rating)
        {
            string query = $@"
                INSERT INTO partners 
                (partner_type, name, legal_address, inn, director_name, phone, email, current_rating)
                VALUES 
                ('{partnerType}', '{name}', '{legalAddress}', '{inn}', '{directorName}', 
                 '{phone}', '{email}', {rating.ToString().Replace(',', '.')})";

            int result = ExecuteNonQuery(query);
            return result > 0;
        }

        // Получить информацию о партнере по ID
        public DataTable GetPartnerById(int partnerId)
        {
            string query = $"SELECT * FROM partners WHERE partner_id = {partnerId}";
            return ExecuteQuery(query);
        }

        // Получить всех партнеров
        public DataTable GetAllPartners()
        {
            string query = @"
                SELECT 
                    partner_id,
                    name as 'Название',
                    partner_type as 'Тип',
                    director_name as 'Руководитель',
                    phone as 'Телефон',
                    email as 'Email',
                    current_rating as 'Рейтинг'
                FROM partners 
                ORDER BY current_rating DESC";

            return ExecuteQuery(query);
        }

        // Получить все заказы
        public DataTable GetAllOrders()
        {
            string query = @"
                SELECT 
                    o.order_id as 'ID',
                    p.name as 'Партнер',
                    o.order_date as 'Дата заказа',
                    o.total_amount as 'Сумма',
                    o.status as 'Статус',
                    o.completed_date as 'Дата выполнения'
                FROM orders o
                JOIN partners p ON o.partner_id = p.partner_id
                ORDER BY o.order_date DESC";

            return ExecuteQuery(query);
        }

        // Получить все материалы
        public DataTable GetAllMaterials()
        {
            string query = @"
                SELECT 
                    m.material_id as 'ID',
                    m.material_type as 'Тип',
                    m.name as 'Наименование',
                    s.name as 'Поставщик',
                    m.cost as 'Стоимость',
                    m.current_stock as 'Текущий запас',
                    m.min_stock as 'Мин. запас'
                FROM materials m
                JOIN suppliers s ON m.supplier_id = s.supplier_id
                ORDER BY m.material_type, m.name";

            return ExecuteQuery(query);
        }

        // Получить всех поставщиков
        public DataTable GetAllSuppliers()
        {
            string query = "SELECT supplier_id, name FROM suppliers ORDER BY name";
            return ExecuteQuery(query);
        }

        // Добавить новый материал
        public bool AddMaterial(string materialType, string name, int supplierId, decimal cost, decimal currentStock, decimal minStock)
        {
            string query = $@"
                INSERT INTO materials 
                (material_type, name, supplier_id, cost, current_stock, min_stock)
                VALUES 
                ('{materialType}', '{name}', {supplierId}, 
                 {cost.ToString().Replace(',', '.')}, 
                 {currentStock.ToString().Replace(',', '.')}, 
                 {minStock.ToString().Replace(',', '.')})";

            int result = ExecuteNonQuery(query);
            return result > 0;
        }

        // Создать новый заказ
        public bool CreateOrder(int partnerId, decimal totalAmount, string status)
        {
            string query = $@"
                INSERT INTO orders (partner_id, total_amount, status)
                VALUES ({partnerId}, {totalAmount.ToString().Replace(',', '.')}, '{status}')";

            int result = ExecuteNonQuery(query);
            return result > 0;
        }

        // Добавить услугу в заказ
        public bool AddServiceToOrder(int orderId, int serviceId, int quantity, decimal unitPrice)
        {
            string query = $@"
                INSERT INTO order_services (order_id, service_id, quantity, unit_price)
                VALUES ({orderId}, {serviceId}, {quantity}, {unitPrice.ToString().Replace(',', '.')})";

            int result = ExecuteNonQuery(query);
            return result > 0;
        }

        // Обновить общую сумму заказа
        public void UpdateOrderTotalAmount(int orderId)
        {
            string query = $@"
                UPDATE orders 
                SET total_amount = (
                    SELECT SUM(quantity * unit_price) 
                    FROM order_services 
                    WHERE order_id = {orderId}
                )
                WHERE order_id = {orderId}";

            ExecuteNonQuery(query);
        }

        // Получить детали заказа
        public DataTable GetOrderDetails(int orderId)
        {
            string query = $@"
                SELECT 
                    o.order_id,
                    p.name as partner_name,
                    o.order_date,
                    o.total_amount,
                    o.status,
                    o.completed_date,
                    o.cancellation_reason
                FROM orders o
                JOIN partners p ON o.partner_id = p.partner_id
                WHERE o.order_id = {orderId}";

            return ExecuteQuery(query);
        }

        // Получить услуги в заказе
        public DataTable GetOrderServices(int orderId)
        {
            string query = $@"
                SELECT 
                    s.name as 'Услуга',
                    os.quantity as 'Количество',
                    os.unit_price as 'Цена за единицу',
                    (os.quantity * os.unit_price) as 'Общая стоимость',
                    os.completion_date as 'Дата выполнения'
                FROM order_services os
                JOIN services s ON os.service_id = s.service_id
                WHERE os.order_id = {orderId}";

            return ExecuteQuery(query);
        }

        // Обновить статус заказа
        public bool UpdateOrderStatus(int orderId, string newStatus)
        {
            string query = $@"
                UPDATE orders 
                SET status = '{newStatus}'";

            if (newStatus == "completed")
            {
                query += $", completed_date = CURDATE()";
            }

            query += $" WHERE order_id = {orderId}";

            int result = ExecuteNonQuery(query);
            return result > 0;
        }

        // Получить историю услуг партнера



        // Получить количество уникальных заказов партнера
       // Получить количество уникальных заказов партнера
public int GetPartnerOrderCount(int partnerId)
{
    string query = $@"
        SELECT COUNT(DISTINCT o.order_id) as order_count 
        FROM order_services os 
        JOIN orders o ON os.order_id = o.order_id 
        WHERE o.partner_id = {partnerId}";

    object result = ExecuteScalar(query);
    return result != null ? Convert.ToInt32(result) : 0;
}

        // Проверить запасы материалов
        public DataTable GetLowStockMaterials()
        {
            string query = @"
                SELECT 
                    name as 'Материал',
                    current_stock as 'Текущий запас',
                    min_stock as 'Мин. запас'
                FROM materials 
                WHERE current_stock <= min_stock
                ORDER BY current_stock ASC";

            return ExecuteQuery(query);
        }

        public DataTable GetPartnerServiceHistory(int partnerId)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT 
                    psh.history_id,
                    psh.partner_id,
                    psh.service_id,
                    psh.order_id,
                    s.name AS 'Услуга',
                    DATE_FORMAT(psh.service_date, '%d.%m.%Y') AS 'Дата услуги',
                    psh.quantity AS 'Количество',
                    psh.unit_price AS 'Цена за единицу',
                    psh.total_amount AS 'Общая сумма',
                    psh.status AS 'Статус',
                    COALESCE(psh.notes, '') AS 'Примечания',
                    o.order_id as 'Номер заказа'
                FROM partner_service_history psh
                JOIN services s ON psh.service_id = s.service_id
                LEFT JOIN orders o ON psh.order_id = o.order_id
                WHERE psh.partner_id = @partnerId
                ORDER BY psh.service_date DESC, psh.history_id DESC";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@partnerId", partnerId);

                        using (var adapter = new MySqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории услуг: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;
        }

        // Добавить запись в историю услуг партнера
        public bool AddPartnerServiceHistory(int partnerId, int serviceId, int? orderId,
                                           DateTime serviceDate, int quantity, decimal unitPrice,
                                           string status, string notes = "")
        {
            try
            {
                decimal totalAmount = quantity * unitPrice;

                string query = @"
            INSERT INTO partner_service_history 
            (partner_id, service_id, order_id, service_date, quantity, unit_price, total_amount, status, notes)
            VALUES 
            (@partnerId, @serviceId, @orderId, @serviceDate, @quantity, @unitPrice, @totalAmount, @status, @notes)";

                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@partnerId", partnerId);
                        command.Parameters.AddWithValue("@serviceId", serviceId);
                        command.Parameters.AddWithValue("@orderId", orderId ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@serviceDate", serviceDate);
                        command.Parameters.AddWithValue("@quantity", quantity);
                        command.Parameters.AddWithValue("@unitPrice", unitPrice);
                        command.Parameters.AddWithValue("@totalAmount", totalAmount);
                        command.Parameters.AddWithValue("@status", status);
                        command.Parameters.AddWithValue("@notes", notes ?? "");

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении истории услуги: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool AddServiceToOrder2(int orderId, int serviceId, int quantity, decimal unitPrice)
        {
            try
            {
                // Сначала получаем partner_id из заказа
                string getPartnerQuery = $"SELECT partner_id FROM orders WHERE order_id = {orderId}";
                object partnerIdObj = ExecuteScalar(getPartnerQuery);

                if (partnerIdObj == null)
                {
                    MessageBox.Show("Не удалось найти заказ", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                int partnerId = Convert.ToInt32(partnerIdObj);

                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // Начинаем транзакцию
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // 1. Добавляем услугу в заказ
                            string orderQuery = @"
                        INSERT INTO order_services (order_id, service_id, quantity, unit_price)
                        VALUES (@orderId, @serviceId, @quantity, @unitPrice)";

                            using (var command = new MySqlCommand(orderQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@orderId", orderId);
                                command.Parameters.AddWithValue("@serviceId", serviceId);
                                command.Parameters.AddWithValue("@quantity", quantity);
                                command.Parameters.AddWithValue("@unitPrice", unitPrice);

                                int result = command.ExecuteNonQuery();
                                if (result <= 0)
                                {
                                    transaction.Rollback();
                                    return false;
                                }
                            }

                            // 2. Добавляем запись в историю услуг партнера
                            string historyQuery = @"
                        INSERT INTO partner_service_history 
                        (partner_id, service_id, order_id, service_date, quantity, unit_price, total_amount, status, notes)
                        VALUES 
                        (@partnerId, @serviceId, @orderId, @serviceDate, @quantity, @unitPrice, @totalAmount, @status, @notes)";

                            decimal totalAmount = quantity * unitPrice;
                            DateTime serviceDate = DateTime.Now;

                            using (var command = new MySqlCommand(historyQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@partnerId", partnerId);
                                command.Parameters.AddWithValue("@serviceId", serviceId);
                                command.Parameters.AddWithValue("@orderId", orderId);
                                command.Parameters.AddWithValue("@serviceDate", serviceDate);
                                command.Parameters.AddWithValue("@quantity", quantity);
                                command.Parameters.AddWithValue("@unitPrice", unitPrice);
                                command.Parameters.AddWithValue("@totalAmount", totalAmount);
                                command.Parameters.AddWithValue("@status", "in_progress");
                                command.Parameters.AddWithValue("@notes", $"Заказ №{orderId}");

                                int historyResult = command.ExecuteNonQuery();
                                if (historyResult <= 0)
                                {
                                    transaction.Rollback();
                                    return false;
                                }
                            }

                            // 3. Обновляем общую сумму заказа
                            string updateOrderQuery = @"
                        UPDATE orders 
                        SET total_amount = (
                            SELECT SUM(quantity * unit_price) 
                            FROM order_services 
                            WHERE order_id = @orderId
                        )
                        WHERE order_id = @orderId";

                            using (var command = new MySqlCommand(updateOrderQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@orderId", orderId);
                                command.ExecuteNonQuery();
                            }

                            // Фиксируем транзакцию
                            transaction.Commit();
                            return true;
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении услуги в заказ: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool UpdateServiceHistoryOnOrderComplete(int orderId)
        {
            try
            {
                string query = @"
            UPDATE partner_service_history 
            SET status = 'completed'
            WHERE order_id = @orderId AND status = 'in_progress'";

                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@orderId", orderId);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления истории услуг: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool UpdateServiceHistoryStatus(int orderId, int serviceId, string newStatus)
        {
            try
            {
                string query = @"
        UPDATE partner_service_history 
        SET status = @status 
        WHERE order_id = @orderId AND service_id = @serviceId";

                using (var connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@status", newStatus);
                        command.Parameters.AddWithValue("@orderId", orderId);
                        command.Parameters.AddWithValue("@serviceId", serviceId);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления статуса в истории: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Заполнить историю услуг из существующих заказов
        public void MigrateOrdersToServiceHistory()
        {
            try
            {
                string query = @"
            INSERT INTO partner_service_history 
            (partner_id, service_id, order_id, service_date, quantity, unit_price, total_amount, status, notes)
            SELECT 
                o.partner_id,
                os.service_id,
                o.order_id,
                COALESCE(o.completed_date, o.order_date) as service_date,
                os.quantity,
                os.unit_price,
                (os.quantity * os.unit_price) as total_amount,
                CASE 
                    WHEN o.status = 'completed' THEN 'completed'
                    ELSE 'in_progress'
                END as status,
                CONCAT('Заказ №', o.order_id) as notes
            FROM order_services os
            JOIN orders o ON os.order_id = o.order_id
            WHERE NOT EXISTS (
                SELECT 1 FROM partner_service_history psh 
                WHERE psh.order_id = o.order_id AND psh.service_id = os.service_id
            )";

                int result = ExecuteNonQuery(query);

                if (result > 0)
                {
                    MessageBox.Show($"Добавлено {result} записей в историю услуг", "Миграция данных",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при миграции данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool DeleteMaterial(int materialId)
        {
            string query = $"DELETE FROM materials WHERE material_id = {materialId}";
            int result = ExecuteNonQuery(query);
            return result > 0;
        }

        // Добавь этот метод в DatabaseHelper
        public bool AddService(string serviceType, string name, string description,
                              decimal minPartnerPrice, int standardTime, string workshopNumber,
                              string requiredStaff, string serviceCode = null)
        {
            try
            {
                // Генерируем service_code если не предоставлен
                if (string.IsNullOrEmpty(serviceCode))
                {
                    serviceCode = GenerateServiceCode(serviceType, name);
                }

                string query = $@"
            INSERT INTO services 
            (service_code, service_type, name, description, min_partner_price, 
             standard_time, workshop_number, required_staff, calculated_cost)
            VALUES 
            ('{serviceCode}', '{serviceType}', '{name}', '{description}', 
             {minPartnerPrice.ToString().Replace(',', '.')}, {standardTime}, 
             '{workshopNumber}', '{requiredStaff}', 0)";

                int result = ExecuteNonQuery(query);
                return result > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении услуги: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Метод для генерации кода услуги
        private string GenerateServiceCode(string serviceType, string serviceName)
        {
            string prefix = "";

            switch (serviceType.ToLower())
            {
                case "laundry": prefix = "LAUNDRY"; break;
                case "dry_cleaning": prefix = "DRYCLN"; break;
                case "repair": prefix = "REPAIR"; break;
                default: prefix = "SERVICE"; break;
            }

            string namePart = serviceName.Length >= 3
                ? serviceName.Substring(0, 3).ToUpper()
                : serviceName.ToUpper();

            string timestamp = DateTime.Now.ToString("HHmmss");

            return $"{prefix}_{namePart}_{timestamp}";
        }

        public bool DeleteService(int serviceId)
        {
            string query = $"DELETE FROM services WHERE service_id = {serviceId}";
            return ExecuteNonQuery(query) > 0;
        }

        public User AuthenticateUser(string username, string password)
        {
            try
            {
                // Используем LEFT JOIN для partner_id, так как он может быть NULL
                string query = $@"
            SELECT 
                u.user_id, 
                u.username, 
                u.full_name, 
                r.role_name, 
                r.role_id, 
                u.partner_id
            FROM users u
            JOIN roles r ON u.role_id = r.role_id
            WHERE u.username = '{username}' AND u.password_hash = '{password}'";

                DataTable result = ExecuteQuery(query);

                if (result.Rows.Count == 1)
                {
                    return new User
                    {
                        UserId = Convert.ToInt32(result.Rows[0]["user_id"]),
                        Username = result.Rows[0]["username"].ToString(),
                        FullName = result.Rows[0]["full_name"].ToString(),
                        RoleName = result.Rows[0]["role_name"].ToString(),
                        RoleId = Convert.ToInt32(result.Rows[0]["role_id"]),
                        PartnerId = result.Rows[0]["partner_id"] == DBNull.Value ?
                            null : (int?)Convert.ToInt32(result.Rows[0]["partner_id"])
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

    }
}
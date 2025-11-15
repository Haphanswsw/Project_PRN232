-- Sample data INSERT statements for ArtistBookingDB
-- Run these after creating the database with the provided schema

USE ArtistBookingDB;
GO

-- Sample Users (Admin role first, then artists, then customers)
INSERT INTO users (email, password_hash, full_name, phone, role, bio, avatar_url, created_at, status) VALUES
('admin@artistbooking.com', LEFT(CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', 'admin123')), 255), 'Admin User', '0123456789', 'admin', 'System Administrator', NULL, SYSDATETIME(), 'active'),

('artist1@artistbooking.com', LEFT(CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', 'artist123')), 255), 'David Nguyen', '0987654321', 'artist', 'Professional singer and guitarist', '/avatars/david.jpg', SYSDATETIME(), 'active'),

('artist2@artistbooking.com', LEFT(CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', 'artist123')), 255), 'Maria Rodriguez', '0912345678', 'artist', 'Fluent in 5 languages, experienced translator', '/avatars/maria.jpg', SYSDATETIME(), 'active'),

('customer1@artistbooking.com', LEFT(CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', 'cus123')), 255), 'John Smith', '0876543210', 'customer', NULL, '/avatars/john.jpg', SYSDATETIME(), 'active'),

('customer2@artistbooking.com', LEFT(CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', 'cus123')), 255), 'Sarah Johnson', '0765432109', 'customer', NULL, '/avatars/sarah.jpg', SYSDATETIME(), 'active'),

('inactive_user@artistbooking.com', LEFT(CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', '123')), 255), 'Inactive User', NULL, 'customer', NULL, NULL, SYSDATETIME(), 'inactive');
GO

-- Sample Artist Profiles (matching the user IDs above, users 2 and 3 are artists)
INSERT INTO artist_profiles (user_id, stage_name, genres, price_per_hour, location, rating_avg, experience_years) VALUES
(2, 'David Music', 'Pop, Rock, Guitar', 500000.00, 'Ho Chi Minh City', 4.7, 8),
(3, 'Maria Voice', 'Pop, R&B, Singing', 450000.00, 'Ha Noi', 4.5, 12);
GO

-- Sample Artist Availabilities (for artist ID 2 - David, which is user_id 2)
INSERT INTO artist_availabilities (artist_id, start_time, end_time, is_booked, created_at) VALUES
(2, '2025-11-20 09:00:00', '2025-11-20 17:00:00', 0, SYSDATETIME()),
(2, '2025-11-21 10:00:00', '2025-11-21 18:00:00', 0, SYSDATETIME()),
(3, '2025-11-22 14:00:00', '2025-11-22 22:00:00', 0, SYSDATETIME()),
(3, '2025-11-23 09:00:00', '2025-11-23 16:00:00', 0, SYSDATETIME());
GO

-- Sample Bookings
INSERT INTO bookings (customer_id, artist_id, event_title, event_location, start_time, end_time, status, price, created_at, updated_at) VALUES
(4, 2, 'Wedding Reception', 'Resort Hoa Binh, Da Lat', '2025-12-01 18:00:00', '2025-12-01 22:00:00', 'confirmed', 1500000.00, SYSDATETIME(), SYSDATETIME()),

(4, 2, 'Birthday Party', 'Family Home', '2025-11-30 20:00:00', '2025-11-30 23:00:00', 'pending', 1000000.00, SYSDATETIME(), SYSDATETIME()),

(5, 3, 'Corporate Event', 'Hotel JW Marriott', '2025-12-05 19:00:00', '2025-12-05 21:00:00', 'confirmed', 900000.00, SYSDATETIME(), SYSDATETIME()),

(5, 3, 'Graduation Ceremony', 'University Hall', '2025-11-28 14:00:00', '2025-11-28 17:00:00', 'completed', 1350000.00, SYSDATETIME(), SYSDATETIME()),

(4, 3, 'Private Party', 'Villa in Nha Trang', '2025-12-10 15:00:00', '2025-12-10 19:00:00', 'pending', 1800000.00, SYSDATETIME(), SYSDATETIME());
GO

-- Sample Reviews (for the completed booking)
INSERT INTO reviews (booking_id, customer_id, artist_id, rating, comment, created_at) VALUES
(4, 5, 3, 5, 'Excellent performance! Maria was amazing and the audience loved her energy.', SYSDATETIME()),

(4, 5, 3, 4, 'Very professional and talented artist. Would definitely book again.', SYSDATETIME());
GO

-- Sample Notifications
INSERT INTO notifications (user_id, type, message, is_read, created_at) VALUES
(4, 'booking_reminder', 'Your booking with David Nguyen is coming up on 12/01/2025', 0, SYSDATETIME()),
(2, 'booking_notification', 'New booking request from John Smith for Wedding Reception', 0, SYSDATETIME()),
(5, 'booking_confirmed', 'Your booking with Maria Rodriguez has been confirmed', 1, SYSDATETIME());
GO

-- Sample Audit Logs
INSERT INTO audit_logs (user_id, action, target_table, target_id, created_at) VALUES
(1, 'LOGIN', 'users', 1, SYSDATETIME()),
(4, 'CREATE_BOOKING', 'bookings', 1, SYSDATETIME()),
(3, 'UPDATE_AVAILABILITY', 'artist_availabilities', 1, SYSDATETIME()),
(1, 'UPDATE_USER_STATUS', 'users', 6, SYSDATETIME());
GO

-- Check data by selecting counts
SELECT 'Users' AS TableName, COUNT(*) AS Count FROM users
UNION ALL
SELECT 'Artist Profiles', COUNT(*) FROM artist_profiles
UNION ALL
SELECT 'Availabilities', COUNT(*) FROM artist_availabilities
UNION ALL
SELECT 'Bookings', COUNT(*) FROM bookings
UNION ALL
SELECT 'Reviews', COUNT(*) FROM reviews
UNION ALL
SELECT 'Notifications', COUNT(*) FROM notifications
UNION ALL
SELECT 'Audit Logs', COUNT(*) FROM audit_logs;
GO

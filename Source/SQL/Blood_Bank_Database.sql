-- Schema and blood groups only. Use a fresh, empty pulse_course_checks database for testing.
-- 1. Authentication and the matching staff profile. Every applicant starts pending.
CREATE TABLE IF NOT EXISTS users (
 user_id INT PRIMARY KEY AUTO_INCREMENT,
 username VARCHAR(50) NOT NULL UNIQUE,
 password_hash BINARY(32) NOT NULL,
 salt BINARY(16) NOT NULL UNIQUE,
 role ENUM('Administrator','Staff') NOT NULL DEFAULT 'Staff',
 status ENUM('Pending','Active','Inactive','Rejected') NOT NULL DEFAULT 'Pending',
 created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS staff (
 user_id INT PRIMARY KEY,
 full_name VARCHAR(100) NOT NULL,
 email VARCHAR(120) NOT NULL UNIQUE,
 phone VARCHAR(25) NOT NULL,
 FOREIGN KEY(user_id) REFERENCES users(user_id)
) ENGINE=InnoDB;
-- 2. The eight allowed labels double as short, readable foreign keys.
CREATE TABLE IF NOT EXISTS blood_groups (
 blood_group VARCHAR(3) PRIMARY KEY,
 display_order TINYINT NOT NULL UNIQUE,
 low_limit SMALLINT NOT NULL DEFAULT 3 CHECK(low_limit > 0)
) ENGINE=InnoDB;
INSERT INTO blood_groups(blood_group,display_order) VALUES
 ('A+',1),('A-',2),('B+',3),('B-',4),('AB+',5),('AB-',6),('O+',7),('O-',8)
 ON DUPLICATE KEY UPDATE display_order=blood_groups.display_order;
CREATE TABLE IF NOT EXISTS donors (
 donor_id INT PRIMARY KEY AUTO_INCREMENT,
 full_name VARCHAR(100) NOT NULL,
 phone VARCHAR(25) NOT NULL UNIQUE,
 blood_group VARCHAR(3) NOT NULL,
 age SMALLINT NOT NULL CHECK(age BETWEEN 1 AND 120),
 gender VARCHAR(24) NOT NULL,
 address VARCHAR(200) NOT NULL,
 eligible BOOLEAN NOT NULL DEFAULT FALSE,
 available BOOLEAN NOT NULL DEFAULT FALSE,
 active BOOLEAN NOT NULL DEFAULT TRUE,
 registered_at DATETIME DEFAULT CURRENT_TIMESTAMP NOT NULL,
 FOREIGN KEY(blood_group) REFERENCES blood_groups(blood_group)
) ENGINE=InnoDB;
-- 3. One collection can supply several individually tracked units.
CREATE TABLE IF NOT EXISTS donations (
 donation_id INT PRIMARY KEY AUTO_INCREMENT,
 donor_id INT NOT NULL,
 collection_ref VARCHAR(40) NOT NULL UNIQUE,
 collected_on DATE NOT NULL,

 expires_on DATE NOT NULL,
 quantity SMALLINT NOT NULL CHECK(quantity BETWEEN 1 AND 50),
 screening ENUM('Pending','Approved','Rejected') NOT NULL DEFAULT 'Pending',
 recorded_by INT NOT NULL,
 reviewed_by INT,
 reviewed_at DATETIME,
 CHECK(expires_on > collected_on),
 UNIQUE(donor_id,collected_on),
 FOREIGN KEY(donor_id) REFERENCES donors(donor_id),
 FOREIGN KEY(recorded_by) REFERENCES users(user_id),
 FOREIGN KEY(reviewed_by) REFERENCES users(user_id)
) ENGINE=InnoDB;
-- Request details live once. An emergency has one extra row with a priority.
CREATE TABLE IF NOT EXISTS blood_requests (
 request_id INT PRIMARY KEY AUTO_INCREMENT,
 patient VARCHAR(100) NOT NULL,
 hospital VARCHAR(140) NOT NULL,
 phone VARCHAR(25) NOT NULL,
 blood_group VARCHAR(3) NOT NULL,
 quantity SMALLINT NOT NULL CHECK(quantity BETWEEN 1 AND 100),
 requested_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
 status ENUM('Pending','Approved','Rejected','Fulfilled','Cancelled') NOT NULL DEFAULT
'Pending',
 created_by INT NOT NULL,
 FOREIGN KEY(blood_group) REFERENCES blood_groups(blood_group),
 FOREIGN KEY(created_by) REFERENCES users(user_id)
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS emergency_requests (
 request_id INT PRIMARY KEY,
 priority ENUM('Urgent','Critical') NOT NULL,
 FOREIGN KEY(request_id) REFERENCES blood_requests(request_id)
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS request_history (
 event_id INT PRIMARY KEY AUTO_INCREMENT,
 request_id INT NOT NULL,
 status VARCHAR(15) NOT NULL,
 changed_by INT NOT NULL,
 changed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
 FOREIGN KEY(request_id) REFERENCES blood_requests(request_id),
 FOREIGN KEY(changed_by) REFERENCES users(user_id)
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS blood_stock (
 unit_id INT PRIMARY KEY AUTO_INCREMENT,
 donation_id INT NOT NULL,
 unit_no SMALLINT NOT NULL CHECK(unit_no > 0),
 state ENUM('Held','Ready','Issued','Discarded') NOT NULL DEFAULT 'Held',
 request_id INT,
 UNIQUE(donation_id,unit_no),
 CHECK((state='Issued') = (request_id IS NOT NULL)),
 FOREIGN KEY(donation_id) REFERENCES donations(donation_id),
 FOREIGN KEY(request_id) REFERENCES blood_requests(request_id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS stock_movements (
 movement_id INT PRIMARY KEY AUTO_INCREMENT,
 unit_id INT NOT NULL,
 movement ENUM('Held','Released','Issued','Discarded') NOT NULL,
 actor_id INT NOT NULL,
 moved_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
 UNIQUE(unit_id,movement),
 FOREIGN KEY(unit_id) REFERENCES blood_stock(unit_id),
 FOREIGN KEY(actor_id) REFERENCES users(user_id)
) ENGINE=InnoDB;
-- 4. Count genuine ready units, never an editable total. The expiry date is exclusive.
CREATE OR REPLACE VIEW v_units AS
SELECT b.unit_id,b.donation_id,b.request_id,n.collection_ref,d.blood_group,
     n.collected_on,n.expires_on,n.screening,b.state,
     CASE WHEN b.state IN ('Issued','Discarded') THEN b.state
         WHEN n.expires_on<=CURDATE() THEN 'Expired'
         WHEN b.state='Ready' AND n.screening='Approved' THEN 'Available'
         ELSE 'Held' END AS unit_status
FROM blood_stock b JOIN donations n ON b.donation_id=n.donation_id
JOIN donors d ON n.donor_id=d.donor_id;
CREATE OR REPLACE VIEW v_availability AS
SELECT g.blood_group,g.display_order,g.low_limit,
     COUNT(u.unit_id) AS available,
     CASE WHEN COUNT(u.unit_id)=0 THEN 'Unavailable'
         WHEN COUNT(u.unit_id)<g.low_limit THEN 'Low stock' ELSE 'Available' END AS
stock_status
FROM blood_groups g LEFT JOIN v_units u ON u.blood_group=g.blood_group AND
u.unit_status='Available'
GROUP BY g.blood_group,g.display_order,g.low_limit;
CREATE OR REPLACE VIEW v_requests AS
SELECT r.*,COALESCE(e.priority,'Standard') AS priority
FROM blood_requests r LEFT JOIN emergency_requests e ON e.request_id=r.request_id;
CREATE OR REPLACE VIEW v_dashboard AS
SELECT (SELECT COUNT(*) FROM donors) AS donors,
 (SELECT COUNT(*) FROM staff) AS staff,
 (SELECT COUNT(*) FROM users WHERE status='Active') AS active_staff,
 (SELECT COUNT(*) FROM v_units WHERE unit_status='Available') AS units,
 (SELECT COUNT(*) FROM v_availability WHERE available=0) AS unavailable,
 (SELECT COUNT(*) FROM v_availability WHERE stock_status='Low stock') AS low_stock,
 (SELECT COUNT(*) FROM v_requests WHERE priority<>'Standard' AND status IN
('Pending','Approved')) AS emergencies,
 (SELECT COUNT(*) FROM blood_requests WHERE status='Pending') AS pending,
 (SELECT COUNT(*) FROM donations WHERE screening='Approved') AS completed,
 (SELECT COUNT(*) FROM v_units WHERE unit_status='Expired') AS expired,
 (SELECT COUNT(*) FROM v_units WHERE unit_status='Available' AND expires_on<=CURDATE()+INTERVAL
7 DAY) AS near_expiry;

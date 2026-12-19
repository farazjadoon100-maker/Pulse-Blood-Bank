-- Fictional records for the disposable checks database only.
INSERT INTO staff SELECT 1,'Demo Administrator','user1@example.invalid','00000000001';
INSERT INTO staff SELECT 2,'Demo Operator','user2@example.invalid','00000000002';
INSERT INTO staff SELECT 3,'Demo Applicant','user3@example.invalid','00000000003';
INSERT INTO donors(donor_id,full_name,phone,blood_group,age,gender,address,eligible,available)
SELECT 1,'Demo Aster','00000100001','A+',23,'Unspecified','Demo sector 1',1,1;
INSERT INTO donations
SELECT 1,1,'DEMO-001',CURDATE()-INTERVAL 8 DAY,CURDATE()+INTERVAL 19
DAY,5,'Approved',2,1,NOW()-INTERVAL 7 DAY;
INSERT INTO donors(donor_id,full_name,phone,blood_group,age,gender,address,eligible,available)
SELECT 2,'Demo Birch','00000100002','A-',24,'Unspecified','Demo sector 2',1,1;
INSERT INTO donations
SELECT 2,2,'DEMO-002',CURDATE()-INTERVAL 20 DAY,CURDATE()+INTERVAL 4
DAY,2,'Approved',2,1,NOW()-INTERVAL 19 DAY;
INSERT INTO donors(donor_id,full_name,phone,blood_group,age,gender,address,eligible,available)
SELECT 3,'Demo Cedar','00000100003','B+',25,'Unspecified','Demo sector 3',1,1;
INSERT INTO donations
SELECT 3,3,'DEMO-003',CURDATE()-INTERVAL 2 DAY,CURDATE()+INTERVAL 25
DAY,4,'Approved',2,1,NOW()-INTERVAL 1 DAY;
INSERT INTO donors(donor_id,full_name,phone,blood_group,age,gender,address,eligible,available)
SELECT 4,'Demo Dahlia','00000100004','B-',26,'Unspecified','Demo sector 4',1,1;
INSERT INTO donations
SELECT 4,4,'DEMO-004',CURDATE()-INTERVAL 18 DAY,CURDATE()+INTERVAL 6
DAY,1,'Approved',2,1,NOW()-INTERVAL 17 DAY;
INSERT INTO donors(donor_id,full_name,phone,blood_group,age,gender,address,eligible,available)
SELECT 5,'Demo Elm','00000100005','AB+',27,'Unspecified','Demo sector 5',1,1;
INSERT INTO donations
SELECT 5,5,'DEMO-005',CURDATE()-INTERVAL 12 DAY,CURDATE()+INTERVAL 12
DAY,3,'Approved',2,1,NOW()-INTERVAL 11 DAY;
INSERT INTO donors(donor_id,full_name,phone,blood_group,age,gender,address,eligible,available)
SELECT 6,'Demo Fern','00000100006','AB-',28,'Unspecified','Demo sector 6',1,1;
INSERT INTO donations
SELECT 6,6,'DEMO-006',CURDATE()-INTERVAL 1 DAY,CURDATE()+INTERVAL 28
DAY,2,'Approved',2,1,NOW()-INTERVAL 0 DAY;
INSERT INTO donors(donor_id,full_name,phone,blood_group,age,gender,address,eligible,available)
SELECT 7,'Demo Grove','00000100007','O+',29,'Unspecified','Demo sector 7',1,1;

INSERT INTO donations
SELECT 7,7,'DEMO-007',CURDATE()-INTERVAL 3 DAY,CURDATE()+INTERVAL 21
DAY,6,'Approved',2,1,NOW()-INTERVAL 2 DAY;
INSERT INTO donors(donor_id,full_name,phone,blood_group,age,gender,address,eligible,available)
SELECT 8,'Demo Hazel','00000100008','O-',30,'Unspecified','Demo sector 8',1,1;
INSERT INTO donations
SELECT 8,8,'DEMO-008',CURDATE()-INTERVAL 49 DAY,CURDATE()+INTERVAL -4
DAY,2,'Approved',2,1,NOW()-INTERVAL 48 DAY;
INSERT INTO donors(donor_id,full_name,phone,blood_group,age,gender,address,eligible,available)
SELECT 9,'Demo Iris','00000100009','O-',31,'Unspecified','Demo sector 9',1,1;
INSERT INTO donations
SELECT 9,9,'DEMO-009',CURDATE()-INTERVAL 4 DAY,CURDATE()+INTERVAL 8 DAY,1,'Pending',2,NULL,NULL;
INSERT INTO donors(donor_id,full_name,phone,blood_group,age,gender,address,eligible,available)
SELECT 10,'Demo Jade','00000100010','B-',32,'Unspecified','Demo sector 10',1,0;
INSERT INTO donations
SELECT 10,10,'DEMO-010',CURDATE()-INTERVAL 2 DAY,CURDATE()+INTERVAL 12
DAY,1,'Rejected',2,1,NOW()-INTERVAL 1 DAY;
INSERT INTO donors(donor_id,full_name,phone,blood_group,age,gender,address,eligible,available)
SELECT 11,'Demo Kiwi','00000100011','O+',33,'Unspecified','Demo sector 11',1,1;
INSERT INTO donations
SELECT 11,11,'DEMO-011',CURDATE()-INTERVAL 68 DAY,CURDATE()+INTERVAL -21
DAY,2,'Approved',2,1,NOW()-INTERVAL 67 DAY;
INSERT INTO donors(donor_id,full_name,phone,blood_group,age,gender,address,eligible,available)
SELECT 12,'Demo Lotus','00000100012','A+',34,'Unspecified','Demo sector 12',1,1;
INSERT INTO donations
SELECT 12,12,'DEMO-012',CURDATE()-INTERVAL 104 DAY,CURDATE()+INTERVAL -60
DAY,1,'Approved',2,1,NOW()-INTERVAL 103 DAY;
INSERT INTO blood_requests SELECT 1,'Case 001','Demo Hospital 1','00000003001','B+',1,NOW()-
INTERVAL 1 HOUR,'Pending',2;
INSERT INTO blood_requests SELECT 2,'Case 002','Demo Hospital 2','00000003002','O-',2,NOW()-
INTERVAL 2 HOUR,'Pending',2;
INSERT INTO emergency_requests SELECT 2,'Critical';
INSERT INTO blood_requests SELECT 3,'Case 003','Demo Hospital 3','00000003003','A-',1,NOW()-
INTERVAL 3 HOUR,'Approved',2;
INSERT INTO emergency_requests SELECT 3,'Urgent';
INSERT INTO blood_requests SELECT 4,'Case 004','Demo Hospital 4','00000003004','O+',1,NOW()-
INTERVAL 4 HOUR,'Fulfilled',2;
INSERT INTO request_history(request_id,status,changed_by,changed_at)
SELECT request_id,'Pending',created_by,requested_at FROM blood_requests;
INSERT INTO request_history(request_id,status,changed_by,changed_at)
SELECT request_id,'Approved',1,requested_at+INTERVAL 5 MINUTE FROM blood_requests WHERE status IN ('Approved','Fulfilled');
INSERT INTO request_history(request_id,status,changed_by,changed_at)
SELECT request_id,'Fulfilled',1,requested_at+INTERVAL 10 MINUTE FROM blood_requests WHERE status='Fulfilled';

INSERT INTO blood_stock(donation_id,unit_no,state,request_id)
SELECT n.donation_id,x.num,
 CASE WHEN n.donation_id=7 AND x.num=1 THEN 'Issued'
     WHEN n.screening='Approved' THEN 'Ready'
     WHEN n.screening='Rejected' THEN 'Discarded' ELSE 'Held' END,
 IF(n.donation_id=7 AND x.num=1,4,NULL)
FROM donations n JOIN (SELECT 1 num UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5
UNION SELECT 6) x
 ON x.num<=n.quantity;
INSERT INTO stock_movements(unit_id,movement,actor_id,moved_at)
 SELECT unit_id,'Held',recorded_by,collected_on FROM blood_stock JOIN donations
USING(donation_id);
INSERT INTO stock_movements(unit_id,movement,actor_id,moved_at)
 SELECT unit_id,IF(screening='Approved','Released','Discarded'),reviewed_by,reviewed_at
 FROM blood_stock JOIN donations USING(donation_id) WHERE screening<>'Pending';
INSERT INTO stock_movements(unit_id,movement,actor_id,moved_at)
 SELECT unit_id,'Issued',1,requested_at+INTERVAL 10 MINUTE
 FROM blood_stock JOIN blood_requests USING(request_id);

/*
SQLyog Ultimate v12.4.3 (64 bit)
MySQL - 8.0.32 : Database - erp
*********************************************************************
*/

/*!40101 SET NAMES utf8 */;

/*!40101 SET SQL_MODE=''*/;

/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
CREATE DATABASE /*!32312 IF NOT EXISTS*/`erp` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `erp`;

/* Function  structure for function  `getBaseUnit` */

/*!50003 DROP FUNCTION IF EXISTS `getBaseUnit` */;
DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` FUNCTION `getBaseUnit`(item VARCHAR(38)) RETURNS varchar(100) CHARSET utf8mb4
BEGIN 


	 RETURN    (SELECT UoM FROM packing WHERE itemId=item AND isBase='True' )
	 
	 ; 
 

    END */$$
DELIMITER ;

/* Function  structure for function  `getConversionFactor` */

/*!50003 DROP FUNCTION IF EXISTS `getConversionFactor` */;
DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` FUNCTION `getConversionFactor`(item VARCHAR(38),unit varchar(50)) RETURNS varchar(100) CHARSET utf8mb4
BEGIN 


	 RETURN   (SELECT Qty FROM packing WHERE itemId=item and  UoM=unit)
	 
	 ;
	
 

    END */$$
DELIMITER ;

/* Function  structure for function  `get_show_unit` */

/*!50003 DROP FUNCTION IF EXISTS `get_show_unit` */;
DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` FUNCTION `get_show_unit`(item VARCHAR(38)) RETURNS varchar(100) CHARSET utf8mb4
BEGIN 

 
	 RETURN    (SELECT UoM FROM packing WHERE itemId=item AND IsShow='True' )
	 
	 ; 
 

    END */$$
DELIMITER ;

/* Function  structure for function  `toBase` */

/*!50003 DROP FUNCTION IF EXISTS `toBase` */;
DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` FUNCTION `toBase`(item VARCHAR(38),unit VARCHAR(50),_qty DOUBLE) RETURNS double
BEGIN
    
	-- DECLARE @qty AS int(11);
-- 	SET @qty = 1;
-- 
--      
-- 	set @qty= default 1;#select IFNULL((SELECT Qty FROM packingentity WHERE itemId=item AND UoM=unit),1) ;

	RETURN    _qty/(IFNULL((SELECT Qty FROM packing WHERE itemId=item AND UoM=unit),1))
	;
      

    END */$$
DELIMITER ;

/* Function  structure for function  `toUnit` */

/*!50003 DROP FUNCTION IF EXISTS `toUnit` */;
DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` FUNCTION `toUnit`(item VARCHAR(38),unit VARCHAR(50),baseQty DOUBLE) RETURNS double
BEGIN 


  RETURN    baseQty * (IFNULL((SELECT Qty FROM packing WHERE itemId=item AND UoM=unit),0))
	
	; 

    END */$$
DELIMITER ;

/* Procedure structure for procedure `checkUsage` */

/*!50003 DROP PROCEDURE IF EXISTS  `checkUsage` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `checkUsage`(in _uoM varchar(50), in _itemId varchar(38))
BEGIN 
  
 
	select * from (  
			(SELECT 1 'exists' FROM beginning WHERE Unit=_uoM AND ItemId=_itemId limit 1) 
		UNION ALL
			(SELECT 1 FROM canvass_detail WHERE (UoM=_uoM OR BaseUoM=_uoM) AND ItemId=_itemId limit 1)
		UNION ALL
			(SELECT 1 FROM inventory_detail WHERE   (UoM=_uoM OR BaseUoM=_uoM) AND ItemId=_itemId limit 1)
		UNION ALL
			(SELECT 1 FROM material_request_detail WHERE  (UoM=_uoM OR BaseUoM=_uoM) AND ItemId=_itemId LIMIT 1)
		UNION ALL
			(SELECT 1 FROM po_detail WHERE  (UoM=_uoM OR BaseUoM=_uoM) AND ItemId=_itemId  LIMIT 1)
		UNION ALL
			(SELECT 1 FROM pr_detail WHERE   (UoM=_uoM OR BaseUoM=_uoM) AND ItemId=_itemId LIMIT 1)
		UNION ALL
			(SELECT 1 FROM stockin_detail WHERE  (UoM=_uoM OR BaseUoM=_uoM) AND ItemId=_itemId LIMIT 1)
		UNION ALL
			(SELECT 1 FROM stockout_detail WHERE  (UoM=_uoM OR BaseUoM=_uoM) AND ItemId=_itemId  LIMIT 1)
		UNION ALL
			(SELECT 1  FROM sales.sales_detail WHERE  (Unit=_uoM OR BaseUoM=_uoM) AND ItemId=_itemId   LIMIT 1)
	
	)x limit 1

 
 ;

	END */$$
DELIMITER ;

/* Procedure structure for procedure `generate_calender` */

/*!50003 DROP PROCEDURE IF EXISTS  `generate_calender` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `generate_calender`(IN dateStart DATE,IN dateEnd DATE)
BEGIN


DROP TEMPORARY TABLE IF EXISTS calendar;

CREATE TEMPORARY TABLE calendar( 
Id INT(11) PRIMARY KEY AUTO_INCREMENT,
days DATE NULL);


WHILE dateStart <= dateEnd DO
INSERT INTO calendar SET days=dateStart ;
SET dateStart = DATE_ADD(dateStart, INTERVAL 1 DAY);

END WHILE
  
  
  
  ;
	END */$$
DELIMITER ;

/* Procedure structure for procedure `generate_data` */

/*!50003 DROP PROCEDURE IF EXISTS  `generate_data` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `generate_data`()
BEGIN
  DECLARE i INT DEFAULT 0;
  WHILE i <= 1000000 DO
    INSERT INTO `data` (`datetime`,`value`,`channel`) VALUES (
      FROM_UNIXTIME(UNIX_TIMESTAMP('2014-01-01 01:00:00')+FLOOR(RAND()*31536000)),
      ROUND(RAND()*100,2),
      1
    );
    SET i = i + 1;
  END WHILE;
END */$$
DELIMITER ;

/* Procedure structure for procedure `loadBeginning` */

/*!50003 DROP PROCEDURE IF EXISTS  `loadBeginning` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `loadBeginning`(in CMPID VARCHAR(38), in _branchId varchar(38))
BEGIN
	
	   
SELECT 
        ifnull(BeginingId,'') 'Id',
	`Type`,
	ClassName 'Class',
	Id AS 'ItemId',
	`Code`,
	Description, 
	IFNULL(Qty,0) 'Qty',
	IFNULL(Unit,UoM) AS 'Unit',  
	IFNULL(ConversionFactor,1) AS 'ConversionFactor',  
	IFNULL(Converted,1) AS 'Converted',  
	IFNULL(BaseUoM,UoM) AS 'BaseUoM'  
FROM item_master
LEFT JOIN (
	SELECT 
          id 'BeginingId',
	  ItemId,
	  Qty,
	  Unit,
	  ConversionFactor,
	  Converted,
	  BaseUoM
	FROM beginning
	WHERE branchId=_branchId
	AND dat IS NULL 
	and CompanyId=CMPID
)X ON x.ItemId=id 
WHERE dat IS NULL
and companyId=CMPID
and status='Active'  


;



	END */$$
DELIMITER ;

/* Procedure structure for procedure `LoadItemInventory` */

/*!50003 DROP PROCEDURE IF EXISTS  `LoadItemInventory` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `LoadItemInventory`(
  IN  CMPID VARCHAR (38),
  IN _Branch VARCHAR (38)
)
BEGIN
  SELECT
	item.Id 'ItemId', 
	UPPER(ClassName) 'Class',
	`Code`,
	Description,
	#SUM (toBase (itemId, inventory_detail.UoM, Qty) ) 'Computed',
	toUnit(itemId,get_show_unit(itemId), ReorderPoint)  'ROP',
	#IFNULL(SUM(Converted),0) 'Stocks',
	SUM(toUnit(itemId,get_show_unit(itemId), converted)) 'Stocks',
	get_show_unit(itemId)  'Unit'
  FROM  item_master item
  LEFT JOIN (select MainId,itemId,Converted,BaseUoM,Qty
	from inventory 
	inner join  inventory_detail on inventory.Id=MainId 
	where inventory.CompanyId=CMPID 
	and inventory.BranchId like _Branch 
	and inventory.dat IS NULL
	and inventory_detail.status  IN('Active','Approved','Locked','For Approval') 
	)dtl  ON itemId = item.Id 
  where item.`Type` in('Inventory')
  and item.CompanyId=CMPID
  GROUP BY item.id, ClassName, `Code`, Description,ReorderPoint, UoM
  HAVING Stocks != 0
  order by ClassName,Description,`Code` 
  ; 
   
END */$$
DELIMITER ;

/* Procedure structure for procedure `LoadStockCard` */

/*!50003 DROP PROCEDURE IF EXISTS  `LoadStockCard` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `LoadStockCard`(in CMPID varchar(38),in branches varchar(38),IN _itemId VARCHAR(38) ,in page int,in take int)
BEGIN 
    
	select 
		 inv.Status
		,inv.TransDate
		,inv.Reference
		,inv.`Type`
		,Qty
		,UoM
		,toUnit(itemId,get_show_unit(itemId), converted)  'ToUniQty' 
		,get_show_unit(itemId)  'Unit' 
		,sum(toUnit(itemId,get_show_unit(itemId), converted)) OVER (PARTITION BY  itemId ORDER BY inv.TransDate,inv.cat,invd.sorting) AS 'Running'
		#,sum(Converted) OVER (PARTITION BY  itemId ORDER BY TransDate,cat,sorting) AS Running
	from inventory_detail invd
	inner join inventory inv on inv.Id=MainId
	where ItemId=_itemId 
	and inv.dat is NULL
	AND inv.CompanyId=CMPID
	AND invd.status  IN('Active','Approved','Locked','For Approval') 
	ORDER BY inv.TransDate,inv.cat,sorting 
	LIMIT  page,take 

;
   
 END */$$
DELIMITER ;

/* Procedure structure for procedure `MRFforPROrStockOutDetail` */

/*!50003 DROP PROCEDURE IF EXISTS  `MRFforPROrStockOutDetail` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `MRFforPROrStockOutDetail`(in CMPID VARCHAR(38), in transId varchar (38))
BEGIN  

  SELECT 
	ItemId,
	ItemCode,
	ItemName,
	Qty-IFNULL(toUnit(ItemId,UoM,IFNULL(RQty,0)+IFNULL(PRQty,0)),0) 'Qty',
	UoM,
	Price, 
	Price * Qty-IFNULL(toUnit(ItemId,UoM,IFNULL(RQty,0)+IFNULL(PRQty,0)),0)  as 'Total',
	IFNULL(toUnit(itemId,UoM,Qty-IFNULL(toUnit(itemId,UoM,IFNULL(RQty,0)+IFNULL(PRQty,0)),0)),0)  AS 'Converted',
	ConversionFactor, 
	getBaseUnit(itemId) AS 'BaseUoM' 
  FROM  material_request main
  INNER JOIN material_request_detail ON MainId=main.Id 
  LEFT JOIN (
	SELECT   
		SUM(Converted) 'PRQty' ,
		BaseUoM 'PRUnit',
		ItemId 'PRItem'
	FROM  pr
	INNER JOIN pr_detail ON MainId=pr.id	
	WHERE pr.dat IS NULL
	AND pr.STATUS!='CANCELED'  
	AND MRFId=transId 
	and pr.CompanyId=CMPID
	GROUP BY ItemId,BaseUoM 
	)pro ON pro.PRItem=ItemId  
	
LEFT JOIN (
	SELECT   
		SUM(Converted) 'RQty' ,
		BaseUoM 'RUnit',
		ItemId 'RItem'
	FROM  stock_out
	INNER JOIN stockout_detail ON MainId=stock_out.id	
	WHERE stock_out.dat IS NULL
	AND stock_out.STATUS!='CANCELED'  
	and MRFId=transId 
	AND stock_out.CompanyId=CMPID
	GROUP BY itemId,BaseUoM
	 )sto ON sto.RItem=ItemId  
	
  WHERE main.Id=transId
  AND main.CompanyId=CMPID
  HAVING Qty>0 
  
 ;
    END */$$
DELIMITER ;

/* Procedure structure for procedure `PO_forStockIn_details` */

/*!50003 DROP PROCEDURE IF EXISTS  `PO_forStockIn_details` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `PO_forStockIn_details`(IN branch VARCHAR(38),in transId varchar (38))
BEGIN  
   
  SELECT 
	ItemId,
	ItemCode,
	ItemName,
	Qty-IFNULL(toUnit(itemId,UoM,IFNULL(RQty,0)),0)  'Qty',
	UoM,
	Price, 
	Price * Qty-IFNULL(toUnit(itemId,UoM,IFNULL(RQty,0)),0) as 'Total',
	Qty-IFNULL(toUnit(itemId,UoM,IFNULL(RQty,0)),0) AS 'Converted',
	ConversionFactor, 
	getBaseUnit(itemId) AS 'BaseUoM' 
  FROM  po
  INNER JOIN po_detail ON MainId=po.Id
  LEFT JOIN (
	 SELECT   
		SUM(Converted) 'RQty' ,
		BaseUoM 'RUnit',
		ItemId 'RItem'
	FROM  stock_in
	INNER JOIN stockin_detail ON MainId=stock_in.id	
	WHERE stock_in.dat IS NULL
	AND stock_in.STATUS!='CANCELED' 
	AND `Type`=0  -- PO   
	AND  typeId=transId
	and stock_in.branchId=branch
	GROUP BY itemId,BaseUoM
	 )st ON st.RItem=ItemId
  WHERE po.Id=transId
  and isopen='True'
  AND po.branchId=branch
  HAVING Qty>0  
   
 ;
    END */$$
DELIMITER ;

/* Procedure structure for procedure `proc_browseCanvassForPO` */

/*!50003 DROP PROCEDURE IF EXISTS  `proc_browseCanvassForPO` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `proc_browseCanvassForPO`(in CMPID varchar(38), in branch  varchar(38))
BEGIN
	
	
 select * from ( 
        
SELECT 
	MRFId,
	PRId,  
	c.Id 'CanvassId',
	BranchId,
	Reference,
	TransDate,
	MRFReference,
	PRReference,
	c.Supplier1Id 'SupplierId',
	c.Supplier1Name 'SupplierName',
	Remarks ,
	ok
FROM canvass c
INNER JOIN canvass_detail  ON MainId = c.Id 
left join (select 1 'ok',SupplierId,CanvassId from  po  where po.dat IS NULL)po1 on CanvassId=c.id and SupplierId=c.Supplier1Id
WHERE c.Supplier1Id != '' AND Supplier1Awarded > 0 
AND c.branchId=branch
AND c.CompanyId=CMPID

GROUP BY  c.id having ok IS NULL
 
UNION ALL 

SELECT
	MRFId,
	PRId,  
	c.Id 'CanvassId',
	BranchId,
	Reference,
	TransDate,
	MRFReference,
	PRReference,
	c.Supplier2Id 'SupplierId',
	c.Supplier2Name 'SupplierName',
	Remarks,
	ok
FROM canvass c
INNER JOIN canvass_detail  ON MainId = c.Id
LEFT JOIN (SELECT 1 'ok',SupplierId,CanvassId FROM  po  WHERE po.dat IS NULL)po1 ON CanvassId=c.id AND SupplierId=c.Supplier2Id 
WHERE c.Supplier2Id != '' AND Supplier2Awarded > 0 
and c.branchId=branch
AND c.CompanyId=CMPID
GROUP BY  c.id HAVING ok IS NULL

UNION ALL 

SELECT
	MRFId,
	PRId,  
	c.Id 'CanvassId',
	BranchId,
	Reference,
	TransDate,
	MRFReference,
	PRReference,
	c.Supplier3Id 'SupplierId',
	c.Supplier3Name 'SupplierName',
	Remarks,
	ok
FROM canvass c
INNER JOIN canvass_detail  ON MainId = c.Id
LEFT JOIN (SELECT 1 'ok',SupplierId,CanvassId FROM  po  WHERE po.dat IS NULL)po1 ON CanvassId=c.id AND SupplierId=c.Supplier3Id 
WHERE c.Supplier3Id != '' AND Supplier3Awarded > 0
AND c.branchId=branch
AND c.CompanyId=CMPID
GROUP BY  c.id HAVING ok IS NULL
	
 )x

;

	END */$$
DELIMITER ;

/* Procedure structure for procedure `proc_browseCanvassForPODetail` */

/*!50003 DROP PROCEDURE IF EXISTS  `proc_browseCanvassForPODetail` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `proc_browseCanvassForPODetail`(in  branchIdx varchar(38), in  mainIdx  varchar(38),IN supplier varchar(38))
BEGIN 
	
select * from ( 
	 
SELECT
	d.Id as 'DetailId',
	ItemCode,
	ItemId,
	ItemName,
	UoM,
	PPU1 'Price',
	Supplier1Awarded 'Qty',
	AwardTotal1 'Total',
	ConversionFactor,
	Converted,
	BaseUoM 
FROM canvass c
INNER JOIN canvass_detail d  ON MainId = c.Id
WHERE c.Supplier1Id != '' AND Supplier1Awarded > 0 
AND c.Id=mainIdx
and c.Supplier1Id =supplier
AND c.branchId=branchIdx
GROUP BY  d.Id
 
UNION ALL 

SELECT
	d.Id AS 'DetailId',
	ItemCode,
	ItemId,
	ItemName,
	UoM,
	PPU2 'Price',
	Supplier2Awarded 'Qty',
	AwardTotal1 'Total',
	ConversionFactor,
	Converted,
	BaseUoM 
FROM canvass c
INNER JOIN canvass_detail d  ON MainId = c.Id
WHERE c.Supplier2Id != '' AND Supplier2Awarded > 0 
AND c.Id=mainIdx
AND c.Supplier2Id =supplier
AND c.branchId=branchIdx
GROUP BY  d.Id

UNION ALL  

SELECT
	d.Id AS 'DetailId',
	ItemCode,
	ItemId,
	ItemName,
	UoM,
	PPU3 'Price',
	Supplier3Awarded 'Qty',
	AwardTotal1 'Total' ,
	ConversionFactor,
	Converted,
	BaseUoM
FROM canvass c
INNER JOIN canvass_detail d  ON MainId = c.Id
WHERE c.Supplier3Id != '' AND Supplier3Awarded > 0 
AND c.Id=mainIdx
AND c.Supplier3Id =supplier
AND c.branchId=branchIdx
GROUP BY  d.Id


	
 )x

;

	END */$$
DELIMITER ;

/* Procedure structure for procedure `proc_stock_transfer_receiving_detail` */

/*!50003 DROP PROCEDURE IF EXISTS  `proc_stock_transfer_receiving_detail` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `proc_stock_transfer_receiving_detail`(IN CMPID varchar(38),in transId varchar (38))
BEGIN  
  
  SELECT 
	ItemId,
	ItemCode,
	ItemName,
	Qty-IFNULL(toUnit(itemId,UoM,IFNULL(RQty,0)),0)  'Qty',
	UoM,
	Price, 
	Price * IFNULL(toUnit(itemId,UoM,Qty-IFNULL(toUnit(itemId,UoM,IFNULL(RQty,0)),0)),0) as 'Total',
	IFNULL(toUnit(itemId,UoM,Qty-IFNULL(toUnit(itemId,UoM,IFNULL(RQty,0)),0)),0) AS 'Converted',
	ConversionFactor, 
	getBaseUnit(itemId) AS 'BaseUoM' 
  FROM  stock_transfer st
  INNER JOIN stock_transfer_detail ON MainId=st.Id
  LEFT JOIN (
	 SELECT   
		SUM(Converted) 'RQty' ,
		BaseUoM 'RUnit',
		ItemId 'RItem'
	FROM  stock_transfer_rr rr
	INNER JOIN stock_transfer_rr_detail ON MainId=rr.id	
	WHERE rr.dat IS NULL
	AND rr.STATUS!='CANCELED'  
	AND  rr.id=transId
	and rr.CompanyId=CMPID
	GROUP BY itemId,BaseUoM
	 )st ON st.RItem=ItemId
  WHERE st.Id=transId
  AND   st.CompanyId=CMPID
  HAVING Qty>0 
   
   ;
    END */$$
DELIMITER ;

/* Procedure structure for procedure `sales_find_product` */

/*!50003 DROP PROCEDURE IF EXISTS  `sales_find_product` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `sales_find_product`(in CMPID varchar(38), in param varchar(255), in page int,in take int)
BEGIN
	 
SELECT 
	p.Id 'Id',
	m.Id 'ItemId',
	pk.UnitCode  'Code' ,
	pk.UnitDescription 'ShortName' ,
	m.Description,
	m.Generic,
	m.ClassName,
	m.Type,
	m.Storage,
	pk.UoM,
	VatExempted,
	p.Price1,
	p.Price2,
	p.Price3,
	p.Price4, 
	pk.Qty ,
	pk.isBase,
	getBaseUnit(m.Id) 'BaseUoM',
	pk.Cost 'UnitCost'
FROM  item_master m 
INNER JOIN packing pk on pk.itemId=m.id
INNER JOIN  price_list p ON PackingId =  pk.Id 
where m.dat IS NULL
and p.Include='True'
and (Description LIKE  param OR unitDescription LIKE param or Generic like param OR ClassName LIKE param  or UnitCode like param )  
and m.status='Active'
and m.dat IS NULL
and m.CompanyId=CMPID
limit  page,take
    
    ;

	END */$$
DELIMITER ;

/* Procedure structure for procedure `sales_find_product_code` */

/*!50003 DROP PROCEDURE IF EXISTS  `sales_find_product_code` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `sales_find_product_code`(IN CMPID VARCHAR(38),in param varchar(255))
BEGIN
	 
SELECT 
	p.Id 'Id',
	m.Id 'ItemId',
	pk.UnitCode  'Code' ,
	pk.UnitDescription 'ShortName' ,
	m.Description,
	m.Generic,
	m.ClassName,
	m.Type,
	m.Storage,
	pk.UoM,
	VatExempted,
	p.Price1,
	p.Price2,
	p.Price3,
	p.Price4, 
	pk.Qty ,
	pk.isBase,
	getBaseUnit(m.Id) 'BaseUoM',
	pk.Cost 'UnitCost'
FROM  item_master m 
INNER JOIN packing pk ON pk.itemId=m.id
INNER JOIN  price_list p ON PackingId =  pk.Id 
WHERE m.dat IS NULL
AND p.Include='True'
AND UnitCode = param    
AND m.status='Active'
AND m.dat IS NULL
and m.CompanyId= CMPID 
    
    ;

	END */$$
DELIMITER ;

/* Procedure structure for procedure `sales_monthly_sales` */

/*!50003 DROP PROCEDURE IF EXISTS  `sales_monthly_sales` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `sales_monthly_sales`(in cmpId varchar(38), df date,in dt date)
BEGIN
	
	
CALL generate_calender(df,dt);

SELECT  days 'Date',sum( IFNULL(Total,0.00) )'Sales'   FROM calendar 
LEFT JOIN
(SELECT  
	transDate,
	SUM(totalDue) 'Total' FROM  sales 
	WHERE STATUS='Active'  and
	companyId=cmpId and 
	date(transDate) between df and dt
 GROUP BY transDate)X ON DATE(x.transDate)=days
 group by days
 ORDER BY days
 
 ;

	END */$$
DELIMITER ;

/* Procedure structure for procedure `sales_PerProduct` */

/*!50003 DROP PROCEDURE IF EXISTS  `sales_PerProduct` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `sales_PerProduct`(in df date,in dt date,in page int,in take int)
BEGIN  
 
 SELECT 
 DATE(TransDate) 'TransDate',
 item.Code,
 item.Description,
 UoM
 ,SUM(Converted) 'Qty'
 FROM sales INNER JOIN sales_detail ON MainId=sales.Id
 INNER JOIN item_master item ON item.id=ItemId 
 WHERE sales.TransDate BETWEEN df and dt
 and sales.Status='Active'
 GROUP BY ItemId,DATE(TransDate)
 ORDER BY Description  asc
 LIMIT page,take
 
 ;

	END */$$
DELIMITER ;

/* Procedure structure for procedure `sales_price_list_setup` */

/*!50003 DROP PROCEDURE IF EXISTS  `sales_price_list_setup` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `sales_price_list_setup`(IN CMPID VARCHAR(38),IN page int,in take int,IN param VARCHAR(38))
BEGIN  
 
	SELECT  
	pk.id 'PackingId',
	IFNULL(pl.Include,'False') 'Include',
	IFNULL(pl.Id,'') 'Id',
	pk.isBase,
	pk.ItemId,
	pk.Qty,
	pk.UoM, 
	pk.UnitCode 'Code' ,
	IFNULL(pl.VatExempted,False) 'VatExempted',
	IFNULL(pl.SamePrice,false) 'SamePrice',
	IFNULL(pl.Price1,0) 'Price1',
	IFNULL(pl.Price2,0) 'Price2',
	IFNULL(pl.Price3,0) 'Price3',
	IFNULL(pl.Price4,0) 'Price4', 
	ClassName,
	`Type`, 
	Description,
	IFNULL(pk.UnitDescription,ShortName) 'UnitDescription',
	Generic  
FROM packing pk
inner join item_master item on pk.ItemId=item.id
LEFT JOIN (select * from price_list where CompanyId=CMPID)pl ON pk.id=PackingId
WHERE item.dat IS NULL 
AND (Description LIKE  param OR Generic LIKE param  OR pk.UnitCode LIKE param)  
and item.CompanyId=CMPID
and pk.CompanyId=CMPID
order by item.description,pk.cat asc 
limit page,take 
 
 ;

	END */$$
DELIMITER ;

/* Procedure structure for procedure `sales_summary` */

/*!50003 DROP PROCEDURE IF EXISTS  `sales_summary` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `sales_summary`(in df date,in dt date,in page int,in take int)
BEGIN  
  
 SELECT  *
 FROM sales 
 WHERE TransDate BETWEEN df and dt
 and sales.Status='Active'  
 ORDER BY  cat  ASC
 LIMIT page,take
 
 
 
 ;

	END */$$
DELIMITER ;

/* Procedure structure for procedure `sales_top_grossing` */

/*!50003 DROP PROCEDURE IF EXISTS  `sales_top_grossing` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `sales_top_grossing`(in df date,in dt date,in page int,in take int)
BEGIN  

SELECT  
	 item.Code,
	 item.Description,
	 UoM , 
	 item.Cost *   SUM(Converted) 'Cost',
	 SUM(SubTotal) 'TotalSales',
	 SUM(SubTotal)-item.Cost * SUM(Converted)  'Gross',
	 0.00 AS 'Percentage' 
FROM sales INNER JOIN sales_detail detail ON MainId=sales.Id
INNER JOIN item_master item ON item.id=ItemId  
WHERE sales.TransDate BETWEEN df AND dt
 AND sales.Status='Active'
GROUP BY itemId 
ORDER BY Gross DESC
LIMIT page,take  
 
 ;
 

	END */$$
DELIMITER ;

/* Procedure structure for procedure `sales_top_product_qty` */

/*!50003 DROP PROCEDURE IF EXISTS  `sales_top_product_qty` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `sales_top_product_qty`(in df date,in dt date,in page int,in take int)
BEGIN  
 
 SELECT 
 item.Code,
 item.Description,
 UoM
 ,SUM(Converted) 'Qty'
 FROM sales INNER JOIN sales_detail ON MainId=sales.Id
 INNER JOIN item_master item ON item.id=ItemId 
 WHERE sales.TransDate BETWEEN df and dt
 AND sales.Status='Active'
 GROUP BY ItemId  
 ORDER BY Qty DESC
 LIMIT page,take
 
 ;

	END */$$
DELIMITER ;

/* Procedure structure for procedure `Transfer_forStockIn_details` */

/*!50003 DROP PROCEDURE IF EXISTS  `Transfer_forStockIn_details` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`root`@`localhost` PROCEDURE `Transfer_forStockIn_details`(IN CMPID varchar(38),in transId varchar (38))
BEGIN 
  
  
  
  SELECT 
	ItemId,
	ItemCode,
	ItemName,
	Qty-IFNULL(toUnit(itemId,UoM,IFNULL(RQty,0)),0)  'Qty',
	UoM,
	Price, 
	Price * IFNULL(toUnit(itemId,UoM,Qty-IFNULL(toUnit(itemId,UoM,IFNULL(RQty,0)),0)),0) as 'Total',
	IFNULL(toUnit(itemId,UoM,Qty-IFNULL(toUnit(itemId,UoM,IFNULL(RQty,0)),0)),0) AS 'Converted',
	ConversionFactor, 
	getBaseUnit(itemId) AS 'BaseUoM' 
  FROM  stock_out
  INNER JOIN stockout_detail ON MainId=stock_out.Id
  LEFT JOIN (
	 SELECT   
		SUM(Converted) 'RQty' ,
		BaseUoM 'RUnit',
		ItemId 'RItem'
	FROM  stock_in
	INNER JOIN stockin_detail ON MainId=stock_in.id	
	WHERE stock_in.dat IS NULL
	AND stock_in.STATUS!='CANCELED' 
	AND `Type`=1  -- Transfer  
	AND  typeId=transId
	and stock_in.CompanyId=CMPID
	GROUP BY itemId,BaseUoM
	 )st ON st.RItem=ItemId
  WHERE stock_out.Id=transId
  AND   stock_out.CompanyId=CMPID
  HAVING Qty>0 
   
   ;
    END */$$
DELIMITER ;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

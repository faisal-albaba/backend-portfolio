use MiniMyThings;
select * from [order] where ID = 3;


select * from OrderStatusHistory where OrderID = 3;

select * from Orderline where OrderID = 3;

select * from OrderProductOption where OrderLineID in (select ID from Orderline where OrderID = 3);


select * from Product where ID in (select ProductID from Orderline where OrderID in (3, 2, 1));
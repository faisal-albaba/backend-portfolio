use OnMyWay;
select * from [ProductAndProductOption] left join ProductOption on [ProductAndProductOption].ProductOptionId = ProductOption.Id;


select * from OptionGroup
update Product set Price = 5 where ID = 1;






select * from [Product] 





select * from Product left join ProductAndOptionGroup on Product.ID = ProductAndOptionGroup.ProductId left join ProductOption on ProductAndProductOption.ProductOptionID = ProductOption.ID;
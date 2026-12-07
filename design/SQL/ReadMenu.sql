use OnMyWay;

select * from store s  left join StoreSection ss on s.Id = ss.StoreID left join Product p on ss.Id = p.StoreSectionID left join ProductAndProductOption ppo on ppo.ProductId = p.ID left join ProductOption po on po.Id = ppo.ProductOptionID where p.Id = 1;

select * from ProductAndOptionGroup

select * from product;



select * from UserLocation

delete from UserLocation where Id = 7;






select * from [order]


SELECT * FROM ORDERLINE


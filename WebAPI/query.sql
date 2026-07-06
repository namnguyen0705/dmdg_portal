alter proc dm_CongViecDinhMucGetById @IdDinhMuc INT = NULL as begin
	select * from dm_CongViecDinhMuc cv join dm_ChuongMucDinhMuc cm on cv.IDChuongMucDinhMuc = cm.IDChuongMucDinhMuc
	where (
	--@IdDinhMuc is null or 
	cm.IDDinhMuc = @IdDinhMuc) order by cv.Ma asc
end
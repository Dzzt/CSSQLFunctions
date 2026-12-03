create function GetStrConvType(@typename nvarchar(25) ='')
returns int
as
begin

	declare @resultX int
	set @resultX = case @typename
		when 'vbUpperCase' then 1
		when 'vbLowerCase' then 2
		when 'vbProperCase' then 3
		when 'vbWide' then 4
		when 'vbNarrow' then 8
		when 'vbKatakana' then 16
		when 'vbHiragana' then 32
		when 'vbUnicode' then 64
		when 'vbFromUnicode' then 128
		else 999
	end

	return @resultX
end
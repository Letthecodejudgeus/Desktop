module register_v(clk,clr,data_in,data_out,latch);
input  [7:0] data_in;
output [7:0] data_out;
input  latch,clk,clr;
reg 	 [7:0] data_out;
always @(posedge clk or negedge clr)
begin
	if(!clr) 
	begin
	   data_out<=8'b0;
		
	end
	else
		begin
			if (latch) 		data_out<=data_in; 
			else   data_out<=data_out;
		end
end
endmodule

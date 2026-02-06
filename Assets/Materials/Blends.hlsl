#ifndef _BLENDS_INCLUDED_
#define _BLENDS_INCLUDED_

float aaStep(float compValue, float gradient){
	float halfChange = fwidth(gradient) / 2;
	//base the range of the inverse lerp on the change over one pixel
	float lowerEdge = compValue - halfChange;
	float upperEdge = compValue + halfChange;
	//do the inverse interpolation
	float stepped = (gradient - lowerEdge) / (upperEdge - lowerEdge);
	stepped = saturate(stepped);
	return stepped;
}

float4 AlphaBlend(float4 top, float4 bottom)
{
	if (top.a > 1) return float4(top.rgb * top.a, top.a);
	float3 col = (top.rgb * top.a) + (bottom.rgb * (1 - top.a));
	return float4(col, top.a + bottom.a * (1 - top.a));
}
			
float4 AdditiveBlend(float4 top, float4 bottom)
{
	float3 col = (top.rgb * top.a) + (bottom.rgb);
	return float4(col, top.a + bottom.a);
}

#endif // _BLENDS_INCLUDED_
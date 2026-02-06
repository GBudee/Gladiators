#ifndef _HEXMATH_INCLUDED_
#define _HEXMATH_INCLUDED_

#define SQRTOFTHREE 1.732051
#define ONETHIRD .333333
            
float _HexSpacing;

float AsInt(float f)
{
	return floor(f + .5);
}

float4 AsHexCoords(float2 worldPos, out int2 sextant)
{
	float2 hexCoords = float2
	(
		2 * ONETHIRD * worldPos.x / _HexSpacing,
		((-ONETHIRD * worldPos.x) + (SQRTOFTHREE * ONETHIRD * worldPos.y)) / _HexSpacing
	);
	float3 cubeCoords = float3(hexCoords.xy, -hexCoords.x - hexCoords.y);

	float rx = AsInt(cubeCoords.x);
	float ry = AsInt(cubeCoords.y);
	float rz = AsInt(cubeCoords.z);
	float3 diff = float3(rx - cubeCoords.x, ry - cubeCoords.y, rz - cubeCoords.z);
	float3 absDiff = abs(diff);
	
	float vicinity;
	if (absDiff.x > absDiff.y && absDiff.x > absDiff.z) {
		rx = -ry - rz;
		if (absDiff.y < absDiff.z)
		{
			sextant = diff.y > 0 ? int2(1, 0) : int2(-1, 0); // NE : SW
			vicinity = absDiff.z + .5 * absDiff.y;
		}
		else
		{
			sextant = diff.z > 0 ? int2(1, -1) : int2(-1, 1); // SE : NW
			vicinity = absDiff.y + .5 * absDiff.z;
		}
	}
	else if (absDiff.y > absDiff.z)
	{
		ry = -rx - rz;
		if (absDiff.x < absDiff.z)
		{
			sextant = diff.x > 0 ? int2(0, 1) : int2(0, -1); // N : S
			vicinity = absDiff.z + .5 * absDiff.x;
		}
		else
		{
			sextant = diff.z < 0 ? int2(1, -1) : int2(-1, 1); // SE : NW
			vicinity = absDiff.x + .5 * absDiff.z;
		}
	}
	else{
		rz = -rx - ry;
		if (absDiff.x < absDiff.y)
		{
			sextant = diff.x < 0 ? int2(0, 1) : int2(0, -1); // N : S
			vicinity = absDiff.y + .5 * absDiff.x;
		}
		else
		{
			sextant = diff.y < 0 ? int2(1, 0) : int2(-1, 0); // NE : SW
			vicinity = absDiff.x + .5 * absDiff.y;
		}
	}
	return float4(rx, ry, rz, vicinity);
}

int2 ClockwiseRot(int2 sextant)
{
	if (sextant.x == 0 && sextant.y == 1) // N
		return int2(1, 0); // NE
	if (sextant.x == 1 && sextant.y == 0) // NE
		return int2(1, -1); // SE
	if (sextant.x == 1 && sextant.y == -1) // SE
		return int2(0, -1); // S
	if (sextant.x == 0 && sextant.y == -1) // S
		return int2(-1, 0); // SW
	if (sextant.x == -1 && sextant.y == 0) // SW
		return int2(-1, 1); // NW
	if (sextant.x == -1 && sextant.y == 1) // NW
		return int2(0, 1); // N
	return int2(0, 0);
}

int2 CounterClockwiseRot(int2 sextant)
{
	if (sextant.x == 0 && sextant.y == 1) // N
		return int2(-1, 1); // NW
	if (sextant.x == -1 && sextant.y == 1) // NW
		return int2(-1, 0); // SW
	if (sextant.x == -1 && sextant.y == 0) // SW
		return int2(0, -1); // S
	if (sextant.x == 0 && sextant.y == -1) // S
		return int2(1, -1); // SE
	if (sextant.x == 1 && sextant.y == -1) // SE
		return int2(1, 0); // NE
	if (sextant.x == 1 && sextant.y == 0) // NE
		return int2(0, 1); // N
	return int2(0, 0);
}

float2 SextantCorner_Right(int2 sextant)
{
	if (sextant.x == 0 && sextant.y == 1) // N
		return float2(.5, SQRTOFTHREE * .5) * _HexSpacing;
	if (sextant.x == 1 && sextant.y == 0) // NE
		return float2(1, 0) * _HexSpacing;
	if (sextant.x == 1 && sextant.y == -1) // SE
		return float2(.5, -SQRTOFTHREE * .5) * _HexSpacing;
	if (sextant.x == 0 && sextant.y == -1) // S
		return float2(-.5, -SQRTOFTHREE * .5) * _HexSpacing;
	if (sextant.x == -1 && sextant.y == 0) // SW
		return float2(-1, 0) * _HexSpacing;
	if (sextant.x == -1 && sextant.y == 1) // NW
		return float2(-.5, SQRTOFTHREE * .5) * _HexSpacing;
	return float2(0, 0);
}

float2 SextantCorner_Left(int2 sextant)
{
	if (sextant.x == 0 && sextant.y == 1) // N
		return float2(-.5, SQRTOFTHREE * .5) * _HexSpacing;
	if (sextant.x == 1 && sextant.y == 0) // NE
		return float2(.5, SQRTOFTHREE * .5) * _HexSpacing;
	if (sextant.x == 1 && sextant.y == -1) // SE
		return float2(1, 0) * _HexSpacing;
	if (sextant.x == 0 && sextant.y == -1) // S
		return float2(.5, -SQRTOFTHREE * .5) * _HexSpacing;
	if (sextant.x == -1 && sextant.y == 0) // SW
		return float2(-.5, -SQRTOFTHREE * .5) * _HexSpacing;
	if (sextant.x == -1 && sextant.y == 1) // NW
		return float2(-1, 0) * _HexSpacing;
	return float2(0, 0);
}

float2 AsWorldCoords(float2 hexCoords)
{
	return float2
	(
		_HexSpacing * (1.5f * hexCoords.x),
		_HexSpacing * (SQRTOFTHREE * .5f * hexCoords.x + SQRTOFTHREE * hexCoords.y)
	);
}

#endif // _HEXMATH_INCLUDED_
/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 hash33(vec3 p) {
	p = fract(p * vec3(443.897, 441.423, 437.195));
	p += dot(p, p.yxz + 19.19);
	return fract(vec3((p.x + p.y) * p.z, (p.x + p.z) * p.y, (p.y + p.z) * p.x));
}

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
	return a + b * cos(6.28318 * (c * t + d));
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
	vec2 st = uv * uScale;
	vec2 i_st = floor(st);
	vec2 f_st = fract(st);
	
	float m1 = 8.0;
	float m2 = 8.0;
	vec2 m_diff = vec2(0.0);
	vec2 m_id = vec2(0.0);
	
	for (int y = -1; y <= 1; y++) {
		for (int x = -1; x <= 1; x++) {
			vec2 neighbor = vec2(float(x), float(y));
			vec3 seed = hash33(vec3(i_st + neighbor, 1.0));
			vec2 pos = neighbor + 0.5 + 0.5 * sin(t + 6.28318 * seed.xy);
			vec2 diff = pos - f_st;
			float dist = length(diff);
			if (dist < m1) {
				m2 = m1;
				m1 = dist;
				m_diff = diff;
				m_id = i_st + neighbor;
			} else if (dist < m2) {
				m2 = dist;
			}
		}
	}
	
	float edge = m2 - m1;
	float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
	float glow = pow(max(0.0, 1.0 - edge * uEdgeGlow), 2.0);
	
	vec3 cellHash = hash33(vec3(m_id, 2.0));
	float colorVal = fract(cellHash.x + hueShift);
	vec3 baseColor = palette(colorVal, vec3(0.5,0.5,0.5), vec3(0.5,0.5,0.5), vec3(1.0,1.0,1.0), vec3(0.0,0.33,0.67));
	
	float facet = dot(m_diff, normalize(cellHash.xy - 0.5)) * uFacetDepth;
	vec3 col = baseColor * (0.6 + 0.4 * facet + audioBoost * 0.4);
	
	vec3 cyanMagenta = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.8), cellHash.z);
	col += cyanMagenta * glow * (1.2 + audioBoost);
	
	gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

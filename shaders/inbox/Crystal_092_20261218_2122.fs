/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec2 hash22(vec2 p) {
	p = fract(p * vec2(234.34, 435.34));
	p += dot(p, p + 34.23);
	return fract(vec2(p.x * p.y));
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
	vec2 st = uv * uScale;
	
	vec2 i_st = floor(st);
	vec2 f_st = fract(st);
	
	float d = 1.0;
	vec2 nearestCenter = vec2(0.0);
	for (int y = -1; y <= 1; y++) {
		for (int x = -1; x <= 1; x++) {
			vec2 neighbor = vec2(float(x), float(y));
			vec2 p = hash22(i_st + neighbor);
			vec2 center = neighbor + 0.5 + 0.4 * vec2(sin(t + p.x * 6.28), cos(t + p.y * 6.28));
			float dist = length(f_st - center);
			if (dist < d) {
				d = dist;
				nearestCenter = center;
			}
		}
	}
	
	vec2 normal = normalize(f_st - nearestCenter + 0.001);
	float audioPulse = pow(clamp(uAudioMed, 0.0, 1.0), 2.5);
	
	float rSample = dot(uv + normal * uDispersion, vec2(0.707));
	float gSample = dot(uv, vec2(0.707));
	float bSample = dot(uv - normal * uDispersion, vec2(-0.707));
	
	vec3 gemColor = vec3(
		sin(rSample * 10.0 + t + hueShift * 6.28),
		sin(gSample * 10.0 + t + 2.09 + hueShift * 6.28),
		sin(bSample * 10.0 + t + 4.18 + hueShift * 6.28)
	) * 0.5 + 0.5;
	
	float caustic = pow(1.0 - d, 3.0) * (1.5 + audioPulse * 2.0);
	float specular = pow(max(0.0, 1.0 - d * 2.5), 4.0) * 2.0;
	
	vec3 col = gemColor * caustic * uGlow + vec3(specular);
	col *= smoothstep(0.5, 0.1, length(uv));
	
	float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
	gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}

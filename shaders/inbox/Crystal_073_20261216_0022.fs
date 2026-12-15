/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 15.0 }, { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.8, 0.2, 1.0, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
	vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
	vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
	return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec2 hash2(vec2 p) {
	p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
	return -1.0 + 2.0 * fract(sin(p) * 43758.5453123);
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
	
	vec2 st = uv * facetDensity;
	vec2 i = floor(st);
	vec2 f = fract(st);
	
	float mdist = 10.0;
	vec2 mpoint = vec2(0.0);
	for (int y = -1; y <= 1; y++) {
		for (int x = -1; x <= 1; x++) {
			vec2 neighbor = vec2(float(x), float(y));
			vec2 point = hash2(i + neighbor);
			point = 0.5 + 0.5 * sin(t + 6.2831 * point);
			vec2 diff = neighbor + point - f;
			float dist = length(diff);
			if (dist < mdist) {
				mdist = dist;
				mpoint = diff;
			}
		}
	}
	
	float facetEdge = smoothstep(0.0, 0.08, mdist);
	float caustic = pow(1.0 - mdist, 3.0) * (1.0 + audioMed * 1.5);
	
	float r_val = sin(mdist * 12.0 - t * 2.0);
	float g_val = sin(mdist * 12.0 - t * 2.0 + 2.0 * dispersion);
	float b_val = sin(mdist * 12.0 - t * 2.0 + 4.0 * dispersion);
	
	vec3 colR = hsv2rgb(vec3(fract(hueShift + mdist * 0.5), 0.9, 1.0)) * max(0.0, r_val);
	vec3 colG = hsv2rgb(vec3(fract(hueShift + mdist * 0.5 + 0.1), 0.9, 1.0)) * max(0.0, g_val);
	vec3 colB = hsv2rgb(vec3(fract(hueShift + mdist * 0.5 + 0.2), 0.9, 1.0)) * max(0.0, b_val);
	
	vec3 crystalCol = (colR + colG + colB) * caustic * gemColor.rgb;
	crystalCol += vec3(1.0 - facetEdge) * 0.8 * glowIntensity;
	
	vec3 finalCol = clamp(crystalCol * (0.8 + audioHigh * 0.4), 0.0, 1.0);
	float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
	
	gl_FragColor = vec4(finalCol, alpha);
}

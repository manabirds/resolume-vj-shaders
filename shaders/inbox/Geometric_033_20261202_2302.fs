/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.5 } ] }*/

vec3 hsv2rgb(vec3 c) {
	vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
	vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
	return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float t = TIME * speed * 0.5;
	
	float r = length(uv);
	float a = atan(uv.y, uv.x);
	
	int petals = int(complexity);
	float sa = 3.14159265 / float(petals);
	state: a = mod(a, sa * 2.0);
	a = abs(a - sa);
	
	vec2 p = vec2(cos(a), sin(a)) * r;
	
	float d = 0.0;
	vec3 col = vec3(0.0);
	
	for(int i = 1; i <= 4; i++) {
		float fi = float(i);
		float z = t + fi * 0.5;
		vec2 st = p * (r * fi + 0.2);
		float pat = sin(st.x * 10.0 + z) * cos(st.y * 10.0 - z);
		float lineDist = abs(pat) / sqrt(dot(st, st) + 0.1);
		float glow = 0.02 / (lineDist + 0.05);
		vec3 c = hsv2rgb(vec3(fract(hueShift + fi * 0.15 + t * 0.1), 0.8, 1.0));
		col += c * glow * glowIntensity;
	}
	
	float centerGlow = 0.05 / (r + 0.05);
	col += hsv2rgb(vec3(hueShift + t * 0.05, 0.5, 1.0)) * centerGlow * glowIntensity;
	
	float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
	gl_FragColor = vec4(col, alpha);
}
/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.283 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 2.0, "MIN": -5.0, "MAX": 5.0 } ] }*/

mat2 rot(float a) {
	float c = cos(a), s = sin(a);
	return mat2(c, -s, s, c);
}

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
	return a + b * cos(6.28318 * (c * t + d));
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float t = TIME * speed * 0.2;
	
	float d = length(uv);
	float a = atan(uv.y, uv.x);
	
	vec2 p = uv;
	vec3 finalColor = vec3(0.0);
	
	for (float i = 1.0; i < 4.0; i++) {
		p = abs(p) / dot(p, p) - vec2(0.5, 0.4);
		p *= rot(t * 0.2 + twist * 0.1);
		float l = length(p);
		vec3 col = palette(l + t + hueShift/6.283, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
		finalColor += col * exp(-l * complexity * 0.5);
	}
	
	finalColor *= glowIntensity * (1.0 - smoothstep(0.0, 1.5, d));
	finalColor = clamp(finalColor, 0.0, 1.0);
	
	gl_FragColor = vec4(finalColor, 1.0);
}
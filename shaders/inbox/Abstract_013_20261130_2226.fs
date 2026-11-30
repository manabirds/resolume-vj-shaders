/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 } ] }*/

mat2 rotate(float a) {
	float s = sin(a), c = cos(a);
	return mat2(c, -s, s, c);
}

float noise(vec2 p) {
	return sin(p.x) * cos(p.y);
}

float fbm(vec2 p) {
	float f = 0.0;
	float w = 0.5;
	for (int i = 0; i < 4; i++) {
		f += w * noise(p);
		p *= 2.0;
		p *= rotate(0.4);
		w *= 0.5;
	}
	return f;
}

vec3 palette(float t, vec3 d) {
	vec3 a = vec3(0.1, 0.2, 0.4);
	vec3 b = vec3(0.2, 0.4, 0.6);
	vec3 c = vec3(1.0, 1.0, 1.0);
	return a + b * cos(6.28318 * (c * t + d));
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	uv *= zoom;
	
	float t = TIME * speed * 0.2;
	uv *= rotate(t * 0.1);
	
	vec2 q = vec2(fbm(uv + t), fbm(uv - t));
	vec2 r = vec2(fbm(uv + q + t * 0.5), fbm(uv + q - t * 0.5));
	
	float f = fbm(uv + r * complexity);
	
	vec3 color = palette(f + hueShift, vec3(0.0, 0.3, 0.7));
	
	float vig = 1.0 - length(uv / zoom) * 0.5;
	color *= vig;
	color *= glowIntensity;
	
	color = clamp(color, 0.0, 1.0);
	gl_FragColor = vec4(color, 1.0);
}
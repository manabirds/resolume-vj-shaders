/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
	vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
	vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
	return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
	float a = atan(uv.y, uv.x);
	float r = length(uv);
	
	float rot = t * rotationSpeed;
	a += rot;
	float segments = density;
	a = mod(a, 6.2831853 / segments) - (3.1415926 / segments);
	vec2 p = vec2(cos(a), sin(a)) * r;
	
	float depth = 1.0 / (r + 0.1) + t * 2.0;
	float pattern = sin(p.x * 10.0 + depth) * cos(p.y * 10.0 - depth);
	
	float audioBoost = 1.0 + audioBass * 0.5;
	float ring = sin(r * 20.0 - t * 4.0 + audioVolume * 3.0);
	ring = smoothstep(0.7, 1.0, abs(ring));
	
	float shape = smoothstep(0.0, 0.05, abs(p.x) - 0.02) * smoothstep(0.0, 0.05, abs(p.y) - 0.02);
	float colVal = (1.0 - shape) * ring * (1.0 / (r * 2.0 + 0.2));
	
	float baseHue = fract(hueShift + r * 0.2 - t * 0.05);
	vec3 baseCol = hsv2rgb(vec3(baseHue, 0.8, 1.0)) * primaryColor.rgb;
	
	vec3 finalCol = baseCol * colVal * glowIntensity * audioBoost;
	finalCol += baseCol * smoothstep(0.8, 1.0, sin(r * 10.0 + t)) * 0.5;
	
	gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}

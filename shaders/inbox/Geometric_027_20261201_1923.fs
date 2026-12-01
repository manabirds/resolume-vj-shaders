/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "rotation", "TYPE": "float", "DEFAULT": 0.0, "MIN": -3.14, "MAX": 3.14 } ] }*/

vec3 palette(float t) {
	vec3 a = vec3(0.5, 0.5, 0.5);
	vec3 b = vec3(0.5, 0.5, 0.5);
	vec3 c = vec3(1.0, 1.0, 1.0);
	vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
	return a + b * cos(6.28318 * (c * t + d));
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	uv *= zoom;
	
	float t = TIME * speed * 0.2;
	
	// Rotate
	float ang = rotation + t * 0.1;
	mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
	uv *= rot;
	
	vec2 uv0 = uv;
	vec3 finalColor = vec3(0.0);
	
	for (float i = 0.0; i < 3.0; i++) {
		uv = fract(uv * 1.5) - 0.5;
		
		float d = length(uv) * exp(-length(uv0));
		
		// Kaleidoscopic symmetry
		float a = atan(uv.y, uv.x);
		float numSlices = complexity;
		// a = mod(a, 6.28318 / numSlices) - (6.28318 / numSlices) * 0.5;
		a = abs(fract(a * numSlices / 6.28318) - 0.5) * (6.28318 / numSlices);
		uv = vec2(cos(a), sin(a)) * length(uv);
		
		vec3 col = palette(length(uv0) + i * 0.3 + t);
		
		d = sin(d * 8.0 + t) / 8.0;
		d = abs(d);
		
		d = pow(0.01 / d, 1.2);
		
		finalColor += col * d;
	}
	
	finalColor *= glowIntensity;
	// Soft highlight compression and dark background
	finalColor = finalColor / (1.0 + finalColor);
	
	gl_FragColor = vec4(finalColor, 1.0);
}
/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.0, "MIN": -3.14, "MAX": 3.14 } ] }*/

vec3 hsv2rgb(vec3 c) {
	vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
	vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
	return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	uv *= scale;
	float t = TIME * speed;
	
	float r = length(uv);
	float a = atan(uv.y, uv.x);
	
	// Reactor core rings and turbine blades
	float blade = sin(a * density + t) * 0.5 + 0.5;
	float ring1 = abs(sin(r * 10.0 - t * 2.0));
	float ring2 = smoothstep(0.3, 0.32, r) - smoothstep(0.48, 0.5, r);
	
	// Toothed gear effect
	float gear = step(0.7, sin(a * 16.0) * 0.5 + 0.5) * step(0.5, r) * step(r, 0.7);
	
	// Central plasma core
	float core = 0.1 / (r + 0.05 * sin(t * 5.0 + a * 4.0));
	
	// Laser reticles and sweeps
	float sweep = step(abs(mod(a + t, 6.28) - 3.14), 0.1) * step(r, 0.9);
	
	float pattern = (blade * 0.3 + ring1 * 0.4 + ring2 * 0.8 + gear * 0.5 + core * 0.5 + sweep * 0.8);
	pattern *= (1.0 + pulse * sin(t * 4.0));
	
	vec3 baseColor = hsv2rgb(vec3(fract(0.58 + hueShift + r * 0.2), 0.8, pattern * glowIntensity));
	vec3 col = baseColor * pattern;
	
	// Vignette and background clamping
	col *= smoothstep(1.5, 0.2, r);
	
	float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
	gl_FragColor = vec4(col, alpha);
}
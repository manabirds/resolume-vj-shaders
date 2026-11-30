/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "laserCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 } ] }*/

vec3 hsv2rgb(vec3 c) {
	vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
	vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
	return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float t = TIME * speed;
	
	vec3 col = vec3(0.0);
	
	// Cyber Grid
	vec2 p = uv;
	float perspective = 1.0 / (p.y + 0.8);
	if (p.y < 0.0) {
		vec2 gridCoord = vec2(p.x * perspective, perspective - t * 2.0);
		vec2 grid = fract(gridCoord * gridDensity) - 0.5;
		float line = smoothstep(0.4, 0.45, abs(grid.x)) * smoothstep(0.4, 0.45, abs(grid.y));
		float fade = clamp(p.y + 0.8, 0.0, 1.0);
		vec3 gridCol = hsv2rgb(vec3(hueShift + 0.6, 0.8, 1.0));
		col += gridCol * (1.0 - line) * fade * 0.7;
	}
	
	// Laser Beams
	for(float i = 0.0; i < 16.0; i++) {
		if(i >= laserCount) break;
		float angle = (i / laserCount) * 3.14159 * 2.0 + t * 0.5;
		vec2 dir = vec2(cos(angle), sin(angle));
		float d = abs(dot(uv, vec2(-dir.y, dir.x)));
		float beam = smoothstep(0.03, 0.0, d);
		float pulse = 0.5 + 0.5 * sin(t * 3.0 + i);
		vec3 laserCol = hsv2rgb(vec3(hueShift + i * 0.05, 0.9, 1.0));
		col += laserCol * beam * pulse * glowIntensity;
	}
	
	float alpha = max(max(col.r, col.g), col.b);
	gl_FragColor = vec4(col, alpha);
}
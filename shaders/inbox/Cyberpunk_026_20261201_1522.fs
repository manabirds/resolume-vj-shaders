/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "laserDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 15.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 } ] }*/

vec3 hue2rgb(float c) {
	vec3 rgb = clamp(abs(mod(c * 6.0 + vec3(0.0, 4.0, 2.0), 6.0) - 3.0) - 1.0, 0.0, 1.0);
	return rgb * rgb * (3.0 - 2.0 * rgb);
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float t = TIME * speed * 1.5;
	
	vec3 col = vec3(0.0);
	
	// Perspective Grid
	vec2 p = uv;
	float perspective = 1.0 / (abs(p.y) + 0.1);
	p.x *= perspective;
	p.y = perspective + t;
	
	vec2 grid = fract(p * gridScale) - 0.5;
	float line = smoothstep(0.4, 0.45, abs(grid.x)) + smoothstep(0.4, 0.45, abs(grid.y));
	
	vec3 gridCol = hue2rgb(hueShift + 0.6) * line * perspective * 0.3;
	col += gridCol;
	
	// Laser Beams
	for(float i = 1.0; i <= 6.0; i++) {
		float angle = i * 1.047 + sin(t * 0.2 + i) * 0.5;
		vec2 dir = vec2(cos(angle), sin(angle));
		float d = abs(dot(uv, dir));
		float beam = pow(0.01 / (d + 0.01), 1.5);
		float pulse = sin(t * 3.0 + i * 2.0) * 0.5 + 0.5;
		vec3 laserCol = hue2rgb(hueShift + i * 0.15);
		col += laserCol * beam * pulse * 0.4;
	}
	
	// Vignette & Tone Mapping
	col *= smoothstep(1.5, 0.2, length(uv));
	col *= glowIntensity;
	col = clamp(col, 0.0, 1.0);
	
	float alpha = dot(col, vec3(0.299, 0.587, 0.114));
	gl_FragColor = vec4(col, alpha);
}
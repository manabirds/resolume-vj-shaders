/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "elevation", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
vec3 hsl2rgb(vec3 c) {
	vec3 rgb = clamp(abs(mod(c.x*6.0+vec3(0.0,4.0,2.0),6.0)-3.0)-1.0, 0.0, 1.0);
	return c.z + c.y * (rgb-0.5)*(1.0-abs(2.0*c.z-1.0));
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	vec2 p = uv * scale;
	p.y -= 0.5 * elevation * sin(p.x + TIME * speed);
	
	vec2 id = floor(p);
	vec2 f = fract(p) - 0.5;
	
	float t = TIME * speed + (id.x + id.y) * 0.3;
	float h = sin(t) * 0.5 + 0.5 + audioBass * 0.5;
	
	float d = max(abs(f.x), abs(f.y));
	float box = step(d, 0.45);
	
	vec3 baseCol = primaryColor.rgb;
	float hue = mod(hueShift + id.x * 0.05 + id.y * 0.05, 1.0);
	vec3 col = mix(baseCol, hsl2rgb(vec3(hue, 0.8, 0.6)), 0.5);
	
	float edge = smoothstep(0.4, 0.45, d);
	col += edge * vec3(0.0, 1.0, 0.8) * glowIntensity;
	
	float pulse = 0.5 + 0.5 * cos(phase * 6.2831853);
	col *= (0.6 + 0.4 * h * pulse);
	
	col *= box;
	gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.283 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.1, "MAX": 5.0 } ] }*/

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float t = TIME * speed * 0.4;
	
	float r = length(uv);
	float a = atan(uv.y, uv.x);
	
	float f = 0.0;
	vec2 p = uv;
	for (float i = 1.0; i < 5.0; i++) {
		p += sin(p.yx * complexity + t + i) / i;
		f += sin(length(p) * twist - t * i);
	}
	
	float angle = a + f * 0.5 + t;
	vec2 warp = vec2(cos(angle), sin(angle)) * r;
	
	float pattern = sin(warp.x * 10.0 + t) * cos(warp.y * 10.0 - t);
	pattern = abs(pattern);
	pattern = pow(pattern, 1.5);
	
	vec3 col = 0.5 + 0.5 * cos(hueShift + vec3(0.0, 2.0, 4.0) + pattern * 3.0 + r * 4.0);
	col *= pattern * glowIntensity;
	
	float mask = smoothstep(0.8, 0.1, r);
	col *= mask;
	
	gl_FragColor = vec4(col, dot(col, vec3(0.299, 0.587, 0.114)));
}
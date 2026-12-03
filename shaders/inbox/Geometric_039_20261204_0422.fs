/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.5 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 } ] }*/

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
	
	float numSegments = complexity;
	float an = 6.28318 / numSegments;
	float sector = mod(a, an) - an * 0.5;
	vec2 st = vec2(cos(sector), sin(sector)) * r;
	
	float d = 0.0;
	vec3 col = vec3(0.0);
	
	for(float i = 1.0; i <= 4.0; i++) {
		float it = t * (mod(i, 2.0) == 0.0 ? 1.0 : -0.7) + i * 1.5;
		vec2 p = uv * zoom * (i * 0.4 + 0.5);
		p *= mat2(cos(it), -sin(it), sin(it), cos(it));
		float pa = atan(p.y, p.x);
		float pr = length(p);
		
		float pattern = sin(pr * 10.0 - t * 3.0 + cos(pa * numSegments)) * 0.5 + 0.5;
		float wire = abs(sin(pr * 20.0 - t * 2.0));
		wire = smoothstep(0.05, 0.0, wire / (pr + 0.1));
		
		vec3 layerCol = hsv2rgb(vec3(fract(hueShift + i * 0.15 + pr * 0.2 - t * 0.1), 0.8, 1.0));
		col += layerCol * (pattern * 0.5 + wire * 0.5) / (pr * 1.5 + 0.2);
	}
	
	col *= glowIntensity;
	col = clamp(col, 0.0, 1.0);
	float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
	gl_FragColor = vec4(col, alpha);
}
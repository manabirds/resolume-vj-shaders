/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "depth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "roughness", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 } ] }*/

float map(vec3 p) {
	vec3 q = mod(p, 4.0) - 2.0;
	float d1 = length(q.xz) - 0.3 * depth;
	float d2 = length(q.xy) - 0.3 * depth;
	float d3 = length(q.yz) - 0.3 * depth;
	float box = length(max(abs(q) - vec3(1.2, 0.1, 1.2), 0.0)) - 0.05;
	return min(min(min(d1, d2), d3), box);
}

void main() {
	vec2 uv = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	vec3 ro = vec3(0.0, 0.0, TIME * speed * 0.5);
	vec3 rd = normalize(vec3(uv, 1.0));
	
	float t = 0.0;
	float acc = 0.0;
	for(int i = 0; i < 48; i++) {
		vec3 p = ro + rd * t;
		float d = map(p);
		if(d < 0.001 || t > 20.0) break;
		t += d * 0.7;
		acc += 0.05;
	}
	
	vec3 col = vec3(0.02) + vec3(0.8, 0.85, 0.9) * acc * glowIntensity;
	col = clamp(col, 0.0, 1.0);
	float alpha = dot(col, vec3(0.299, 0.587, 0.114));
	gl_FragColor = vec4(col, alpha);
}
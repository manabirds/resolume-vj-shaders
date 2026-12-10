/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": -5.0, "MAX": 5.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.8, 1.0] } ] }*/
vec3 hsl2rgb(vec3 c) {
	vec3 rgb = clamp(abs(mod(c.x*6.0+vec3(0.0,4.0,2.0),6.0)-3.0)-1.0, 0.0, 1.0);
	return c.z + c.y * (rgb-0.5)*(1.0-abs(2.0*c.z-1.0));
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float r = length(uv);
	float a = atan(uv.y, uv.x);
	
	float t = TIME * speed * 0.5;
	a += twist * r - t;
	
	vec2 st = vec2(r * cos(a), r * sin(a)) * complexity;
	
	float f = 0.0;
	vec2 q = st;
	for(int i = 0; i < 3; i++) {
		f += sin(q.x + t) * cos(q.y - t);
		q = q * 1.5 + vec2(t * 0.2, -t * 0.3);
	}
	
	float audioBoost = audioMed * 0.8;
	float wave = sin(r * 10.0 - t * 3.0 + f + audioBoost);
	
	float hue = mod(hueShift + r * 0.5 + t * 0.1, 1.0);
	vec3 col = hsl2rgb(vec3(hue, 0.9, 0.5 + 0.2 * wave));
	
	col += accentColor.rgb * abs(wave) * 0.7 * glowIntensity;
	col += vec3(0.1, 0.4, 0.8) * smoothstep(0.8, 0.0, r);
	
	gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

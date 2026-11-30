/*{
"ISFVSN": "2.0",
"INPUTS": [
{
"NAME": "speed",
"TYPE": "float",
"DEFAULT": 0.8,
"MIN": 0.0,
"MAX": 3.0
},
{
"NAME": "hueShift",
"TYPE": "float",
"DEFAULT": 0.0,
"MIN": 0.0,
"MAX": 1.0
},
{
"NAME": "glowIntensity",
"TYPE": "float",
"DEFAULT": 0.6,
"MIN": 0.0,
"MAX": 1.5
},
{
"NAME": "starSize",
"TYPE": "float",
"DEFAULT": 0.5,
"MIN": 0.1,
"MAX": 1.0
},
{
"NAME": "density",
"TYPE": "float",
"DEFAULT": 5.0,
"MIN": 2.0,
"MAX": 10.0
},
{
"NAME": "rotationSpeed",
"TYPE": "float",
"DEFAULT": 0.5,
"MIN": -2.0,
"MAX": 2.0
}
]
}*/

vec3 hue2rgb(float c) {
	vec3 rgb = clamp(abs(mod(c * 6.0 + vec3(0.0, 4.0, 2.0), 6.0) - 3.0) - 1.0, 0.0, 1.0);
	return rgb * rgb * (3.0 - 2.0 * rgb);
}

float sdStar5(vec2 p, float r, float rf) {
	const vec2 k1 = vec2(0.809016994375, -0.587785252292);
	const vec2 k2 = vec2(-0.809016994375, -0.587785252292);
	p.x = abs(p.x);
	p -= 2.0 * max(dot(k1, p), 0.0) * k1;
	p -= 2.0 * max(dot(k2, p), 0.0) * k2;
	p.x = abs(p.x);
	p.y -= r;
	vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0.0, 1.0);
	float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
	return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float t = TIME * speed * 0.5;
	
	vec3 col = vec3(0.0);
	float totalAlpha = 0.0;
	
	for(float i = 0.0; i < 9.0; i++) {
		float id = i + 1.0;
		vec2 offset = vec2(
			sin(t * 0.3 + id * 1.5) * 0.6,
			cos(t * 0.4 + id * 2.1) * 0.4
		);
		
		vec2 p = uv + offset * (1.0 + 0.2 * sin(t + id));
		
		float ang = t * rotationSpeed + id;
		mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
		p *= rot;
		
		float d = sdStar5(p, starSize * 0.2, 0.5);
		float glow = smoothstep(0.08, 0.0, abs(d));
		float core = smoothstep(0.01, 0.0, abs(d));
		
		float pulse = 0.5 + 0.5 * sin(t * 2.0 + id);
		
		vec3 starCol = hue2rgb(mod(hueShift + id * 0.1 + t * 0.1, 1.0));
		
		col += (starCol * core * 2.0 + starCol * glow * glowIntensity) * pulse;
		totalAlpha += (core + glow * 0.5) * pulse;
	}
	
	col = clamp(col, 0.0, 1.0);
	totalAlpha = clamp(totalAlpha, 0.0, 1.0);
	
	gl_FragColor = vec4(col, totalAlpha);
}
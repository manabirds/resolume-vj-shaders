/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scanlineDensity", "TYPE": "float", "DEFAULT": 400.0, "MIN": 100.0, "MAX": 800.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "blockScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 30.0 } ] }*/

vec3 rainbow(float t) {
	vec3 c = cos(t * 6.28318 + vec3(0.0, 2.094, 4.188)) * 0.5 + 0.5;
	return mix(c, cos((t + hueShift) * 6.28318 + vec3(0.0, 2.094, 4.188)) * 0.5 + 0.5, 0.5);
}

float random(vec2 st) {
	return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

void main() {
	vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
	float t = TIME * speed;
	
	// Glitch displacement
	float gTime = floor(t * 10.0);
	float slice = floor(uv.y * blockScale + gTime);
	float sliceRand = random(vec2(slice, gTime));
	
	vec2 uv_r = uv;
	vec2 uv_g = uv;
	vec2 uv_b = uv;
	
	if (sliceRand < glitchAmount * 0.6) {
		float offset = (random(vec2(gTime, slice)) - 0.5) * 0.1 * glitchAmount;
		uv_r.x += offset;
		uv_b.x -= offset;
	}
	
	// Data stream blocks
	vec2 blockUV = floor(uv * blockScale * vec2(1.0, 2.0)) / (blockScale * vec2(1.0, 2.0));
	float blockVal = step(0.7, random(blockUV + floor(t * 2.0)));
	
	// Core tunnel / grid pattern
	vec2 p = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float r = length(p);
	float a = atan(p.y, p.x);
	
	float grid = sin(r * 10.0 - t * 3.0 + sin(a * 4.0) * 2.0);
	grid = smoothstep(0.2, 0.8, abs(grid));
	
	// Chromatic color combination
	vec3 col = vec3(0.0);
	float pat_r = sin(uv_r.x * 20.0 + t) + cos(uv_r.y * 20.0 - t);
	float pat_g = sin(uv_g.x * 15.0 - t) + cos(uv_g.y * 25.0 + t);
	float pat_b = sin(uv_b.x * 25.0 + t) + cos(uv_b.y * 15.0 - t);
	
	col.r = smoothstep(0.0, 1.0, pat_r * 0.5 + 0.5) * (1.0 - r * 0.5);
	col.g = smoothstep(0.0, 1.0, pat_g * 0.5 + 0.5) * (1.0 - r * 0.5);
	col.b = smoothstep(0.0, 1.0, pat_b * 0.5 + 0.5) * (1.0 - r * 0.5);
	
	// Apply block streams and grid
	vec3 neonColor = rainbow(r * 0.2 - t * 0.1);
	col += neonColor * blockVal * 0.6;
	col += neonColor * (1.0 - grid) * 0.4;
	
	// Scanlines
	float scanline = sin(gl_FragCoord.y * scanlineDensity * 3.14159 / RENDERSIZE.y) * 0.15 + 0.85;
	col *= scanline;
	
	// Vignette and dark background enforcement
	float vig = 1.0 - r * 0.6;
	col *= clamp(vig, 0.0, 1.0);
	
	// Glow intensity mapping
	col *= glowIntensity;
	
	// Soft highlight compression
	col = (1.0 - exp(-col * 1.3));
	
	gl_FragColor = vec4(col, 1.0);
}
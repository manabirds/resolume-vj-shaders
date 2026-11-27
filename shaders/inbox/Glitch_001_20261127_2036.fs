/*{
	"DESCRIPTION": "Controlled digital glitch strata, CRT scanlines, and luminous data streams for Layer 4 main loops",
	"CREDIT": "Resolume ISF VJ Pack",
	"ISFVSN": "2.0",
	"CATEGORIES": ["Generator", "Glitch", "Cyber"],
	"INPUTS": [
		{"NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5},
		{"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
		{"NAME": "pulse", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0},
		{"NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0},
		{"NAME": "blockScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0},
		{"NAME": "scanlineMix", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0},
		{"NAME": "aberration", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0}
	]
}*/

float hash21(vec2 p) {
	p = fract(p * vec2(123.34, 456.21));
	p += dot(p, p + 45.32);
	return fract(p.x * p.y);
}

float smoothHash(vec2 p, float t) {
	float ft = floor(t);
	float fr = smoothstep(0.0, 1.0, fract(t));
	return mix(hash21(p + ft), hash21(p + ft + 1.0), fr);
}

vec3 palette(float t, float shift) {
	vec3 a = vec3(0.45, 0.5, 0.55);
	vec3 b = vec3(0.45, 0.4, 0.45);
	vec3 c = vec3(1.0, 1.0, 1.0);
	vec3 d = vec3(0.05, 0.25, 0.55) + shift;
	return a + b * cos(6.28318 * (c * t + d));
}

float evalStrata(vec2 uv, float t) {
	float energy = 0.0;
	float gridBase = mix(6.0, 26.0, blockScale);

	for (int i = 0; i < 3; i++) {
		float fi = float(i);
		float layerScale = 1.0 + fi * 0.65;
		float zDepth = abs(uv.y) + 0.18 + fi * 0.05;
		vec2 p = vec2(uv.x / zDepth, 1.0 / zDepth);
		p.y += t * (0.9 + fi * 0.45);

		vec2 blockId = floor(p * vec2(gridBase * 0.45, gridBase * 0.25));
		float n = smoothHash(blockId, t * 0.85 + fi * 3.1);
		float shift = (n - 0.5) * glitchAmount * (0.65 + pulse * 0.8);
		p.x += shift * step(0.42, n);

		vec2 cell = fract(p * vec2(2.2 * layerScale, 1.4 * layerScale));
		float streamId = hash21(floor(p * vec2(2.2 * layerScale, 1.4 * layerScale)));
		float barMask = smoothstep(0.18, 0.04, abs(cell.y - 0.5));
		float packet = smoothstep(0.45, 0.1, abs(fract(cell.x + t * 0.35 * (streamId - 0.5)) - 0.5));
		float blockFill = step(0.58 - pulse * 0.15, streamId) * 0.35;

		float horizonFade = smoothstep(0.02, 0.42, abs(uv.y));
		float layerVal = (barMask * packet + blockFill * barMask) * horizonFade;
		energy += layerVal / (1.0 + fi * 0.55);
	}

	vec2 bandId = floor(vec2(uv.x * 3.0, uv.y * gridBase * 0.7));
	float bandN = smoothHash(bandId, t * 1.1);
	float coreLine = exp(-abs(uv.y) * (14.0 - pulse * 5.0)) * (0.45 + 0.55 * bandN);
	float dataTicks = smoothstep(0.85, 0.98, sin(uv.x * gridBase * 2.0 + t * 2.5)) * exp(-abs(uv.y) * 9.0);
	return energy + coreLine + dataTicks * (0.4 + pulse * 0.6);
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
	float t = TIME * speed;

	float caSpread = aberration * (0.008 + pulse * 0.015);
	float bandGlitch = (smoothHash(vec2(0.0, floor(uv.y * 18.0)), t * 1.4) - 0.5) * glitchAmount * 0.04;
	vec2 gUv = uv + vec2(bandGlitch, 0.0);

	float rVal = evalStrata(gUv + vec2(caSpread, 0.0), t);
	float gVal = evalStrata(gUv, t);
	float bVal = evalStrata(gUv - vec2(caSpread, 0.0), t);

	vec3 baseCol = palette(uv.x * 0.25 + abs(uv.y) * 0.4 + t * 0.08, hueShift);
	vec3 col = vec3(rVal, gVal, bVal) * mix(vec3(0.4, 0.8, 1.0), baseCol, 0.78);
	col += vec3(0.12, 0.22, 0.35) * gVal * (0.5 + pulse * 0.5);

	float scan = 1.0 - scanlineMix * (0.28 + 0.22 * sin(gl_FragCoord.y * 1.6 + t * 2.0));
	col *= scan;

	float vig = 1.0 - dot(uv * 0.62, uv * 0.62);
	col *= clamp(vig, 0.15, 1.0);
	col = col / (1.0 + col * 0.45);

	gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

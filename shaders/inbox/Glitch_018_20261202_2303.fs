/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "waveFreq", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 15.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.5 } ] }*/

vec3 palette(float t) {
	vec3 a = vec3(0.5, 0.5, 0.5);
	vec3 b = vec3(0.5, 0.5, 0.5);
	vec3 c = vec3(1.0, 1.0, 1.0);
	vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
	return a + b * cos(6.28318 * (c * t + d));
}

void main() {
	vec2 uv = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float t = TIME * speed;
	
	// Horizontal slice displacement
	float slice = floor(uv.y * 30.0 + t * 5.0);
	float displacement = fract(sin(slice) * 43758.5453) - 0.5;
	if (abs(displacement) < 0.3 * glitchAmount) {
		uv.x += displacement * 0.2;
	}

	// Chromatic split coordinates
	float split = 0.02 * glitchAmount;
	vec2 uvR = uv + vec2(split, 0.0);
	vec2 uvG = uv;
	vec2 uvB = uv - vec2(split, 0.0);

	// Background dark base
	vec3 col = vec3(0.02);

	// Neon cyber data-streams & waves
	float waveR = sin(uvR.x * waveFreq + t + sin(uvR.y * 4.0 - t));
	float waveG = sin(uvG.x * waveFreq + t * 1.2 + cos(uvG.y * 5.0 + t));
	float waveB = sin(uvB.x * waveFreq + t * 0.8 + sin(uvB.y * 3.0 - t));

	vec3 beamR = palette(waveR + t * 0.1);
	vec3 beamG = palette(waveG + t * 0.1 + 0.3);
	vec3 beamB = palette(waveB + t * 0.1 + 0.6);

	float lineR = 0.05 / abs(uvR.y + waveR * 0.3);
	float lineG = 0.05 / abs(uvG.y + waveG * 0.3);
	float lineB = 0.05 / abs(uvB.y + waveB * 0.3);

	col += vec3(lineR * beamR.r, lineG * beamG.g, lineB * beamB.b) * glowIntensity;

	// Grid lines
	vec2 gridUV = fract(uv * 10.0 + vec2(0.0, t * 2.0));
	float grid = step(0.9, gridUV.x) + step(0.9, gridUV.y);
	col += palette(uv.y + t * 0.2) * grid * 0.3 * glowIntensity;

	// Output color and alpha
	col = clamp(col, 0.0, 1.0);
	float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
	gl_FragColor = vec4(col, alpha);
}
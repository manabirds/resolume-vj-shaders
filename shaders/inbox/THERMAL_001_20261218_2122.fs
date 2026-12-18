/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float noise(vec2 p) {
	return sin(p.x * 4.0) * cos(p.y * 4.0) * 0.5 + 0.5;
}

float fbm(vec2 p) {
	float f = 0.0;
	float w = 0.5;
	for (int i = 0; i < 4; i++) {
		f += w * noise(p);
		p *= 2.0;
		w *= 0.5;
	}
	return f;
}

vec3 infernoRamp(float t) {
	vec3 c = vec3(0.0);
	if (t < 0.25) {
		c = mix(vec3(0.0, 0.0, 0.5), vec3(0.4, 0.0, 0.6), t * 4.0);
	} else if (t < 0.5) {
		c = mix(vec3(0.4, 0.0, 0.6), vec3(0.8, 0.1, 0.4), (t - 0.25) * 4.0);
	} else if (t < 0.75) {
		c = mix(vec3(0.8, 0.1, 0.4), vec3(1.0, 0.6, 0.0), (t - 0.5) * 4.0);
	} else {
		c = mix(vec3(1.0, 0.6, 0.0), vec3(1.0, 1.0, 0.8), (t - 0.75) * 4.0);
	}
	return c;
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
	vec2 tc = uv * uScale;
	
	vec2 warp = vec2(sin(t + tc.y), cos(t - tc.x));
	float T = fbm(tc + warp + vec2(cos(t), sin(t)) * 0.5) + uHeatBias;
	T += pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.4;
	T = clamp(T, 0.0, 1.0);
	
	vec3 col = infernoRamp(fract(T + hueShift));
	
	float contour = abs(sin(T * 30.0));
	float contourMask = smoothstep(0.0, 0.2, contour) * uContourBoost;
	col += vec3(1.0, 1.0, 1.0) * (1.0 - contourMask) * 0.4;
	
	gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

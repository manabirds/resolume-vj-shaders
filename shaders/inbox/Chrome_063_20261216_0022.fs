/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "roughness", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "chromeTint", "TYPE": "color", "DEFAULT": [0.9, 0.95, 1.0, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
	vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
	vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
	return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float noise(vec2 p) {
	return sin(p.x * 10.0) * cos(p.y * 10.0);
}

float fbm(vec2 p) {
	float f = 0.0;
	float w = 0.5;
	for (int i = 0; i < 3; i++) {
		f += w * noise(p);
		p *= 2.0;
		w *= 0.5;
	}
	return f;
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
	
	vec2 tCircle = vec2(cos(t), sin(t)) * 0.2;
	vec2 p = uv * roughness + tCircle;
	
	float n1 = fbm(p + vec2(t * 0.5, -t * 0.3));
	float n2 = fbm(p - vec2(-t * 0.3, t * 0.5));
	
	vec2 normal = vec2(n1 - n2, fbm(p + vec2(1.0)) - fbm(p - vec2(1.0)));
	vec3 surfNormal = normalize(vec3(normal, 0.5));
	
	vec3 lightDir = normalize(vec3(sin(t * 2.0), cos(t * 2.0), 1.0));
	float diff = max(dot(surfNormal, lightDir), 0.0);
	
	vec3 viewDir = vec3(0.0, 0.0, 1.0);
	vec3 reflectDir = reflect(-lightDir, surfNormal);
	float spec = pow(max(dot(viewDir, reflectDir), 0.0), 16.0);
	
	float fresnel = pow(1.0 - max(dot(surfNormal, viewDir), 0.0), 3.0);
	
	float iridVal = fract(hueShift + diff * 2.0 + fresnel * iridescence + audioBass * 0.3);
	vec3 rainbow = hsv2rgb(vec3(iridVal, 0.8, 1.0));
	
	vec3 chromeBase = mix(vec3(0.1), chromeTint.rgb, diff + fresnel);
	vec3 finalCol = (chromeBase + rainbow * iridescence + spec * 1.5) * glowIntensity;
	finalCol += vec3(0.05, 0.08, 0.15) * (1.0 - length(uv));
	
	gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}

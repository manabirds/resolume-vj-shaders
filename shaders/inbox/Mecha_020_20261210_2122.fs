/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "coreSize", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.5, 1.0] } ] }*/
vec3 hsl2rgb(vec3 c) {
	vec3 rgb = clamp(abs(mod(c.x*6.0+vec3(0.0,4.0,2.0),6.0)-3.0)-1.0, 0.0, 1.0);
	return c.z + c.y * (rgb-0.5)*(1.0-abs(2.0*c.z-1.0));
}

void main() {
	vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
	float r = length(uv);
	float a = atan(uv.y, uv.x);
	
	float t = TIME * speed;
	
	// Core reactor ring
	float coreDist = abs(r - coreSize);
	float core = smoothstep(0.05, 0.0, coreDist);
	
	// Rotating gear teeth
	float gearAngle = a * gearTeeth + t;
	float gearShape = cos(gearAngle);
	float gearDist = abs(r - (coreSize + 0.15 + 0.03 * gearShape));
	float gear = smoothstep(0.02, 0.0, gearDist);
	
	// Outer HUD reticle
	float hudAngle = a * 4.0 - t * 0.5;
	float hud = step(0.9, abs(sin(hudAngle))) * smoothstep(0.45, 0.48, r) * smoothstep(0.52, 0.49, r);
	
	vec3 baseCol = coreColor.rgb;
	vec3 col = vec3(0.0);
	
	col += baseCol * (core * 2.0 + audioHigh * 1.5);
	col += hsl2rgb(vec3(mod(hueShift + 0.3, 1.0), 0.9, 0.6)) * gear * 1.5;
	col += vec3(0.2, 0.8, 1.0) * hud * 1.2;
	
	// Center power pulse
	float pulse = 0.5 + 0.5 * cos(phase * 6.2831853);
	col += baseCol * smoothstep(coreSize, 0.0, r) * (1.0 + pulse * audioBass);
	
	col *= glowIntensity;
	float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
	
	gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}

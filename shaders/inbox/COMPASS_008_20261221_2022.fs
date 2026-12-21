/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Celestial astrolabe compass with tilted orbital rings on a pure pitch-black background.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
uv *= uScale;
float t = mod(TIME * uSpeed, 8.0) * 0.785398;
float r = length(uv);
float theta = atan(uv.y, uv.x);
float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
float colR = 0.0, colG = 0.0, colB = 0.0;
float ring = abs(r - 0.35) - 0.003;
colR += smoothstep(0.008, 0.0, abs(ring)) * (0.8 + audio * 0.5);
colB += smoothstep(0.008, 0.0, abs(ring)) * (1.0 + audio);
for (int i = 0; i < 4; i++) {
float fi = float(i);
float ang = t * (1.0 + fi * 0.5);
vec2 duv = vec2(uv.x * cos(ang) - uv.y * sin(ang), uv.x * sin(ang) + uv.y * cos(ang));
duv.y /= (0.3 + uTilt * 0.5);
float dr = length(duv);
float orbit = abs(dr - (0.2 + fi * 0.08)) - 0.002;
colG += smoothstep(0.005, 0.0, abs(orbit)) * 0.9;
colR += smoothstep(0.005, 0.0, abs(orbit)) * 0.6;
}
float ticks = abs(sin(theta * uTicks)) - (1.0 - 0.05);
if (r > 0.45 && r < 0.48) {
colR += ticks * 0.5;
colB += ticks * 0.8;
}
vec3 col = vec3(colR, colG, colB);
float luma = dot(col, vec3(0.299, 0.587, 0.114));
col *= smoothstep(0.02, 0.08, luma);
float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
gl_FragColor = vec4(col, alpha);
}

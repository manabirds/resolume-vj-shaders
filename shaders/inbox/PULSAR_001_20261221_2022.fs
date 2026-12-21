/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric shockwave rings, symmetric rotating beams, and bright star core.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
float t = mod(TIME * uSpeed, 8.0) * 0.785398;
float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
float r = length(uv);
float theta = atan(uv.y, uv.x);
float s = sin(r * uRingFreq - t * 4.0);
float rings = pow(max(s, 0.0), 8.0) * (1.0 + audio * 2.0);
float beam = pow(abs(cos((theta - t * 0.5) * uBeamCount)), uBeamTightness);
float core = 0.05 / (r + 0.02) * (1.0 + audio * 3.0);
vec3 col = vec3(0.0, 0.8, 1.0) * rings + vec3(1.0, 1.0, 1.0) * beam * 0.8 + vec3(0.6, 0.9, 1.0) * core;
float luma = dot(col, vec3(0.299, 0.587, 0.114));
col *= smoothstep(0.02, 0.08, luma);
float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
gl_FragColor = vec4(col, alpha);
}

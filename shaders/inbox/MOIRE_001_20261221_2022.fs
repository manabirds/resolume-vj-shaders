/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-contrast Moire interference pattern on a pure black background.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
float t = mod(TIME * uSpeed, 8.0) * 0.785398;
float audio = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
float r = length(uv);
float ang = atan(uv.y, uv.x);
float wave1 = sin((r - t * 0.1) * uDensity * 3.14159);
float rot = t * 0.2;
vec2 guv = vec2(uv.x * cos(rot) - uv.y * sin(rot), uv.x * sin(rot) + uv.y * cos(rot));
float wave2 = sin((guv.x + uOffset) * uDensity * 3.14159);
float pattern = wave1 * wave2;
float line = exp(-abs(pattern) * uSharpness) * (1.0 + audio * 1.5);
vec3 col = vec3(0.0, 0.9, 1.0) * line;
col += vec3(0.9, 0.1, 0.8) * line * 0.5;
float luma = dot(col, vec3(0.299, 0.587, 0.114));
col *= smoothstep(0.02, 0.08, luma);
float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
gl_FragColor = vec4(col, alpha);
}

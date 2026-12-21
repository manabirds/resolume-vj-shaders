/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Bright, cute, vibrant Pop festival VJ visual with glossy candy/jewel 3D lighting.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
uv *= uScale;
float t = mod(TIME * uSpeed, 8.0) * 0.785398;
float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
vec2 p = uv;
p.y -= 0.1 * sin(t + p.x * 2.0);
p.x = abs(p.x);
float d = length(p - vec2(0.2, 0.2));
float heart = length(vec2(p.x - 0.2, p.y - 0.2));
float shape = smoothstep(0.3 + kick * 0.05, 0.28, heart);
vec3 col = vec3(1.0, 0.4, 0.8) * shape * uGlow;
col += vec3(0.2, 0.9, 1.0) * (1.0 - smoothstep(0.0, 0.5, length(uv))) * 0.5;
float luma = dot(col, vec3(0.299, 0.587, 0.114));
col *= smoothstep(0.02, 0.08, luma);
float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
gl_FragColor = vec4(col, alpha);
}

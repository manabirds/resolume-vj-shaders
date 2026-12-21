/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested Platonic solids laser projection with analytic edges and vertex flares.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.004, "MIN": 0.001, "MAX": 0.02 }, { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
uv *= uScale;
float t = mod(TIME * uSpeed, 8.0) * 0.785398;
float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
float r = length(uv);
float ang = atan(uv.y, uv.x) + t * uRotSpeed;
float c = cos(ang), s = sin(ang);
vec2 p = vec2(c * uv.x - s * uv.y, s * uv.x + c * uv.y);
float d1 = abs(p.x) + abs(p.y) - (0.4 + kick * 0.1);
float d2 = abs(uv.x * 0.866 + uv.y * 0.5) + abs(-uv.x * 0.866 + uv.y * 0.5) - 0.25;
float line1 = smoothstep(uLineWidth, 0.0, abs(d1));
float line2 = smoothstep(uLineWidth, 0.0, abs(d2));
float flare = (uVertexFlare + kick) / (r * 10.0 + 0.2);
vec3 col = vec3(0.0);
col += vec3(0.0, 0.8, 1.0) * line1 * uGlow;
col += vec3(1.0, 0.2, 0.8) * line2 * uGlow;
col += vec3(1.0, 1.0, 1.0) * flare * 0.15;
float luma = dot(col, vec3(0.299, 0.587, 0.114));
col *= smoothstep(0.02, 0.08, luma);
float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
gl_FragColor = vec4(col, alpha);
}

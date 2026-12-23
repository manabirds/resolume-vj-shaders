/*{
"ISFVSN": "2.0",
"CREDIT": "Resolume Expert",
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dynamic RGB Glitch Stream",
"CATEGORIES": ["Glitch"],
"INPUTS": [
{
"NAME": "uSpeed",
"TYPE": "float",
"DEFAULT": 1.0,
"MIN": 0.0,
"MAX": 3.0
},
{
"NAME": "uGlitchIntensity",
"TYPE": "float",
"DEFAULT": 0.8,
"MIN": 0.1,
"MAX": 2.0
},
{
"NAME": "uAudioLow",
"TYPE": "float",
"DEFAULT": 0.0,
"MIN": 0.0,
"MAX": 1.0
},
{
"NAME": "uAlphaMode",
"TYPE": "bool",
"DEFAULT": true
}
]
}*/
const float PI = 3.14159265359;

float noise(vec2 p) {
return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

float slice = floor(uv.y * 20.0 + t * 5.0);
float glitchOffset = (noise(vec2(slice, t)) - 0.5) * 0.1 * uGlitchIntensity * (1.0 + audioKick);

vec2 uvR = uv + vec2(glitchOffset + 0.02, 0.0);
vec2 uvG = uv + vec2(glitchOffset, 0.0);
vec2 uvB = uv + vec2(glitchOffset - 0.02, 0.0);

float streamR = step(0.9, noise(vec2(uvR.x * 10.0, uvR.y * 2.0 - t * 4.0)));
float streamG = step(0.9, noise(vec2(uvG.x * 10.0, uvG.y * 2.0 - t * 4.0)));
float streamB = step(0.9, noise(vec2(uvB.x * 10.0, uvB.y * 2.0 - t * 4.0)));

vec3 col = vec3(streamR, streamG, streamB);
col *= (1.0 + audioKick * 2.0);

col = col / (col + vec3(1.0));
float luma = dot(col, vec3(0.299, 0.587, 0.114));
col *= smoothstep(0.02, 0.08, luma);

float alpha = 1.0;
if (uAlphaMode) {
alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
}

gl_FragColor = vec4(col, alpha);
}

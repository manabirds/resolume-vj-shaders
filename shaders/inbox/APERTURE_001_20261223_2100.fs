/*{
"ISFVSN": "2.0",
"CREDIT": "Resolume Expert",
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical Iris Shutter Overlay",
"CATEGORIES": ["APERTURE"],
"INPUTS": [
{
"NAME": "uSpeed",
"TYPE": "float",
"DEFAULT": 0.6,
"MIN": 0.0,
"MAX": 3.0
},
{
"NAME": "uScale",
"TYPE": "float",
"DEFAULT": 2.5,
"MIN": 1.0,
"MAX": 5.0
},
{
"NAME": "uGlow",
"TYPE": "float",
"DEFAULT": 1.0,
"MIN": 0.2,
"MAX": 2.0
},
{
"NAME": "uBlades",
"TYPE": "float",
"DEFAULT": 6.0,
"MIN": 4.0,
"MAX": 12.0
},
{
"NAME": "uOpenAmount",
"TYPE": "float",
"DEFAULT": 0.5,
"MIN": 0.35,
"MAX": 1.0
},
{
"NAME": "uTickDensity",
"TYPE": "float",
"DEFAULT": 24.0,
"MIN": 12.0,
"MAX": 48.0
},
{
"NAME": "uAudioLow",
"TYPE": "float",
"DEFAULT": 0.0,
"MIN": 0.0,
"MAX": 1.0
},
{
"NAME": "uAudioMid",
"TYPE": "float",
"DEFAULT": 0.0,
"MIN": 0.0,
"MAX": 1.0
},
{
"NAME": "uAudioHigh",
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

void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

vec2 p = uv * uScale;
float r = length(p);
float theta = atan(p.y, p.x);

float openVal = max(uOpenAmount, 0.35) + audioKick * 0.1;
float bladePattern = sin(theta * uBlades + t) * 0.5 + 0.5;
float iris = smoothstep(openVal - 0.05, openVal + 0.05, r);

float tick = step(0.85, abs(sin(theta * uTickDensity))) * step(0.5, r) * (1.0 - iris);

vec3 col = vec3(0.0);
vec3 iceBlue = vec3(0.0, 0.8, 1.0);
vec3 coolWhite = vec3(0.9, 0.9, 1.0);

col += iceBlue * (1.0 - iris) * uGlow;
col += coolWhite * tick * (1.0 + audioKick * 2.0);

col = col / (col + vec3(1.0));
float luma = dot(col, vec3(0.299, 0.587, 0.114));
col *= smoothstep(0.02, 0.08, luma);

float alpha = 1.0;
if (uAlphaMode) {
alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
}

gl_FragColor = vec4(col, alpha);
}

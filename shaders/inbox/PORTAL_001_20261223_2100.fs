/*{
"ISFVSN": "2.0",
"CREDIT": "Resolume Expert",
"DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite Mirror Portal Overlay",
"CATEGORIES": ["PORTAL"],
"INPUTS": [
{
"NAME": "uSpeed",
"TYPE": "float",
"DEFAULT": 0.6,
"MIN": 0.0,
"MAX": 3.0
},
{
"NAME": "uSides",
"TYPE": "float",
"DEFAULT": 8.0,
"MIN": 4.0,
"MAX": 10.0
},
{
"NAME": "uTwist",
"TYPE": "float",
"DEFAULT": 0.35,
"MIN": -1.5,
"MAX": 1.5
},
{
"NAME": "uFrameWidth",
"TYPE": "float",
"DEFAULT": 0.015,
"MIN": 0.005,
"MAX": 0.04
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

float polygonSDF(vec2 p, float sides) {
float a = atan(p.x, p.y) + PI;
float r = 2.0 * PI / sides;
return cos(floor(0.5 + a / r) * r - a) * length(p);
}

void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

vec3 col = vec3(0.0);
for (int i = 0; i < 12; i++) {
float fi = float(i) / 12.0;
float scale = exp(-fract(fi - t * 0.2) * 3.0);
float twistAngle = fi * uTwist + t;

mat2 rot = mat2(cos(twistAngle), -sin(twistAngle), sin(twistAngle), cos(twistAngle));
vec2 p = rot * uv * scale;

float poly = polygonSDF(p, uSides);
float frame = smoothstep(uFrameWidth, 0.0, abs(poly - 0.4));

vec3 frameColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), fi);
col += frameColor * frame * (1.0 + audioKick * 2.0) * scale;
}

col = col / (col + vec3(1.0));
float luma = dot(col, vec3(0.299, 0.587, 0.114));
col *= smoothstep(0.02, 0.08, luma);

float alpha = 1.0;
if (uAlphaMode) {
alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
}

gl_FragColor = vec4(col, alpha);
}

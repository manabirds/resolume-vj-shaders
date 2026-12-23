/*{
"ISFVSN": "2.0",
"CREDIT": "Resolume Expert",
"DESCRIPTION": "Logarithmic Spiral Plasma Vortex Layer 4",
"CATEGORIES": ["VORTEX"],
"INPUTS": [
{
"NAME": "uSpeed",
"TYPE": "float",
"DEFAULT": 0.7,
"MIN": 0.0,
"MAX": 3.0
},
{
"NAME": "uArms",
"TYPE": "float",
"DEFAULT": 4.0,
"MIN": 2.0,
"MAX": 8.0
},
{
"NAME": "uSpiral",
"TYPE": "float",
"DEFAULT": 3.5,
"MIN": 1.0,
"MAX": 8.0
},
{
"NAME": "uGlow",
"TYPE": "float",
"DEFAULT": 1.3,
"MIN": 0.4,
"MAX": 2.8
},
{
"NAME": "uAudioLow",
"TYPE": "float",
"DEFAULT": 0.0,
"MIN": 0.0,
"MAX": 1.0
}
]
}*/
const float PI = 3.14159265359;

float noise(vec2 p) {
return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float fbm(vec2 p) {
float f = 0.0;
float w = 0.5;
for (int i = 0; i < 3; i++) {
if (i >= 3) break;
f += w * noise(p);
p *= 2.0;
w *= 0.5;
}
return f;
}

void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

float r = length(uv);
float theta = atan(uv.y, uv.x);

float logSpiral = log(max(r, 0.001)) * uSpiral - theta * uArms + t * 2.0;
float n = fbm(vec2(logSpiral, r * 3.0 - t));
float plasma = pow(1.0 - abs(sin(logSpiral + n * 3.0)), 2.5) * uGlow;
plasma *= (1.0 + audioKick * 1.5);

vec3 col = vec3(0.0);
vec3 deepBlue = vec3(0.05, 0.1, 0.3);
vec3 electricCyan = vec3(0.0, 0.8, 1.0);
vec3 royalViolet = vec3(0.5, 0.0, 0.8);
vec3 warmGold = vec3(1.0, 0.8, 0.3);

col += deepBlue * (1.0 - r);
col += electricCyan * plasma;
col += royalViolet * (fbm(uv * 4.0 + t) * 0.5);
col += warmGold * audioKick * plasma;

col = col / (col + vec3(1.0));
gl_FragColor = vec4(col, 1.0);
}

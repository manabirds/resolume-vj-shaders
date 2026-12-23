/*{
"ISFVSN": "2.0",
"CREDIT": "Resolume Expert",
"DESCRIPTION": "Volumetric God Rays Layer 4",
"CATEGORIES": ["GODRAY"],
"INPUTS": [
{
"NAME": "uSpeed",
"TYPE": "float",
"DEFAULT": 0.4,
"MIN": 0.0,
"MAX": 2.0
},
{
"NAME": "uRayDensity",
"TYPE": "float",
"DEFAULT": 10.0,
"MIN": 3.0,
"MAX": 24.0
},
{
"NAME": "uAngle",
"TYPE": "float",
"DEFAULT": -0.4,
"MIN": -1.0,
"MAX": 1.0
},
{
"NAME": "uHaze",
"TYPE": "float",
"DEFAULT": 0.8,
"MIN": 0.2,
"MAX": 1.8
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
for (int i = 0; i < 4; i++) {
if (i >= 4) break;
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

vec2 lightPos = vec2(uAngle * 1.5, 0.8);
vec2 dir = uv - lightPos;
float r = length(dir);
float theta = atan(dir.y, dir.x);

float rays = sin(theta * uRayDensity + t * 2.0) * 0.5 + 0.5;
rays += cos(theta * (uRayDensity * 0.5) - t) * 0.3;
rays /= (r + 0.2);

vec2 smokeUv = uv * 2.0 + vec2(t * 0.1, -t * 0.2);
float haze = fbm(smokeUv) * uHaze;

float beam = rays * (1.0 - smoothstep(0.1, 1.5, r)) * (1.0 + audioKick * 1.5);
beam *= (0.5 + 0.5 * haze);

vec3 col = vec3(0.05, 0.1, 0.2) * haze;
col += vec3(0.1, 0.5, 0.9) * beam;
col += vec3(0.8, 0.9, 1.0) * beam * beam * 0.5;
col += vec3(0.9, 0.6, 0.2) * audioKick * beam;

col = col / (col + vec3(1.0));
gl_FragColor = vec4(col, 1.0);
}

/*{
"ISFVSN": "2.0",
"INPUTS": [
{
"NAME": "speed",
"TYPE": "float",
"DEFAULT": 0.8,
"MIN": 0.0,
"MAX": 3.0
},
{
"NAME": "hueShift",
"TYPE": "float",
"DEFAULT": 0.0,
"MIN": 0.0,
"MAX": 1.0
},
{
"NAME": "complexity",
"TYPE": "float",
"DEFAULT": 5.0,
"MIN": 2.0,
"MAX": 10.0
},
{
"NAME": "glowIntensity",
"TYPE": "float",
"DEFAULT": 0.9,
"MIN": 0.2,
"MAX": 1.5
}
]
}*/

mat2 rot(float a) {
float c = cos(a), s = sin(a);
return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float map(vec3 p, float t) {
p.z += t * 2.0;
p.xy *= rot(p.z * 0.1);

// Infinite tunnel with sacred geometry modulation
vec2 q = mod(p.xy, 2.0) - 1.0;
float r = length(q);

// Fold into mandala symmetry
float a = atan(q.y, q.x);
float sector = 6.28318 / complexity;
a = mod(a, sector) - sector * 0.5;
vec2 p2 = vec2(cos(a), sin(a)) * r;

float d = abs(p2.y) - 0.1;
float tunnel = 1.2 - length(p.xy);
return max(d, tunnel);
}

void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

vec3 ro = vec3(0.0, 0.0, -2.0);
vec3 rd = normalize(vec3(uv, 1.0));

float t = TIME * speed;
float acc = 0.0;
vec3 p = ro;

for(int i = 0; i < 48; i++) {
float d = map(p, t);
if(d < 0.001 || p.z > 10.0) break;
p += rd * d;
acc += 1.0;
}

float intensity = acc / 48.0;
vec3 col = hsv2rgb(vec3(hueShift + p.z * 0.05 + TIME * 0.1, 0.8, 1.0));
col *= intensity * glowIntensity * 2.0;

float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
gl_FragColor = vec4(col, alpha);
}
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
"NAME": "coreGlow",
"TYPE": "float",
"DEFAULT": 0.9,
"MIN": 0.2,
"MAX": 1.5
},
{
"NAME": "gearDensity",
"TYPE": "float",
"DEFAULT": 5.0,
"MIN": 2.0,
"MAX": 10.0
},
{
"NAME": "pulseRate",
"TYPE": "float",
"DEFAULT": 1.0,
"MIN": 0.0,
"MAX": 3.0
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

float map(vec3 p) {
float t = TIME * speed;
p.xy *= rot(t * 0.2);
vec3 q = p;
q.z = mod(p.z, 4.0) - 2.0;
float d1 = length(max(abs(q) - vec3(1.2, 1.2, 0.2), 0.0)) - 0.1;
float ang = atan(q.y, q.x);
float gears = sin(ang * gearDensity + t * 2.0);
float d2 = length(q.xy) - (0.8 + 0.1 * gears);
float cyl = max(d2, abs(q.z) - 1.8);
float pistons = length(q.xy) - (0.4 + 0.15 * sin(t * pulseRate * 4.0 + q.z * 3.0));
float d = min(d1, -cyl);
d = min(d, pistons);
return d;
}

void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
vec3 ro = vec3(0.0, 0.0, TIME * speed);
vec3 rd = normalize(vec3(uv, 1.0));
rd.xy *= rot(sin(TIME * 0.1) * 0.2);

float d = 0.0;
float dist = 0.0;
for(int i = 0; i < 48; i++) {
p = ro + rd * dist;
float s = map(p);
dis += s;
if(s < 0.001 || dist > 20.0) break;
}

vec3 p = ro + rd * dist;
vec3 col = vec3(0.0);
if(dist < 20.0) {
float lit = 1.0 - (dist / 20.0);
col = vec3(0.1, 0.8, 1.0) * (2.0 / (dist * dist * 0.1 + 1.0)) * coreGlow;
col += vec3(0.8, 0.2, 0.5) * max(0.0, sin(p.z * 2.0));
col *= lit;
}

vec3 baseCol = hsv2rgb(vec3(hueShift + length(uv) * 0.3, 0.8, 1.0));
col *= baseCol;

float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
gl_FragColor = vec4(col, alpha);
}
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
"DEFAULT": 1.5,
"MIN": 0.5,
"MAX": 3.0
},
{
"NAME": "gateMove",
"TYPE": "float",
"DEFAULT": 0.5,
"MIN": 0.0,
"MAX": 2.0
},
{
"NAME": "glowIntensity",
"TYPE": "float",
"DEFAULT": 1.0,
"MIN": 0.2,
"MAX": 1.5
}
]
}*/

mat2 rot(float a) {
float c = cos(a), s = sin(a);
return mat2(c, -s, s, c);
}

float box(vec3 p, vec3 b) {
vec3 d = abs(p) - b;
return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p) {
vec3 q = p;
q.xy *= rot(TIME * 0.1 * speed);
float t = TIME * speed * gateMove;
float gate = abs(q.z - round(q.z / 4.0) * 4.0) - (0.5 + 0.3 * sin(t));
float corridor = 2.0 - max(abs(q.x), abs(q.y));
float mechanism = box(mod(q + 2.0, 4.0) - 2.0, vec3(0.8, 0.8, 0.2));
float dist = max(corridor, -gate);
dist = min(dist, mechanism);
return dist;
}

void main() {
vec2 uv = (gl_FragCoord.xy * 2.0 - RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
vec3 ro = vec3(0.0, 0.0, TIME * speed);
vec3 rd = normalize(vec3(uv, 1.0));
rd.xy *= rot(sin(TIME * 0.2) * 0.2);

float d = 0.0, acc = 0.0;
vec3 p = ro;
for(int i = 0; i < 48; i++) {
float h = map(p);
if(h < 0.001 || d > 20.0) break;
d += h;
p = ro + rd * d;
acc += 1.0;
}

vec3 col = vec3(0.0);
if(d < 20.0) {
float f = 1.0 - (d / 20.0);
col = vec3(0.1, 0.7, 1.0) * (acc / 48.0) * f * glowIntensity;
}

col += vec3(0.05, 0.2, 0.4) * (1.0 - length(uv));
col = clamp(col, 0.0, 1.0);
float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
gl_FragColor = vec4(col, alpha);
}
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
"DEFAULT": 2.0,
"MIN": 1.0,
"MAX": 5.0
},
{
"NAME": "glowIntensity",
"TYPE": "float",
"DEFAULT": 0.8,
"MIN": 0.1,
"MAX": 1.5
},
{
"NAME": "metalness",
"TYPE": "float",
"DEFAULT": 0.7,
"MIN": 0.0,
"MAX": 1.0
}
]
}*/

float sdBox(vec3 p, vec3 b) {
vec3 d = abs(p) - b;
return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p) {
float t = TIME * speed;
p.z += t;
p = mod(p, 4.0) - 2.0;

float box = sdBox(p, vec3(0.8, 1.2 * complexity, 0.8));
float cyl = length(p.xz) - 0.3;
float piston = max(box, -cyl);

vec3 q = p;
q.y += sin(t * 2.0 + p.z) * 0.4;
float inner = sdBox(q, vec3(0.5, 0.2, 0.5));

return min(piston, inner);
}

void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
vec3 ro = vec3(0.0, 0.0, -3.0);
vec3 rd = normalize(vec3(uv, 1.0));

float d = 0.0;
float acc = 0.0;
for(int i = 0; i < 40; i++) {
vec3 p = ro + rd * d;
float dt = map(p);
if(dt < 0.001 || d > 20.0) break;
d += dt;
acc += 0.1;
}

vec3 col = vec3(0.02);
if(d < 20.0) {
float shade = clamp(1.0 - (d / 20.0), 0.0, 1.0);
float structure = clamp(acc * 0.1 * glowIntensity, 0.0, 1.0);
col = vec3(structure * (0.5 + 0.5 * metalness) + shade * 0.2);
}

col *= vec3(0.9, 0.95, 1.0);
gl_FragColor = vec4(col, 1.0);
}
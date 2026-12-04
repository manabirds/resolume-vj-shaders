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
"NAME": "scaleVal",
"TYPE": "float",
"DEFAULT": 1.2,
"MIN": 0.5,
"MAX": 2.5
},
{
"NAME": "density",
"TYPE": "float",
"DEFAULT": 5.0,
"MIN": 2.0,
"MAX": 10.0
},
{
"NAME": "glowInt",
"TYPE": "float",
"DEFAULT": 0.9,
"MIN": 0.2,
"MAX": 1.5
},
{
"NAME": "pulse",
"TYPE": "float",
"DEFAULT": 0.5,
"MIN": 0.0,
"MAX": 1.0
},
{
"NAME": "twist",
"TYPE": "float",
"DEFAULT": 0.3,
"MIN": -1.0,
"MAX": 1.0
}
]
}*/

vec3 palette(float t, float shift) {
vec3 a = vec3(0.5, 0.5, 0.5);
vec3 b = vec3(0.5, 0.5, 0.5);
vec3 c = vec3(1.0, 1.0, 1.0);
vec3 d = vec3(0.0, 0.33, 0.67) + shift;
return a + b * cos(6.28318 * (c * t + d));
}

void main(void) {
vec2 uv = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
float t = TIME * speed * 0.5;

float r = length(uv);
float a = atan(uv.y, uv.x);
a += twist * sin(r * 2.0 - t);

float d = 0.5 / (r + 0.05);
float id = floor(d * density - t);

d = fract(d * density - t) - 0.5;

float c = abs(d);
float angleGate = abs(sin(a * 6.0 + t));

float edge = smoothstep(0.4, 0.45, abs(uv.x)) * smoothstep(0.4, 0.45, abs(uv.y));
vec3 col = vec3(0.0);

if (r < 0.95) {
float glow = 0.02 / (c + 0.01);
vec3 baseCol = palette(id * 0.1 + hueShift, hueShift);
col = baseCol * glow * glowInt * (1.0 + pulse * sin(TIME * 4.0));
}

float centerGlow = 0.1 / (r + 0.1);
col += vec3(0.1, 0.4, 0.8) * centerGlow * glowInt;

float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
gl_FragColor = vec4(col, alpha);
}
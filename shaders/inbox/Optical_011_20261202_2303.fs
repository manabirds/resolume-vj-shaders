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
"NAME": "density",
"TYPE": "float",
"DEFAULT": 20.0,
"MIN": 5.0,
"MAX": 50.0
},
{
"NAME": "twist",
"TYPE": "float",
"DEFAULT": 1.5,
"MIN": -5.0,
"MAX": 5.0
},
{
"NAME": "glowIntensity",
"TYPE": "float",
"DEFAULT": 1.0,
"MIN": 0.0,
"MAX": 1.5
}
]
}*/

vec3 palette(float t) {
vec3 a = vec3(0.5, 0.5, 0.5);
vec3 b = vec3(0.5, 0.5, 0.5);
vec3 c = vec3(1.0, 1.0, 1.0);
vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
return a + b * cos(6.28318 * (c * t + d));
}

void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
float t = TIME * speed;

float r = length(uv);
float a = atan(uv.y, uv.x);

float angle1 = a + t * 0.2 + sin(r * twist - t);
float angle2 = a - t * 0.3 + cos(r * twist + t);

float p1 = sin(r * density + angle1 * 4.0);
float p2 = cos(r * density - angle2 * 4.0);

float pattern = abs(p1 * p2);
pattern = pow(pattern, 0.25);

float lissajous = sin(uv.x * 10.0 + t) * cos(uv.y * 10.0 - t);
float combined = mix(pattern, abs(lissajous), 0.3);

vec3 col = palette(combined + t * 0.1) * combined * glowIntensity;

float mask = smoothstep(0.8, 0.1, r);
col *= mask;

float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
gl_FragColor = vec4(col, alpha);
}
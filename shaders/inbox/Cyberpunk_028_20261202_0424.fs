/*{
"ISFVSN": "2.0",
"INPUTS": [
{
"NAME": "speed",
"TYPE": "float",
"DEFAULT": 1.0,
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
"NAME": "gridScale",
"TYPE": "float",
"DEFAULT": 5.0,
"MIN": 1.0,
"MAX": 10.0
},
{
"NAME": "laserIntensity",
"TYPE": "float",
"DEFAULT": 0.8,
"MIN": 0.0,
"MAX": 1.5
},
{
"NAME": "glowIntensity",
"TYPE": "float",
"DEFAULT": 0.7,
"MIN": 0.1,
"MAX": 1.5
},
{
"NAME": "complexity",
"TYPE": "float",
"DEFAULT": 3.0,
"MIN": 1.0,
"MAX": 6.0
}
]
}*/

vec3 hsv2rgb(vec3 c) {
vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
float t = TIME * speed * 1.5;

vec3 col = vec3(0.0);

vec2 p = uv;
float r = length(p);
float a = atan(p.y, p.x);

for(float i = 1.0; i <= 5.0; i++) {
if(i > complexity) break;
float fi = i;
float phase = t * (0.2 + fi * 0.1);
vec2 rayUv = p;
float beam = abs(sin(a * (fi + 2.0) + phase) * cos(r * gridScale - t * 2.0));
beam = pow(beam, 4.0);
col += hsv2rgb(vec3(hueShift + fi * 0.15 + t * 0.05, 0.8, 1.0)) * beam * laserIntensity * (1.0 / (r + 0.2));
}

vec2 gridUv = uv;
float perspective = 1.0 / (abs(gridUv.y) + 0.1);
vec2 gPos = vec2(gridUv.x * perspective, perspective - t);
vec2 g = fract(gPos * gridScale) - 0.5;
float gridLine = smoothstep(0.4, 0.45, abs(g.x)) + smoothstep(0.4, 0.45, abs(g.y));
vec3 gridColor = hsv2rgb(vec3(hueShift + 0.6, 0.9, 0.8));
col += gridColor * gridLine * perspective * 0.3 * (1.0 - smoothstep(0.0, 1.5, abs(uv.y)));

col *= glowIntensity;
col = mix(col, vec3(dot(col, vec3(0.299, 0.587, 0.114))), -0.1);
col = clamp(col, 0.0, 1.0);

float alpha = dot(col, vec3(0.299, 0.587, 0.114));
gl_FragColor = vec4(col, alpha);
}
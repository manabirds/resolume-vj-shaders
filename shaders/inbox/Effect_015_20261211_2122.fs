/*{
"ISFVSN": "2.0",
"INPUTS": [
{
"NAME": "inputImage",
"TYPE": "image"
},
{
"NAME": "speed",
"TYPE": "float",
"DEFAULT": 1.0,
"MIN": 0.0,
"MAX": 3.0
},
{
"NAME": "segments",
"TYPE": "float",
"DEFAULT": 6.0,
"MIN": 2.0,
"MAX": 16.0
},
{
"NAME": "chromaSplit",
"TYPE": "float",
"DEFAULT": 0.02,
"MIN": 0.0,
"MAX": 0.1
},
{
"NAME": "zoom",
"TYPE": "float",
"DEFAULT": 1.0,
"MIN": 0.5,
"MAX": 2.0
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
void main() {
vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
vec2 centerUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
float audioFactor = 1.0 + audioBass * 0.3;

float r = length(centerUV) * zoom * audioFactor;
float a = atan(centerUV.y, centerUV.x);

float segAngle = 6.2831853 / segments;
a = mod(a, segAngle);
a = abs(a - segAngle * 0.5);

vec2 st = vec2(cos(a), sin(a)) * r + 0.5;

float glitch = sin(uv.y * 100.0 + t * 5.0) * audioHigh * 0.02;
st.x += glitch;

float split = chromaSplit * (1.0 + audioMed);
vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(st + vec2(split, 0.0), 0.0, 1.0));
vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(st, 0.0, 1.0));
vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(st - vec2(split, 0.0), 0.0, 1.0));

vec4 finalCol = vec4(colR.r, colG.g, colB.b, 1.0);
finalCol.rgb *= glowIntensity;

gl_FragColor = finalCol;
}

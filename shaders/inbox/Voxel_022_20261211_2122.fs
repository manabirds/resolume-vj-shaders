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
"NAME": "scale",
"TYPE": "float",
"DEFAULT": 10.0,
"MIN": 4.0,
"MAX": 25.0
},
{
"NAME": "hueShift",
"TYPE": "float",
"DEFAULT": 0.5,
"MIN": 0.0,
"MAX": 1.0
},
{
"NAME": "glowIntensity",
"TYPE": "float",
"DEFAULT": 1.0,
"MIN": 0.2,
"MAX": 1.5
},
{
"NAME": "primaryColor",
"TYPE": "color",
"DEFAULT": [0.0, 0.9, 1.0, 1.0]
},
{
"NAME": "secondaryColor",
"TYPE": "color",
"DEFAULT": [1.0, 0.0, 0.6, 1.0]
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
float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
float audioBoost = 1.0 + audioBass * 0.8;

vec2 st = uv * scale;
st.x += st.y * 0.5;
st.y *= 0.866025;

vec2 id = floor(st);
st = fract(st) - 0.5;

float dist = length(id);
float wave = sin(dist * 0.5 - t + phase * 6.2831853) * 0.5 + 0.5;
wave *= audioBoost;

vec3 col = vec3(0.0);
float d = max(abs(st.x), abs(st.y));
float cubeSize = 0.45 * (0.3 + 0.7 * wave);

if (d < cubeSize) {
float topShade = 1.0;
float leftShade = 0.7;
float rightShade = 0.4;

vec3 baseCol = mix(primaryColor.rgb, secondaryColor.rgb, clamp(wave + hueShift - floor(wave + hueShift), 0.0, 1.0));

if (st.y > 0.0 && abs(st.x) < st.y) {
col = baseCol * topShade;
} else if (st.x < 0.0) {
col = baseCol * leftShade;
} else {
col = baseCol * rightShade;
}

float edge = smoothstep(cubeSize - 0.08, cubeSize, d);
col += vec3(1.0) * (1.0 - edge) * glowIntensity * 0.5;
} else if (d < cubeSize + 0.06) {
col = primaryColor.rgb * glowIntensity * wave;
}

gl_FragColor = vec4(col, 1.0);
}

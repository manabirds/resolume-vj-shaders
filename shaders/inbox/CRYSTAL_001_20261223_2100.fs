/*{
"ISFVSN": "2.0",
"CREDIT": "Resolume Expert",
"DESCRIPTION": "Crystal Refraction and Diamond Sparkles Layer 4",
"CATEGORIES": ["CRYSTAL"],
"INPUTS": [
{
"NAME": "uSpeed",
"TYPE": "float",
"DEFAULT": 0.5,
"MIN": 0.0,
"MAX": 2.5
},
{
"NAME": "uScale",
"TYPE": "float",
"DEFAULT": 4.0,
"MIN": 1.5,
"MAX": 10.0
},
{
"NAME": "uDispersion",
"TYPE": "float",
"DEFAULT": 0.04,
"MIN": 0.0,
"MAX": 0.15
},
{
"NAME": "uSparkle",
"TYPE": "float",
"DEFAULT": 1.4,
"MIN": 0.3,
"MAX": 3.0
},
{
"NAME": "uAudioHigh",
"TYPE": "float",
"DEFAULT": 0.0,
"MIN": 0.0,
"MAX": 1.0
}
]
}*/
const float PI = 3.14159265359;

float rand(vec2 co) {
return fract(sin(dot(co, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

vec2 p = uv * uScale;
float ang = t * 0.2;
mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
p = rot * p;

vec2 g = fract(p) - 0.5;
vec2 id = floor(p);

float cellRand = rand(id);
float facetAngle = cellRand * 6.2831 + t;
vec2 normal = vec2(cos(facetAngle), sin(facetAngle));

float dist = dot(g, normal);
float sparkle = pow(max(0.0, 1.0 - abs(dist * 4.0)), 3.0) * uSparkle;
sparkle *= (1.0 + audioHigh * 3.0);

vec3 col = vec3(0.0);
col.r += sin(dist * 10.0 + t + uDispersion) * 0.5 + 0.5;
col.g += sin(dist * 10.0 + t) * 0.5 + 0.5;
col.b += sin(dist * 10.0 + t - uDispersion) * 0.5 + 0.5;

col *= sparkle;
col += vec3(0.1, 0.4, 0.8) * (1.0 - length(uv));
col += vec3(0.9, 0.9, 1.0) * sparkle * sparkle;

col = col / (col + vec3(1.0));
gl_FragColor = vec4(col, 1.0);
}

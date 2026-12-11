/*{
"ISFVSN": "2.0",
"INPUTS": [
{
"NAME": "speed",
"TYPE": "float",
"DEFAULT": 0.6,
"MIN": 0.0,
"MAX": 3.0
},
{
"NAME": "complexity",
"TYPE": "float",
"DEFAULT": 6.0,
"MIN": 3.0,
"MAX": 16.0
},
{
"NAME": "hueShift",
"TYPE": "float",
"DEFAULT": 0.2,
"MIN": 0.0,
"MAX": 1.0
},
{
"NAME": "glowIntensity",
"TYPE": "float",
"DEFAULT": 1.2,
"MIN": 0.2,
"MAX": 1.5
},
{
"NAME": "primaryColor",
"TYPE": "color",
"DEFAULT": [0.0, 1.0, 0.8, 1.0]
},
{
"NAME": "coreColor",
"TYPE": "color",
"DEFAULT": [1.0, 0.4, 0.0, 1.0]
}
]
}*/
void main() {
vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
float r = length(uv);
float a = atan(uv.y, uv.x);

float audioPulse = 1.0 + audioVolume * 1.5;

float gear1 = abs(sin(a * complexity + t));
float mask1 = smoothstep(0.35 * audioPulse, 0.36 * audioPulse, r) - smoothstep(0.48, 0.49, r);

float gear2 = abs(cos(a * (complexity * 1.5) - t * 1.5));
float mask2 = smoothstep(0.22, 0.23, r) - smoothstep(0.32 * audioPulse, 0.33 * audioPulse, r);

float core = smoothstep(0.18, 0.0, r) * (1.0 + audioBass * 2.0);

vec3 col = vec3(0.0);
col += primaryColor.rgb * gear1 * mask1 * glowIntensity;
col += secondaryColor(coreColor.rgb, primaryColor.rgb, sin(t)*0.5+0.5) * gear2 * mask2 * glowIntensity;
col += coreColor.rgb * core * glowIntensity * 2.0;

float ring = smoothstep(0.01, 0.0, abs(r - 0.55 - 0.05 * sin(t * 2.0)));
col += primaryColor.rgb * ring * glowIntensity;

float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
gl_FragColor = vec4(col, alpha);
}
